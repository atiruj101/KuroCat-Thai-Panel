using System; using System.Collections.Generic;
static class T {
  static int fails;
  static void Check(string n, bool ok) { Console.WriteLine((ok ? "PASS " : "FAIL ") + n); if (!ok) fails++; }
  static void Main() {
    var log = new List<string>();
    var p = new Pending(100000);
    int due = 0; p.Due += delegate { due++; };
    Check("empty -> not Any", !p.Any);
    p.Put("coat", delegate { log.Add("coat1"); });
    p.Put("eye", delegate { log.Add("eye"); });
    p.Put("coat", delegate { log.Add("coat2"); });   // same key: last wins, moves to end
    p.Remove("eye");
    p.Put("size", delegate { log.Add("size"); });
    Check("Any after puts", p.Any);
    foreach (var a in p.Take()) a();
    Check("order + last-wins + remove: " + string.Join(",", log), string.Join(",", log) == "coat2,size");
    Check("Take clears", !p.Any);
    p.Now();
    Check("Now fires Due once", due == 1);
    Check("eye colors match coats", Array.TrueForAll(CatLook.Coats, c => c.DefaultEye >= 0 && c.DefaultEye < CatLook.EyeColors.Length));
    Check("6 coats, 7 eyes, 7 eye names", CatLook.Coats.Length == 6 && CatLook.EyeColors.Length == 7 && CatLook.EyeNames.Length == 7);
    Environment.Exit(fails);
  }
}
