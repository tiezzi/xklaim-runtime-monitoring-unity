package runtime.monitoring.casestudy;

@SuppressWarnings("all")
public class Test2Main {
  public static void main(final String[] args) throws Exception {
    TestDueNet testDueNet = new TestDueNet();
    testDueNet.addNodes();
    testDueNet.waitForCompletion();
  }
}
