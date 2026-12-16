package runtime.monitoring.casestudy;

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
public class TestDueNet extends LogicalNet {
  private static final LogicalLocality CaseStudyExample = new LogicalLocality("CaseStudyExample");

  public static class CaseStudyExample extends ClientNode {
    private static class CaseStudyExampleProcess extends KlavaNodeCoordinator {
      @Override
      public void executeProcess() {
        try {
          final int maxMovements = 20;
          final PhysicalLocality monitorLoc = this.newloc();
          final PhysicalLocality safetyLoc = this.newloc();
          final PhysicalLocality logLoc = this.newloc();
          final PhysicalLocality jointsLoc = this.newloc();
          PhysicalLocality gripperLoc = this.newloc();
          PhysicalLocality sensorLoc = this.newloc();
          out(new Tuple(new Object[] {"Level", 0}), safetyLoc);
          ArmProximitySensor _armProximitySensor = new ArmProximitySensor(monitorLoc);
          eval(_armProximitySensor, this.self);
          ArmMovementSensor _armMovementSensor = new ArmMovementSensor(sensorLoc);
          eval(_armMovementSensor, this.self);
          Thread.sleep(1000);
          ArmMonitor _armMonitor = new ArmMonitor(monitorLoc, safetyLoc, logLoc);
          eval(_armMonitor, this.self);
          Thread.sleep(1000);
          in(new Tuple(new Object[] {"ArmControllerEnded"}), logLoc);
          InputOutput.<String>println("FINISH");
          this.done();
        } catch (Throwable _e) {
          throw Exceptions.sneakyThrow(_e);
        }
      }
    }

    public CaseStudyExample() {
      super(new PhysicalLocality("localhost:9999"), new LogicalLocality("CaseStudyExample"));
    }

    public void addMainProcess() throws IMCException {
      KlavaNodeCoordinator _coordinator = new TestDueNet.CaseStudyExample.CaseStudyExampleProcess();
      setMainCoordinator(_coordinator);
      addNodeCoordinator(_coordinator);
    }
  }

  public TestDueNet() throws IMCException {
    super(new PhysicalLocality("localhost:9999"));
  }

  public void addNodes() throws IMCException {
    TestDueNet.CaseStudyExample caseStudyExample = new TestDueNet.CaseStudyExample();
    addManagedNode(caseStudyExample);
    caseStudyExample.addMainProcess();
  }
}
