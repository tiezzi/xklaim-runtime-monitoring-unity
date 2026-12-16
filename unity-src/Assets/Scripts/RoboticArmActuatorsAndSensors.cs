using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;

public class RoboticArmActuatorsAndSensors : MonoBehaviour
{
    public enum SensorStatus { Normal, Warning, Emergency }
    private enum MotionDestination { None, Pickup, Place }
    private enum MotionStage { Lift, Travel, Descend }

    public ConveyorFeed conveyor;
    public CartStation cartStation;
    public Collider operatorCollider;
    public SphereCollider innerZone;
    public SphereCollider outerZone;
    public Transform shoulder;
    public Transform elbow;
    public Transform upperArm;
    public Transform forearm;
    public Transform wrist;
    public Transform leftFinger;
    public Transform rightFinger;

    public SensorStatus ProximitySensorStatus { get; private set; } = SensorStatus.Normal;
    public bool WaitingForCart { get; private set; }
    public Transform HeldProduct => heldProduct;
    public bool IsMoving => motionDestination != MotionDestination.None;
    public bool GripperClosed => gripperClosed;

    private const float GripOffset = 0.245f;
    // private const float ArmSpeed = 1.8f;
    // private const float SlowArmSpeed = ArmSpeed * 0.55f;
    public float ArmSpeed = 2.5f;
    public float SlowArmSpeed = 1f;


    public const float SLOW_SPEED = 0.55f;
    public const float NORMAL_SPEED = 1f;
    public const float FAST_SPEED = 1.75f;



    private const string EmergencyUrl = "http://127.0.0.1:8080/emergency";
    private const string WarningUrl = "http://127.0.0.1:8080/warning";
    private const string NormalUrl = "http://127.0.0.1:8080/normal";
    private const string armMotionCompletedUrl = "http://127.0.0.1:8082/armMotionCompleted";
    private const string gripperGraspCompletedUrl = "http://127.0.0.1:8082/gripperGraspCompleted";
    private const string gripperReleaseCompletedUrl = "http://127.0.0.1:8082/gripperReleaseCompleted";

    private const string JavaCommandPrefix = "http://127.0.0.1:8081/";
    private const string JavaCommandPath = "/command";
    private const int MaxJavaCommandLength = 32;
    private static readonly Vector3 HomePosition = new Vector3(0.25f, 2.75f, 0f);

    private HttpListener javaCommandListener;
    private readonly ConcurrentQueue<string> pendingJavaCommands = new ConcurrentQueue<string>();
    private readonly Queue<string> scheduledCommands = new Queue<string>();
    private string listenerError;
    private Transform heldProduct;
    private Vector3 motionTarget;
    private Vector3 liftWaypoint;
    private Vector3 travelWaypoint;
    private Vector3 placementSlot;
    private MotionDestination motionDestination;
    private MotionStage motionStage;
    private float commandedSpeed;
    private bool gripperClosed;
    private bool exchangeWhenClear;
    private bool initialized;

    // ***** START *****
    private void Start()
    {
        if (conveyor == null || cartStation == null || operatorCollider == null ||
            innerZone == null || outerZone == null || !innerZone.isTrigger || !outerZone.isTrigger ||
            shoulder == null || elbow == null ||
            upperArm == null || forearm == null || wrist == null || leftFinger == null || rightFinger == null)
        {
            Debug.LogError("Robotic Arm is missing a required reference.", this);
            return;
        }

        wrist.position = HomePosition;
        UpdateArmGeometry();
        initialized = true;
        StartJavaCommandListener();
    }

    // ***** PROXIMITY SENSORS *****

    private void OnTriggerEnter(Collider other)
    {
        UpdateOperatorProximity(other);
    }

    private void OnTriggerStay(Collider other)
    {
        UpdateOperatorProximity(other);
    }

    private void OnTriggerExit(Collider other)
    {
        UpdateOperatorProximity(other);
    }

    private void UpdateOperatorProximity(Collider other)
    {
        if (other != operatorCollider || innerZone == null || outerZone == null) return;

        bool insideInner = Overlaps(innerZone, other);
        bool insideOuter = Overlaps(outerZone, other);
        SetOperatorProximity(insideInner, insideOuter);
    }

    private static bool Overlaps(Collider zone, Collider other)
    {
        return zone.enabled && other.enabled &&
            Physics.ComputePenetration(zone, zone.transform.position, zone.transform.rotation,
                other, other.transform.position, other.transform.rotation, out _, out _);
    }


