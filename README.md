# Timed runtime monitoring of a robotic loading cell

Source code for the robotic pick-and-place case study in **“Extending Klaim with Time-Bounded Tuple-Space Coordination for Runtime Monitoring of Robotic Software”** by Lorenzo Bettini, Rosario Pugliese, and Francesco Tiezzi.

The case study connects an X-Klaim controller and runtime monitor to a Unity simulation of a conveyor, a robotic arm, a loading cart, and a movable human operator. The timed case study uses bounded waits for a safe proximity level before issuing the next arm movement. The setup runs entirely on one computer and controls a simulated arm, not physical hardware.

## Repository layout

| Path | Contents |
| --- | --- |
| [`src/runtime/monitoring/timed/casestudy/`](src/runtime/monitoring/timed/casestudy/) | Main case study with timeout-based escalation (`TimedCaseStudyExample.xklaim`, `EscalateExecute.xklaim`, controller, monitor, sensors, and actuators). |
| [`src/runtime/monitoring/casestudy/`](src/runtime/monitoring/casestudy/) | Comparison implementation with immediate level-based decisions and no timeout windows. |
| [`src/runtime/monitoring/`](src/runtime/monitoring/) | Smaller examples of monitoring and guarded execution. |
| [`src-gen/`](src-gen/) | Generated Java sources, including the two case-study `Main` classes. |
| [`unity-src/`](unity-src/) | Unity project, including [`Assets/Scenes/SampleScene.unity`](unity-src/Assets/Scenes/SampleScene.unity) and the C# HTTP bridge. |

## Requirements

