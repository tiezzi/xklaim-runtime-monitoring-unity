package runtime.monitoring.casestudy;

import java.io.IOException;
import java.io.OutputStream;
import java.net.HttpURLConnection;
import java.net.URI;
import java.net.URLConnection;
import java.nio.charset.StandardCharsets;
import klava.LogicalLocality;
import klava.PhysicalLocality;
import klava.Tuple;
import klava.topology.ClientNode;
import klava.topology.KlavaNodeCoordinator;
import klava.topology.LogicalNet;
import org.eclipse.xtext.xbase.lib.Exceptions;
import org.eclipse.xtext.xbase.lib.InputOutput;
import org.eclipse.xtext.xbase.lib.Procedures.Procedure1;
import org.mikado.imc.common.IMCException;

@SuppressWarnings("all")
public class TestNet extends LogicalNet {
  private static final LogicalLocality CaseStudyExample = new LogicalLocality("CaseStudyExample");

  public static class CaseStudyExample extends ClientNode {
    private static class CaseStudyExampleProcess extends KlavaNodeCoordinator {
      @Override
      public void executeProcess() {
        try {
          final PhysicalLocality monitorLoc = this.newloc();
          final PhysicalLocality safetyLoc = this.newloc();
          final PhysicalLocality logLoc = this.newloc();
          final PhysicalLocality jointsLoc = this.newloc();
          PhysicalLocality gripperLoc = this.newloc();
          PhysicalLocality sensorLoc = this.newloc();
          final Procedure1<String> _function = (String command) -> {
            try {
              final byte[] payload = command.getBytes(StandardCharsets.UTF_8);
              URLConnection _openConnection = URI.create("http://127.0.0.1:8081/command").toURL().openConnection();
              final HttpURLConnection connection = ((HttpURLConnection) _openConnection);
              try {
                connection.setRequestMethod("POST");
                connection.setConnectTimeout(2000);
                connection.setReadTimeout(2000);
                connection.setDoOutput(true);
                connection.setRequestProperty("Content-Type", "text/plain; charset=UTF-8");
                connection.setFixedLengthStreamingMode(payload.length);
                final OutputStream output = connection.getOutputStream();
                try {
                  output.write(payload);
                } finally {
                  output.close();
                }
                final int status = connection.getResponseCode();
                if ((status != HttpURLConnection.HTTP_ACCEPTED)) {
                  throw new IOException(("Unity returned HTTP " + Integer.valueOf(status)));
                }
              } finally {
                connection.disconnect();
              }
            } catch (Throwable _e) {
              throw Exceptions.sneakyThrow(_e);
            }
          };
          final Procedure1<String> invoke = _function;
          out(new Tuple(new Object[] {"Level", 0}), safetyLoc);
          ArmMovementSensor _armMovementSensor = new ArmMovementSensor(sensorLoc);
          eval(_armMovementSensor, this.self);
          Thread.sleep(2000);
          invoke.apply("move_Normal_to_PICK_COORDINATE");
          in(new Tuple(new Object[] {"ArmMotionCompletedDetected"}), sensorLoc);
          invoke.apply("gripper_Grasp");
          in(new Tuple(new Object[] {"GripperGraspCompletedDetected"}), sensorLoc);
          invoke.apply("move_Normal_to_PLACE_COORDINATE");
          in(new Tuple(new Object[] {"ArmMotionCompletedDetected"}), sensorLoc);
          invoke.apply("gripper_Release");
          in(new Tuple(new Object[] {"GripperReleaseCompletedDetected"}), sensorLoc);
          invoke.apply("move_Normal_to_PICK_COORDINATE");
          Thread.sleep(1000);
          invoke.apply("Halt");
          Thread.sleep(2000);
          invoke.apply("move_Slowly_to_PICK_COORDINATE");
          in(new Tuple(new Object[] {"ArmMotionCompletedDetected"}), sensorLoc);
          invoke.apply("gripper_Grasp");
          in(new Tuple(new Object[] {"GripperGraspCompletedDetected"}), sensorLoc);
          invoke.apply("move_Slowly_to_PLACE_COORDINATE");
          in(new Tuple(new Object[] {"ArmMotionCompletedDetected"}), sensorLoc);
          invoke.apply("gripper_Release");
          in(new Tuple(new Object[] {"GripperReleaseCompletedDetected"}), sensorLoc);
          invoke.apply("move_Slowly_to_PICK_COORDINATE");
          in(new Tuple(new Object[] {"ArmMotionCompletedDetected"}), sensorLoc);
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
      KlavaNodeCoordinator _coordinator = new TestNet.CaseStudyExample.CaseStudyExampleProcess();
      setMainCoordinator(_coordinator);
      addNodeCoordinator(_coordinator);
    }
  }

  public TestNet() throws IMCException {
    super(new PhysicalLocality("localhost:9999"));
  }

  public void addNodes() throws IMCException {
    TestNet.CaseStudyExample caseStudyExample = new TestNet.CaseStudyExample();
    addManagedNode(caseStudyExample);
    caseStudyExample.addMainProcess();
  }
}
