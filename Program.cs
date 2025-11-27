using System.IO.Compression;
using System.Text;
using System.Text.Json;

namespace Edit
{
    public class Data
    {
        public string data { get; set; }
        public Dictionary<int, int> foreColor { get; set; }
        public Dictionary<int, int> backColor { get; set; }
        public Dictionary<int, bool> bold { get; set; }
    }
    internal static class Program
    {
        public static RichTextBox field = new();
        public static Color foreColor = Color.Black;
        public static Color backColor = Color.Transparent;
        public static Dictionary<int, int> fore = new();
        public static Dictionary<int, int> back = new();
        public static Dictionary<int, bool> bold = new();
        public static string tmp = string.Empty;
        public static string path = string.Empty;
        public static bool trigger = false;
        [STAThread]
        static void Main()
        {
            try
            {
                ApplicationConfiguration.Initialize();
				Application.SetColorMode(SystemColorMode.System);
				Application.Run(new Base());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
        public static void SaveFile()
        {
            Data data = new()
            {
                data = field.Text,
                foreColor = fore,
                backColor = back,
                bold = bold,
            };
            string json = JsonSerializer.Serialize(data);
            File.WriteAllBytes(path, Compress(Encoding.UTF8.GetBytes(json)));
        }
        public static void LoadFile()
        {
            string json = Encoding.UTF8.GetString(Decompress(File.ReadAllBytes(path)));
            Data? data = JsonSerializer.Deserialize<Data>(json);
            if (data != null)
            {
                tmp = data.data;
                fore = data.foreColor;
                back = data.backColor;
                bold = data.bold;
                trigger = true;
            }
        }
        public static byte[] Compress(byte[] data)
        {
            MemoryStream output = new MemoryStream();
            using (DeflateStream dstream = new DeflateStream(output, CompressionLevel.Optimal))
            {
                dstream.Write(data, 0, data.Length);
            }
            return output.ToArray();
        }

        public static byte[] Decompress(byte[] data)
        {
            MemoryStream input = new MemoryStream(data);
            MemoryStream output = new MemoryStream();
            using (DeflateStream dstream = new DeflateStream(input, CompressionMode.Decompress))
            {
                dstream.CopyTo(output);
            }
            return output.ToArray();
        }
    }
}