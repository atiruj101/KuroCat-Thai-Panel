using System;
static class T {
  static int fails;
  static void Check(string name, bool ok) { Console.WriteLine((ok ? "PASS " : "FAIL ") + name); if (!ok) fails++; }
  static void Main() {
    Check("denied -> game mode", Cat.ElevationFromOpenResult(false, 5, false) == true);
    Check("process gone -> normal", Cat.ElevationFromOpenResult(false, 87, false) == false);
    Check("token elevated -> game", Cat.ElevationFromOpenResult(true, 0, true) == true);
    Check("token normal -> normal", Cat.ElevationFromOpenResult(true, 0, false) == false);
    Check("running cat (normal) -> IsElevated false", Cat.IsRunning() && Cat.IsElevated() == false);
    Environment.Exit(fails);
  }
}