    public void SetOperatorProximity(bool insideInner, bool insideOuter)
    {
        SensorStatus status = insideInner ? SensorStatus.Emergency
            : insideOuter ? SensorStatus.Warning
            : SensorStatus.Normal;

        if (status == ProximitySensorStatus) return;

        ProximitySensorStatus = status;

        if (status == SensorStatus.Emergency)
        {
            StartCoroutine(NotifyEmergency());
        }
        else if (status == SensorStatus.Warning)
        {
            StartCoroutine(NotifyWarning());
        }
        else
        {
            StartCoroutine(NotifyNormal());
        }
    }

    private IEnumerator NotifyEmergency()
    {
        using (UnityWebRequest request = new UnityWebRequest(EmergencyUrl, UnityWebRequest.kHttpVerbPOST))
        {
            request.uploadHandler = new UploadHandlerRaw(System.Array.Empty<byte>());
            request.downloadHandler = new DownloadHandlerBuffer();
            request.timeout = 2;

            yield return request.SendWebRequest();
            Debug.Log("STOP!!", this);
            if (request.result != UnityWebRequest.Result.Success)
                Debug.LogWarning($"Emergency notification failed: {request.error}", this);
        }
    }

    private IEnumerator NotifyWarning()
    {
        using (UnityWebRequest request = new UnityWebRequest(WarningUrl, UnityWebRequest.kHttpVerbPOST))
        {
            request.uploadHandler = new UploadHandlerRaw(System.Array.Empty<byte>());
            request.downloadHandler = new DownloadHandlerBuffer();
            request.timeout = 2;

            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
                Debug.LogWarning($"Warning notification failed: {request.error}", this);
        }
    }

    private IEnumerator NotifyNormal()
    {
        using (UnityWebRequest request = new UnityWebRequest(NormalUrl, UnityWebRequest.kHttpVerbPOST))
        {
            request.uploadHandler = new UploadHandlerRaw(System.Array.Empty<byte>());
            request.downloadHandler = new DownloadHandlerBuffer();
            request.timeout = 2;

            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
                Debug.LogWarning($"Normal notification failed: {request.error}", this);
        }
    }

    private IEnumerator NotifyArmMotionCompleted()
    {
        using (UnityWebRequest request = new UnityWebRequest(armMotionCompletedUrl, UnityWebRequest.kHttpVerbPOST))
        {
            request.uploadHandler = new UploadHandlerRaw(System.Array.Empty<byte>());
            request.downloadHandler = new DownloadHandlerBuffer();
            request.timeout = 2;

            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
                Debug.LogWarning($"Arm Motion Completed notification failed: {request.error}", this);
        }
    }

    private IEnumerator NotifyGripperGraspCompleted()
    {
        using (UnityWebRequest request = new UnityWebRequest(gripperGraspCompletedUrl, UnityWebRequest.kHttpVerbPOST))
        {
            request.uploadHandler = new UploadHandlerRaw(System.Array.Empty<byte>());
            request.downloadHandler = new DownloadHandlerBuffer();
            request.timeout = 2;

            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
                Debug.LogWarning($"Gripper Grasp Completed notification failed: {request.error}", this);
        }
    }

    private IEnumerator NotifyGripperReleaseCompleted()
    {
        using (UnityWebRequest request = new UnityWebRequest(gripperReleaseCompletedUrl, UnityWebRequest.kHttpVerbPOST))
        {
            request.uploadHandler = new UploadHandlerRaw(System.Array.Empty<byte>());
            request.downloadHandler = new DownloadHandlerBuffer();
            request.timeout = 2;

            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
                Debug.LogWarning($"Gripper Release Completed notification failed: {request.error}", this);
        }
    }

    // ***** ACTUATORS *****

    private void StartJavaCommandListener()
    {
        try
        {
            javaCommandListener = new HttpListener();
            javaCommandListener.Prefixes.Add(JavaCommandPrefix);
            javaCommandListener.Start();
            javaCommandListener.BeginGetContext(ReceiveJavaCommand, javaCommandListener);
        }
        catch (Exception exception)
        {
            javaCommandListener?.Close();
            javaCommandListener = null;
            Debug.LogError("Could not start Java command listener: " + exception.Message, this);
        }
    }

