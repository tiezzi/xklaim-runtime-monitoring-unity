package runtime.monitoring.timed.casestudy;

import klava.Locality;
import klava.topology.KlavaProcess;

@SuppressWarnings("all")
public class ArmMonitor extends KlavaProcess {
  private Locality monitorLoc;

  private Locality safetyLoc;

  private Locality logLoc;

  public ArmMonitor(final Locality monitorLoc, final Locality safetyLoc, final Locality logLoc) {
    this.monitorLoc = monitorLoc;
    this.safetyLoc = safetyLoc;
    this.logLoc = logLoc;
  }

  @Override
  public void executeProcess() {
    LevelMonitor _levelMonitor = new LevelMonitor(this.monitorLoc, this.safetyLoc, this.logLoc, 
      "NormalRestored", 
      "WarningDetected", 
      "EmergencyDetected");
    this.executeNodeProcess(_levelMonitor);
  }
}
