using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PONG
{
    public static class FontManager
    {
        public static PrivateFontCollection Fonts = new PrivateFontCollection();

        static FontManager()
        {
            byte[] data = Properties.Resources.bit5x3;

            IntPtr ptr = Marshal.AllocCoTaskMem(data.Length);

            Marshal.Copy(data, 0, ptr, data.Length);

            Fonts.AddMemoryFont(ptr, data.Length);

            Marshal.FreeCoTaskMem(ptr);
        }

        public static Font Bit5x3(float size)
        {
            return new Font(Fonts.Families[0], size);
        }
    }
}

