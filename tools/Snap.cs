using System; using System.Drawing; using System.Windows.Forms;
static class Snap {
  [STAThread] static void Main(string[] a) {
    Theme.ForceScale = float.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture);
    Program.InitScale();
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
    var f = new PanelForm(); f.StartPosition = FormStartPosition.Manual; f.Location = new Point(-5000,-5000);
    f.ForceState(a[2] == "1", a[3] == "1", a.Length > 4 ? int.Parse(a[4]) : 0);
    var t = new Timer(); t.Interval = 700;
    t.Tick += delegate { t.Stop(); var bmp = new Bitmap(f.Width, f.Height); f.DrawToBitmap(bmp, new Rectangle(0,0,f.Width,f.Height)); bmp.Save(a[0]); f.Close(); };
    f.Shown += delegate { t.Start(); };
    Application.Run(f);
  }
}
