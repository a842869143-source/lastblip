using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;

namespace LastBlip
{
    internal static class IconBuilder
    {
        [STAThread]
        public static void Main()
        {
            int[] sizes = { 16, 20, 24, 32, 40, 48, 64, 128, 256 };
            var images = new List<byte[]>();
            using (var writer = new BinaryWriter(File.Create(@"build\LastBlip.ico")))
            {
                writer.Write((short)0);
                writer.Write((short)1);
                writer.Write((short)sizes.Length);
                int offset = 6 + 16 * sizes.Length;
                foreach (int size in sizes)
                {
                    var icon = new Image { Source = Art.Logo() };
                    byte[] png = Art.Encode(Art.Render(icon, size, size, 1));
                    images.Add(png);
                    writer.Write((byte)size);
                    writer.Write((byte)size);
                    writer.Write((short)0);
                    writer.Write((short)1);
                    writer.Write((short)32);
                    writer.Write(png.Length);
                    writer.Write(offset);
                    offset += png.Length;
                }
                foreach (var data in images) writer.Write(data);
            }
        }
    }
}