- **Unity Editor 6000.3.10f1**, the version recorded in [`unity-src/ProjectSettings/ProjectVersion.txt`](unity-src/ProjectSettings/ProjectVersion.txt). Open the `unity-src` directory as the Unity project.
- **JDK 21** and Eclipse with [X-Klaim support](https://github.com/LorenzoBettini/xklaim). The upstream project provides [Eclipse distributions with X-Klaim installed](https://sourceforge.net/projects/xklaim/files/products/) and an [Eclipse update site](https://lorenzobettini.github.io/xklaim-releases/).
- The Eclipse project requires the `xklaim.runtime` bundle and uses the Java, PDE, and Xtext natures declared in [`.project`](.project). There is no Maven or Gradle build file in this repository.
- Ports **8080**, **8081**, **8082**, and **9999** must be available. The integration uses hard-coded loopback addresses, so Unity and X-Klaim must run on the same computer.

## Run the timed case study

1. Clone this repository and open `unity-src/` in Unity Hub.

   ```sh
   git clone https://github.com/tiezzi/xklaim-runtime-monitoring-unity.git
   ```

2. In Unity, open `Assets/Scenes/SampleScene.unity` and press **Play**. The robotic arm component starts its command listener at `127.0.0.1:8081` when the scene starts. Leave Unity in Play mode.
3. In the X-Klaim-enabled Eclipse, choose **File → Import → General → Existing Projects into Workspace** and select the cloned repository directory. Use a Java 21 JDK for the project and let Eclipse build it.
4. Run `src/runtime/monitoring/timed/casestudy/TimedCaseStudyExample.xklaim` as an **XKlaim Application**. Alternatively, run the generated `runtime.monitoring.timed.casestudy.TimedCaseStudyExampleMain` as a Java application. The X-Klaim console should report that `ArmProximitySensor` is listening on port 8080 and `ArmMovementSensor` on port 8082.
5. In Unity's Game view, move the operator with **W/A/S/D** or the **arrow keys**. Moving into the outer safety zone sends a warning; moving into the inner zone sends an emergency event; leaving both zones restores the normal level. Keep the operator in the outer zone when the controller requests its next movement to exercise the timeout policy. Watch the X-Klaim console for `-- Warning Level 1`, `-- Emergency Level 2`, and `-- Normal Level 0`, and the Unity Console for arm commands and completion events.
6. To finish, terminate the X-Klaim application in Eclipse and stop Play mode in Unity. Stop an existing run before starting either variant again, so the ports can be rebound.

The controller begins with safety level 0 and repeatedly picks a package from the conveyor and places it on the cart. It waits for movement and gripper completion events before issuing the next action.

## Timed safety policy

The timed network sets `tau1 = 5000L` and `tau2 = 5000L` (milliseconds; five seconds each) in [`TimedCaseStudyExample.xklaim`](src/runtime/monitoring/timed/casestudy/TimedCaseStudyExample.xklaim). At the start of each arm-movement operation, [`EscalateExecute.xklaim`](src/runtime/monitoring/timed/casestudy/EscalateExecute.xklaim) applies this policy:

| Safety level | Decision for the next movement |
| --- | --- |
| **0 — normal** | Issue a normal-speed movement. |
| **1 — warning** | Wait up to `tau1` for level 0 and then move normally. If it is restored only during the following `tau2`, move slowly. If neither wait succeeds, issue `Halt`. |
| **2 — emergency** | Issue `Halt`; an emergency can preempt the pending warning-level wait. |

The timeout values govern the X-Klaim tuple-space waits. They do **not** establish a measured end-to-end bound for HTTP delivery or physical stopping. The safety decision is made when a movement is requested; an already executing movement is not necessarily stopped as soon as the operator changes zones.

## Local communication

| Port | Listener | Purpose |
| --- | --- | --- |
| `8080` | X-Klaim proximity sensor | Unity posts `/normal`, `/warning`, or `/emergency`. |
| `8081` | Unity arm component | X-Klaim posts movement, gripper, or `Halt` commands to `/command`. |
| `8082` | X-Klaim movement sensor | Unity posts `/armMotionCompleted`, `/gripperGraspCompleted`, or `/gripperReleaseCompleted`. |
| `9999` | X-Klaim network | Locality used by the case-study network. |

All HTTP calls use `POST`. The endpoint addresses are defined in [`RoboticArmActuatorsAndSensors.cs`](unity-src/Assets/Scripts/RoboticArmActuatorsAndSensors.cs) and the sensor and actuator files in the timed case-study directory.

## Run the comparison variant

To compare the level-based implementation without timeout windows, stop the timed run and launch `src/runtime/monitoring/casestudy/CaseStudyExample.xklaim` as an **XKlaim Application**, or run `runtime.monitoring.casestudy.CaseStudyExampleMain`. In that variant, level 0 selects normal movement, level 1 selects slow movement immediately, and level 2 selects `Halt`. Do not run both variants together: they use the same local ports.

## If the integration does not start

- If Eclipse reports an unresolved `xklaim.runtime` bundle or does not recognize `.xklaim` files, install or use an Eclipse distribution with X-Klaim support and check that the project uses JDK 21.
- If Unity reports `Could not start Java command listener`, another process may already be using port 8081. Stop the previous Unity Play session or other listener and try again.
- If the arm receives no commands, check that Unity is in Play mode before starting X-Klaim and that the X-Klaim console reports listeners on ports 8080 and 8082. The two applications must run on the same machine.


# Publications

Here is a list of publications related to the use of X-KLAIM for developing robotics applications, in reverse chronological order:

- 2025: [Translating BPMN models into X-Klaim programs for developing multi-robot missions](https://link.springer.com/article/10.1007/s10009-025-00832-y). Bourr K., Tiezzi F., Bettini L., Seriani S. International Journal on Software Tools for Technology Transfer, 27(6), 557-575.
- 2024: [Model-Driven Development of Multi-Robot Systems: From BPMN Models to X-Klaim Code](https://doi.org/10.1007/978-3-031-75107-3_14). Bourr K., Tiezzi F., Bettini L. In: Leveraging Applications of Formal Methods, Verification and Validation. Rigorous Engineering of Collective Adaptive Systems. Lecture Notes in Computer Science, vol. 15220. Springer.
- 2023: [Coordinating and programming multiple ROS-based robots with X-KLAIM](https://link.springer.com/article/10.1007/s10009-023-00727-w). Bettini L., Bourr K., Pugliese R., Tiezzi F. International Journal on Software Tools for Technology Transfer, 25(5-6), 747-764.
- 2022: [Programming Multi-robot Systems with X-Klaim](https://doi.org/10.1007/978-3-031-19759-8_18). Bettini L., Bourr K., Pugliese R., Tiezzi F. In: Leveraging Applications of Formal Methods, Verification and Validation. Adaptation and Learning. Lecture Notes in Computer Science, vol. 13703. Springer.
- 2020: [Writing Robotics Applications with X-Klaim](https://doi.org/10.1007/978-3-030-61470-6_22). Bettini L., Bourr K., Pugliese R., Tiezzi F. In: Leveraging Applications of Formal Methods, Verification and Validation: Engineering Principles. Lecture Notes in Computer Science, vol. 12477. Springer.
- 2019: [X-Klaim Is Back](https://doi.org/10.1007/978-3-030-21485-2_8). Bettini L., Merelli E., Tiezzi F. In: Boreale M., Corradini F., Loreti M., Pugliese R. (eds) Models, Languages, and Tools for Concurrent and Distributed Programming. Lecture Notes in Computer Science, vol. 11665. Springer.
