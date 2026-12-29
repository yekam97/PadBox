// PadBox: iluminaciones. Al tocar un pad, los de alrededor se encienden en orden (en la pantalla y en el aparato, si tiene luces).
// Trae efectos listos y un editor para crear los propios.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace PadBox
{
    // Una iluminación: qué casillas se encienden alrededor del pad tocado y en qué turno.
    public class LightFx
    {
        public string Name { get; set; }
        public string Cells { get; set; }   // "dx,dy,turno;…" (dx: columnas a la derecha, dy: filas hacia abajo, turno desde 1)
        public string Color { get; set; }   // "" = color del pad tocado, "arcoiris" o "#RRGGBB"
        public int Ms { get; set; }         // tiempo entre un turno y el siguiente
        public const string Rainbow = "arcoiris";
        public LightFx() { Name = ""; Cells = ""; Color = ""; Ms = 80; }

        public static List<int[]> Parse(string s)
        {
            var l = new List<int[]>();
            foreach (var part in (s ?? "").Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var f = part.Split(',');
                int x, y, t;
                if (f.Length == 3 && int.TryParse(f[0], out x) && int.TryParse(f[1], out y) && int.TryParse(f[2], out t) && t > 0) l.Add(new[] { x, y, t });
            }
            return l;
        }
        public static string Join(IEnumerable<int[]> cells) { return string.Join(";", cells.Select(c => c[0] + "," + c[1] + "," + c[2])); }

        // Casillas que caen dentro del controlador: {pad, turno desde 0}. En las esquinas se saltan los turnos vacíos, para que no haya pausas.
        public List<int[]> Resolve(int pad, int padCount)
        {
            int cx = pad % 4, cy = pad / 4, rows = padCount / 4;
            var inside = Parse(Cells).Where(c => cx + c[0] >= 0 && cx + c[0] < 4 && cy + c[1] >= 0 && cy + c[1] < rows).ToList();
            var turns = inside.Select(c => c[2]).Distinct().OrderBy(t => t).ToList();
            return inside.Select(c => new[] { (cy + c[1]) * 4 + cx + c[0], turns.IndexOf(c[2]) }).ToList();
        }

        static string Build(Func<int, int, int> turn)
        {
            var l = new List<int[]>();
            for (int y = -3; y <= 3; y++)
                for (int x = -3; x <= 3; x++) { int t = turn(x, y); if (t > 0) l.Add(new[] { x, y, t }); }
            return Join(l);
        }
        // Las ocho casillas de alrededor en el sentido del reloj, desde arriba
        static readonly int[][] Clock = { new[] {0, -1}, new[] {1, -1}, new[] {1, 0}, new[] {1, 1}, new[] {0, 1}, new[] {-1, 1}, new[] {-1, 0}, new[] {-1, -1} };

        public static readonly List<LightFx> BuiltIn = new List<LightFx> {
            new LightFx { Name = L.T("Vuelta alrededor"), Ms = 70, Cells = Join(Clock.Select((c, i) => new[] { c[0], c[1], i + 1 })) },
            new LightFx { Name = L.T("Onda"), Ms = 90, Cells = Build((x, y) => Math.Max(Math.Abs(x), Math.Abs(y))) },
            new LightFx { Name = L.T("Cruz"), Ms = 80, Cells = Build((x, y) => x == 0 || y == 0 ? Math.Abs(x) + Math.Abs(y) : 0) },
            new LightFx { Name = L.T("Equis"), Ms = 80, Cells = Build((x, y) => Math.Abs(x) == Math.Abs(y) ? Math.Abs(x) : 0) },
            new LightFx { Name = L.T("Onda arcoíris"), Ms = 90, Color = Rainbow, Cells = Build((x, y) => Math.Abs(x) + Math.Abs(y)) },
        };
    }

    // Lleva la cuenta de las iluminaciones en marcha y dice cómo está cada pad en cada momento.
    class FxEngine
    {
        class Spark { public int Pad; public double On, Off; public Color C; }
        readonly List<Spark> sparks = new List<Spark>();
        readonly Stopwatch clock = Stopwatch.StartNew();
        public const double Hold = 2.2;   // cuántos turnos se queda encendida cada casilla

        public bool Active { get { return sparks.Count > 0; } }
        public void Clear() { sparks.Clear(); }

        public void Start(LightFx fx, int pad, int padCount, Color padColor)
        {
            double now = clock.Elapsed.TotalMilliseconds, ms = Math.Max(30, Math.Min(600, fx.Ms));
            var cells = fx.Resolve(pad, padCount);
            int turns = cells.Count == 0 ? 1 : cells.Max(c => c[1]) + 1;
            foreach (var c in cells)
            {
                double on = now + (c[1] + 0.5) * ms;
                sparks.Add(new Spark { Pad = c[0], On = on, Off = on + ms * Hold, C = ColorOf(fx, c[1], turns, padColor) });
            }
        }
        public static Color ColorOf(LightFx fx, int turn, int turns, Color padColor)
        {
            if (fx.Color == LightFx.Rainbow) return Hue(360.0 * turn / Math.Max(1, turns));
            Color c;
            return Theme.TryHex(fx.Color, out c) ? c : padColor;
        }
        static Color Hue(double h)
        {
            double x = 1 - Math.Abs(h / 60 % 2 - 1);
            double r = 0, g = 0, b = 0;
            switch ((int)(h / 60) % 6)
            {
                case 0: r = 1; g = x; break;
                case 1: r = x; g = 1; break;
                case 2: g = 1; b = x; break;
                case 3: g = x; b = 1; break;
                case 4: r = x; b = 1; break;
                default: r = 1; b = x; break;
            }
            return Color.FromArgb((int)(r * 255), (int)(g * 255), (int)(b * 255));
        }

        // glow[i] = 0..1 (se desvanece); color[i] = color de la casilla. Devuelve qué pads están encendidos (para el aparato, que no desvanece).
        public bool[] Frame(float[] glow, Color[] color)
        {
            double now = clock.Elapsed.TotalMilliseconds;
            sparks.RemoveAll(s => now >= s.Off);
            var on = new bool[16];
            Array.Clear(glow, 0, 16);
            foreach (var s in sparks)
            {
                if (now < s.On) continue;
                float v = (float)(1 - (now - s.On) / (s.Off - s.On) * 0.85);
                on[s.Pad] = true;
                if (v > glow[s.Pad]) { glow[s.Pad] = v; color[s.Pad] = s.C; }
            }
            return on;
        }
    }

    // Cuadrícula del editor: el centro es el pad que se toca; en cada casilla va su turno.
    class FxGrid : Control
    {
        public const int N = 5;
        public readonly int[,] Turn = new int[N, N];
        readonly float[,] glow = new float[N, N];
        readonly Color[,] glowColor = new Color[N, N];
        readonly Timer anim = new Timer { Interval = 30 };
        readonly Stopwatch sw = new Stopwatch();
        LightFx playing;
        public event Action Changed;
        public Color PadColor = Theme.Music;

        public FxGrid()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            anim.Tick += (s, e) => Animate();
        }
        protected override void Dispose(bool disposing) { if (disposing) anim.Dispose(); base.Dispose(disposing); }

        public void Load(string cells)
        {
            Array.Clear(Turn, 0, Turn.Length);
            foreach (var c in LightFx.Parse(cells)) if (Math.Abs(c[0]) <= 2 && Math.Abs(c[1]) <= 2 && (c[0] != 0 || c[1] != 0)) Turn[c[0] + 2, c[1] + 2] = c[2];
            Invalidate();
        }
        public string Cells()
        {
            var l = new List<int[]>();
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) if (Turn[x, y] > 0) l.Add(new[] { x - 2, y - 2, Turn[x, y] });
            return LightFx.Join(l.OrderBy(c => c[2]));
        }
        int Last { get { int m = 0; foreach (int t in Turn) m = Math.Max(m, t); return m; } }

        // Clic: turno siguiente (o quitar si ya tenía). Clic derecho: mismo turno que la última, para que se enciendan juntas.
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int x = e.X * N / Math.Max(1, Width), y = e.Y * N / Math.Max(1, Height);
            if (x < 0 || y < 0 || x >= N || y >= N || (x == 2 && y == 2)) return;
            if (Turn[x, y] > 0) { Turn[x, y] = 0; Compact(); }
            else Turn[x, y] = e.Button == MouseButtons.Right ? Math.Max(1, Last) : Last + 1;
            Invalidate();
            if (Changed != null) Changed();
        }
        // Al quitar una casilla, los turnos quedan seguidos
        void Compact()
        {
            var used = new List<int>();
            foreach (int t in Turn) if (t > 0 && !used.Contains(t)) used.Add(t);
            used.Sort();
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) if (Turn[x, y] > 0) Turn[x, y] = used.IndexOf(Turn[x, y]) + 1;
        }
        public void Clean() { Array.Clear(Turn, 0, Turn.Length); Invalidate(); if (Changed != null) Changed(); }
        public void Play(LightFx fx) { playing = fx; sw.Restart(); anim.Start(); }
        void Animate()
        {
            double now = sw.Elapsed.TotalMilliseconds, ms = Math.Max(30, playing.Ms);
            int turns = Math.Max(1, Last);
            bool any = now < ms * (turns + FxEngine.Hold + 1);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int t = x == 2 && y == 2 ? 0 : Turn[x, y];
                    if (t == 0 && !(x == 2 && y == 2)) { glow[x, y] = 0; continue; }
                    double k = (now - (t == 0 ? 0 : (t - 0.5) * ms)) / (ms * FxEngine.Hold);
                    glow[x, y] = k >= 0 && k < 1 ? (float)(1 - k * .85) : 0;
                    glowColor[x, y] = t == 0 ? Color.White : FxEngine.ColorOf(playing, t - 1, turns, PadColor);
                }
            if (!any) { anim.Stop(); Array.Clear(glow, 0, glow.Length); }
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.Bg);
            float cw = Width / (float)N, chh = Height / (float)N, m = cw * .06f;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    bool mid = x == 2 && y == 2;
                    var r = new RectangleF(x * cw + m, y * chh + m, cw - 2 * m, chh - 2 * m);
                    var c = mid ? Theme.Music : Turn[x, y] > 0 ? Theme.Blend(Theme.Field, Theme.Music, .35) : Theme.Field;
                    if (glow[x, y] > 0) c = Theme.Blend(c, glowColor[x, y], glow[x, y]);
                    using (var p = Theme.Round(r, cw * .16f))
                    using (var b = new SolidBrush(c)) g.FillPath(b, p);
                    string t = mid ? L.T("TOCAS") : Turn[x, y] > 0 ? Turn[x, y].ToString() : "";
                    if (t.Length > 0)
                        TextRenderer.DrawText(g, t, mid ? Theme.Small : Theme.Title, Rectangle.Round(r), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                }
        }
    }

    // Ventana para crear o cambiar una iluminación
    class FxEditor : Form
    {
        readonly FxGrid grid;
        readonly TextBox txtName;
        readonly TrackBar speed;
        readonly Label lblMsg;
        readonly List<Button> colors = new List<Button>();
        static readonly string[] Palette = { "", LightFx.Rainbow, Defaults.Red, Defaults.Orange, Defaults.Green, Defaults.Cyan, Defaults.Blue, Defaults.Purple, Defaults.Pink, Defaults.White };
        string color;
        public LightFx Result;

        public FxEditor(LightFx fx)
        {
            color = fx.Color ?? "";
            Ui.Dialog(this, L.T("Crear iluminación"), 640, 440);
            grid = new FxGrid { Left = 20, Top = 20, Width = 340, Height = 340 };
            grid.Load(fx.Cells);
            Ui.Caption(this, L.T("Nombre"), 384, 18);
            txtName = Ui.Text(this, 384, 38, 236, fx.Name);
            Ui.Caption(this, L.T("Color"), 384, 78);
            for (int i = 0; i < Palette.Length; i++)
            {
                var hex = Palette[i];
                var b = new Button { Left = 384 + i % 5 * 48, Top = 98 + i / 5 * 38, Width = 44, Padding = Padding.Empty, Height = 32, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false, Cursor = Cursors.Hand, Font = Theme.Small, ForeColor = Theme.Text, BackColor = Theme.Field };
                Color c;
                if (Theme.TryHex(hex, out c)) b.BackColor = c;
                b.Text = hex == "" ? "Pad" : hex == LightFx.Rainbow ? "RGB" : "";
                new ToolTip().SetToolTip(b, hex == "" ? L.T("El color del pad que tocas") : hex == LightFx.Rainbow ? L.T("Arcoíris") : L.T("Usar este color"));
                b.Click += (s, e) => { color = hex; MarkColor(); Preview(); };
                colors.Add(b);
                Controls.Add(b);
            }
            Ui.Caption(this, L.T("Velocidad"), 384, 180);
            speed = new TrackBar { Left = 378, Top = 198, Width = 248, Minimum = 0, Maximum = 27, TickStyle = TickStyle.None, BackColor = Theme.Bg, Value = Math.Max(0, Math.Min(27, (300 - fx.Ms) / 10)) };
            speed.ValueChanged += (s, e) => Preview();
            var help = new Label { Left = 384, Top = 244, Width = 236, Height = 116, ForeColor = Theme.Muted, Font = Theme.Small,
                Text = L.T("Haz clic en las casillas en el orden en que se deben encender.\n\nClic derecho: se enciende junto con la última.\nOtro clic: la quita.") };
            var bPlay = Ui.Button(L.T("▶  Probar"), 20, 384, 110, Theme.Field); bPlay.Click += (s, e) => Preview();
            var bClean = Ui.Button(L.T("Limpiar"), 138, 384, 90, Theme.Field); bClean.Click += (s, e) => grid.Clean();
            lblMsg = new Label { Left = 238, Top = 392, Width = 150, Height = 36, ForeColor = Theme.Warn, Font = Theme.Small };
            var ok = Ui.Button(L.T("Guardar"), 510, 384, 110, Theme.Music); ok.Click += (s, e) => Accept();
            var cancel = Ui.Button(L.T("Cancelar"), 396, 384, 106, Theme.Field); cancel.DialogResult = DialogResult.Cancel;
            Controls.AddRange(new Control[] { grid, speed, help, bPlay, bClean, lblMsg, ok, cancel });
            speed.SendToBack();
            CancelButton = cancel;
            MarkColor();
            Ui.Done(this);
        }
        LightFx Current() { return new LightFx { Name = txtName.Text.Trim(), Cells = grid.Cells(), Color = color, Ms = 300 - speed.Value * 10 }; }
        void Preview() { grid.Play(Current()); }
        void MarkColor()
        {
            for (int i = 0; i < Palette.Length; i++) { colors[i].FlatAppearance.BorderSize = Palette[i] == color ? 3 : 1; colors[i].FlatAppearance.BorderColor = Palette[i] == color ? Color.White : Theme.Line; }
        }
        void Accept()
        {
            var fx = Current();
            if (fx.Name.Length == 0) { lblMsg.Text = L.T("Ponle un nombre."); return; }
            if (fx.Cells.Length == 0) { lblMsg.Text = L.T("Marca al menos una casilla."); return; }
            Result = fx;
            DialogResult = DialogResult.OK;
        }
    }

    // Piezas comunes de las ventanas nuevas, con el estilo de la app
    static class Ui
    {
        public static void Dialog(Form f, string title, int w, int h)
        {
            f.SuspendLayout();
            f.AutoScaleDimensions = new SizeF(96f, 96f);
            f.AutoScaleMode = AutoScaleMode.Dpi;
            f.Text = title + " · PadBox";
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false; f.MinimizeBox = false; f.ShowInTaskbar = false;
            f.StartPosition = FormStartPosition.CenterParent;
            f.BackColor = Theme.Bg; f.ForeColor = Theme.Text; f.Font = Theme.Base;
            f.ClientSize = new Size(w, h);
        }
        public static void Done(Form f) { f.ResumeLayout(false); f.PerformLayout(); }
        public static Label Caption(Control parent, string text, int x, int y)
        {
            var l = new Label { Text = text, Left = x, Top = y, AutoSize = true, ForeColor = Theme.Muted, Font = Theme.Small };
            parent.Controls.Add(l);
            return l;
        }
        public static TextBox Text(Control parent, int x, int y, int w, string value)
        {
            var t = new TextBox { Left = x, Top = y, Width = w, Text = value ?? "", BackColor = Theme.Field, ForeColor = Theme.Text, BorderStyle = BorderStyle.FixedSingle };
            parent.Controls.Add(t);
            return t;
        }
        public static Button Button(string text, int x, int y, int w, Color back)
        {
            var b = new Button { Text = text, Left = x, Top = y, Width = w, Height = 34, FlatStyle = FlatStyle.Flat, BackColor = back, ForeColor = back == Theme.Field ? Theme.Text : Color.White, Cursor = Cursors.Hand, UseVisualStyleBackColor = false };
            b.FlatAppearance.BorderColor = back == Theme.Field ? Theme.Line : back;
            b.FlatAppearance.MouseOverBackColor = Theme.Blend(back, Color.White, .12);
            return b;
        }
        public static ComboBox Combo(Control parent, int x, int y, int w)
        {
            var c = new ComboBox { Left = x, Top = y, Width = w, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat, BackColor = Theme.Field, ForeColor = Theme.Text };
            parent.Controls.Add(c);
            return c;
        }
        public static NumericUpDown Num(Control parent, int x, int y, int w, int min, int max, int value)
        {
            var n = new NumericUpDown { Left = x, Top = y, Width = w, Minimum = min, Maximum = max, Value = Math.Max(min, Math.Min(max, value)), BackColor = Theme.Field, ForeColor = Theme.Text, BorderStyle = BorderStyle.FixedSingle };
            parent.Controls.Add(n);
            return n;
        }
    }

    // ---------- la ventana principal: iluminación al tocar ----------
    public partial class MainForm
    {
        readonly FxEngine fx = new FxEngine();
        readonly Timer fxTimer = new Timer { Interval = 25 };
        readonly float[] fxGlow = new float[16];
        readonly Color[] fxColor = new Color[16];
        bool[] fxShown = new bool[16];
        Button btnFx;

        List<LightFx> CustomFx { get { if (cfg.CustomFx == null) cfg.CustomFx = new List<LightFx>(); return cfg.CustomFx; } }
        LightFx CurFx { get { return string.IsNullOrEmpty(cfg.LightFx) ? null : CustomFx.Concat(LightFx.BuiltIn).FirstOrDefault(f => f.Name == cfg.LightFx); } }

        void BuildFx(FlowLayoutPanel bar)
        {
            fxTimer.Tick += (s, e) => FxTick();
            btnFx = MkButton("", 236);
            btnFx.Click += (s, e) => FxMenu();
            bar.Controls.Add(btnFx);
            FxLabel();
        }
        void FxLabel() { var f = CurFx; btnFx.Text = L.T("Luces al tocar: ") + (f != null ? f.Name : L.T("no")); btnFx.AutoEllipsis = true; }

        void FxMenu()
        {
            var m = new ContextMenuStrip();
            Action<string, string> item = (text, name) =>
            {
                var it = new ToolStripMenuItem(text, null, (s, e) => PickFx(name));
                it.Checked = (cfg.LightFx ?? "") == name;
                m.Items.Add(it);
            };
            item(L.T("Sin iluminación"), "");
            foreach (var f in LightFx.BuiltIn) item(f.Name, f.Name);
            if (CustomFx.Count > 0) m.Items.Add(new ToolStripSeparator());
            foreach (var f in CustomFx) item(f.Name, f.Name);
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(L.T("Crear iluminación…"), null, (s, e) => EditFx(null));
            var mine = CustomFx.FirstOrDefault(f => f.Name == cfg.LightFx);
            if (mine != null)
            {
                m.Items.Add(L.T("Cambiar «") + mine.Name + "»…", null, (s, e) => EditFx(mine));
                m.Items.Add(L.T("Borrar «") + mine.Name + "»", null, (s, e) =>
                {
                    if (MessageBox.Show(this, L.T("¿Borrar la iluminación «") + mine.Name + L.T("»?"), "PadBox", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    CustomFx.Remove(mine); PickFx("");
                });
            }
            m.Show(btnFx, new Point(0, 0), ToolStripDropDownDirection.AboveRight);
        }
        void PickFx(string name)
        {
            cfg.LightFx = name;
            FxLabel();
            ScheduleSave();
            fx.Clear();
            if (!learnOn) FxStart(Math.Min(PadCount - 1, 5));   // muestra cómo se ve
        }
        void EditFx(LightFx old)
        {
            var start = old ?? new LightFx { Name = L.T("Mi iluminación"), Cells = "", Ms = 90 };
            using (var d = new FxEditor(start))
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                var r = d.Result;
                if (old != null) CustomFx.Remove(old);
                string name = r.Name;
                for (int k = 2; CustomFx.Concat(LightFx.BuiltIn).Any(f => f.Name == r.Name); k++) r.Name = name + " " + k;
                CustomFx.Add(r);
                PickFx(r.Name);
            }
        }

        void FxStart(int pad)
        {
            var f = CurFx;
            if (f == null || pad >= PadCount) return;
            fx.Start(f, pad, PadCount, pad < PadLayout.FixedPads ? Accent : PadColor(ActionAt(pad)));
            if (!fxTimer.Enabled) fxTimer.Start();
        }
        void FxTick()
        {
            var on = fx.Frame(fxGlow, fxColor);
            for (int i = 0; i < 16; i++)
                if (pads[i].Glow != fxGlow[i]) { pads[i].Glow = fxGlow[i]; pads[i].GlowColor = fxColor[i]; pads[i].Invalidate(); }
            if (!on.SequenceEqual(fxShown)) { fxShown = on; if (lights != null && !LessonKit) lights.Animate(BaseColors(), cfg.InNotes.ToArray()); }
            if (!fx.Active) fxTimer.Stop();
        }
        void FxStop()
        {
            fx.Clear();
            fxTimer.Stop();
            fxShown = new bool[16];
            foreach (var p in pads) { p.Glow = 0; p.Invalidate(); }
        }
    }
}
