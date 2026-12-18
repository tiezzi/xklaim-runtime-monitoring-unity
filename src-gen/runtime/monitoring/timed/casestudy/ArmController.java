package runtime.monitoring.timed.casestudy;

import klava.Locality;
import klava.Tuple;
import klava.topology.KlavaProcess;
import org.eclipse.xtext.xbase.lib.Exceptions;

@SuppressWarnings("all")
public class ArmController extends KlavaProcess {
  private Locality safetyLoc;

  private Locality logLoc;

  private Locality jointsLoc;

  private Locality gripperLoc;

  private Locality sensorLoc;

  private Coordinate pickCoordinate;

  private Coordinate placeCoordinate;

  private long tau1;

  private long tau2;

  public ArmController(final Locality safetyLoc, final Locality logLoc, final Locality jointsLoc, final Locality gripperLoc, final Locality sensorLoc, final Coordinate pickCoordinate, final Coordinate placeCoordinate, final long tau1, final long tau2) {
    this.safetyLoc = safetyLoc;
    this.logLoc = logLoc;
    this.jointsLoc = jointsLoc;
    this.gripperLoc = gripperLoc;
    this.sensorLoc = sensorLoc;
    this.pickCoordinate = pickCoordinate;
    this.placeCoordinate = placeCoordinate;
    this.tau1 = tau1;
    this.tau2 = tau2;
  }

  @Override
  public void executeProcess() {
    try {
      Boolean grippedItem = Boolean.valueOf(false);
      while ((!Thread.interrupted())) {
        {
          if ((!(grippedItem).booleanValue())) {
            KlavaProcess _Proc = new KlavaProcess() {
              Locality sensorLoc;
              Locality gripperLoc;
              Coordinate pickCoordinate;
              private KlavaProcess _initFields(Locality sensorLoc, Locality gripperLoc, Coordinate pickCoordinate) {
                this.sensorLoc = sensorLoc;
                this.gripperLoc = gripperLoc;
                this.pickCoordinate = pickCoordinate;
                return this;
              }
              @Override public void executeProcess() {
                {
                  in(new Tuple(new Object[] {"ArmMotionCompletedDetected"}), this.sensorLoc);
                  out(new Tuple(new Object[] {"Grasp"}), this.gripperLoc);
                  in(new Tuple(new Object[] {"GripperGraspCompletedDetected"}), this.sensorLoc);
                  out(new Tuple(new Object[] {"Arm", "MoveResult", this.pickCoordinate, true}), this.self);
                }
              }
            }._initFields(sensorLoc, gripperLoc, pickCoordinate);
            ArmControllerMoveOperation _armControllerMoveOperation = new ArmControllerMoveOperation(
              this.safetyLoc, 
              this.logLoc, 
              this.jointsLoc, 
              this.pickCoordinate, _Proc, 
              this.tau1, 
              this.tau2);
            this.executeNodeProcess(_armControllerMoveOperation);
            Boolean pickResult = null;
            Tuple _Tuple = new Tuple(new Object[] {"Arm", "MoveResult", this.pickCoordinate, Boolean.class});
            in(_Tuple, this.self);
            pickResult = (Boolean) _Tuple.getItem(3);
            if ((!(pickResult).booleanValue())) {
              out(new Tuple(new Object[] {"ArmController", "Pick", "Aborted"}), this.logLoc);
              Thread.sleep(500);
            } else {
              out(new Tuple(new Object[] {"ArmController", "Pick", "OK"}), this.logLoc);
              grippedItem = Boolean.valueOf(true);
            }
          }
          if ((grippedItem).booleanValue()) {
            KlavaProcess _Proc_1 = new KlavaProcess() {
              Locality sensorLoc;
              Locality gripperLoc;
              Coordinate placeCoordinate;
              private KlavaProcess _initFields(Locality sensorLoc, Locality gripperLoc, Coordinate placeCoordinate) {
                this.sensorLoc = sensorLoc;
                this.gripperLoc = gripperLoc;
                this.placeCoordinate = placeCoordinate;
                return this;
              }
              @Override public void executeProcess() {
                {
                  in(new Tuple(new Object[] {"ArmMotionCompletedDetected"}), this.sensorLoc);
                  out(new Tuple(new Object[] {"Release"}), this.gripperLoc);
                  in(new Tuple(new Object[] {"GripperReleaseCompletedDetected"}), this.sensorLoc);
                  out(new Tuple(new Object[] {"Arm", "MoveResult", this.placeCoordinate, true}), this.self);
                }
              }
            }._initFields(sensorLoc, gripperLoc, placeCoordinate);
            ArmControllerMoveOperation _armControllerMoveOperation_1 = new ArmControllerMoveOperation(
              this.safetyLoc, 
              this.logLoc, 
              this.jointsLoc, 
              this.placeCoordinate, _Proc_1, 
              this.tau1, 
              this.tau2);
            this.executeNodeProcess(_armControllerMoveOperation_1);
            Boolean placeResult = null;
            Tuple _Tuple_1 = new Tuple(new Object[] {"Arm", "MoveResult", this.placeCoordinate, Boolean.class});
            in(_Tuple_1, this.self);
            placeResult = (Boolean) _Tuple_1.getItem(3);
            if ((!(placeResult).booleanValue())) {
              out(new Tuple(new Object[] {"ArmController", "Place", "Aborted"}), this.logLoc);
              Thread.sleep(500);
            } else {
              out(new Tuple(new Object[] {"ArmController", "Place", "OK"}), this.logLoc);
              grippedItem = Boolean.valueOf(false);
            }
          }
        }
      }
      out(new Tuple(new Object[] {"ArmControllerEnded"}), this.logLoc);
    } catch (Throwable _e) {
      throw Exceptions.sneakyThrow(_e);
    }
  }
}