    private void ReceiveJavaCommand(IAsyncResult result)
    {
        HttpListener listener = (HttpListener)result.AsyncState;
        try
        {
            HttpListenerContext context = listener.EndGetContext(result);
            listener.BeginGetContext(ReceiveJavaCommand, listener);

            if (context.Request.Url.AbsolutePath != JavaCommandPath)
            {
                context.Response.StatusCode = 404;
            }
            else if (context.Request.HttpMethod != "POST")
            {
                context.Response.StatusCode = 405;
                context.Response.Headers["Allow"] = "POST";
            }
            else
            {
                char[] payload = new char[MaxJavaCommandLength + 1];
                int length;
                using (StreamReader reader = new StreamReader(context.Request.InputStream, Encoding.UTF8))
                    length = reader.ReadBlock(payload, 0, payload.Length);

                if (length > MaxJavaCommandLength)
                {
                    context.Response.StatusCode = 413;
                }
                else
                {
                    string command = new string(payload, 0, length).Trim();
                    if (IsSupportedCommand(command))
                    {
                        pendingJavaCommands.Enqueue(command);
                        context.Response.StatusCode = 202;
                    }
                    else
                    {
                        context.Response.StatusCode = 400;
                    }
                }
            }

            context.Response.Close();
        }
        catch (HttpListenerException) when (!listener.IsListening)
        {
            // Stopping the listener cancels its pending receive.
        }
        catch (ObjectDisposedException)
        {
            // The scene was unloaded while a request was in progress.
        }
        catch (Exception exception)
        {
            Interlocked.Exchange(ref listenerError, exception.Message);
        }
    }

    private static bool IsSupportedCommand(string command)
    {
        switch (command)
        {
            case "move_Normal_to_PICK_COORDINATE":
            case "move_Slowly_to_PICK_COORDINATE":
            case "move_Normal_to_PLACE_COORDINATE":
            case "move_Slowly_to_PLACE_COORDINATE":
            case "Halt":
            case "gripper_Grasp":
            case "gripper_Release":
                return true;
            default:
                return false;
        }
    }

    private void Update()
    {
        string error = Interlocked.Exchange(ref listenerError, null);
        if (error != null)
            Debug.LogError("Java command listener failed: " + error, this);

        while (pendingJavaCommands.TryDequeue(out string command))
        {
            switch (command)
            {
                case "Halt":
                    Debug.Log("Halt", this);
                    Halt();
                    break;
                default:
                    scheduledCommands.Enqueue(command);
                    break;
            }
        }
    }

    public void Tick(float dt)
    {
        //if (!initialized || SafetyMode == SafetyMotionMode.Stopped) return;
        if (!initialized) return;
        TryStartCartExchange();
        if (motionDestination == MotionDestination.None)
            StartNextCommand();
        if (motionDestination == MotionDestination.None) return;

        if (WaitingForCart)
        {
            if (!cartStation.IsReady || cartStation.LoadedCount == cartStation.Capacity) return;
            WaitingForCart = false;
            ConfigureMotionPath();
        }

        Vector3 waypoint = motionStage == MotionStage.Lift ? liftWaypoint
            : motionStage == MotionStage.Travel ? travelWaypoint : motionTarget;
        float distance = commandedSpeed * dt;
        //if (SafetyMode == SafetyMotionMode.Slow)
        if (commandedSpeed == SlowArmSpeed)
            distance = Mathf.Min(distance, SlowArmSpeed * Time.deltaTime);
        wrist.position = Vector3.MoveTowards(wrist.position, waypoint, distance);
        UpdateArmGeometry();
        TryStartCartExchange();
        if (Vector3.Distance(wrist.position, waypoint) > 0.002f) return;

        if (motionStage == MotionStage.Lift) motionStage = MotionStage.Travel;
        else if (motionStage == MotionStage.Travel) motionStage = MotionStage.Descend;
        else if (motionDestination != MotionDestination.Pickup || heldProduct != null ||
            conveyor.HasProductAtPickup)
        {
            motionDestination = MotionDestination.None;
            Debug.Log("armMotionCompleted", this);
            StartCoroutine(NotifyArmMotionCompleted());
        }
    }

    private void StartNextCommand()
    {
        while (motionDestination == MotionDestination.None && scheduledCommands.Count > 0)
        {
            switch (scheduledCommands.Dequeue())
            {
                case "move_Normal_to_PICK_COORDINATE":
                    Debug.Log("move_Normal_to_PICK_COORDINATE", this);
                    MoveNormalToPickCoordinate();
                    break;
                case "move_Slowly_to_PICK_COORDINATE":
                    Debug.Log("move_Slowly_to_PICK_COORDINATE", this);
                    MoveSlowlyToPickCoordinate();
                    break;
                case "move_Normal_to_PLACE_COORDINATE":
                    Debug.Log("move_Normal_to_PLACE_COORDINATE", this);
                    MoveNormalToPlaceCoordinate();
                    break;
                case "move_Slowly_to_PLACE_COORDINATE":
                    Debug.Log("move_Slowly_to_PLACE_COORDINATE", this);
                    MoveSlowlyToPlaceCoordinate();
                    break;
                case "gripper_Grasp":
                    Debug.Log("gripper_Grasp", this);
                    GripperGrasp();
                    break;
                case "gripper_Release":
                    Debug.Log("gripper_Release", this);
                    GripperRelease();
                    break;
            }
        }
    }

