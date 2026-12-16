package runtime.monitoring.casestudy;

@SuppressWarnings("all")
public class TestMain {
  public static void main(final String[] args) throws Exception {
    TestNet testNet = new TestNet();
    testNet.addNodes();
    testNet.waitForCompletion();
  }
}
