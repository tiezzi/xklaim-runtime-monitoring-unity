package runtime.monitoring.timed.casestudy;

import java.io.IOException;
import java.io.OutputStream;
import java.net.HttpURLConnection;
import java.net.URI;
import java.net.URLConnection;
import java.nio.charset.StandardCharsets;
import klava.Locality;
import klava.Tuple;
import klava.topology.KlavaProcess;
import org.eclipse.xtext.xbase.lib.Exceptions;
import org.eclipse.xtext.xbase.lib.Procedures.Procedure1;

@SuppressWarnings("all")
public class ArmGripperActuator extends KlavaProcess {
  private Locality gripperLoc;

  public ArmGripperActuator(final Locality gripperLoc) {
    this.gripperLoc = gripperLoc;
  }

  @Override
  public void executeProcess() {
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
    while ((!Thread.interrupted())) {
      {
        String act = null;
        Tuple _Tuple = new Tuple(new Object[] {String.class});
        in(_Tuple, this.gripperLoc);
        act = (String) _Tuple.getItem(0);
        final String gripperAction = ("gripper_" + act);
        invoke.apply(gripperAction);
      }
    }
  }
}
