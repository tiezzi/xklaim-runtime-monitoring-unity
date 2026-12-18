package runtime.monitoring.timed.casestudy;

import klava.LogicalLocality;
import klava.PhysicalLocality;
import klava.Tuple;
import klava.topology.ClientNode;
import klava.topology.KlavaNodeCoordinator;
import klava.topology.LogicalNet;
import org.eclipse.xtext.xbase.lib.Exceptions;
import org.eclipse.xtext.xbase.lib.InputOutput;
import org.mikado.imc.common.IMCException;

@SuppressWarnings("all")
public class TimedCaseStudyExampleNet extends LogicalNet {
  private static final LogicalLocality TimedCaseStudyExample = new LogicalLocality("TimedCaseStudyExample");

  public static class TimedCaseStudyExample extends ClientNode {
    private static class TimedCaseStudyExampleProcess extends KlavaNodeCoordinator {
      @Override
      public void executeProcess() {
        try {
          final PhysicalLocality monitorLoc = this.newloc();
          PhysicalLocality movementSensorLoc = this.newloc();
          final PhysicalLocality safetyLoc = this.newloc();
          final PhysicalLocality logLoc = this.newloc();
          final PhysicalLocality jointsLoc = this.newloc();
          PhysicalLocality gripperLoc = this.newloc();
          out(new Tuple(new Object[] {"Level", 0}), safetyLoc);
          ArmProximitySensor _armProximitySensor = new ArmProximitySensor(monitorLoc);
          eval(_armProximitySensor, this.self);
          ArmMovementSensor _armMovementSensor = new ArmMovementSensor(movementSensorLoc);
          eval(_armMovementSensor, this.self);
          Thread.sleep(1000);
          ArmMonitor _armMonitor = new ArmMonitor(monitorLoc, safetyLoc, logLoc);
          eval(_armMonitor, this.self);
          Thread.sleep(1000);
          ArmJointsActuator _armJointsActuator = new ArmJointsActuator(jointsLoc);
          eval(_armJointsActuator, this.self);
          ArmGripperActuator _armGripperActuator = new ArmGripperActuator(gripperLoc);
          eval(_armGripperActuator, this.self);
          Coordinate _coordinate = new Coordinate(Destination.PICK_COORDINATE);
          Coordinate _coordinate_1 = new Coordinate(Destination.PLACE_COORDINATE);
          ArmController _armController = new ArmController(safetyLoc, logLoc, jointsLoc, gripperLoc, movementSensorLoc, _coordinate, _coordinate_1);
          eval(_armController, this.self);
          in(new Tuple(new Object[] {"ArmControllerEnded"}), logLoc);
          InputOutput.<String>println("FINISH");
          this.done();
        } catch (Throwable _e) {
          throw Exceptions.sneakyThrow(_e);
        }
      }
    }

    public TimedCaseStudyExample() {
      super(new PhysicalLocality("localhost:9999"), new LogicalLocality("TimedCaseStudyExample"));
    }

    public void addMainProcess() throws IMCException {
      KlavaNodeCoordinator _coordinator = new TimedCaseStudyExampleNet.TimedCaseStudyExample.TimedCaseStudyExampleProcess();
      setMainCoordinator(_coordinator);
      addNodeCoordinator(_coordinator);
    }
  }

  public TimedCaseStudyExampleNet() throws IMCException {
    super(new PhysicalLocality("localhost:9999"));
  }

  public void addNodes() throws IMCException {
    TimedCaseStudyExampleNet.TimedCaseStudyExample timedCaseStudyExample = new TimedCaseStudyExampleNet.TimedCaseStudyExample();
    addManagedNode(timedCaseStudyExample);
    timedCaseStudyExample.addMainProcess();
  }
}
