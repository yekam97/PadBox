// PadBox: lectura de canciones para el modo «Aprender».
// - Audio (mp3, wav, m4a…): se decodifica con Windows (Media Foundation), se buscan los golpes y se corta en pedazos, uno por pad.
// - MIDI (.mid): se leen las notas de cada instrumento.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace PadBox
{
    // Canción decodificada: estéreo, 16 bits, 44,1 kHz
    class Song
    {
        public const int Rate = Mixer.Rate, Hop = Rate / 100;   // análisis en tramos de 10 ms
        public const int MaxSeconds = 12 * 60;
        public short[] S = new short[0];
        public float[] Peak;    // volumen máximo de cada tramo (para dibujar la onda)
        public float[] Onset;   // qué tan fuerte es el golpe que empieza en cada tramo
        public double Seconds { get { return S.Length / 2 / (double)Rate; } }

        public static Song Load(string path)
        {
            var sink = new Resampler();
            if (!ReadWav(path, sink)) MediaFoundation.Read(path, sink);
            var s = new Song { S = sink.Take() };
            if (s.S.Length < Rate) throw new InvalidDataException(L.T("El archivo no tiene suficiente sonido."));
            s.Analyze();
            return s;
        }

        // Recibe audio de cualquier frecuencia y número de canales y lo deja en estéreo a 44,1 kHz (interpolación lineal)
        public class Resampler
        {
            readonly List<short[]> blocks = new List<short[]>();
            short[] cur = new short[1 << 18];
            int n; long total;
            double step = 1, frac; float pl, pr; bool any;
            public int Ch = 2;
            public bool Full { get { return total >= (long)MaxSeconds * Rate * 2; } }
            public void Format(int rate, int ch) { step = rate / (double)Rate; Ch = Math.Max(1, ch); }
            public void Add(float l, float r)
            {
                if (!any) { any = true; pl = l; pr = r; }
                while (frac < 1)
                {
                    Put(pl + (l - pl) * (float)frac); Put(pr + (r - pr) * (float)frac);
                    frac += step;
                }
                frac -= 1; pl = l; pr = r;
            }
            void Put(float v)
            {
                if (n == cur.Length) { blocks.Add(cur); cur = new short[1 << 18]; n = 0; }
                cur[n++] = (short)(Math.Max(-1f, Math.Min(1f, v)) * 32767);
                total++;
            }
            public short[] Take()
            {
                var o = new short[total];
                int at = 0;
                foreach (var b in blocks) { Array.Copy(b, 0, o, at, b.Length); at += b.Length; }
                Array.Copy(cur, 0, o, at, n);
                return o;
            }
        }

        // WAV sin comprimir (8, 16, 24 y 32 bits, o decimal). Devuelve false si es otra cosa.
        static bool ReadWav(string path, Resampler sink)
        {
            using (var f = new BinaryReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16)))
            {
                long len = f.BaseStream.Length;
                if (len < 44 || Encoding.ASCII.GetString(f.ReadBytes(4)) != "RIFF") return false;
                f.ReadInt32();
                if (Encoding.ASCII.GetString(f.ReadBytes(4)) != "WAVE") return false;
                int fmt = 0, ch = 0, rate = 0, bits = 0;
                while (f.BaseStream.Position + 8 <= len)
                {
                    string id = Encoding.ASCII.GetString(f.ReadBytes(4));
                    long size = f.ReadUInt32(), next = f.BaseStream.Position + size + (size & 1);
                    if (id == "fmt ")
                    {
                        fmt = f.ReadUInt16(); ch = f.ReadUInt16(); rate = f.ReadInt32(); f.ReadInt32(); f.ReadInt16(); bits = f.ReadUInt16();
                        if (fmt == 0xFFFE && size >= 40) { f.ReadBytes(8); fmt = f.ReadUInt16(); }
                    }
                    else if (id == "data")
                    {
                        int by = bits / 8;
                        if ((fmt != 1 && fmt != 3) || ch < 1 || rate < 4000 || (fmt == 3 ? bits != 32 : by < 1 || by > 4)) return false;
                        sink.Format(rate, ch);
                        long frames = Math.Min(size, len - f.BaseStream.Position) / (by * ch);
                        var buf = new byte[by * ch * 4096];
                        while (frames > 0 && !sink.Full)
                        {
                            int want = (int)Math.Min(4096, frames), got = f.Read(buf, 0, want * by * ch) / (by * ch);
                            if (got == 0) break;
                            for (int i = 0; i < got; i++)
                            {
                                float l = Sample(buf, i * by * ch, by, fmt), r = ch > 1 ? Sample(buf, i * by * ch + by, by, fmt) : l;
                                sink.Add(l, r);
                            }
                            frames -= got;
                        }
                        return true;
                    }
                    f.BaseStream.Position = Math.Min(len, next);
                }
            }
            return false;
        }
        static float Sample(byte[] b, int p, int by, int fmt)
        {
            if (fmt == 3) return BitConverter.ToSingle(b, p);
            switch (by)
            {
                case 1: return (b[p] - 128) / 128f;
                case 2: return BitConverter.ToInt16(b, p) / 32768f;
                case 3: return ((b[p] << 8 | b[p + 1] << 16 | b[p + 2] << 24) >> 8) / 8388608f;
                default: return BitConverter.ToInt32(b, p) / 2147483648f;
            }
        }

        // Un golpe es una subida repentina de energía. Se miran los agudos (diferencia entre muestras) y el total por separado.
        void Analyze()
        {
            int n = S.Length / 2 / Hop;
            Peak = new float[n]; Onset = new float[n];
            var hi = new double[n]; var all = new double[n];
            int prev = 0;
            for (int i = 0; i < n; i++)
            {
                double eh = 0, ea = 0; int pk = 0;
                for (int k = i * Hop; k < (i + 1) * Hop; k++)
                {
                    int v = (S[k * 2] + S[k * 2 + 1]) / 2, d = v - prev;
                    prev = v;
                    eh += (double)d * d; ea += (double)v * v;
                    pk = Math.Max(pk, Math.Abs(v));
                }
                Peak[i] = pk / 32768f;
                hi[i] = Math.Log10(eh / Hop + 100); all[i] = Math.Log10(ea / Hop + 1000);
            }
            for (int i = 1; i < n; i++)
            {
                double bh = 0, ba = 0; int c = 0;
                for (int k = Math.Max(0, i - 4); k < i; k++) { bh += hi[k]; ba += all[k]; c++; }
                Onset[i] = (float)(Math.Max(0, hi[i] - bh / c) + Math.Max(0, all[i] - ba / c));
            }
        }

        // Divide el tramo elegido en «parts» pedazos. Devuelve parts + 1 cortes, en segundos.
        // auto: corta en los golpes más fuertes; si no hay suficientes, parte el pedazo más largo.
        public List<double> Split(double start, double length, int parts, bool auto)
        {
            var cuts = new List<double> { start, start + length };
            if (!auto)
            {
                for (int i = 1; i < parts; i++) cuts.Add(start + length * i / parts);
                cuts.Sort();
                return cuts;
            }
            double gap = Math.Max(0.09, length / parts / 3);
            int a = Math.Max(1, (int)(start * 100)), b = Math.Min(Onset.Length - 1, (int)((start + length) * 100));
            var peaks = new List<int>();
            for (int i = a; i < b; i++)
                if (Onset[i] > 0.25f && Onset[i] >= Onset[i - 1] && Onset[i] > Onset[i + 1]) peaks.Add(i);
            foreach (int i in peaks.OrderByDescending(p => Onset[p]))
            {
                if (cuts.Count >= parts + 1) break;
                double t = i / 100.0;
                if (cuts.All(c => Math.Abs(c - t) >= gap)) cuts.Add(t);
            }
            cuts.Sort();
            while (cuts.Count < parts + 1)
            {
                int w = 0;
                for (int i = 1; i + 1 < cuts.Count; i++) if (cuts[i + 1] - cuts[i] > cuts[w + 1] - cuts[w]) w = i;
                cuts.Insert(w + 1, (cuts[w] + cuts[w + 1]) / 2);
            }
            return cuts;
        }
        // Golpe más cercano (para que el tramo empiece justo en uno)
        public double Snap(double t)
        {
            int c = (int)Math.Round(t * 100), best = -1;
            for (int i = Math.Max(1, c - 15); i < Math.Min(Onset.Length, c + 16); i++) if (Onset[i] > 0.25f && (best < 0 || Onset[i] > Onset[best])) best = i;
            return best < 0 ? t : best / 100.0;
        }

        // Pedazo entre dos momentos, con entrada y salida suaves para que no suene un chasquido
        short[] Piece(double from, double to)
        {
            int a = Math.Max(0, (int)(from * Rate)), b = Math.Min(S.Length / 2, (int)(to * Rate)), n = Math.Max(0, b - a);
            var o = new short[n * 2];
            Array.Copy(S, a * 2, o, 0, o.Length);
            int fi = Math.Min(n / 4, Rate / 1000), fo = Math.Min(n / 4, Rate * 6 / 1000);
            for (int i = 0; i < fi; i++) { o[i * 2] = (short)(o[i * 2] * i / fi); o[i * 2 + 1] = (short)(o[i * 2 + 1] * i / fi); }
            for (int i = 0; i < fo; i++) { int k = (n - 1 - i) * 2; o[k] = (short)(o[k] * i / fo); o[k + 1] = (short)(o[k + 1] * i / fo); }
            return o;
        }
        public Clip ClipOf(double from, double to) { return new Clip { Ch = 2, S = Piece(from, to).Select(v => v / 32768f).ToArray() }; }
        public void SavePiece(string path, double from, double to)
        {
            var p = Piece(from, to);
            using (var w = new BinaryWriter(File.Create(path)))
            {
                w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + p.Length * 2); w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                w.Write(16); w.Write((short)1); w.Write((short)2); w.Write(Rate); w.Write(Rate * 4); w.Write((short)4); w.Write((short)16);
                w.Write(Encoding.ASCII.GetBytes("data")); w.Write(p.Length * 2);
                var b = new byte[p.Length * 2];
                Buffer.BlockCopy(p, 0, b, 0, b.Length);
                w.Write(b);
            }
        }
    }

    // Decodificador de Windows (Media Foundation). Se llama a los objetos COM por la posición de cada método en su tabla,
    // así no hace falta declarar todas las interfaces.
    static class MediaFoundation
    {
        [DllImport("ole32.dll")] static extern int CoInitializeEx(IntPtr r, int mode);
        [DllImport("ole32.dll")] static extern void CoUninitialize();
        [DllImport("mfplat.dll")] static extern int MFStartup(int version, int flags);
        [DllImport("mfplat.dll")] static extern int MFShutdown();
        [DllImport("mfplat.dll")] static extern int MFCreateMediaType(out IntPtr type);
        [DllImport("mfreadwrite.dll", CharSet = CharSet.Unicode)] static extern int MFCreateSourceReaderFromURL(string url, IntPtr attributes, out IntPtr reader);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int SetGuidFn(IntPtr self, ref Guid key, ref Guid value);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int SetIntFn(IntPtr self, ref Guid key, int value);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int GetIntFn(IntPtr self, ref Guid key, out int value);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int SelectFn(IntPtr self, uint stream, int on);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int GetTypeFn(IntPtr self, uint stream, out IntPtr type);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int SetTypeFn(IntPtr self, uint stream, IntPtr reserved, IntPtr type);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int ReadFn(IntPtr self, uint stream, int control, out int index, out int flags, out long time, out IntPtr sample);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int GetPtrFn(IntPtr self, out IntPtr p);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int LockFn(IntPtr self, out IntPtr data, out int max, out int cur);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int VoidFn(IntPtr self);

        static T Fn<T>(IntPtr obj, int slot) where T : class
        {
            return (T)(object)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(Marshal.ReadIntPtr(obj), slot * IntPtr.Size), typeof(T));
        }
        static void Check(int hr) { if (hr < 0) Marshal.ThrowExceptionForHR(hr); }
        static void Free(ref IntPtr p) { if (p != IntPtr.Zero) Marshal.Release(p); p = IntPtr.Zero; }

        static Guid MajorType = new Guid("48eba18e-f8c9-4687-bf11-0a74c9f96a8f"), SubType = new Guid("f7e34c9a-42e8-4714-b74b-cb29d72c35e5"),
            Audio = new Guid("73647561-0000-0010-8000-00aa00389b71"), Pcm = new Guid("00000001-0000-0010-8000-00aa00389b71"),
            Bits = new Guid("f2deb57f-40fa-4764-aa33-ed4f2d1ff669"), Channels = new Guid("37e48bf5-645e-4c5b-89de-ada9e29b696a"), SampleRate = new Guid("5faeeae7-0290-4c31-9e8a-c534f68d9dba");
        const uint FirstAudio = 0xFFFFFFFD, AllStreams = 0xFFFFFFFE;

        // Se usa desde un hilo aparte
        public static void Read(string path, Song.Resampler sink)
        {
            int co = CoInitializeEx(IntPtr.Zero, 0);
            IntPtr reader = IntPtr.Zero, want = IntPtr.Zero, type = IntPtr.Zero;
            bool started = false;
            try
            {
                Check(MFStartup(0x00020070, 0)); started = true;
                Check(MFCreateSourceReaderFromURL(path, IntPtr.Zero, out reader));
                Fn<SelectFn>(reader, 4)(reader, AllStreams, 0);
                Check(Fn<SelectFn>(reader, 4)(reader, FirstAudio, 1));
                Check(MFCreateMediaType(out want));
                Check(Fn<SetGuidFn>(want, 24)(want, ref MajorType, ref Audio));
                Check(Fn<SetGuidFn>(want, 24)(want, ref SubType, ref Pcm));
                Check(Fn<SetIntFn>(want, 21)(want, ref Bits, 16));
                Check(Fn<SetTypeFn>(reader, 7)(reader, FirstAudio, IntPtr.Zero, want));
                Format(reader, ref type, sink);
                var read = Fn<ReadFn>(reader, 9);
                var buf = new byte[0];
                while (!sink.Full)
                {
                    int index, flags; long time; IntPtr sample, mem = IntPtr.Zero;
                    Check(read(reader, FirstAudio, 0, out index, out flags, out time, out sample));
                    try
                    {
                        if ((flags & 0x20) != 0) Format(reader, ref type, sink);   // cambió el formato a mitad del archivo
                        if (sample != IntPtr.Zero)
                        {
                            Check(Fn<GetPtrFn>(sample, 41)(sample, out mem));      // ConvertToContiguousBuffer
                            IntPtr data; int max, len;
                            Check(Fn<LockFn>(mem, 3)(mem, out data, out max, out len));
                            if (buf.Length < len) buf = new byte[len];
                            Marshal.Copy(data, buf, 0, len);
                            Fn<VoidFn>(mem, 4)(mem);
                            int ch = sink.Ch, fr = ch * 2;
                            for (int p = 0; p + fr <= len; p += fr)
                            {
                                float l = BitConverter.ToInt16(buf, p) / 32768f;
                                sink.Add(l, ch > 1 ? BitConverter.ToInt16(buf, p + 2) / 32768f : l);
                            }
                        }
                    }
                    finally { Free(ref mem); Free(ref sample); }
                    if ((flags & 3) != 0) break;   // error o fin del archivo
                }
            }
            finally
            {
                Free(ref type); Free(ref want); Free(ref reader);
                if (started) MFShutdown();
                if (co >= 0) CoUninitialize();
            }
        }
        static void Format(IntPtr reader, ref IntPtr type, Song.Resampler sink)
        {
            Free(ref type);
            int ch, rate;
            Check(Fn<GetTypeFn>(reader, 6)(reader, FirstAudio, out type));
            Check(Fn<GetIntFn>(type, 7)(type, ref Channels, out ch));
            Check(Fn<GetIntFn>(type, 7)(type, ref SampleRate, out rate));
            sink.Format(rate, ch);
        }
    }

    // Archivo MIDI estándar (.mid): notas agrupadas por instrumento (pista + canal)
    class MidiSong
    {
        public class Part
        {
            public string Name = ""; public int Ch, Program = 1;
            public readonly List<double[]> Notes = new List<double[]>();   // {tiempo en negras, nota}
            public bool Drums { get { return Ch == 9; } }
        }
        public double Bpm = 120;
        public readonly List<Part> Parts = new List<Part>();

        public static MidiSong Load(string path) { return new MidiSong(File.ReadAllBytes(path)); }

        MidiSong(byte[] b)
        {
            var bad = new InvalidDataException(L.T("No es un archivo MIDI que PadBox pueda leer."));
            if (b.Length < 14 || Encoding.ASCII.GetString(b, 0, 4) != "MThd") throw bad;
            int div = b[12] << 8 | b[13];
            if (div == 0 || (div & 0x8000) != 0) throw bad;
            int pos = 8 + Int(b, 4);
            bool tempo = false;
            try
            {
                while (pos + 8 <= b.Length)
                {
                    int len = Int(b, pos + 4), end = Math.Min(b.Length, pos + 8 + len);
                    if (len < 0) throw bad;
                    if (Encoding.ASCII.GetString(b, pos, 4) == "MTrk") Track(b, pos + 8, end, div, ref tempo);
                    pos = end;
                }
            }
            catch (IndexOutOfRangeException) { throw bad; }
            Parts.RemoveAll(p => p.Notes.Count == 0);
            if (Parts.Count == 0) throw new InvalidDataException(L.T("Ese archivo MIDI no tiene notas."));
        }
        static int Int(byte[] b, int p) { return b[p] << 24 | b[p + 1] << 16 | b[p + 2] << 8 | b[p + 3]; }
        static int Var(byte[] b, ref int p) { int v = 0; byte c; do { c = b[p++]; v = v << 7 | (c & 0x7F); } while ((c & 0x80) != 0); return v; }

        void Track(byte[] b, int p, int end, int div, ref bool tempo)
        {
            long tick = 0; int status = 0; string name = "";
            var by = new Dictionary<int, Part>();
            var prog = new int[16];
            while (p < end)
            {
                tick += Var(b, ref p);
                if (p >= end) break;
                if ((b[p] & 0x80) != 0) { status = b[p++]; }
                if (status == 0xFF)
                {
                    int type = b[p++], len = Var(b, ref p);
                    if (type == 0x03 && name.Length == 0) name = Encoding.Default.GetString(b, p, len).Trim('\0', ' ');
                    else if (type == 0x51 && len == 3 && !tempo) { int us = b[p] << 16 | b[p + 1] << 8 | b[p + 2]; if (us > 0) { Bpm = 60000000.0 / us; tempo = true; } }
                    p += len; status = 0;
                    continue;
                }
                if (status == 0xF0 || status == 0xF7) { p += Var(b, ref p); status = 0; continue; }
                if (status < 0x80) throw new IndexOutOfRangeException();
                int kind = status & 0xF0, ch = status & 0x0F;
                int d1 = b[p++], d2 = kind == 0xC0 || kind == 0xD0 ? 0 : b[p++];
                if (kind == 0xC0) prog[ch] = d1;
                else if (kind == 0x90 && d2 > 0)
                {
                    Part part;
                    if (!by.TryGetValue(ch, out part)) { part = new Part { Ch = ch, Program = prog[ch] + 1 }; by[ch] = part; Parts.Add(part); }
                    part.Notes.Add(new[] { tick / (double)div, d1 });
                }
            }
            foreach (var part in by.Values) part.Name = name;
        }

        // La parte que más parece la melodía: por el nombre o, si no, la que tiene más notas (sin contar la batería)
        public int Best()
        {
            var words = new[] { "mel", "voz", "voc", "lead", "sing", "canto" };
            int i = Parts.FindIndex(p => !p.Drums && words.Any(w => p.Name.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0));
            if (i >= 0) return i;
            var best = Parts.OrderBy(p => p.Drums).ThenByDescending(p => p.Notes.Count).First();
            return Parts.IndexOf(best);
        }
    }
}
