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
public class ArmProximitySensor extends KlavaProcess {
  private Locality monitorLoc;

  public ArmProximitySensor(final Locality monitorLoc) {
    this.monitorLoc = monitorLoc;
  }

  @Override
  public void executeProcess() {
    try {
      final AtomicInteger emergencyCount = new AtomicInteger();
      final AtomicInteger warningCount = new AtomicInteger();
      final Procedure1<HttpExchange> _function = (HttpExchange exchange) -> {
        try {
          try {
            boolean _equals = "/emergency".equals(exchange.getRequestURI().getPath());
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
              final int count = emergencyCount.incrementAndGet();
              InputOutput.<String>println((("EmergencyDetected (total: " + Integer.valueOf(count)) + ")"));
              boolean _read_nb = read_nb(new Tuple(new Object[] {"EmergencyDetected"}), this.monitorLoc);
              boolean _not_2 = (!_read_nb);
              if (_not_2) {
                String s = null;
                Tuple _Tuple = new Tuple(new Object[] {String.class});
                boolean _in_nb = in_nb(_Tuple, this.monitorLoc);
                s = _in_nb ? (String) _Tuple.getItem(0) : null;
                out(new Tuple(new Object[] {"EmergencyDetected"}), this.monitorLoc);
              }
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
      final Procedure1<HttpExchange> handleEmergency = _function;
      final Procedure1<HttpExchange> _function_1 = (HttpExchange exchange) -> {
        try {
          try {
            boolean _equals = "/warning".equals(exchange.getRequestURI().getPath());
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
              final int count = warningCount.incrementAndGet();
              InputOutput.<String>println((("WarningDetected (total: " + Integer.valueOf(count)) + ")"));
              boolean _read_nb = read_nb(new Tuple(new Object[] {"WarningDetected"}), this.monitorLoc);
              boolean _not_2 = (!_read_nb);
              if (_not_2) {
                String s = null;
                Tuple _Tuple = new Tuple(new Object[] {String.class});
                boolean _in_nb = in_nb(_Tuple, this.monitorLoc);
                s = _in_nb ? (String) _Tuple.getItem(0) : null;
                out(new Tuple(new Object[] {"WarningDetected"}), this.monitorLoc);
              }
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
      final Procedure1<HttpExchange> handleWarning = _function_1;
      final Procedure1<HttpExchange> _function_2 = (HttpExchange exchange) -> {
        try {
          try {
            boolean _equals = "/normal".equals(exchange.getRequestURI().getPath());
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
              InputOutput.<String>println("NormalRestored");
              boolean _read_nb = read_nb(new Tuple(new Object[] {"NormalRestored"}), this.monitorLoc);
              boolean _not_2 = (!_read_nb);
              if (_not_2) {
                String s = null;
                Tuple _Tuple = new Tuple(new Object[] {String.class});
                boolean _in_nb = in_nb(_Tuple, this.monitorLoc);
                s = _in_nb ? (String) _Tuple.getItem(0) : null;
                out(new Tuple(new Object[] {"NormalRestored"}), this.monitorLoc);
              }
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
      final Procedure1<HttpExchange> handleNormal = _function_2;
      InetSocketAddress _inetSocketAddress = new InetSocketAddress("127.0.0.1", 8080);
      final HttpServer server = HttpServer.create(_inetSocketAddress, 0);
      server.createContext("/emergency", new HttpHandler() {
          public void handle(HttpExchange exchange) {
            handleEmergency.apply(exchange);
          }
      });
      server.createContext("/warning", new HttpHandler() {
          public void handle(HttpExchange exchange) {
            handleWarning.apply(exchange);
          }
      });
      server.createContext("/normal", new HttpHandler() {
          public void handle(HttpExchange exchange) {
            handleNormal.apply(exchange);
          }
      });
      server.start();
      InputOutput.<String>println(((("ArmProximitySensor listening on:\n " + "http://127.0.0.1:8080/emergency\n") + "http://127.0.0.1:8080/warning\n") + "http://127.0.0.1:8080/normal\n"));
      out(new Tuple(new Object[] {"NormalRestored"}), this.monitorLoc);
    } catch (Throwable _e) {
      throw Exceptions.sneakyThrow(_e);
    }
  }
}
