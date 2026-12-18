package runtime.monitoring.timed.casestudy;

import java.util.List;
import klava.Locality;
import klava.Tuple;
import klava.topology.KlavaOrProcess;
import klava.topology.KlavaProcess;

@SuppressWarnings("all")
public class EscalateExecute extends KlavaProcess {
  private KlavaProcess P0;

  private KlavaProcess P1;

  private KlavaProcess Pdeg;

  private KlavaProcess E;

  private KlavaProcess F;

  private Locality safetyLoc;

  private long tau1;

  private long tau2;

  public EscalateExecute(final KlavaProcess P0, final KlavaProcess P1, final KlavaProcess Pdeg, final KlavaProcess E, final KlavaProcess F, final Locality safetyLoc, final long tau1, final long tau2) {
    this.P0 = P0;
    this.P1 = P1;
    this.Pdeg = Pdeg;
    this.E = E;
    this.F = F;
    this.safetyLoc = safetyLoc;
    this.tau1 = tau1;
    this.tau2 = tau2;
  }

  @Override
  public void executeProcess() {
    KlavaOrProcess _OrProc = new KlavaOrProcess() {
      Locality safetyLoc;
      KlavaProcess P0;
      private KlavaOrProcess _initFields(Locality safetyLoc, KlavaProcess P0) {
        this.safetyLoc = safetyLoc;
        this.P0 = P0;
        return this;
      }
      @Override public void executeProcess() {
        {
          read(new Tuple(new Object[] {"Level", 0}), this.safetyLoc);
          this.executeNodeProcess(this.P0);
        }
      }
    }._initFields(safetyLoc, P0);
    KlavaOrProcess _OrProc_1 = new KlavaOrProcess() {
      Locality safetyLoc;
      KlavaProcess E;
      long tau1;
      KlavaProcess P1;
      long tau2;
      KlavaProcess Pdeg;
      KlavaProcess F;
      private KlavaOrProcess _initFields(Locality safetyLoc, KlavaProcess E, long tau1, KlavaProcess P1, long tau2, KlavaProcess Pdeg, KlavaProcess F) {
        this.safetyLoc = safetyLoc;
        this.E = E;
        this.tau1 = tau1;
        this.P1 = P1;
        this.tau2 = tau2;
        this.Pdeg = Pdeg;
        this.F = F;
        return this;
      }
      @Override public void executeProcess() {
        {
          read(new Tuple(new Object[] {"Level", 1}), this.safetyLoc);
          KlavaOrProcess _OrProc_2 = new KlavaOrProcess() {
            Locality safetyLoc;
            KlavaProcess E;
            private KlavaOrProcess _initFields(Locality safetyLoc, KlavaProcess E) {
              this.safetyLoc = safetyLoc;
              this.E = E;
              return this;
            }
            @Override public void executeProcess() {
              {
                read(new Tuple(new Object[] {"Level", 2}), this.safetyLoc);
                this.executeNodeProcess(this.E);
              }
            }
          }._initFields(safetyLoc, E);
          KlavaOrProcess _OrProc_3 = new KlavaOrProcess() {
            Locality safetyLoc;
            long tau1;
            KlavaProcess P1;
            long tau2;
            KlavaProcess Pdeg;
            KlavaProcess F;
            private KlavaOrProcess _initFields(Locality safetyLoc, long tau1, KlavaProcess P1, long tau2, KlavaProcess Pdeg, KlavaProcess F) {
              this.safetyLoc = safetyLoc;
              this.tau1 = tau1;
              this.P1 = P1;
              this.tau2 = tau2;
              this.Pdeg = Pdeg;
              this.F = F;
              return this;
            }
            @Override public void executeProcess() {
              boolean _read = read_t(new Tuple(new Object[] {"Level", 0}), this.safetyLoc, this.tau1);
              if (_read) {
                this.executeNodeProcess(this.P1);
              } else {
                boolean _read_1 = read_t(new Tuple(new Object[] {"Level", 0}), this.safetyLoc, this.tau2);
                if (_read_1) {
                  this.executeNodeProcess(this.Pdeg);
                } else {
                  this.executeNodeProcess(this.F);
                }
              }
            }
          }._initFields(safetyLoc, tau1, P1, tau2, Pdeg, F);
          or(List.of(_OrProc_2, _OrProc_3));
        }
      }
    }._initFields(safetyLoc, E, tau1, P1, tau2, Pdeg, F);
    KlavaOrProcess _OrProc_2 = new KlavaOrProcess() {
      Locality safetyLoc;
      KlavaProcess E;
      private KlavaOrProcess _initFields(Locality safetyLoc, KlavaProcess E) {
        this.safetyLoc = safetyLoc;
        this.E = E;
        return this;
      }
      @Override public void executeProcess() {
        {
          read(new Tuple(new Object[] {"Level", 2}), this.safetyLoc);
          this.executeNodeProcess(this.E);
        }
      }
    }._initFields(safetyLoc, E);
    or(List.of(_OrProc, _OrProc_1, _OrProc_2));
  }
}