    public void MoveNormalToPickCoordinate()
    {
        BeginMotion(MotionDestination.Pickup, ArmSpeed);
    }

    public void MoveSlowlyToPickCoordinate()
    {
        BeginMotion(MotionDestination.Pickup, SlowArmSpeed);
    }

    public void MoveNormalToPlaceCoordinate()
    {
        BeginMotion(MotionDestination.Place, ArmSpeed);
    }

    public void MoveSlowlyToPlaceCoordinate()
    {
        BeginMotion(MotionDestination.Place, SlowArmSpeed);
    }

    public void Halt()
    {
        scheduledCommands.Clear();
        motionDestination = MotionDestination.None;
        WaitingForCart = false;
    }

    private void BeginMotion(MotionDestination destination, float speed)
    {
        if (!initialized) return;
        motionDestination = destination;
        commandedSpeed = speed;
        WaitingForCart = destination == MotionDestination.Place &&
            (!cartStation.IsReady || cartStation.LoadedCount == cartStation.Capacity);
        if (!WaitingForCart) ConfigureMotionPath();
    }

    private void ConfigureMotionPath()
    {
        if (motionDestination == MotionDestination.Pickup)
        {
            motionTarget = conveyor.PickupPosition + Vector3.up * GripOffset;
        }
        else
        {
            placementSlot = cartStation.GetNextSlot();
            motionTarget = placementSlot + Vector3.up * GripOffset;
        }

        float clearanceY = Mathf.Max(1.9f, wrist.position.y, motionTarget.y + 0.5f);
        liftWaypoint = new Vector3(wrist.position.x, clearanceY, wrist.position.z);
        travelWaypoint = new Vector3(motionTarget.x, clearanceY, motionTarget.z);
        motionStage = MotionStage.Lift;
    }

    public void GripperGrasp()
    {
        if (!initialized) return;
        gripperClosed = true;
        Vector3 pickup = conveyor.PickupPosition + Vector3.up * GripOffset;
        if (heldProduct == null && conveyor.HasProductAtPickup &&
            Vector3.Distance(wrist.position, pickup) <= 0.05f)
        {
            heldProduct = conveyor.TakeProduct();
            if (heldProduct != null)
            {
                heldProduct.SetParent(wrist, true);
                heldProduct.localPosition = new Vector3(0f, -GripOffset, 0f);
                Debug.Log("gripperGraspCompleted", this);
                StartCoroutine(NotifyGripperGraspCompleted());
            }
        }
        UpdateArmGeometry();
    }

    public void GripperRelease()
    {
        if (!initialized) return;
        gripperClosed = false;
        if (heldProduct != null)
        {
            Vector3 place = placementSlot + Vector3.up * GripOffset;
            if (cartStation.IsReady && Vector3.Distance(wrist.position, place) <= 0.05f)
            {
                cartStation.PlaceProduct(heldProduct);
                exchangeWhenClear = cartStation.LoadedCount == cartStation.Capacity;
            }
            else
            {
                heldProduct.SetParent(null, true);
            }
            heldProduct = null;
            Debug.Log("gripperReleaseCompleted", this);
            StartCoroutine(NotifyGripperReleaseCompleted());
        }
        UpdateArmGeometry();
    }

    private void TryStartCartExchange()
    {
        // A full cart can leave after a commanded move lifts the gripper clear.
        if (!exchangeWhenClear || wrist.position.y < placementSlot.y + 0.55f) return;
        cartStation.BeginExchange();
        exchangeWhenClear = false;
    }

    private void UpdateArmGeometry()
    {
        Vector3 start = shoulder.position;
        Vector3 end = wrist.position + Vector3.up * 0.15f;
        Vector3 midpoint = Vector3.Lerp(start, end, 0.5f) + Vector3.up * 0.62f;
        elbow.position = midpoint;
        PlaceLink(upperArm, start, midpoint);
        PlaceLink(forearm, midpoint, end);
        float gap = gripperClosed ? 0.19f : 0.23f;
        leftFinger.localPosition = new Vector3(-gap, -0.18f, 0f);
        rightFinger.localPosition = new Vector3(gap, -0.18f, 0f);
    }

    private static void PlaceLink(Transform link, Vector3 a, Vector3 b)
    {
        link.position = (a + b) * 0.5f;
        link.rotation = Quaternion.FromToRotation(Vector3.up, b - a);
        Vector3 scale = link.localScale;
        scale.y = Vector3.Distance(a, b);
        link.localScale = scale;
    }

    private void OnDestroy()
    {
        javaCommandListener?.Close();
        javaCommandListener = null;
    }

}
