using UnityEngine;

public class SimulationManager : MonoBehaviour
{
    public ConveyorFeed conveyor;
    public CartStation cartStation;
    public RoboticArmActuatorsAndSensors roboticArm;

    private bool running = true;
    private int speedLevel = 1;
    
    public const float SLOW_SPEED = 0.55f;
    public const float NORMAL_SPEED = 1f;
    public const float FAST_SPEED = 1.75f;

    private void Start()
    {
        if (conveyor != null && cartStation != null && roboticArm != null) return;
        Debug.LogError("Simulation Manager needs the conveyor, cart station, and robotic arm components.", this);
        enabled = false;
    }

    private void Update()
    {
        if (!running) return;

        float dt = Time.deltaTime * SpeedMultiplier();
        conveyor.Tick(dt);
        cartStation.Tick(dt);
        roboticArm.Tick(dt);
    }

    private float SpeedMultiplier()
    {
        return speedLevel == 0 ? SLOW_SPEED : speedLevel == 1 ? NORMAL_SPEED : FAST_SPEED;
    }

       
}
