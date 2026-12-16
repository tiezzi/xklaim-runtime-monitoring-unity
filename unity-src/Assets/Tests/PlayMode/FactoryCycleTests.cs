using System;
using System.Collections;
using System.Reflection;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class FactoryCycleTests
{
    private float originalTimeScale;
    private float originalMaximumDeltaTime;

    [SetUp]
    public void SetUp()
    {
        originalTimeScale = Time.timeScale;
        originalMaximumDeltaTime = Time.maximumDeltaTime;
        Time.timeScale = 20f;
        Time.maximumDeltaTime = 0.25f;
    }

    [TearDown]
    public void TearDown()
    {
        Time.timeScale = originalTimeScale;
        Time.maximumDeltaTime = originalMaximumDeltaTime;
    }

    [UnityTest]
    public IEnumerator JavaPostDispatchesCommandPayload()
    {
        SceneManager.LoadScene("SampleScene", LoadSceneMode.Single);
        yield return null;

        string[] payloads = { "normal", "warning", "emergency" };
        string[] expectedLogs = { "Normal", "Warning", "Emergency" };
        for (int i = 0; i < payloads.Length; i++)
        {
            LogAssert.Expect(LogType.Log, expectedLogs[i]);
            yield return PostCommand(payloads[i]);
            yield return null;
        }

        yield return PostCommand("Halt");
        yield return PostCommand("unknown", 400L);

        yield return null;
        LogAssert.NoUnexpectedReceived();
    }

    [UnityTest]
    public IEnumerator JavaCommandsMoveGraspAndReleaseProducts()
    {
        SceneManager.LoadScene("SampleScene", LoadSceneMode.Single);
        yield return null;

        MonoBehaviour arm = ComponentOn("Robotic Arm", "RoboticArmController");
        MonoBehaviour station = ComponentOn("Loading Cart", "CartStation");
        MonoBehaviour conveyor = ComponentOn("Conveyor Belt", "ConveyorFeed");
        Transform wrist = Read<Transform>(arm, "wrist");
        Assert.IsNotNull(wrist);
        Transform leftFinger = Read<Transform>(arm, "leftFinger");
        Transform rightFinger = Read<Transform>(arm, "rightFinger");
        Vector3 home = wrist.position;
        Vector3 pickup = Read<Vector3>(conveyor, "PickupPosition") + Vector3.up * 0.245f;

        yield return Until(() => Read<bool>(conveyor, "HasProductAtPickup"),
            "No package reached the pickup coordinate.");
        Time.timeScale = 1f;
        for (int i = 0; i < 5; i++)
        {
            yield return null;
            Assert.Less(Vector3.Distance(home, wrist.position), 0.001f,
                "The arm moved without a Java command.");
        }

        yield return PostCommand("move_Normal_to_PICK_COORDINATE");
        yield return Until(() => Vector3.Distance(home, wrist.position) > 0.1f,
            "The normal pickup command did not start moving the arm.");
        yield return PostCommand("Halt");
        for (int i = 0; i < 3; i++) yield return null;
        Vector3 haltedPosition = wrist.position;
        for (int i = 0; i < 5; i++)
        {
            yield return null;
            Assert.Less(Vector3.Distance(haltedPosition, wrist.position), 0.001f,
                "Halt did not stop the arm.");
        }

        yield return PostCommand("move_Normal_to_PICK_COORDINATE");
        yield return Until(() => Vector3.Distance(pickup, wrist.position) < 0.01f,
            "The arm did not reach the pickup coordinate.");
        yield return PostCommand("gripper_Grasp");
        yield return Until(() => Read<Transform>(arm, "HeldProduct") != null,
            "The grasp command did not attach the package.");
        Transform firstProduct = Read<Transform>(arm, "HeldProduct");
        Assert.AreSame(wrist, firstProduct.parent);
        Assert.AreEqual(-0.19f, leftFinger.localPosition.x, 0.001f);
        Assert.AreEqual(0.19f, rightFinger.localPosition.x, 0.001f);

        Vector3 firstSlot = Call<Vector3>(station, "GetNextSlot") + Vector3.up * 0.245f;
        yield return PostCommand("move_Slowly_to_PLACE_COORDINATE");
        yield return Until(() => Vector3.Distance(firstSlot, wrist.position) < 0.01f,
            "The slow placement command did not reach the cart slot.");
        yield return PostCommand("gripper_Release");
        yield return Until(() => Read<int>(station, "TotalLoaded") == 1,
            "The release command did not place the first package.");
        Assert.IsNull(Read<Transform>(arm, "HeldProduct"));
        Assert.AreSame(Read<Transform>(station, "CurrentLoad"), firstProduct.parent);
        Assert.AreEqual(-0.23f, leftFinger.localPosition.x, 0.001f);
        Assert.AreEqual(0.23f, rightFinger.localPosition.x, 0.001f);

        yield return Until(() => Read<bool>(conveyor, "HasProductAtPickup"),
            "No second package reached the pickup coordinate.");
        yield return PostCommand("move_Slowly_to_PICK_COORDINATE");
        yield return Until(() => Vector3.Distance(pickup, wrist.position) < 0.01f,
            "The slow pickup command did not reach the package.");
        yield return PostCommand("gripper_Grasp");
        yield return Until(() => Read<Transform>(arm, "HeldProduct") != null,
            "The second grasp command did not attach a package.");
        Vector3 secondSlot = Call<Vector3>(station, "GetNextSlot") + Vector3.up * 0.245f;
        yield return PostCommand("move_Normal_to_PLACE_COORDINATE");
        yield return Until(() => Vector3.Distance(secondSlot, wrist.position) < 0.01f,
            "The normal placement command did not reach the cart slot.");
        yield return PostCommand("gripper_Release");
        yield return Until(() => Read<int>(station, "TotalLoaded") == 2,
            "The second package was not placed.");
        Assert.AreEqual(2, Read<Transform>(station, "CurrentLoad").childCount);
    }

    [UnityTest]
    public IEnumerator QueuedJavaCommandsCompleteOnePickupAndPlacement()
    {
        SceneManager.LoadScene("SampleScene", LoadSceneMode.Single);
        yield return null;

        MonoBehaviour arm = ComponentOn("Robotic Arm", "RoboticArmController");
        MonoBehaviour station = ComponentOn("Loading Cart", "CartStation");
        MonoBehaviour conveyor = ComponentOn("Conveyor Belt", "ConveyorFeed");
        yield return Until(() => Read<bool>(conveyor, "HasProductAtPickup"),
            "No package reached the pickup coordinate.");
        Time.timeScale = 1f;

        yield return PostCommand("move_Normal_to_PICK_COORDINATE");
        yield return PostCommand("gripper_Grasp");
        yield return PostCommand("move_Normal_to_PLACE_COORDINATE");
        yield return PostCommand("gripper_Release");

        yield return Until(() => Read<int>(station, "TotalLoaded") == 1,
            "The queued Java commands did not load a package.");
        Assert.IsNull(Read<Transform>(arm, "HeldProduct"));
    }

    [UnityTest]
    public IEnumerator HumanOperatorControlsArmSafetySpeed()
    {
        SceneManager.LoadScene("SampleScene", LoadSceneMode.Single);
        yield return null;

        Transform floor = GameObject.Find("Factory Floor").transform;
        Assert.AreEqual(50f, floor.localScale.x, 0.001f);
        Assert.AreEqual(20f, floor.localScale.z, 0.001f);

        GameObject armObject = GameObject.Find("Robotic Arm");
        SphereCollider[] zones = armObject.GetComponents<SphereCollider>();
        Assert.AreEqual(2, zones.Length, "The arm needs two spherical safety triggers.");
        Assert.IsTrue(zones[0].isTrigger);
        Assert.IsTrue(zones[1].isTrigger);
        Assert.AreEqual(1.65f, zones[0].radius, 0.001f);
        Assert.AreEqual(3.30f, zones[1].radius, 0.001f);

        GameObject human = GameObject.Find("Human Operator");
        Assert.IsNotNull(human);
        Assert.IsNotNull(human.GetComponent<CapsuleCollider>());
        Rigidbody body = human.GetComponent<Rigidbody>();
        Assert.IsNotNull(body);
        Assert.IsFalse(body.isKinematic);
        Assert.IsTrue(body.useGravity);

        MonoBehaviour arm = ComponentOn("Robotic Arm", "RoboticArmController");
        MonoBehaviour operatorController = ComponentOn("Human Operator", "HumanOperatorController");
        Assert.AreSame(zones[0], Read<SphereCollider>(arm, "innerZone"));
        Assert.AreSame(zones[1], Read<SphereCollider>(arm, "outerZone"));
        Assert.AreSame(human.GetComponent<CapsuleCollider>(), Read<Collider>(arm, "operatorCollider"));
        Assert.AreEqual("Normal", Read<object>(arm, "SafetyMode").ToString());

        Transform wrist = Read<Transform>(arm, "wrist");
        Vector3 home = wrist.position;
        MonoBehaviour conveyor = ComponentOn("Conveyor Belt", "ConveyorFeed");
        yield return Until(() => Read<bool>(conveyor, "HasProductAtPickup"),
            "No package reached the pickup coordinate before the safety check.");
        Time.timeScale = 1f;
        yield return PostCommand("move_Normal_to_PICK_COORDINATE");
        yield return Until(() => Vector3.Distance(wrist.position, home) > 0.1f,
            "The arm never started moving before the safety check.");

        operatorController.enabled = false;
        body.position = new Vector3(0f, 0f, -2.5f);
        yield return Until(() => Read<object>(arm, "SafetyMode").ToString() == "Slow",
            "The outer safety trigger did not slow the arm.");

        body.position = new Vector3(0f, 0f, -1f);
        yield return Until(() => Read<object>(arm, "SafetyMode").ToString() == "Stopped",
            "The inner safety trigger did not stop the arm.");
        Vector3 stoppedPosition = wrist.position;
        for (int i = 0; i < 5; i++)
        {
            yield return null;
            Assert.Less(Vector3.Distance(stoppedPosition, wrist.position), 0.001f,
                "The arm moved while the operator was in the inner safety zone.");
        }

        body.position = new Vector3(0f, 0f, -2.5f);
        yield return Until(() => Read<object>(arm, "SafetyMode").ToString() == "Slow",
            "The arm did not resume at slow speed after leaving the inner zone.");

        body.position = new Vector3(0f, 0f, -3.8f);
        yield return Until(() => Read<object>(arm, "SafetyMode").ToString() == "Normal",
            "The arm did not return to normal speed outside the outer zone.");
    }

    [UnityTest]
    public IEnumerator OperatorCannotPassThroughConveyorCartOrArm()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene", LoadSceneMode.Single);
        yield return null;

        ComponentOn("Factory Controller", "FactoryController").enabled = false;
        ComponentOn("Human Operator", "HumanOperatorController").enabled = false;
        Rigidbody body = GameObject.Find("Human Operator").GetComponent<Rigidbody>();
        Assert.IsFalse(body.isKinematic);
        Assert.AreEqual(CollisionDetectionMode.ContinuousDynamic, body.collisionDetectionMode);

        AssertSolidCollider("Factory Floor");
        AssertSolidCollider("Belt Surface");
        AssertSolidCollider("Front Guide Rail");
        AssertSolidCollider("Cart Deck");
        AssertSolidCollider("Cart Side Wall");
        AssertSolidCollider("Robot Pedestal");
        AssertSolidCollider("Robot Column");
        AssertSolidCollider("Upper Arm");
        AssertSolidCollider("Gripper Housing");

        yield return PushForward(body, new Vector3(-2.25f, 0f, -1.35f));
        Assert.Less(body.position.z, -0.8f, "The operator crossed the conveyor.");

        yield return PushForward(body, new Vector3(2.6f, 0f, -1.4f));
        Assert.Less(body.position.z, -0.9f, "The operator crossed the cart.");

        yield return PushForward(body, new Vector3(0.45f, 0f, -1.2f));
        Assert.Less(body.position.z, -0.35f, "The operator crossed the robotic arm base.");
    }

    private static IEnumerator PushForward(Rigidbody body, Vector3 start)
    {
        body.position = start;
        body.linearVelocity = Vector3.zero;
        Physics.SyncTransforms();
        yield return new WaitForFixedUpdate();

        for (int i = 0; i < 70; i++)
        {
            body.linearVelocity = new Vector3(0f, body.linearVelocity.y, 2.5f);
            yield return new WaitForFixedUpdate();
        }
    }

    private static IEnumerator PostCommand(string command, long expectedResponseCode = 202L)
    {
        const string commandUrl = "http://127.0.0.1:8081/command";
        using (UnityWebRequest request = new UnityWebRequest(
            commandUrl, UnityWebRequest.kHttpVerbPOST))
        {
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(command));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "text/plain; charset=UTF-8");
            request.timeout = 5;
            yield return request.SendWebRequest();
            if (expectedResponseCode < 400)
                Assert.AreEqual(UnityWebRequest.Result.Success, request.result, request.error);
            Assert.AreEqual(expectedResponseCode, request.responseCode,
                "Unexpected response to Java command: " + command);
        }
    }

    private static void AssertSolidCollider(string objectName)
    {
        GameObject owner = GameObject.Find(objectName);
        Assert.IsNotNull(owner, "SampleScene must contain " + objectName + ".");
        Collider collider = owner.GetComponent<Collider>();
        Assert.IsNotNull(collider, objectName + " needs a collider.");
        Assert.IsFalse(collider.isTrigger, objectName + " must block the operator.");
    }

    private static MonoBehaviour ComponentOn(string objectName, string componentName)
    {
        GameObject owner = GameObject.Find(objectName);
        Assert.IsNotNull(owner, "SampleScene must contain " + objectName + ".");
        foreach (MonoBehaviour component in owner.GetComponents<MonoBehaviour>())
            if (component != null && component.GetType().Name == componentName)
                return component;

        Assert.Fail(objectName + " must have a " + componentName + " component.");
        return null;
    }

    private static IEnumerator Until(Func<bool> condition, string failureMessage)
    {
        float deadline = Time.realtimeSinceStartup + 45f;
        while (!condition())
        {
            Assert.Less(Time.realtimeSinceStartup, deadline, failureMessage);
            yield return null;
        }
    }

    private static T Read<T>(MonoBehaviour component, string name)
    {
        Type type = component.GetType();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        PropertyInfo property = type.GetProperty(name, flags);
        if (property != null) return (T)property.GetValue(component);

        FieldInfo field = type.GetField(name, flags);
        Assert.IsNotNull(field, "Missing " + type.Name + " member: " + name);
        return (T)field.GetValue(component);
    }

    private static T Call<T>(MonoBehaviour component, string name)
    {
        Type type = component.GetType();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        MethodInfo method = type.GetMethod(name, flags);
        Assert.IsNotNull(method, "Missing " + type.Name + " method: " + name);
        return (T)method.Invoke(component, null);
    }
}
