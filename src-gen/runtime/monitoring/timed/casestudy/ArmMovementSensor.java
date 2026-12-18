package runtime.monitoring.timed.casestudy;

import com.sun.net.httpserver.HttpExchange;
import com.sun.net.httpserver.HttpHandler;
import com.sun.net.httpserver.HttpServer;
import java.net.InetSocketAddress;
import java.util.concurrent.atomic.AtomicInteger;
import klava.Locality;
import klava.Tuple;
import klava.topology.KlavaProcess;
import org.eclipse.xtext.xbase.lib.Exceptions;
import org.eclipse.xtext.xbase.lib.InputOutput;
import org.eclipse.xtext.xbase.lib.Procedures.Procedure1;

@SuppressWarnings("all")
public class ArmMovementSensor extends KlavaProcess {
  private Locality sensorLoc;

  public ArmMovementSensor(final Locality sensorLoc) {
    this.sensorLoc = sensorLoc;
  }

  @Override
  public void executeProcess() {
    try {
      final AtomicInteger armMotionCompletedCount = new AtomicInteger();
      final AtomicInteger gripperGraspCompletedCount = new AtomicInteger();
      final AtomicInteger gripperReleaseCompletedCount = new AtomicInteger();
      final Procedure1<HttpExchange> _function = (HttpExchange exchange) -> {
        try {
          try {
            boolean _equals = "/armMotionCompleted".equals(exchange.getRequestURI().getPath());
            boolean _not = (!_equals);
            if (_not) {
              exchange.sendResponseHeaders(404, (-1));
              return;
            }
            boolean _equals_1 = "POST".equals(exchange.getRequestMethod());
            boolean _not_1 = (!_equals_1);
            if (_not_1) {
              exchange.getResponseHeaders().set("Allow", "POST");
              exchange.sendResponseHeaders(405, (-1));
              return;
            }
            try {
              final int count = armMotionCompletedCount.incrementAndGet();
              out(new Tuple(new Object[] {"ArmMotionCompletedDetected"}), this.sensorLoc);
              exchange.sendResponseHeaders(204, (-1));
            } catch (final Throwable _t) {
              if (_t instanceof RuntimeException) {
                final RuntimeException error = (RuntimeException)_t;
                error.printStackTrace();
                exchange.sendResponseHeaders(500, (-1));
              } else {
                throw Exceptions.sneakyThrow(_t);
              }
            }
          } finally {
            exchange.close();
          }
        } catch (Throwable _e) {
          throw Exceptions.sneakyThrow(_e);
        }
      };
      final Procedure1<HttpExchange> handleArmMotionCompleted = _function;
      final Procedure1<HttpExchange> _function_1 = (HttpExchange exchange) -> {
        try {
          try {
            boolean _equals = "/gripperGraspCompleted".equals(exchange.getRequestURI().getPath());
            boolean _not = (!_equals);
            if (_not) {
              exchange.sendResponseHeaders(404, (-1));
              return;
            }
            boolean _equals_1 = "POST".equals(exchange.getRequestMethod());
            boolean _not_1 = (!_equals_1);
            if (_not_1) {
              exchange.getResponseHeaders().set("Allow", "POST");
              exchange.sendResponseHeaders(405, (-1));
              return;
            }
            try {
              final int count = gripperGraspCompletedCount.incrementAndGet();
              out(new Tuple(new Object[] {"GripperGraspCompletedDetected"}), this.sensorLoc);
              exchange.sendResponseHeaders(204, (-1));
            } catch (final Throwable _t) {
              if (_t instanceof RuntimeException) {
                final RuntimeException error = (RuntimeException)_t;
                error.printStackTrace();
                exchange.sendResponseHeaders(500, (-1));
              } else {
                throw Exceptions.sneakyThrow(_t);
              }
            }
          } finally {
            exchange.close();
          }
        } catch (Throwable _e) {
          throw Exceptions.sneakyThrow(_e);
        }
      };
      final Procedure1<HttpExchange> handleGripperGraspCompleted = _function_1;
      final Procedure1<HttpExchange> _function_2 = (HttpExchange exchange) -> {
        try {
          try {
            boolean _equals = "/gripperReleaseCompleted".equals(exchange.getRequestURI().getPath());
            boolean _not = (!_equals);
            if (_not) {
              exchange.sendResponseHeaders(404, (-1));
              return;
            }
            boolean _equals_1 = "POST".equals(exchange.getRequestMethod());
            boolean _not_1 = (!_equals_1);
            if (_not_1) {
              exchange.getResponseHeaders().set("Allow", "POST");
              exchange.sendResponseHeaders(405, (-1));
              return;
            }
            try {
              final int count = gripperReleaseCompletedCount.incrementAndGet();
              out(new Tuple(new Object[] {"GripperReleaseCompletedDetected"}), this.sensorLoc);
              exchange.sendResponseHeaders(204, (-1));
            } catch (final Throwable _t) {
              if (_t instanceof RuntimeException) {
                final RuntimeException error = (RuntimeException)_t;
                error.printStackTrace();
                exchange.sendResponseHeaders(500, (-1));
              } else {
                throw Exceptions.sneakyThrow(_t);
              }
            }
          } finally {
            exchange.close();
          }
        } catch (Throwable _e) {
          throw Exceptions.sneakyThrow(_e);
        }
      };
      final Procedure1<HttpExchange> handleGripperReleaseCompleted = _function_2;
      InetSocketAddress _inetSocketAddress = new InetSocketAddress("127.0.0.1", 8082);
      final HttpServer server = HttpServer.create(_inetSocketAddress, 0);
      server.createContext("/armMotionCompleted", new HttpHandler() {
          public void handle(HttpExchange exchange) {
            handleArmMotionCompleted.apply(exchange);
          }
      });
      server.createContext("/gripperGraspCompleted", new HttpHandler() {
          public void handle(HttpExchange exchange) {
            handleGripperGraspCompleted.apply(exchange);
          }
      });
      server.createContext("/gripperReleaseCompleted", new HttpHandler() {
          public void handle(HttpExchange exchange) {
            handleGripperReleaseCompleted.apply(exchange);
          }
      });
      server.start();
      InputOutput.<String>println(((("ArmMovementSensor listening on:\n " + "http://127.0.0.1:8082/armMotionCompleted\n") + "http://127.0.0.1:8082/gripperGraspCompleted\n") + "http://127.0.0.1:8082/gripperReleaseCompleted\n"));
    } catch (Throwable _e) {
      throw Exceptions.sneakyThrow(_e);
    }
  }
}
