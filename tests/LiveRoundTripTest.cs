using System;
static class T {
  static int fails;
  static void Check(string n, bool ok) { Console.WriteLine((ok ? "PASS " : "FAIL ") + n); if (!ok) fails++; }
  static void Main() {
    bool wasRunning = Cat.IsRunning();
    int scale0 = Prefs.ScalePct, kv0 = Prefs.KeyVolume, eye0 = Prefs.Eye, coat0 = Prefs.Coat;
    int over0 = Prefs.Read("OverrideSkinIris", 0);
    Console.WriteLine("original: scale=" + scale0 + " keyvol=" + kv0 + " coat=" + coat0 + " eye=" + eye0);
    if (wasRunning) Cat.Stop();
    Prefs.SetScalePct(scale0 == 105 ? 110 : 105);
    Prefs.SetKeyVolume(kv0 == 35 ? 40 : 35);
    Prefs.SetEye(eye0 == 3 ? 2 : 3);
    int wantScale = Prefs.ScalePct, wantKv = Prefs.KeyVolume, wantEye = Prefs.Eye;
    Check("cat started", Cat.StartNormal() && Cat.WaitFor(true, 6000));
    System.Threading.Thread.Sleep(1500);
    Cat.Stop();                                  // cat saves its in-memory settings on quit
    Check("cat stopped", !Cat.IsRunning());
    Check("cat kept scale " + wantScale + " (got " + Prefs.ScalePct + ")", Prefs.ScalePct == wantScale);
    Check("cat kept key volume " + wantKv + " (got " + Prefs.KeyVolume + ")", Prefs.KeyVolume == wantKv);
    Check("cat kept eye " + wantEye + " (got " + Prefs.Eye + ")", Prefs.Eye == wantEye);
    // restore the user's own values
    Prefs.SetScalePct(scale0); Prefs.SetKeyVolume(kv0);
    using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\KuroCat")) { k.SetValue("EyeTheme", eye0, Microsoft.Win32.RegistryValueKind.DWord); k.SetValue("OverrideSkinIris", over0, Microsoft.Win32.RegistryValueKind.DWord); }
    if (wasRunning) { Cat.StartNormal(); Cat.WaitFor(true, 6000); }
    Check("restored: scale=" + Prefs.ScalePct + " keyvol=" + Prefs.KeyVolume + " eye=" + Prefs.Eye, Prefs.ScalePct == scale0 && Prefs.KeyVolume == kv0 && Prefs.Eye == eye0);
    Check("cat back to running=" + wasRunning, Cat.IsRunning() == wasRunning);
    Environment.Exit(fails);
  }
}
