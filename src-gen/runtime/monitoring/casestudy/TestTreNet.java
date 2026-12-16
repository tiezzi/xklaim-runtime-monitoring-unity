package runtime.monitoring.casestudy;

import klava.LogicalLocality;
import klava.PhysicalLocality;
import klava.Tuple;
import klava.topology.ClientNode;
import klava.topology.KlavaNodeCoordinator;
import klava.topology.LogicalNet;
import org.eclipse.xtext.xbase.lib.InputOutput;
import org.mikado.imc.common.IMCException;

@SuppressWarnings("all")
public class TestTreNet extends LogicalNet {
  private static final LogicalLocality CaseStudyExample = new LogicalLocality("CaseStudyExample");

  public static class CaseStudyExample extends ClientNode {
    private static class CaseStudyExampleProcess extends KlavaNodeCoordinator {
      @Override
      public void executeProcess() {
        final PhysicalLocality monitorLoc = this.newloc();
        String s = null;
        Tuple _Tuple = new Tuple(new Object[] {String.class});
        boolean _in_nb = in_nb(_Tuple, monitorLoc);
        s = _in_nb ? (String) _Tuple.getItem(0) : null;
        InputOutput.<String>println(("s: " + s));
      }
    }

    public CaseStudyExample() {
      super(new PhysicalLocality("localhost:9999"), new LogicalLocality("CaseStudyExample"));
    }

    public void addMainProcess() throws IMCException {
      KlavaNodeCoordinator _coordinator = new TestTreNet.CaseStudyExample.CaseStudyExampleProcess();
      setMainCoordinator(_coordinator);
      addNodeCoordinator(_coordinator);
    }
  }

  public TestTreNet() throws IMCException {
    super(new PhysicalLocality("localhost:9999"));
  }

  public void addNodes() throws IMCException {
    TestTreNet.CaseStudyExample caseStudyExample = new TestTreNet.CaseStudyExample();
    addManagedNode(caseStudyExample);
    caseStudyExample.addMainProcess();
  }
}
