using System;
static class T {
  static void Main() {
    bool wasRunning = Cat.IsRunning();
    if (wasRunning) Cat.Stop();
    Console.WriteLine("start muted=" + Sound.IsMuted);
    Sound.SetMuted(true);  Console.WriteLine("after mute muted=" + Sound.IsMuted);
    Sound.SetMuted(false); Console.WriteLine("after unmute muted=" + Sound.IsMuted);
    if (wasRunning) { Cat.Start(false); Cat.WaitFor(true, 5000); }
    Console.WriteLine("cat running=" + Cat.IsRunning());
  }
}
