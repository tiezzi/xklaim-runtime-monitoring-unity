package runtime.monitoring.timed.casestudy;

@SuppressWarnings("all")
public class TimedCaseStudyExampleMain {
  public static void main(final String[] args) throws Exception {
    TimedCaseStudyExampleNet timedCaseStudyExampleNet = new TimedCaseStudyExampleNet();
    timedCaseStudyExampleNet.addNodes();
    timedCaseStudyExampleNet.waitForCompletion();
  }
}
