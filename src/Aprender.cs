// PadBox: modo «Aprender». Un tutorial que ilumina el pad que sigue: verde = toca ahora, azul = sigue después, rojo = ese no era.
// Las lecciones salen de los ritmos de PadBox, de notas escritas, de lo que el usuario graba tocando o de una canción (audio o MIDI).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace PadBox
{
    static partial class L
    {
        static readonly Dictionary<string, string> More = new Dictionary<string, string> {
            {"Vuelta alrededor", "Around the pad"}, {"Onda", "Wave"}, {"Cruz", "Cross"}, {"Equis", "X shape"}, {"Onda arcoíris", "Rainbow wave"},
            {"TOCAS", "PRESS"}, {"Crear iluminación", "Create light effect"}, {"Color", "Color"}, {"El color del pad que tocas", "The color of the pad you press"},
            {"Arcoíris", "Rainbow"}, {"Velocidad", "Speed"},
            {"Haz clic en las casillas en el orden en que se deben encender.\n\nClic derecho: se enciende junto con la última.\nOtro clic: la quita.", "Click the squares in the order they should light up.\n\nRight-click: lights up together with the last one.\nClick again: removes it."},
            {"Limpiar", "Clear"}, {"Guardar", "Save"}, {"Ponle un nombre.", "Give it a name."}, {"Marca al menos una casilla.", "Mark at least one square."},
            {"Luces al tocar: ", "Lights on press: "}, {"no", "off"}, {"Sin iluminación", "No light effect"}, {"Crear iluminación…", "Create light effect…"},
            {"Cambiar «", "Edit “"}, {"Borrar «", "Delete “"}, {"¿Borrar la iluminación «", "Delete the light effect “"}, {"Mi iluminación", "My light effect"},
            {"El archivo no tiene suficiente sonido.", "The file doesn't have enough sound."}, {"No es un archivo MIDI que PadBox pueda leer.", "PadBox can't read this MIDI file."},
            {"Ese archivo MIDI no tiene notas.", "That MIDI file has no notes."},
            {"APRENDER", "LEARN"}, {"Aprender", "Learn"}, {"Salir de Aprender", "Exit Learn"}, {"Escuchar", "Listen"}, {"Empezar de nuevo", "Start over"},
            {"Pandereta", "Tambourine"}, {"Palmas", "Clap"}, {"Guacharaca", "Guacharaca"},
            {"¿Qué quieres aprender?", "What do you want to learn?"}, {"Escribir notas…", "Write notes…"}, {"Grabar tocando", "Record by playing"}, {"Cargar canción…", "Load song…"}, {"Borrar lección", "Delete lesson"},
            {"Nivel", "Level"}, {"Parte", "Section"}, {"Fácil", "Easy"}, {"Medio", "Medium"}, {"Completo", "Full"}, {"Toda", "All"}, {"Parte ", "Section "},
            {"Paso a paso", "Step by step"}, {"Con el tempo", "In time"}, {"▶ Escuchar", "▶ Listen"}, {"■ Terminar", "■ Stop"},
            {"Verde: toca ahora · Azul: sigue después · Rojo: ese no era.\nPad 1: salir · Pad 2: escuchar · Pad 3: empezar de nuevo.\nTambién puedes tocar con el mouse.", "Green: press now · Blue: comes next · Red: wrong pad.\nPad 1: exit · Pad 2: listen · Pad 3: start over.\nYou can also press pads with the mouse."},
            {"¡TOCA!", "PRESS!"}, {"TOCA × ", "PRESS × "}, {"TOCA JUNTOS", "TOGETHER"}, {"Después", "Next"},
            {"Toca el pad verde. Te espero.", "Press the green pad. I'll wait."}, {"Escucha y mira el orden.", "Listen and watch the order."}, {"Prepárate: ", "Get ready: "}, {"Toca cuando se ponga verde.", "Press when it turns green."},
            {"¡Perfecto!", "Perfect!"}, {"Bien, un poco antes", "Good, a little early"}, {"Bien, un poco tarde", "Good, a little late"}, {"Ese no era. Busca el verde.", "Not that one. Look for the green pad."}, {"Ahora no tocaba ese.", "Not that one right now."},
            {"¡Vuelta perfecta! Prueba «Con el tempo».", "Perfect round! Try “In time”."}, {"¡Completa! Errores: ", "Done! Mistakes: "}, {". Va otra vez.", ". Here we go again."},
            {"Resultado: ", "Score: "}, {" % a tiempo. Toca cualquier pad para repetir.", " % in time. Press any pad to repeat."}, {"Aciertos ", "Hits "}, {" · Errores ", " · Mistakes "}, {" · Paso ", " · Step "},
            {"Ritmo · ", "Beat · "}, {"Escala mayor", "Major scale"}, {"Escala menor", "Minor scale"}, {"Arpegios", "Arpeggios"}, {"Ejercicio · ", "Exercise · "}, {"Canción · ", "Song · "}, {"En la gruta del rey de la montaña", "In the Hall of the Mountain King"},
            {"Grabando con «", "Recording with “"}, {"»: toca tu ritmo o melodía. Pad 1 o «Terminar» para guardar.", "”: play your beat or melody. Pad 1 or “Stop” to save."},
            {"Toca al menos dos golpes para guardar la lección.", "Play at least two hits to save the lesson."}, {"Nombre de la lección", "Lesson name"}, {"Mi ritmo", "My beat"},
            {"Golpes: ", "Hits: "}, {"¿Borrar la lección «", "Delete the lesson “"}, {"Mi melodía", "My melody"},
            {"Este controlador tiene pocos pads para esta lección: se quitaron ", "This controller has too few pads for this lesson: "}, {" sonidos.", " sounds were left out."},
            {"No se pudieron guardar las lecciones: ", "Could not save the lessons: "},
            {"Escribir notas", "Write notes"}, {"Instrumento", "Instrument"}, {"Notas", "Notes"},
            {"Piano eléctrico", "Electric piano"}, {"Órgano", "Organ"}, {"Guitarra", "Guitar"}, {"Sintetizador", "Synth"},
            {"Do Re Mi Fa Sol La Si (o C D E…), con # o b y octava: Sol#3.\nLarga: Mi4*2 · Corta: Mi4*0.5 · Juntas: Do4+Mi4 · Silencio: _", "C D E F G A B (or Do Re Mi…), with # or b and an octave: G#3.\nLong: E4*2 · Short: E4*0.5 · Together: C4+E4 · Rest: _"},
            {"No entiendo «", "I don't understand “"}, {" pasos · ", " steps · "}, {" notas distintas", " different notes"}, {"Usa máximo ", "Use at most "}, {" notas distintas (ahora hay ", " different notes (now there are "}, {"Escribe al menos dos notas.", "Write at least two notes."},
            {"Crear lección", "Create lesson"},
            {"Canciones y MIDI|*.mp3;*.wav;*.wma;*.m4a;*.aac;*.mid;*.midi|Todos los archivos|*.*", "Songs and MIDI|*.mp3;*.wav;*.wma;*.m4a;*.aac;*.mid;*.midi|All files|*.*"},
            {"Dividir canción", "Split song"}, {"Leyendo la canción…", "Reading the song…"}, {"No se pudo leer la canción: ", "Could not read the song: "}, {"No se pudo crear la lección: ", "Could not create the lesson: "},
            {"Arrastra en la onda de arriba para elegir el tramo. Abajo puedes mover los cortes.", "Drag on the top wave to choose the section. Below you can move the cuts."},
            {"Duración (segundos)", "Length (seconds)"}, {"Pedazos (uno por pad)", "Pieces (one per pad)"}, {"Cómo cortar", "How to cut"}, {"En los golpes (automático)", "On the hits (automatic)"}, {"En partes iguales", "In equal parts"},
            {"Pedazo ", "Piece "}, {"Usa canciones que tengas derecho a usar.", "Use songs you have the right to use."},
            {"Archivo MIDI", "MIDI file"}, {"Instrumento que quieres tocar", "Instrument you want to play"}, {" notas", " notes"}, {"Pista ", "Track "},
            {"Se simplificó: quedaron las 13 notas más usadas.", "Simplified: the 13 most used notes were kept."},
        };
    }

    enum PadCue { None, Unused, Idle, Control, After, Ok, Now, Bad }   // de After en adelante, con borde grueso

    // Colores del tutorial: los mismos en la pantalla y en el aparato
    static class LearnTheme
    {
        public static readonly Color Main = Color.FromArgb(10, 132, 255), Green = Color.FromArgb(40, 220, 100), Blue = Color.FromArgb(10, 132, 255), Red = Color.FromArgb(255, 59, 48);

        public static Color Fill(PadCue c, Color accent)
        {
            switch (c)
            {
                case PadCue.Now: return Green;
                case PadCue.After: return Theme.Blend(Theme.Pad, Blue, .42);
                case PadCue.Ok: return Theme.Blend(Green, Color.White, .75);
                case PadCue.Bad: return Theme.Blend(Theme.Pad, Red, .9);
                case PadCue.Idle: return Theme.Blend(Theme.Pad, Color.White, .07);
                case PadCue.Control: return Theme.Blend(Theme.Pad, accent, .14);
            }
            return Theme.Blend(Theme.Bg, Theme.Pad, .4);
        }
        public static Color Border(PadCue c, Color accent)
        {
            switch (c)
            {
                case PadCue.Now: case PadCue.Ok: return Color.White;
                case PadCue.After: return Blue;
                case PadCue.Bad: return Red;
                case PadCue.Idle: return Theme.Line;
                case PadCue.Control: return Theme.Blend(Theme.Line, accent, .3);
            }
            return Theme.Blend(Theme.Bg, Theme.Line, .5);
        }
        // Color del pad en el aparato
        public static Color Device(PadCue c)
        {
            switch (c)
            {
                case PadCue.Now: return Color.FromArgb(0, 255, 40);
                case PadCue.After: return Color.FromArgb(0, 20, 90);
                case PadCue.Ok: return Color.White;
                case PadCue.Bad: return Color.FromArgb(255, 0, 0);
                case PadCue.Control: return Color.FromArgb(24, 16, 0);
            }
            return Color.Black;
        }
        public static void DrawText(Graphics g, PadButton b, int pad, int subH, int top)
        {
            if (b.Cue == PadCue.Unused) return;
            bool light = b.Cue == PadCue.Now || b.Cue == PadCue.Ok;
            var strong = light ? Color.FromArgb(6, 40, 18) : b.Cue == PadCue.Idle ? Theme.Blend(Theme.Text, Theme.Bg, .25) : Theme.Text;
            var weak = light ? strong : b.Cue == PadCue.Bad ? Color.White : Theme.Muted;
            int number = b.Number;
            TextRenderer.DrawText(g, number.ToString(), Theme.Small, new Point(pad, pad - 4), weak);
            TextRenderer.DrawText(g, b.Title, Theme.Bold, new Rectangle(pad, pad + top, b.Width - 2 * pad, b.Height - 2 * pad - subH - top), strong,
                TextFormatFlags.Bottom | TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, b.Sub, light ? Theme.Bold : Theme.Small, new Rectangle(pad, b.Height - pad - subH, b.Width - 2 * pad, subH), weak,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        }
    }

    // ---------- lecciones ----------
    class LessonStep { public double Beat; public int[] Snd; }   // Snd: sonidos de la lección que van juntos

    public class Lesson
    {
        public string Name { get; set; }
        public double Bpm { get; set; }                 // 60 = los tiempos están en segundos (grabaciones y audio)
        public double Beats { get; set; }               // largo total, en tiempos
        public List<PadAction> Sounds { get; set; }
        public string Steps { get; set; }               // "tiempo:sonido+sonido;…"
        public int Program { get; set; }
        public int Program2 { get; set; }
        public int DrumKit { get; set; }
        public int SyncBpm { get; set; }
        public int SyncBars { get; set; }
        public bool Fixed { get; set; }                 // grabada: cada sonido se queda en el pad donde se tocó
        public string Text { get; set; }                // notas tal como se escribieron (para volver a editarlas)
        public string Folder { get; set; }              // carpeta con los pedazos de la canción
        public Lesson() { Name = ""; Bpm = 60; Sounds = new List<PadAction>(); Steps = ""; }

        internal void SetSteps(IEnumerable<LessonStep> steps)
        {
            Steps = string.Join(";", steps.Select(s => Math.Round(s.Beat, 4).ToString(CultureInfo.InvariantCulture) + ":" + string.Join("+", s.Snd)));
        }
        internal List<LessonStep> GetSteps()
        {
            var l = new List<LessonStep>();
            foreach (var part in (Steps ?? "").Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                int c = part.IndexOf(':'); double t;
                if (c < 0 || !double.TryParse(part.Substring(0, c), NumberStyles.Float, CultureInfo.InvariantCulture, out t)) continue;
                var snd = new List<int>();
                foreach (var x in part.Substring(c + 1).Split('+')) { int k; if (int.TryParse(x, out k) && k >= 0 && k < Sounds.Count) snd.Add(k); }
                if (snd.Count > 0) l.Add(new LessonStep { Beat = t, Snd = snd.Distinct().ToArray() });
            }
            return l;
        }
    }

    static class Lessons
    {
        public const int MaxSounds = PadLayout.Actions;
        static string FilePath { get { return Path.Combine(AppPaths.Data, "padbox-lecciones.json"); } }

        public static List<Lesson> Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var l = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Deserialize<List<Lesson>>(File.ReadAllText(FilePath, Encoding.UTF8));
                    if (l != null) return l.Where(x => x != null && x.Sounds != null && x.Bpm > 0).ToList();
                }
            }
            catch (Exception) { try { File.Copy(FilePath, FilePath + ".dañado", true); } catch (Exception) { } }
            return new List<Lesson>();
        }
        public static void Save(List<Lesson> l) { File.WriteAllText(FilePath, new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(l), Encoding.UTF8); }

        static readonly Dictionary<int, string> Drums = new Dictionary<int, string> {
            {35, "Bombo"}, {36, "Bombo"}, {37, "Aro"}, {38, "Redoblante"}, {39, "Palmas"}, {40, "Redoblante"}, {41, "Tom piso"}, {42, "Hat cerrado"}, {43, "Tom piso"}, {44, "Hat pedal"},
            {45, "Tom bajo"}, {46, "Hat abierto"}, {47, "Tom medio"}, {48, "Tom medio"}, {49, "Crash"}, {50, "Tom alto"}, {51, "Ride"}, {54, "Pandereta"}, {56, "Cencerro"}, {57, "Crash"},
            {60, "Bongó alto"}, {61, "Bongó bajo"}, {62, "Conga muda"}, {63, "Conga abierta"}, {64, "Conga baja"}, {65, "Timbal alto"}, {66, "Timbal bajo"}, {69, "Guacharaca"}, {70, "Maracas"},
            {73, "Güiro corto"}, {74, "Güiro largo"}, {75, "Claves"} };
        public static PadAction Sound(int note, bool drum)
        {
            string n;
            return new PadAction { Name = drum ? (Drums.TryGetValue(note, out n) ? L.T(n) : L.T("Nota ") + note) : Mus.SolfaName(note), Type = "note", Num = note, Ch = drum ? 10 : 1 };
        }

        // Tempo y juego de batería de cada ritmo, como en los presets
        static readonly Dictionary<string, int[]> RhythmInfo = new Dictionary<string, int[]> {
            {"cumbia", new[] {92, 1}}, {"villera", new[] {96, 1}}, {"cuarteto", new[] {112, 1}}, {"vallenato", new[] {115, 1}}, {"rebajada", new[] {70, 9}}, {"rock", new[] {100, 17}}, {"balada", new[] {72, 1}},
            {"blues", new[] {90, 33}}, {"bossa", new[] {120, 41}}, {"dembow", new[] {95, 26}}, {"house", new[] {124, 26}}, {"techno", new[] {130, 26}}, {"dubstep", new[] {140, 25}} };

        // Un ritmo de PadBox como lección. Nivel 0: los 2 sonidos principales; 1: cuatro; 2: todos.
        public static Lesson Rhythm(string key, int level, int capacity)
        {
            var pat = Looper.Patterns[key];
            // Primero el bombo; después, los sonidos que más se oyen
            var voices = pat.GroupBy(e => e[1]).OrderBy(g => g.Key == 36 ? 0 : 1).ThenByDescending(g => g.Max(e => e[2])).ThenBy(g => g.Count()).Select(g => g.Key).ToList();
            voices = voices.Take(Math.Min(capacity, level == 0 ? 2 : level == 1 ? 4 : MaxSounds)).ToList();
            var info = RhythmInfo[key];
            var l = new Lesson { Name = Looper.DisplayName(key), Bpm = info[0], DrumKit = info[1], Beats = 4, Sounds = voices.Select(v => Sound(v, true)).ToList() };
            l.SetSteps(pat.Where(e => voices.Contains(e[1])).GroupBy(e => e[0]).OrderBy(g => g.Key).Select(g => new LessonStep { Beat = g.Key / 4.0, Snd = g.Select(e => voices.IndexOf(e[1])).OrderBy(x => x).ToArray() }));
            return l;
        }

        // Notas escritas: "Do4 Mi4*2 Do4+Mi4 _". Si algo no se entiende, bad = ese texto.
        public static Lesson FromText(string text, out string bad)
        {
            bad = null;
            double t = 0;
            var steps = new List<KeyValuePair<double, List<int>>>();
            foreach (var tok in (text ?? "").Split(new[] { ' ', ',', ';', '|', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var f = tok.Split('*');
                double len = 1;
                if (f.Length > 2 || (f.Length == 2 && (!double.TryParse(f[1], NumberStyles.Float, CultureInfo.InvariantCulture, out len) || !(len > 0 && len <= 16)))) { bad = tok; return null; }
                if (f[0] != "_")
                {
                    var notes = new List<int>();
                    foreach (var n in f[0].Split('+'))
                    {
                        var one = Mus.ParseSeq(n);
                        if (one == null || one.Count != 1) { bad = tok; return null; }
                        notes.Add(one[0]);
                    }
                    steps.Add(new KeyValuePair<double, List<int>>(t, notes));
                }
                t += len;
            }
            return Build(steps, t, false);
        }
        // Lección a partir de notas sueltas: un sonido por nota distinta, de grave a agudo
        static Lesson Build(List<KeyValuePair<double, List<int>>> steps, double beats, bool drums)
        {
            var notes = steps.SelectMany(s => s.Value).Distinct().OrderBy(n => n).ToList();
            var l = new Lesson { Beats = beats, Text = "", Sounds = notes.Select(n => Sound(n, drums)).ToList() };
            l.SetSteps(steps.Select(s => new LessonStep { Beat = s.Key, Snd = s.Value.Select(n => notes.IndexOf(n)).Distinct().OrderBy(x => x).ToArray() }));
            return l;
        }

        // Un instrumento de un archivo MIDI. Se simplifica para que quepa en los pads: máximo dos notas a la vez y las 13 más usadas.
        public static Lesson FromMidi(MidiSong song, MidiSong.Part part, out bool simplified)
        {
            var groups = new List<KeyValuePair<double, List<int>>>();
            foreach (var n in part.Notes.OrderBy(x => x[0]))
            {
                if (groups.Count == 0 || n[0] - groups[groups.Count - 1].Key > 0.07) groups.Add(new KeyValuePair<double, List<int>>(n[0], new List<int>()));
                groups[groups.Count - 1].Value.Add((int)n[1]);
            }
            var keep = new HashSet<int>(groups.SelectMany(g => g.Value).GroupBy(n => n).OrderByDescending(g => g.Count()).Take(MaxSounds).Select(g => g.Key));
            simplified = groups.SelectMany(g => g.Value).Any(n => !keep.Contains(n));
            double start = Math.Floor(groups[0].Key / 4) * 4;   // desde el compás donde empieza
            var steps = groups.Select(g => new KeyValuePair<double, List<int>>(g.Key - start, g.Value.Where(keep.Contains).Distinct().OrderByDescending(n => n).Take(2).ToList())).Where(g => g.Value.Count > 0).ToList();
            var l = Build(steps, Math.Ceiling((steps[steps.Count - 1].Key + 0.5) / 4) * 4, part.Drums);
            l.Bpm = Math.Max(30, Math.Min(260, song.Bpm));
            l.Program = part.Drums ? 0 : part.Program;
            return l;
        }

        // Pads para n sonidos: desde la fila de abajo hacia arriba (como en los MPC) o, en orden de lectura, para los pedazos de canción
        public static int[] Layout(int n, int padCount, bool reading)
        {
            var order = new List<int>();
            if (reading)
            {
                int rows = (n + 3) / 4, first = Math.Max(PadLayout.FixedPads, padCount - rows * 4);
                if (n > padCount - first) first = PadLayout.FixedPads;
                for (int i = first; i < padCount; i++) order.Add(i);
            }
            else
                for (int r = padCount / 4 - 1; r >= 0; r--) for (int c = 0; c < 4; c++) if (r * 4 + c >= PadLayout.FixedPads) order.Add(r * 4 + c);
            return order.Take(n).ToArray();
        }
    }

    // ---------- la tira con lo que viene ----------
    class LearnStrip : Control
    {
        List<int[]> next = new List<int[]>();   // pads (desde 1) de cada paso que viene
        bool playing;
        public LearnStrip() { SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true); }
        public void Set(List<int[]> l, bool demo) { next = l; playing = demo; Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.Panel);
            float big = Height - 2, small = big * .66f, gap = big * .1f, x = 0;
            for (int i = 0; i < next.Count && x < Width; i++)
            {
                float s = i == 0 ? big : small;
                var r = new RectangleF(x, (Height - 1 - s) / 2, s, s);
                if (r.Right > Width) break;
                var c = i == 0 ? (playing ? Color.White : LearnTheme.Green) : i == 1 ? LearnTheme.Fill(PadCue.After, Color.Empty) : Theme.Field;
                using (var p = Theme.Round(r, s * .18f))
                using (var b = new SolidBrush(c)) g.FillPath(b, p);
                TextRenderer.DrawText(g, string.Join("+", next[i]), i == 0 && next[i].Length < 3 ? Theme.Title : next[i].Length > 1 ? Theme.Small : Theme.Bold, Rectangle.Round(r), i == 0 ? Color.FromArgb(6, 40, 18) : Theme.Text,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                x += s + gap;
            }
        }
    }

    // ---------- ventana para escribir notas ----------
    class NotesForm : Form
    {
        static readonly string[] InstrumentNames = { "Piano", "Piano eléctrico", "Órgano", "Acordeón", "Guitarra", "Saxofón", "Sintetizador", "Marimba" };
        static readonly int[] InstrumentPrograms = { 1, 5, 17, 22, 26, 66, 82, 13 };
        readonly TextBox txtName, txtNotes;
        readonly ComboBox cboIns;
        readonly NumericUpDown numBpm;
        readonly Label lblMsg;
        readonly Button ok;
        public Lesson Result;

        public NotesForm(Lesson old)
        {
            Ui.Dialog(this, L.T("Escribir notas"), 560, 400);
            Ui.Caption(this, L.T("Nombre"), 20, 16);
            txtName = Ui.Text(this, 20, 36, 230, old != null ? old.Name : L.T("Mi melodía"));
            Ui.Caption(this, L.T("Instrumento"), 266, 16);
            cboIns = Ui.Combo(this, 266, 35, 170);
            cboIns.Items.AddRange(InstrumentNames.Select(L.T).ToArray());
            cboIns.SelectedIndex = old != null ? Math.Max(0, Array.IndexOf(InstrumentPrograms, old.Program)) : 0;
            Ui.Caption(this, "BPM", 452, 16);
            numBpm = Ui.Num(this, 452, 36, 88, 40, 220, old != null ? (int)old.Bpm : 100);
            Ui.Caption(this, L.T("Notas"), 20, 78);
            txtNotes = Ui.Text(this, 20, 98, 520, "");
            txtNotes.Multiline = true; txtNotes.Height = 130; txtNotes.ScrollBars = ScrollBars.Vertical; txtNotes.Font = new Font("Segoe UI", 12f);
            txtNotes.Text = old != null ? old.Text : L.En ? "C4 D4 E4 C4 | E4 F4 G4*2" : "Do4 Re4 Mi4 Do4 | Mi4 Fa4 Sol4*2";
            txtNotes.TextChanged += (s, e) => Check();
            var help = new Label { Left = 20, Top = 238, Width = 520, Height = 48, ForeColor = Theme.Muted, Font = Theme.Small,
                Text = L.T("Do Re Mi Fa Sol La Si (o C D E…), con # o b y octava: Sol#3.\nLarga: Mi4*2 · Corta: Mi4*0.5 · Juntas: Do4+Mi4 · Silencio: _") };
            lblMsg = new Label { Left = 20, Top = 294, Width = 520, Height = 24, Font = Theme.Bold };
            ok = Ui.Button(L.T("Crear lección"), 400, 344, 140, Theme.Music); ok.Click += (s, e) => Accept();
            var cancel = Ui.Button(L.T("Cancelar"), 286, 344, 106, Theme.Field); cancel.DialogResult = DialogResult.Cancel;
            Controls.AddRange(new Control[] { help, lblMsg, ok, cancel });
            CancelButton = cancel;
            Check();
            Ui.Done(this);
        }
        Lesson Check()
        {
            string bad;
            var l = Lessons.FromText(txtNotes.Text, out bad);
            int steps = l != null ? l.GetSteps().Count : 0;
            string err = l == null ? L.T("No entiendo «") + bad + L.T("».") : steps < 2 ? L.T("Escribe al menos dos notas.")
                : l.Sounds.Count > Lessons.MaxSounds ? L.T("Usa máximo ") + Lessons.MaxSounds + L.T(" notas distintas (ahora hay ") + l.Sounds.Count + ")." : null;
            lblMsg.Text = err ?? steps + L.T(" pasos · ") + l.Sounds.Count + L.T(" notas distintas");
            lblMsg.ForeColor = err != null ? Theme.Warn : Theme.Ok;
            ok.Enabled = err == null;
            return err == null ? l : null;
        }
        void Accept()
        {
            var l = Check();
            if (l == null) return;
            l.Name = txtName.Text.Trim().Length > 0 ? txtName.Text.Trim() : L.T("Mi melodía");
            l.Bpm = (double)numBpm.Value;
            l.Program = InstrumentPrograms[Math.Max(0, cboIns.SelectedIndex)];
            l.Text = txtNotes.Text;
            Result = l;
            DialogResult = DialogResult.OK;
        }
    }

    // ---------- ventana para dividir una canción ----------
    // Arriba, la canción completa con el tramo elegido; abajo, ese tramo con los cortes, que se pueden mover.
    class WaveView : Control
    {
        public Song Song;
        public double Start, Length = 4;
        public List<double> Cuts = new List<double>();
        public event Action<double> StartPicked;   // arrastrando arriba
        public event Action StartDone, CutMoved;
        int drag = -1;                             // -1 nada, 0 arriba, n = corte n
        public WaveView() { SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true); }
        int TopH { get { return Height * 34 / 100; } }
        int ZoomY { get { return Height * 40 / 100; } }
        float XOf(double t) { return (float)((t - Start) / Length * Width); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (Song == null) return;
            if (e.Y < TopH) { drag = 0; OnMouseMove(e); return; }
            for (int i = 1; i < Cuts.Count - 1; i++) if (Math.Abs(XOf(Cuts[i]) - e.X) < 9) { drag = i; return; }
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (Song == null) return;
            if (drag == 0) { if (StartPicked != null) StartPicked(e.X / (double)Width * Song.Seconds - Length / 2); }
            else if (drag > 0)
            {
                Cuts[drag] = Math.Max(Cuts[drag - 1] + .05, Math.Min(Cuts[drag + 1] - .05, Start + e.X / (double)Width * Length));
                Invalidate();
            }
            else Cursor = e.Y < TopH ? Cursors.Hand : Enumerable.Range(1, Math.Max(0, Cuts.Count - 2)).Any(i => Math.Abs(XOf(Cuts[i]) - e.X) < 9) ? Cursors.SizeWE : Cursors.Default;
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            int d = drag; drag = -1;
            if (d == 0 && StartDone != null) StartDone();
            if (d > 0 && CutMoved != null) CutMoved();
        }
        void Wave(Graphics g, Rectangle r, double from, double len, Func<double, Color> color)
        {
            using (var p = new Pen(Color.White))
                for (int x = 0; x < r.Width; x++)
                {
                    int a = (int)((from + len * x / r.Width) * 100), b = Math.Max(a + 1, (int)((from + len * (x + 1) / r.Width) * 100));
                    float m = 0;
                    for (int i = Math.Max(0, a); i < b && i < Song.Peak.Length; i++) m = Math.Max(m, Song.Peak[i]);
                    p.Color = color(from + len * x / r.Width);
                    float h = Math.Max(1, m * r.Height * .92f), mid = r.Top + r.Height / 2f;
                    g.DrawLine(p, r.Left + x, mid - h / 2, r.Left + x, mid + h / 2);
                }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Theme.Bg);
            var top = new Rectangle(0, 0, Width, TopH); var zoom = new Rectangle(0, ZoomY, Width, Height - ZoomY);
            using (var b = new SolidBrush(Theme.Panel)) { g.FillRectangle(b, top); g.FillRectangle(b, zoom); }
            if (Song == null) { TextRenderer.DrawText(g, L.T("Leyendo la canción…"), Theme.Bold, ClientRectangle, Theme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter); return; }
            float x0 = (float)(Start / Song.Seconds * Width), x1 = (float)((Start + Length) / Song.Seconds * Width);
            using (var b = new SolidBrush(Theme.Blend(Theme.Panel, LearnTheme.Blue, .5))) g.FillRectangle(b, x0, 0, Math.Max(3, x1 - x0), top.Height);
            Wave(g, top, 0, Song.Seconds, t => t >= Start && t <= Start + Length ? Color.White : Theme.Muted);
            var c1 = LearnTheme.Blue; var c2 = LearnTheme.Green;
            Wave(g, zoom, Start, Length, t => { int k = Cuts.FindLastIndex(c => c <= t + .0001); return k % 2 == 0 ? c1 : c2; });
            using (var p = new Pen(Color.White, 2 * DeviceDpi / 96f))
                for (int i = 0; i < Cuts.Count - 1; i++)
                {
                    float x = XOf(Cuts[i]);
                    if (i > 0) g.DrawLine(p, x, zoom.Top, x, zoom.Bottom);
                    TextRenderer.DrawText(g, (i + 1).ToString(), Theme.Small, new Point((int)x + 3, zoom.Top + 2), Theme.Text);
                }
        }
    }

    class SongForm : Form
    {
        readonly WaveView wave;
        readonly TextBox txtName;
        readonly NumericUpDown numLen, numParts;
        readonly ComboBox cboHow;
        readonly Button ok, bPlay;
        readonly Label lblMsg;
        readonly Mixer mixer;
        const int PreviewPad = 99;
        public Lesson Result;

        public SongForm(string path, int maxParts, Mixer mixer)
        {
            this.mixer = mixer;
            Ui.Dialog(this, L.T("Dividir canción"), 760, 470);
            wave = new WaveView { Left = 20, Top = 44, Width = 720, Height = 240 };
            var help = new Label { Left = 20, Top = 16, Width = 720, Height = 22, ForeColor = Theme.Muted, Font = Theme.Small, Text = L.T("Arrastra en la onda de arriba para elegir el tramo. Abajo puedes mover los cortes.") };
            Ui.Caption(this, L.T("Nombre"), 20, 300);
            txtName = Ui.Text(this, 20, 320, 220, Sounds.NameFor(path));
            Ui.Caption(this, L.T("Duración (segundos)"), 256, 300);
            numLen = Ui.Num(this, 256, 320, 110, 1, 30, 4);
            Ui.Caption(this, L.T("Pedazos (uno por pad)"), 392, 300);
            numParts = Ui.Num(this, 392, 320, 110, 2, maxParts, Math.Min(8, maxParts));
            Ui.Caption(this, L.T("Cómo cortar"), 528, 300);
            cboHow = Ui.Combo(this, 528, 319, 212);
            cboHow.Items.AddRange(new object[] { L.T("En los golpes (automático)"), L.T("En partes iguales") });
            cboHow.SelectedIndex = 0;
            lblMsg = new Label { Left = 20, Top = 366, Width = 720, Height = 40, ForeColor = Theme.Muted, Font = Theme.Small, Text = L.T("Usa canciones que tengas derecho a usar.") };
            bPlay = Ui.Button(L.T("▶ Escuchar"), 20, 414, 120, Theme.Field); bPlay.Click += (s, e) => Preview();
            ok = Ui.Button(L.T("Crear lección"), 600, 414, 140, Theme.Music); ok.Click += (s, e) => Accept();
            var cancel = Ui.Button(L.T("Cancelar"), 486, 414, 106, Theme.Field); cancel.DialogResult = DialogResult.Cancel;
            Controls.AddRange(new Control[] { wave, help, lblMsg, bPlay, ok, cancel });
            CancelButton = cancel;
            ok.Enabled = bPlay.Enabled = false;
            wave.StartPicked += t => { wave.Start = Clamp(t); Resplit(); };
            wave.StartDone += () => { if (cboHow.SelectedIndex == 0) { wave.Start = Clamp(wave.Song.Snap(wave.Start)); Resplit(); } Preview(); };
            wave.CutMoved += Preview;
            numLen.ValueChanged += (s, e) => { if (wave.Song == null) return; wave.Length = Math.Min((double)numLen.Value, wave.Song.Seconds); wave.Start = Clamp(wave.Start); Resplit(); };
            numParts.ValueChanged += (s, e) => Resplit();
            cboHow.SelectedIndexChanged += (s, e) => Resplit();
            Ui.Done(this);
            Shown += (s, e) => Read(path);
        }
        double Clamp(double t) { return Math.Max(0, Math.Min(wave.Song.Seconds - wave.Length, t)); }

        void Read(string path)
        {
            var th = new System.Threading.Thread(() =>
            {
                Song song = null; string err = null;
                try { song = Song.Load(path); }
                catch (Exception ex) { err = ex.Message; }
                try { BeginInvoke(new Action(() => Ready(song, err))); }
                catch (InvalidOperationException) { }   // cerraron la ventana antes de terminar
            }) { IsBackground = true };
            th.SetApartmentState(System.Threading.ApartmentState.MTA);
            th.Start();
        }
        void Ready(Song song, string err)
        {
            if (song == null) { lblMsg.Text = L.T("No se pudo leer la canción: ") + err; lblMsg.ForeColor = Theme.Err; return; }
            wave.Song = song;
            wave.Length = Math.Min((double)numLen.Value, song.Seconds);
            // Empieza en el primer golpe claro
            float loud = song.Peak.Max() * .25f;
            int first = Enumerable.Range(0, song.Onset.Length - 5).Where(i => song.Onset[i] > 0.6f && song.Peak.Skip(i).Take(5).Max() > loud).DefaultIfEmpty(0).First();
            wave.Start = Clamp(first > 0 ? first / 100.0 : 0);
            ok.Enabled = bPlay.Enabled = true;
            Resplit();
        }
        void Resplit()
        {
            if (wave.Song == null) return;
            wave.Cuts = wave.Song.Split(wave.Start, wave.Length, (int)numParts.Value, cboHow.SelectedIndex == 0);
            wave.Invalidate();
        }
        void Preview() { mixer.Play(PreviewPad, wave.Song.ClipOf(wave.Start, wave.Start + wave.Length), .9f, false, 0); }
        protected override void OnFormClosed(FormClosedEventArgs e) { mixer.Stop(PreviewPad); base.OnFormClosed(e); }

        void Accept()
        {
            var name = txtName.Text.Trim().Length > 0 ? txtName.Text.Trim() : "Canción";
            try
            {
                var safe = new string(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c).ToArray()).Trim(' ', '.');
                string root = Path.Combine(AppPaths.Data, "Sonidos", "Lecciones"), folder = safe.Length > 0 ? safe : "Cancion";
                for (int k = 2; Directory.Exists(Path.Combine(root, folder)); k++) folder = safe + " " + k;
                Directory.CreateDirectory(Path.Combine(root, folder));
                var l = new Lesson { Name = name, Bpm = 60, Beats = wave.Length, Folder = folder };
                var steps = new List<LessonStep>();
                for (int i = 0; i + 1 < wave.Cuts.Count; i++)
                {
                    var file = (i + 1).ToString("00") + ".wav";
                    wave.Song.SavePiece(Path.Combine(root, folder, file), wave.Cuts[i], wave.Cuts[i + 1]);
                    l.Sounds.Add(new PadAction { Name = L.T("Pedazo ") + (i + 1), Type = "sound", Value = "Sonidos\\Lecciones\\" + folder + "\\" + file, Vel = 120 });
                    steps.Add(new LessonStep { Beat = wave.Cuts[i] - wave.Start, Snd = new[] { i } });
                }
                l.SetSteps(steps);
                Result = l;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { lblMsg.Text = L.T("No se pudo crear la lección: ") + ex.Message; lblMsg.ForeColor = Theme.Err; }
        }
    }

    // ---------- la ventana principal: modo Aprender ----------
    public partial class MainForm
    {
        enum Practice { Step, Tempo, Demo }
        class Hit { public double T; public int Pad, Step; public bool Done, Missed; }
        class PadStep { public double Beat; public int[] Pads; }

        bool learnOn, learnRec, learnWasOffice, learnIdle;
        Lesson lesson;
        List<Lesson> myLessons;
        readonly PadAction[] learnKit = new PadAction[16];
        readonly PadCue[] cues = new PadCue[16];
        List<PadStep> allSteps = new List<PadStep>(), steps = new List<PadStep>();
        double stepsLength;                       // largo de lo que se practica, en tiempos
        int learnPads;                            // cuántos pads tenía el aparato al preparar la lección
        Practice practice = Practice.Step, wanted = Practice.Step;
        int pos, hits, errors;
        readonly HashSet<int> done = new HashSet<int>();
        List<Hit> line = new List<Hit>();         // golpes con su momento (modos con tempo)
        readonly Stopwatch wall = Stopwatch.StartNew();
        double lineStart; int counted;
        double countGap;
        readonly double[] okUntil = new double[16], badUntil = new double[16], offAt = new double[16];
        readonly List<KeyValuePair<double, int>> recorded = new List<KeyValuePair<double, int>>();
        readonly Timer learnTimer = new Timer { Interval = 15 };
        const double Window = 160, Tight = 65;    // ms de margen para que un golpe cuente y para que sea «perfecto»
        static readonly double[] Speeds = { .5, .7, .85, 1 };

        Panel editorPanel, learnPanel;
        Button btnLearn, btnStep, btnTempo, btnDemo, btnRecLesson, btnDelLesson;
        ComboBox cboLesson, cboPart, cboSpeed;
        Label lblPart, lblScore, lblCoach;
        LearnStrip strip;
        static readonly string[] Exercises = { "Escala mayor", "Escala menor", "Arpegios" };
        static readonly string[] ExerciseNotes = {
            "Do3 Re3 Mi3 Fa3 Sol3 La3 Si3 Do4 Do4 Si3 La3 Sol3 Fa3 Mi3 Re3 Do3",
            "La2 Si2 Do3 Re3 Mi3 Fa3 Sol3 La3 La3 Sol3 Fa3 Mi3 Re3 Do3 Si2 La2",
            "Do3 Mi3 Sol3 Do4 Sol3 Mi3 Do3 _ La2 Do3 Mi3 La3 Mi3 Do3 La2 _" };

        // Canciones de dominio público, con arreglo propio para 13 pads
        class Tune { public string Name, Notes; public int Bpm, Program; }
        const string CaveA = "Si2*.5 Do#3*.5 Re3*.5 Mi3*.5 Fa#3*.5 Re3*.5 Fa#3 | Fa3*.5 Do#3*.5 Fa3 Mi3*.5 Do3*.5 Mi3 | Si2*.5 Do#3*.5 Re3*.5 Mi3*.5 Fa#3*.5 Re3*.5 Fa#3*.5 Si3*.5 | La3*.5 Fa#3*.5 Re3*.5 Fa#3*.5 La3*2 ";
        const string CaveB = "Fa#3*.5 Sol#3*.5 La#3*.5 Si3*.5 Do#4*.5 La#3*.5 Do#4 | Re4*.5 La#3*.5 Re4 Do#4*.5 La#3*.5 Do#4 | Fa#3*.5 Sol#3*.5 La#3*.5 Si3*.5 Do#4*.5 La#3*.5 Do#4 | Re4*.5 La#3*.5 Re4 Do#4*2 ";
        static readonly Tune[] Tunes = {
            new Tune { Name = "En la gruta del rey de la montaña", Bpm = 126, Program = 46, Notes = CaveA + CaveA + CaveB + CaveB + CaveA + CaveA } };   // Edvard Grieg, 1875; cuerdas pellizcadas

        bool LessonKit { get { return learnOn && !learnRec && lesson != null; } }
        static readonly PadAction Empty = new PadAction();
        // Lo que hace un pad ahora mismo: lo de la lección o lo del preset
        PadAction ActionAt(int i) { return LessonKit ? learnKit[i] ?? Empty : Cur.Pads[i - PadLayout.FixedPads]; }

        void BuildLearn()
        {
            learnPanel = new Panel { Dock = DockStyle.Right, Width = 350 + 18, BackColor = Theme.Panel, AutoScroll = true, Visible = false };
            var p = learnPanel;
            p.Controls.Add(new Label { Left = 16, Top = 14, AutoSize = true, Font = Theme.Title, Text = L.T("Aprender"), ForeColor = LearnTheme.Main });
            Cap(p, L.T("¿Qué quieres aprender?"), 18, 50);
            cboLesson = MkCombo(312); cboLesson.Left = 18; cboLesson.Top = 70; cboLesson.Margin = Padding.Empty;
            cboLesson.SelectedIndexChanged += (s, e) => { if (!loading) LoadLesson(true); };
            p.Controls.Add(cboLesson);
            Func<string, int, int, int, EventHandler, Button> add = (text, x, y, w, click) =>
            {
                var b = MkButton(text, w); b.Left = x; b.Top = y; b.Margin = Padding.Empty; b.Click += click;
                p.Controls.Add(b);
                return b;
            };
            add(L.T("Escribir notas…"), 18, 106, 152, (s, e) => WriteNotes());
            btnRecLesson = add(L.T("Grabar tocando"), 178, 106, 152, (s, e) => { if (learnRec) StopLessonRec(); else StartLessonRec(); });
            add(L.T("Cargar canción…"), 18, 144, 152, (s, e) => PickSong());
            btnDelLesson = add(L.T("Borrar lección"), 178, 144, 152, (s, e) => DeleteLesson());
            lblPart = Cap(p, L.T("Nivel"), 18, 190);
            cboPart = MkCombo(152); cboPart.Left = 18; cboPart.Top = 210; cboPart.Margin = Padding.Empty;
            cboPart.SelectedIndexChanged += (s, e) => { if (!loading) LoadLesson(false); };
            Cap(p, L.T("Velocidad"), 178, 190);
            cboSpeed = MkCombo(152); cboSpeed.Left = 178; cboSpeed.Top = 210; cboSpeed.Margin = Padding.Empty;
            cboSpeed.Items.AddRange(Speeds.Select(v => (object)((int)Math.Round(v * 100) + " %")).ToArray());
            cboSpeed.SelectedIndex = 1;
            cboSpeed.SelectedIndexChanged += (s, e) => { if (learnOn && !learnRec && practice != Practice.Step) StartPractice(practice); };
            p.Controls.Add(cboPart); p.Controls.Add(cboSpeed);
            btnStep = add(L.T("Paso a paso"), 18, 250, 101, (s, e) => StartPractice(Practice.Step));
            btnTempo = add(L.T("Con el tempo"), 123, 250, 102, (s, e) => StartPractice(Practice.Tempo));
            btnDemo = add(L.T("▶ Escuchar"), 229, 250, 101, (s, e) => StartPractice(Practice.Demo));
            strip = new LearnStrip { Left = 18, Top = 300, Width = 312, Height = 68 };
            p.Controls.Add(strip);
            lblScore = new Label { Left = 16, Top = 380, Width = 316, Height = 20, ForeColor = Theme.Muted, Font = Theme.Small };
            lblCoach = new Label { Left = 15, Top = 402, Width = 318, Height = 68, Font = Theme.Bold };
            p.Controls.Add(lblScore); p.Controls.Add(lblCoach);
            p.Controls.Add(new Label { Left = 16, Top = 476, Width = 316, Height = 72, ForeColor = Theme.Muted, Font = Theme.Small,
                Text = L.T("Verde: toca ahora · Azul: sigue después · Rojo: ese no era.\nPad 1: salir · Pad 2: escuchar · Pad 3: empezar de nuevo.\nTambién puedes tocar con el mouse.") });
            learnTimer.Tick += (s, e) => LearnTick();
        }

        // ---------- entrar y salir ----------
        void EnterLearn()
        {
            if (learnOn) return;
            if (myLessons == null) myLessons = Lessons.Load();
            learnWasOffice = cfg.OfficeMode;
            if (cfg.OfficeMode) SetMode(false);
            ReleaseAll(); StopLoops(); FxStop();
            learnOn = true;
            StopRec();
            editorPanel.Visible = false; learnPanel.Visible = true;
            if (cboLesson.Items.Count == 0) FillLessons(0);
            LoadLesson(true);
            learnTimer.Start();
        }
        void ExitLearn()
        {
            if (!learnOn) return;
            LeaveLearn();
            if (learnWasOffice) { SetMode(true); return; }
            ApplyProgram(); RefreshAll(); PreloadSounds();
        }
        // Deja de practicar sin refrescar la ventana (lo hace quien llama)
        void LeaveLearn()
        {
            if (!learnOn) return;
            learnTimer.Stop();
            SilenceLearn();
            learnOn = learnRec = false;
            btnRecLesson.Text = L.T("Grabar tocando");
            Array.Clear(cues, 0, 16);
            learnPanel.Visible = false; editorPanel.Visible = true;
        }
        void SilenceLearn()
        {
            ReleaseAll(); StopLoops();
            samples.StopAll(); mixer.StopAll();
            Array.Clear(toggles, 0, 16); Array.Clear(offAt, 0, 16); Array.Clear(okUntil, 0, 16); Array.Clear(badUntil, 0, 16);
            foreach (var b in pads) b.On = false;
        }

        // ---------- lista de lecciones ----------
        int BuiltInCount { get { return Looper.Keys.Length + Exercises.Length + Tunes.Length; } }
        void FillLessons(int select)
        {
            loading = true;
            cboLesson.Items.Clear();
            foreach (var d in Looper.Display) cboLesson.Items.Add(L.T("Ritmo · ") + d);
            foreach (var x in Exercises) cboLesson.Items.Add(L.T("Ejercicio · ") + L.T(x));
            foreach (var t in Tunes) cboLesson.Items.Add(L.T("Canción · ") + L.T(t.Name));
            foreach (var l in myLessons) cboLesson.Items.Add("★ " + l.Name);
            cboLesson.SelectedIndex = Math.Max(0, Math.Min(cboLesson.Items.Count - 1, select));
            loading = false;
        }
        Lesson MyLesson { get { int k = cboLesson.SelectedIndex - BuiltInCount; return k >= 0 && k < myLessons.Count ? myLessons[k] : null; } }

        // fresh: se eligió otra lección (se llena la lista de niveles o partes); si no, solo cambió el nivel o la parte
        void LoadLesson(bool fresh)
        {
            if (learnRec) CancelLessonRec();
            SilenceLearn();
            int idx = Math.Max(0, cboLesson.SelectedIndex), capacity = PadCount - PadLayout.FixedPads;
            bool rhythm = idx < Looper.Keys.Length;
            int part = fresh ? 0 : Math.Max(0, cboPart.SelectedIndex);
            if (rhythm) lesson = Lessons.Rhythm(Looper.Keys[idx], part, capacity);
            else if (idx < BuiltInCount)
            {
                string bad;
                int k = idx - Looper.Keys.Length;
                var tune = k < Exercises.Length ? new Tune { Notes = ExerciseNotes[k], Bpm = 100, Program = 1 } : Tunes[k - Exercises.Length];
                lesson = Lessons.FromText(tune.Notes, out bad);
                lesson.Bpm = tune.Bpm; lesson.Program = tune.Program;
            }
            else lesson = MyLesson;

            // Reparto de los sonidos en los pads
            learnPads = PadCount;
            Array.Clear(learnKit, 0, 16);
            var at = lesson.Fixed ? Enumerable.Range(PadLayout.FixedPads, lesson.Sounds.Count).Where(i => i < PadCount).ToArray() : Lessons.Layout(lesson.Sounds.Count, PadCount, !string.IsNullOrEmpty(lesson.Folder));
            for (int k = 0; k < at.Length; k++) learnKit[at[k]] = lesson.Sounds[k];
            allSteps = lesson.GetSteps().Select(s => new PadStep { Beat = s.Beat, Pads = s.Snd.Where(k => k < at.Length).Select(k => at[k]).ToArray() }).Where(s => s.Pads.Length > 0).ToList();
            if (lesson.Fixed)   // de lo grabado, solo se muestran los pads que se usan
            {
                var used = new HashSet<int>(allSteps.SelectMany(s => s.Pads));
                for (int i = 0; i < 16; i++) if (!used.Contains(i)) learnKit[i] = null;
            }

            // Canciones largas: por partes de 16 tiempos
            const double Chunk = 16;
            var chunks = lesson.Beats > Chunk + 4 ? allSteps.GroupBy(s => (int)(s.Beat / Chunk)).OrderBy(g => g.Key).ToList() : null;
            if (fresh)
            {
                loading = true;
                cboPart.Items.Clear();
                lblPart.Text = rhythm ? L.T("Nivel") : L.T("Parte");
                if (rhythm) cboPart.Items.AddRange(new object[] { L.T("Fácil"), L.T("Medio"), L.T("Completo") });
                else
                {
                    if (chunks != null) for (int k = 0; k < chunks.Count; k++) cboPart.Items.Add(L.T("Parte ") + (k + 1) + L.T(" de ") + chunks.Count);
                    cboPart.Items.Add(L.T("Toda"));
                }
                cboPart.SelectedIndex = 0;
                cboPart.Enabled = cboPart.Items.Count > 1;
                loading = false;
            }
            if (!rhythm && chunks != null && part < chunks.Count)
            {
                double from = chunks[part].Key * Chunk;
                steps = chunks[part].Select(s => new PadStep { Beat = s.Beat - from, Pads = s.Pads }).ToList();
                stepsLength = Chunk;
            }
            else { steps = allSteps; stepsLength = Math.Max(lesson.Beats, steps.Count > 0 ? steps[steps.Count - 1].Beat + .25 : 1); }

            btnDelLesson.Visible = MyLesson != null;
            ApplyProgram();
            PreloadSounds();
            StartPractice(wanted);
            RefreshAll();
            int lost = lesson.Sounds.Count - at.Length;
            if (lost > 0) Status(L.T("Este controlador tiene pocos pads para esta lección: se quitaron ") + lost + L.T(" sonidos."));
        }

        // ---------- practicar ----------
        double Now { get { return wall.Elapsed.TotalMilliseconds; } }

        void StartPractice(Practice m)
        {
            if (learnRec) CancelLessonRec();
            if (lesson == null || steps.Count == 0) return;
            SilenceLearn();
            practice = m;
            if (m != Practice.Demo) wanted = m;
            pos = hits = errors = 0; counted = 0;
            done.Clear(); line.Clear();
            learnIdle = false;
            if (m != Practice.Step)
            {
                double beat = 60000 / lesson.Bpm / Speeds[Math.Max(0, cboSpeed.SelectedIndex)];
                countGap = Math.Max(350, Math.Min(700, beat));
                lineStart = Now + (m == Practice.Tempo ? 4 * countGap : 400);
                int reps = stepsLength <= 4 ? (m == Practice.Tempo ? 4 : 2) : 1;   // un ritmo de un compás se repite
                for (int r = 0; r < reps; r++)
                    for (int k = 0; k < steps.Count; k++)
                        foreach (int p in steps[k].Pads) line.Add(new Hit { T = lineStart + (r * stepsLength + steps[k].Beat) * beat, Pad = p, Step = r * steps.Count + k });
            }
            Coach(m == Practice.Step ? L.T("Toca el pad verde. Te espero.") : m == Practice.Demo ? L.T("Escucha y mira el orden.") : L.T("Toca cuando se ponga verde."), Theme.Text);
            StyleMode(btnStep, m == Practice.Step, LearnTheme.Main);
            StyleMode(btnTempo, m == Practice.Tempo, LearnTheme.Main);
            StyleMode(btnDemo, m == Practice.Demo, LearnTheme.Main);
            Array.Clear(cues, 0, 16);
            LearnTick();
            ShowProgress();
        }
        void Coach(string s, Color c) { lblCoach.Text = s; lblCoach.ForeColor = c; }

        // Golpe en un pad durante «Aprender»
        void LearnDown(int i, int vel)
        {
            if (learnRec)
            {
                if (i == 0) { BeginInvoke(new Action(StopLessonRec)); return; }
                if (i < PadLayout.FixedPads) return;
                recorded.Add(new KeyValuePair<double, int>(Now, i));
                lblScore.Text = L.T("Golpes: ") + recorded.Count;
                FxStart(i);
                Exec(i, ActionAt(i), vel);
                return;
            }
            if (i == 0) { ExitLearn(); return; }
            if (i == 1) { StartPractice(Practice.Demo); return; }
            if (i == 2 || learnIdle) { StartPractice(wanted); return; }
            if (practice == Practice.Demo) StartPractice(wanted);   // tocar corta la demostración
            double now = Now;
            if (learnKit[i] != null) Exec(i, learnKit[i], vel);
            if (practice == Practice.Step) StepHit(i, now); else TempoHit(i, now);
            LearnTick();
            ShowProgress();
        }
        void StepHit(int i, double now)
        {
            if (!steps[pos].Pads.Contains(i) || done.Contains(i))
            {
                errors++;
                badUntil[i] = now + 260;
                Coach(L.T("Ese no era. Busca el verde."), LearnTheme.Red);
                return;
            }
            hits++;
            done.Add(i);
            okUntil[i] = now + 110;   // destello: así se nota cuando el mismo pad va otra vez
            if (done.Count < steps[pos].Pads.Length) return;
            done.Clear();
            pos++;
            if (pos >= steps.Count)
            {
                Coach(errors == 0 ? L.T("¡Vuelta perfecta! Prueba «Con el tempo».") : L.T("¡Completa! Errores: ") + errors + L.T(". Va otra vez."), Theme.Ok);
                pos = hits = errors = 0;
            }
            else if (lblCoach.ForeColor == LearnTheme.Red) Coach(L.T("Toca el pad verde. Te espero."), Theme.Text);
        }
        void TempoHit(int i, double now)
        {
            var h = line.Where(x => x.Pad == i && !x.Done && !x.Missed && Math.Abs(x.T - now) <= Window).OrderBy(x => Math.Abs(x.T - now)).FirstOrDefault();
            if (h == null)
            {
                if (now < lineStart - Window) return;   // todavía va la cuenta
                errors++; badUntil[i] = now + 220;
                Coach(L.T("Ahora no tocaba ese."), LearnTheme.Red);
                return;
            }
            h.Done = true; hits++;
            okUntil[i] = now + 130;
            double d = now - h.T;
            Coach(Math.Abs(d) <= Tight ? L.T("¡Perfecto!") : d < 0 ? L.T("Bien, un poco antes") : L.T("Bien, un poco tarde"), Math.Abs(d) <= Tight ? Theme.Ok : Theme.Warn);
        }

        void LearnTick()
        {
            if (!LessonKit) return;
            double now = Now;
            for (int i = 0; i < 16; i++) if (offAt[i] > 0 && now >= offAt[i]) { offAt[i] = 0; Release(i); }
            if (practice != Practice.Step && !learnIdle) LineTick(now);
            var c = new PadCue[16];
            for (int i = 0; i < 16; i++) c[i] = i < PadLayout.FixedPads ? PadCue.Control : learnKit[i] != null ? PadCue.Idle : PadCue.Unused;
            if (practice == Practice.Step)
            {
                foreach (int p in steps[(pos + 1) % steps.Count].Pads) c[p] = PadCue.After;
                foreach (int p in steps[pos].Pads) if (!done.Contains(p)) c[p] = PadCue.Now;
            }
            else if (!learnIdle)
            {
                double beat = 60000 / lesson.Bpm / Speeds[Math.Max(0, cboSpeed.SelectedIndex)], ahead = Math.Max(500, Math.Min(1200, beat));
                int after = -1;   // solo se anuncia un paso: el primero que todavía no toca
                foreach (var h in line)
                {
                    if (h.Done || h.Missed) continue;
                    if (h.T - now > ahead || (after >= 0 && h.Step != after)) break;
                    bool isNow = practice == Practice.Tempo && h.T - now <= Window * .75;
                    if (!isNow) after = h.Step;
                    var want = isNow ? PadCue.Now : PadCue.After;
                    if (want > c[h.Pad]) c[h.Pad] = want;
                }
            }
            for (int i = PadLayout.FixedPads; i < 16; i++) { if (now < okUntil[i]) c[i] = PadCue.Ok; if (now < badUntil[i]) c[i] = PadCue.Bad; }
            if (c.SequenceEqual(cues)) return;
            Array.Copy(c, cues, 16);
            RefreshPads();
            if (lights != null) lights.Animate(LearnColors(), cfg.InNotes.ToArray());
        }
        // Lo que pasa por tiempo: la cuenta de entrada, la demostración y los golpes que se pasaron
        void LineTick(double now)
        {
            if (practice == Practice.Tempo && counted < 4 && now >= lineStart - (4 - counted) * countGap)
            {
                counted++;
                Coach(L.T("Prepárate: ") + counted, Theme.Text);
                if (midiOut != null) { midiOut.Send(0x99, 76, counted == 1 ? 110 : 80); midiOut.Send(0x89, 76, 0); }   // caja china
            }
            bool changed = false;
            foreach (var h in line)
            {
                if (h.Done || h.Missed) continue;
                if (practice == Practice.Demo && now >= h.T)
                {
                    h.Done = true; changed = true;
                    if (learnKit[h.Pad] != null) Exec(h.Pad, learnKit[h.Pad], 100);
                    var nx = line.FirstOrDefault(x => x.T > h.T + 1);
                    double hold = Math.Min(500, nx != null ? (nx.T - h.T) * .9 : 400);
                    offAt[h.Pad] = now + hold;
                    okUntil[h.Pad] = now + Math.Min(150, hold * .8);
                }
                else if (practice == Practice.Tempo && now > h.T + Window) { h.Missed = true; errors++; changed = true; }
            }
            if (line.Count > 0 && now > line[line.Count - 1].T + 700 && line.All(h => h.Done || h.Missed))
            {
                if (practice == Practice.Demo) { StartPractice(wanted); return; }
                learnIdle = true; changed = true;
                int pct = (int)Math.Round(100.0 * line.Count(h => h.Done) / line.Count);
                Coach(L.T("Resultado: ") + pct + L.T(" % a tiempo. Toca cualquier pad para repetir."), pct >= 80 ? Theme.Ok : Theme.Warn);
            }
            if (changed) ShowProgress();
        }
        // Marcador y tira con lo que viene
        void ShowProgress()
        {
            var next = new List<int[]>();
            if (practice == Practice.Step)
            {
                for (int k = 0; k < 6; k++) { int s = (pos + k) % steps.Count; next.Add(steps[s].Pads.Where(p => k > 0 || !done.Contains(p)).Select(p => p + 1).ToArray()); }
                lblScore.Text = L.T("Aciertos ") + hits + L.T(" · Errores ") + errors + L.T(" · Paso ") + (pos + 1) + L.T(" de ") + steps.Count;
            }
            else
            {
                next = line.Where(h => !h.Done && !h.Missed).GroupBy(h => h.Step).OrderBy(g => g.Key).Take(6).Select(g => g.Select(h => h.Pad + 1).ToArray()).ToList();
                lblScore.Text = practice == Practice.Demo ? "" : L.T("Aciertos ") + hits + L.T(" · Errores ") + errors;
            }
            strip.Set(next, practice == Practice.Demo);
            if (practice == Practice.Step) RefreshPads();   // cambia el «× 2» aunque los colores sigan igual
        }

        // Textos de los pads durante la lección. Devuelve false si el pad se muestra como siempre (al grabar).
        bool LearnPad(PadButton b, int i)
        {
            if (!LessonKit) { b.Cue = PadCue.None; return false; }
            b.Fixed = b.On = b.Selected = false;
            b.Note = "";
            if (i < PadLayout.FixedPads)
            {
                b.Accent = i == 0 ? LearnTheme.Main : Theme.Fixed;
                b.Title = i == 0 ? L.T("Salir de Aprender") : i == 1 ? L.T("Escuchar") : L.T("Empezar de nuevo"); b.Sub = "";
                return true;
            }
            b.Title = learnKit[i] != null ? learnKit[i].Name : "";
            b.Sub = "";
            if (cues[i] == PadCue.After) b.Sub = L.T("Después");
            else if (cues[i] == PadCue.Now)
            {
                int rep = 1;
                if (practice == Practice.Step && steps[pos].Pads.Length == 1)
                    while (pos + rep < steps.Count && steps[pos + rep].Pads.Length == 1 && steps[pos + rep].Pads[0] == i) rep++;
                b.Sub = rep > 1 ? L.T("TOCA × ") + rep : practice == Practice.Step && steps[pos].Pads.Length > 1 ? L.T("TOCA JUNTOS") : L.T("¡TOCA!");
            }
            return true;
        }
        Color[] LearnColors() { return LessonKit ? cues.Select(LearnTheme.Device).ToArray() : BaseColors(); }

        // ---------- crear lecciones ----------
        void AddLesson(Lesson l)
        {
            int same = l.Text != null && l.Text.Length > 0 ? myLessons.FindIndex(x => x.Name == l.Name && !string.IsNullOrEmpty(x.Text)) : -1;   // volver a escribir una la reemplaza
            if (same >= 0) myLessons[same] = l;
            else
            {
                string name = l.Name;
                for (int k = 2; myLessons.Any(x => x.Name == l.Name); k++) l.Name = name + " " + k;
                myLessons.Add(l); same = myLessons.Count - 1;
            }
            SaveLessons();
            FillLessons(BuiltInCount + same);
            LoadLesson(true);
        }
        void SaveLessons() { try { Lessons.Save(myLessons); } catch (Exception ex) { Status(L.T("No se pudieron guardar las lecciones: ") + ex.Message); } }
        void DeleteLesson()
        {
            var l = MyLesson;
            if (l == null || MessageBox.Show(this, L.T("¿Borrar la lección «") + l.Name + L.T("»?"), "PadBox", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (learnRec) CancelLessonRec();
            SilenceLearn();
            myLessons.Remove(l);
            SaveLessons();
            if (!string.IsNullOrEmpty(l.Folder) && l.Folder.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 && l.Folder.Trim('.').Length > 0)   // solo sus propios pedazos
                try { foreach (var a in l.Sounds) File.Delete(Path.Combine(AppPaths.Data, "Sonidos", "Lecciones", l.Folder, Path.GetFileName(a.Value))); Directory.Delete(Path.Combine(AppPaths.Data, "Sonidos", "Lecciones", l.Folder), false); }
                catch (Exception) { }
            foreach (var a in l.Sounds) clips.Remove(Sounds.Resolve(a.Value));
            FillLessons(0);
            LoadLesson(true);
        }
        void WriteNotes()
        {
            if (learnRec) CancelLessonRec();
            var old = MyLesson != null && !string.IsNullOrEmpty(MyLesson.Text) ? MyLesson : null;
            PauseLearn();
            using (var d = new NotesForm(old)) if (d.ShowDialog(this) == DialogResult.OK) { AddLesson(d.Result); return; }
            StartPractice(wanted);
        }
        void PauseLearn() { SilenceLearn(); if (practice != Practice.Step) StartPractice(Practice.Step); }

        void PickSong()
        {
            PauseLearn();
            using (var d = new OpenFileDialog { Filter = L.T("Canciones y MIDI|*.mp3;*.wav;*.wma;*.m4a;*.aac;*.mid;*.midi|Todos los archivos|*.*") })
                if (d.ShowDialog(this) == DialogResult.OK) ImportSong(d.FileName);
        }
        static bool IsMidi(string path) { var e = (Path.GetExtension(path) ?? "").ToLowerInvariant(); return e == ".mid" || e == ".midi"; }
        void ImportSong(string path)
        {
            if (learnRec) CancelLessonRec();
            PauseLearn();
            if (IsMidi(path)) { ImportMidi(path); return; }
            using (var d = new SongForm(path, PadCount - PadLayout.FixedPads, mixer)) if (d.ShowDialog(this) == DialogResult.OK) AddLesson(d.Result);
        }
        void ImportMidi(string path)
        {
            MidiSong song;
            try { song = MidiSong.Load(path); }
            catch (Exception ex) { MessageBox.Show(this, L.T("No se pudo leer la canción: ") + ex.Message, "PadBox"); return; }
            int pick = song.Best();
            if (song.Parts.Count > 1)
                using (var f = new Form())
                {
                    Ui.Dialog(f, L.T("Archivo MIDI"), 420, 140);
                    Ui.Caption(f, L.T("Instrumento que quieres tocar"), 20, 16);
                    var cbo = Ui.Combo(f, 20, 36, 380);
                    for (int i = 0; i < song.Parts.Count; i++)
                    {
                        var p = song.Parts[i];
                        cbo.Items.Add((p.Name.Length > 0 ? p.Name : L.T("Pista ") + (i + 1)) + (p.Drums ? " · " + L.T("Batería") : "") + " · " + p.Notes.Count + L.T(" notas"));
                    }
                    cbo.SelectedIndex = pick;
                    var ok = Ui.Button(L.T("Crear lección"), 260, 88, 140, Theme.Music); ok.DialogResult = DialogResult.OK;
                    var cancel = Ui.Button(L.T("Cancelar"), 146, 88, 106, Theme.Field); cancel.DialogResult = DialogResult.Cancel;
                    f.Controls.AddRange(new Control[] { ok, cancel });
                    f.AcceptButton = ok; f.CancelButton = cancel;
                    Ui.Done(f);
                    if (f.ShowDialog(this) != DialogResult.OK) return;
                    pick = cbo.SelectedIndex;
                }
            bool simplified;
            var l = Lessons.FromMidi(song, song.Parts[pick], out simplified);
            l.Name = Sounds.NameFor(path);
            AddLesson(l);
            if (simplified) Status(L.T("Se simplificó: quedaron las 13 notas más usadas."));
        }

        // Grabar tocando: con los sonidos del preset que estaba puesto
        void StartLessonRec()
        {
            SilenceLearn();
            learnRec = true;
            recorded.Clear();
            Array.Clear(cues, 0, 16);
            btnRecLesson.Text = L.T("■ Terminar");
            btnRecLesson.BackColor = LearnTheme.Red;
            strip.Set(new List<int[]>(), false);
            lblScore.Text = L.T("Golpes: ") + 0;
            Coach(L.T("Grabando con «") + Cur.Name + L.T("»: toca tu ritmo o melodía. Pad 1 o «Terminar» para guardar."), LearnTheme.Red);
            ApplyProgram(); PreloadSounds(); RefreshPads(); UpdatePadColors();
        }
        void CancelLessonRec()
        {
            learnRec = false;
            btnRecLesson.Text = L.T("Grabar tocando");
            btnRecLesson.BackColor = Theme.Field;
            FxStop(); SilenceLearn();
            ApplyProgram(); PreloadSounds();
        }
        void StopLessonRec()
        {
            if (!learnRec) return;
            var rec = recorded.ToList();
            double end = Now;
            CancelLessonRec();
            if (rec.Count < 2) { StartPractice(wanted); Coach(L.T("Toca al menos dos golpes para guardar la lección."), Theme.Warn); return; }
            StartPractice(Practice.Step);
            var name = Prompt(L.T("Nombre de la lección"), L.T("Mi ritmo"));
            if (name == null) return;
            var l = FromRecording(rec, end);
            l.Name = name;
            AddLesson(l);
        }
        Lesson FromRecording(List<KeyValuePair<double, int>> rec, double end)
        {
            var l = new Lesson { Bpm = 60, Fixed = true, Sounds = Cur.Pads.Select(a => a.Clone()).ToList(), Program = Cur.Program, Program2 = Cur.Program2, DrumKit = Cur.DrumKit, SyncBpm = Cur.SyncBpm, SyncBars = Cur.SyncBars };
            var st = new List<LessonStep>();
            double t0 = rec[0].Key;
            foreach (var r in rec)
            {
                double t = (r.Key - t0) / 1000; int snd = r.Value - PadLayout.FixedPads;
                var last = st.Count > 0 ? st[st.Count - 1] : null;
                if (last != null && t - last.Beat < 0.045 && !last.Snd.Contains(snd)) last.Snd = last.Snd.Concat(new[] { snd }).ToArray();   // casi a la vez = juntos
                else st.Add(new LessonStep { Beat = t, Snd = new[] { snd } });
            }
            l.SetSteps(st);
            l.Beats = Math.Min((end - t0) / 1000, st[st.Count - 1].Beat + 1);
            return l;
        }
    }
}
