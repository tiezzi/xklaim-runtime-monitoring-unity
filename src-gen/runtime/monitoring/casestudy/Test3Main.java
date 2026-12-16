package runtime.monitoring.casestudy;

@SuppressWarnings("all")
public class Test3Main {
  public static void main(final String[] args) throws Exception {
    TestTreNet testTreNet = new TestTreNet();
    testTreNet.addNodes();
    testTreNet.waitForCompletion();
  }
}
