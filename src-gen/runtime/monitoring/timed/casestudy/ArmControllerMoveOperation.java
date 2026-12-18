package runtime.monitoring.timed.casestudy;

import klava.Locality;
import klava.Tuple;
import klava.topology.KlavaProcess;

@SuppressWarnings("all")
public class ArmControllerMoveOperation extends KlavaProcess {
  private Locality safetyLoc;

  private Locality logLoc;

  private Locality jointsLoc;

  private Coordinate target;

  private KlavaProcess afterMove;

  private long tau1;

  private long tau2;

  public ArmControllerMoveOperation(final Locality safetyLoc, final Locality logLoc, final Locality jointsLoc, final Coordinate target, final KlavaProcess afterMove, final long tau1, final long tau2) {
    this.safetyLoc = safetyLoc;
    this.logLoc = logLoc;
    this.jointsLoc = jointsLoc;
    this.target = target;
    this.afterMove = afterMove;
    this.tau1 = tau1;
    this.tau2 = tau2;
  }

  @Override
  public void executeProcess() {
    KlavaProcess _Proc = new KlavaProcess() {
      Coordinate target;
      Locality jointsLoc;
      KlavaProcess afterMove;
      private KlavaProcess _initFields(Coordinate target, Locality jointsLoc, KlavaProcess afterMove) {
        this.target = target;
        this.jointsLoc = jointsLoc;
        this.afterMove = afterMove;
        return this;
      }
      @Override public void executeProcess() {
        {
          out(new Tuple(new Object[] {"Move", "Normal", this.target}), this.jointsLoc);
          this.executeNodeProcess(this.afterMove);
        }
      }
    }._initFields(target, jointsLoc, afterMove);
    final KlavaProcess normal = _Proc;
    KlavaProcess _Proc_1 = new KlavaProcess() {
      Coordinate target;
      Locality jointsLoc;
      KlavaProcess afterMove;
      private KlavaProcess _initFields(Coordinate target, Locality jointsLoc, KlavaProcess afterMove) {
        this.target = target;
        this.jointsLoc = jointsLoc;
        this.afterMove = afterMove;
        return this;
      }
      @Override public void executeProcess() {
        {
          out(new Tuple(new Object[] {"Move", "Slowly", this.target}), this.jointsLoc);
          this.executeNodeProcess(this.afterMove);
        }
      }
    }._initFields(target, jointsLoc, afterMove);
    final KlavaProcess slow = _Proc_1;
    KlavaProcess _Proc_2 = new KlavaProcess() {
      Coordinate target;
      Locality jointsLoc;
      private KlavaProcess _initFields(Coordinate target, Locality jointsLoc) {
        this.target = target;
        this.jointsLoc = jointsLoc;
        return this;
      }
      @Override public void executeProcess() {
        {
          out(new Tuple(new Object[] {"Move", "Halt", this.target}), this.jointsLoc);
          out(new Tuple(new Object[] {"Arm", "MoveResult", this.target, false}), this.self);
        }
      }
    }._initFields(target, jointsLoc);
    final KlavaProcess halt = _Proc_2;
    EscalateExecute _escalateExecute = new EscalateExecute(normal, normal, slow, halt, halt, this.safetyLoc, this.tau1, this.tau2);
    this.executeNodeProcess(_escalateExecute);
  }
}
