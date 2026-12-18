package runtime.monitoring.timed.casestudy;

import java.util.List;
import klava.Locality;
import klava.Tuple;
import klava.topology.KlavaOrProcess;
import klava.topology.KlavaProcess;
import org.eclipse.xtext.xbase.lib.InputOutput;

@SuppressWarnings("all")
public class LevelMonitor extends KlavaProcess {
  private Locality monitorLoc;

  private Locality safetyLoc;

  private Locality logLoc;

  private String normalTuple;

  private String warningTuple;

  private String emergencyTuple;

  public LevelMonitor(final Locality monitorLoc, final Locality safetyLoc, final Locality logLoc, final String normalTuple, final String warningTuple, final String emergencyTuple) {
    this.monitorLoc = monitorLoc;
    this.safetyLoc = safetyLoc;
    this.logLoc = logLoc;
    this.normalTuple = normalTuple;
    this.warningTuple = warningTuple;
    this.emergencyTuple = emergencyTuple;
  }

  @Override
  public void executeProcess() {
    while ((!Thread.interrupted())) {
      KlavaOrProcess _OrProc = new KlavaOrProcess() {
        String normalTuple;
        Locality monitorLoc;
        Locality safetyLoc;
        Locality logLoc;
        private KlavaOrProcess _initFields(String normalTuple, Locality monitorLoc, Locality safetyLoc, Locality logLoc) {
          this.normalTuple = normalTuple;
          this.monitorLoc = monitorLoc;
          this.safetyLoc = safetyLoc;
          this.logLoc = logLoc;
          return this;
        }
        @Override public void executeProcess() {
          {
            in(new Tuple(new Object[] {this.normalTuple}), this.monitorLoc);
            InputOutput.<String>println("-- Normal Level 0");
            Integer k = null;
            Tuple _Tuple = new Tuple(new Object[] {"Level", Integer.class});
            in(_Tuple, this.safetyLoc);
            k = (Integer) _Tuple.getItem(1);
            out(new Tuple(new Object[] {"Level", 0}), this.safetyLoc);
            long _currentTimeMillis = System.currentTimeMillis();
            out(new Tuple(new Object[] {"Event", "LevelRestored", k, 0, _currentTimeMillis}), this.logLoc);
          }
        }
      }._initFields(normalTuple, monitorLoc, safetyLoc, logLoc);
      KlavaOrProcess _OrProc_1 = new KlavaOrProcess() {
        String warningTuple;
        Locality monitorLoc;
        Locality safetyLoc;
        Locality logLoc;
        private KlavaOrProcess _initFields(String warningTuple, Locality monitorLoc, Locality safetyLoc, Locality logLoc) {
          this.warningTuple = warningTuple;
          this.monitorLoc = monitorLoc;
          this.safetyLoc = safetyLoc;
          this.logLoc = logLoc;
          return this;
        }
        @Override public void executeProcess() {
          {
            in(new Tuple(new Object[] {this.warningTuple}), this.monitorLoc);
            InputOutput.<String>println("-- Warning Level 1");
            Integer k = null;
            Tuple _Tuple = new Tuple(new Object[] {"Level", Integer.class});
            in(_Tuple, this.safetyLoc);
            k = (Integer) _Tuple.getItem(1);
            out(new Tuple(new Object[] {"Level", 1}), this.safetyLoc);
            long _currentTimeMillis = System.currentTimeMillis();
            out(new Tuple(new Object[] {"Event", "LevelRaised", k, 1, _currentTimeMillis}), this.logLoc);
          }
        }
      }._initFields(warningTuple, monitorLoc, safetyLoc, logLoc);
      KlavaOrProcess _OrProc_2 = new KlavaOrProcess() {
        String emergencyTuple;
        Locality monitorLoc;
        Locality safetyLoc;
        Locality logLoc;
        private KlavaOrProcess _initFields(String emergencyTuple, Locality monitorLoc, Locality safetyLoc, Locality logLoc) {
          this.emergencyTuple = emergencyTuple;
          this.monitorLoc = monitorLoc;
          this.safetyLoc = safetyLoc;
          this.logLoc = logLoc;
          return this;
        }
        @Override public void executeProcess() {
          {
            in(new Tuple(new Object[] {this.emergencyTuple}), this.monitorLoc);
            InputOutput.<String>println("-- Emergency Level 2");
            Integer k = null;
            Tuple _Tuple = new Tuple(new Object[] {"Level", Integer.class});
            in(_Tuple, this.safetyLoc);
            k = (Integer) _Tuple.getItem(1);
            out(new Tuple(new Object[] {"Level", 2}), this.safetyLoc);
            long _currentTimeMillis = System.currentTimeMillis();
            out(new Tuple(new Object[] {"Event", "LevelRaised", k, 2, _currentTimeMillis}), this.logLoc);
          }
        }
      }._initFields(emergencyTuple, monitorLoc, safetyLoc, logLoc);
      or(List.of(_OrProc, _OrProc_1, _OrProc_2));
    }
  }
}
