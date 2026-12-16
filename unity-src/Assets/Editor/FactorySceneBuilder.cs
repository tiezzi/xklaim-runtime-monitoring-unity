using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class FactorySceneBuilder
{
    [MenuItem("Tools/Build Robotic Loading Cell")]
    public static void Build()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");

        Material floor = MakeMaterial("Floor", new Color(0.12f, 0.17f, 0.20f));
        Material metal = MakeMaterial("Machine Metal", new Color(0.30f, 0.39f, 0.44f));
        Material dark = MakeMaterial("Dark Steel", new Color(0.065f, 0.11f, 0.14f));
        Material belt = MakeMaterial("Conveyor Belt", new Color(0.10f, 0.15f, 0.18f));
        Material cyan = MakeMaterial("Robot Cyan", new Color(0.02f, 0.68f, 0.78f));
        Material orange = MakeMaterial("Safety Orange", new Color(1f, 0.42f, 0.08f));
        Material yellow = MakeMaterial("Safety Yellow", new Color(1f, 0.77f, 0.10f));
        Material red = MakeMaterial("Safety Red", new Color(0.95f, 0.08f, 0.06f));
        Material blue = MakeMaterial("Package Blue", new Color(0.15f, 0.47f, 0.80f));
        Material green = MakeMaterial("Package Green", new Color(0.21f, 0.68f, 0.42f));
        Material purple = MakeMaterial("Package Purple", new Color(0.60f, 0.34f, 0.77f));
        Material skin = MakeMaterial("Operator Skin", new Color(0.84f, 0.59f, 0.43f));
        Material vest = MakeMaterial("Operator Vest", new Color(1f, 0.48f, 0.06f));

        Box("Factory Floor", null, new Vector3(-5f, -0.13f, 0), new Vector3(50, 0.25f, 20f), floor, solid: true);
        Box("Rear Safety Stripe", null, new Vector3(0, 0.008f, 1.65f), new Vector3(9.3f, 0.025f, 0.07f), yellow);
        Transform frontSafetyStripe = Box("Front Safety Stripe", null, new Vector3(0, 0.008f, -1.65f), new Vector3(9.3f, 0.025f, 0.07f), yellow);

        Transform conveyor = NewRoot("Conveyor Belt");
        Box("Belt Surface", conveyor, new Vector3(-12f, 0.75f, 0), new Vector3(23.4f, 0.13f, 1.12f), belt, solid: true);
        Box("Rear Guide Rail", conveyor, new Vector3(-12f, 0.91f, 0.58f), new Vector3(23.55f, 0.21f, 0.08f), metal, solid: true);
        Box("Front Guide Rail", conveyor, new Vector3(-12f, 0.91f, -0.58f), new Vector3(23.55f, 0.21f, 0.08f), metal, solid: true);
        foreach (float x in new[] { -23.4f, -22.1f, -20.8f, -19.5f, -18.2f, -16.9f, -15.6f, -14.3f, -13f, -11.7f, -10.4f, -9.1f, -7.8f, -6.5f, -5.2f, -3.9f, -2.65f, -1.35f, -0.58f })
        {
            Cylinder("Support Leg", conveyor, new Vector3(x, 0.36f, -0.42f), new Vector3(0.09f, 0.35f, 0.09f), metal, solid: true);
            Cylinder("Support Leg", conveyor, new Vector3(x, 0.36f, 0.42f), new Vector3(0.09f, 0.35f, 0.09f), metal, solid: true);
        }
        for (int i = 0; i < 75; i++)
        {
            Cylinder("Conveyor Roller", conveyor, new Vector3(-23.5f + i * 0.31f, 0.76f, 0), new Vector3(0.045f, 0.49f, 0.045f), metal, new Vector3(90, 0, 0), solid: true);
        }
        Box("Pickup Sensor", conveyor, new Vector3(-0.68f, 1.02f, 0.68f), new Vector3(0.16f, 0.26f, 0.13f), orange, solid: true);

        Transform cart = NewRoot("Loading Cart");
        Box("Cart Deck", cart, new Vector3(2.6f, 0.63f, 0), new Vector3(1.7f, 0.14f, 1.5f), metal, solid: true);
        Box("Cart Rear Wall", cart, new Vector3(3.46f, 0.91f, 0), new Vector3(0.1f, 0.55f, 1.5f), dark, solid: true);
        Box("Cart Side Wall", cart, new Vector3(2.6f, 0.82f, 0.73f), new Vector3(1.7f, 0.36f, 0.09f), dark, solid: true);
        Box("Cart Side Wall", cart, new Vector3(2.6f, 0.82f, -0.73f), new Vector3(1.7f, 0.36f, 0.09f), dark, solid: true);
        Box("Cart Handle", cart, new Vector3(3.7f, 1.16f, 0), new Vector3(0.09f, 0.85f, 0.95f), orange, solid: true);
        foreach (float x in new[] { 2.03f, 3.17f })
            foreach (float z in new[] { -0.57f, 0.57f })
                Cylinder("Cart Wheel", cart, new Vector3(x, 0.28f, z), new Vector3(0.22f, 0.08f, 0.22f), dark, new Vector3(90, 0, 0), solid: true);
        Transform cartLoad = NewChild("Cart Load", cart);

        Transform robot = NewRoot("Robotic Arm");
        float innerRadius = Vector2.Distance(new Vector2(robot.position.x, robot.position.z),
            new Vector2(frontSafetyStripe.position.x, frontSafetyStripe.position.z));
        SphereCollider innerZone = robot.gameObject.AddComponent<SphereCollider>();
        innerZone.isTrigger = true;
        innerZone.radius = innerRadius;
        SphereCollider outerZone = robot.gameObject.AddComponent<SphereCollider>();
        outerZone.isTrigger = true;
        outerZone.radius = innerRadius * 2f;
        SafetyCircle("Inner Safety Circle", innerZone, red);
        SafetyCircle("Outer Safety Circle", outerZone, yellow);
        Cylinder("Robot Pedestal", robot, new Vector3(0.45f, 0.39f, 0), new Vector3(0.36f, 0.38f, 0.36f), dark, solid: true);
        Cylinder("Robot Base", robot, new Vector3(0.45f, 0.83f, 0), new Vector3(0.47f, 0.12f, 0.47f), cyan, solid: true);
        Box("Robot Column", robot, new Vector3(0.45f, 1.23f, 0), new Vector3(0.35f, 0.69f, 0.35f), metal, solid: true);
        Transform shoulder = Sphere("Shoulder Joint", robot, new Vector3(0.45f, 1.59f, 0), new Vector3(0.42f, 0.42f, 0.42f), orange, solid: true);
        Transform elbow = Sphere("Elbow Joint", robot, new Vector3(0, 2.5f, 0), new Vector3(0.35f, 0.35f, 0.35f), orange, solid: true);
        Transform upper = Box("Upper Arm", robot, Vector3.zero, new Vector3(0.25f, 1f, 0.25f), cyan, solid: true);
        Transform forearm = Box("Forearm", robot, Vector3.zero, new Vector3(0.20f, 1f, 0.20f), cyan, solid: true);
        Transform wrist = NewChild("Gripper", robot);
        Box("Gripper Housing", wrist, new Vector3(0, -0.06f, 0), new Vector3(0.47f, 0.17f, 0.36f), dark, solid: true);
        Transform leftFinger = Box("Left Finger", wrist, new Vector3(-0.23f, -0.18f, 0), new Vector3(0.09f, 0.30f, 0.13f), orange, solid: true);
        Transform rightFinger = Box("Right Finger", wrist, new Vector3(0.23f, -0.18f, 0), new Vector3(0.09f, 0.30f, 0.13f), orange, solid: true);

        Transform packages = NewRoot("Packages");
        Transform[] packageObjects = new Transform[48];
        Material[] colors = { blue, green, purple, orange };
        for (int i = 0; i < packageObjects.Length; i++)
        {
            Transform package = Box("Package " + (i + 1), packages, new Vector3(-23.41f + i * 0.48f, 0.955f, 0), new Vector3(0.30f, 0.28f, 0.30f), colors[(i + 3) % colors.Length]);
            Box("Package Strap", package, package.position + new Vector3(0, 0.15f, 0), new Vector3(0.11f, 0.025f, 0.30f), yellow);
            packageObjects[i] = package;
        }

        ConveyorFeed feed = conveyor.gameObject.AddComponent<ConveyorFeed>();
        feed.initialPackages = packageObjects;
        CartStation station = cart.gameObject.AddComponent<CartStation>();
        station.cartLoad = cartLoad;
        RoboticArmActuatorsAndSensors arm = robot.gameObject.AddComponent<RoboticArmActuatorsAndSensors>();
        arm.conveyor = feed;
        arm.cartStation = station;
        arm.innerZone = innerZone;
        arm.outerZone = outerZone;
        arm.shoulder = shoulder;
        arm.elbow = elbow;
        arm.upperArm = upper;
        arm.forearm = forearm;
        arm.wrist = wrist;
        arm.leftFinger = leftFinger;
        arm.rightFinger = rightFinger;

        Transform human = NewRoot("Human Operator");
        human.position = new Vector3(0f, 0f, -3.8f);
        Vector3 operatorPosition = human.position;
        Cylinder("Left Leg", human, operatorPosition + new Vector3(-0.15f, 0.42f, 0f), new Vector3(0.13f, 0.42f, 0.13f), dark);
        Cylinder("Right Leg", human, operatorPosition + new Vector3(0.15f, 0.42f, 0f), new Vector3(0.13f, 0.42f, 0.13f), dark);
        Box("High Visibility Vest", human, operatorPosition + new Vector3(0f, 1.18f, 0f), new Vector3(0.57f, 0.72f, 0.32f), vest);
        Box("Left Arm", human, operatorPosition + new Vector3(-0.39f, 1.14f, 0f), new Vector3(0.16f, 0.68f, 0.18f), skin);
        Box("Right Arm", human, operatorPosition + new Vector3(0.39f, 1.14f, 0f), new Vector3(0.16f, 0.68f, 0.18f), skin);
        Sphere("Head", human, operatorPosition + new Vector3(0f, 1.78f, 0f), new Vector3(0.38f, 0.38f, 0.38f), skin);
        Box("Safety Helmet", human, operatorPosition + new Vector3(0f, 1.99f, 0f), new Vector3(0.48f, 0.17f, 0.45f), yellow);
        CapsuleCollider humanCollider = human.gameObject.AddComponent<CapsuleCollider>();
        humanCollider.center = new Vector3(0f, 1f, 0f);
        humanCollider.height = 2f;
        humanCollider.radius = 0.28f;
        Rigidbody humanBody = human.gameObject.AddComponent<Rigidbody>();
        humanBody.isKinematic = false;
        humanBody.useGravity = true;
        humanBody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        humanBody.constraints = RigidbodyConstraints.FreezeRotation;
        human.gameObject.AddComponent<HumanOperatorController>();
        arm.operatorCollider = humanCollider;

        GameObject managerObj = new GameObject("Simulation Manager");
        SimulationManager manager = managerObj.AddComponent<SimulationManager>();
        manager.conveyor = feed;
        manager.cartStation = station;
        manager.roboticArm = arm;
        wrist.position = new Vector3(0.25f, 2.75f, 0);
        Vector3 armEnd = wrist.position + Vector3.up * 0.15f;
        elbow.position = Vector3.Lerp(shoulder.position, armEnd, 0.5f) + Vector3.up * 0.62f;
        PlaceLink(upper, shoulder.position, elbow.position);
        PlaceLink(forearm, elbow.position, armEnd);

        GameObject cameraObject = new GameObject("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();
        cameraObject.tag = "MainCamera";
        camera.transform.position = new Vector3(-10f, 7.5f, -24f);
        camera.transform.LookAt(new Vector3(-10f, 0.9f, 0));
        camera.fieldOfView = 52;
        camera.backgroundColor = new Color(0.07f, 0.12f, 0.16f);
        camera.clearFlags = CameraClearFlags.SolidColor;

        GameObject lightObject = new GameObject("Key Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.8f;
        light.transform.rotation = Quaternion.Euler(45, -35, 0);
        RenderSettings.ambientLight = new Color(0.48f, 0.55f, 0.59f);

        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), "Assets/Scenes/SampleScene.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("Robotic loading cell scene built successfully.");
    }

    private static Material MakeMaterial(string name, Color color)
    {
        string path = "Assets/Materials/" + name.Replace(" ", "") + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;
        Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.name = name;
        material.color = color;
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static Transform NewRoot(string name) { return new GameObject(name).transform; }
    private static Transform NewChild(string name, Transform parent)
    {
        Transform child = NewRoot(name);
        child.SetParent(parent);
        return child;
    }

    private static Transform Primitive(string name, PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Material material, Vector3 rotation, bool solid)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.transform.eulerAngles = rotation;
        if (parent != null) obj.transform.SetParent(parent, true);
        obj.GetComponent<Renderer>().sharedMaterial = material;
        if (!solid) Object.DestroyImmediate(obj.GetComponent<Collider>());
        return obj.transform;
    }

    private static Transform Box(string name, Transform parent, Vector3 position, Vector3 scale, Material material, bool solid = false)
        => Primitive(name, PrimitiveType.Cube, parent, position, scale, material, Vector3.zero, solid);
    private static Transform Cylinder(string name, Transform parent, Vector3 position, Vector3 scale, Material material, Vector3 rotation = default, bool solid = false)
        => Primitive(name, PrimitiveType.Cylinder, parent, position, scale, material, rotation, solid);
    private static Transform Sphere(string name, Transform parent, Vector3 position, Vector3 scale, Material material, bool solid = false)
        => Primitive(name, PrimitiveType.Sphere, parent, position, scale, material, Vector3.zero, solid);

    private static void SafetyCircle(string name, SphereCollider zone, Material material)
    {
        GameObject circle = new GameObject(name);
        circle.transform.SetParent(zone.transform, false);
        LineRenderer line = circle.AddComponent<LineRenderer>();
        line.sharedMaterial = material;
        line.useWorldSpace = false;
        line.loop = true;
        line.widthMultiplier = 0.055f;
        line.numCornerVertices = 4;
        line.positionCount = 128;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
        for (int i = 0; i < line.positionCount; i++)
        {
            float angle = 2f * Mathf.PI * i / line.positionCount;
            line.SetPosition(i, new Vector3(
                zone.center.x + Mathf.Cos(angle) * zone.radius,
                0.035f,
                zone.center.z + Mathf.Sin(angle) * zone.radius));
        }
    }

    private static void PlaceLink(Transform link, Vector3 start, Vector3 end)
    {
        link.position = (start + end) * 0.5f;
        link.rotation = Quaternion.FromToRotation(Vector3.up, end - start);
        Vector3 scale = link.localScale;
        scale.y = Vector3.Distance(start, end);
        link.localScale = scale;
    }
}
