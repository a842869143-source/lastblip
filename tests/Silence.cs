using System;
using System.Runtime.InteropServices;

namespace LastBlip
{
    // Optional hardware check only. Three seconds of digital silence in our own
    // shared playback stream, with no changes to volume, mute or device routing.
    internal sealed class Silence : IDisposable
    {
        [StructLayout(LayoutKind.Sequential, Pack=2)]
        private struct Format
        {
            public ushort Tag, Channels;
            public uint Hz, ByteRate;
            public ushort Align, Bits, Extra;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct Header
        {
            public IntPtr Data;
            public uint Length, Recorded;
            public UIntPtr User;
            public uint Flags, Loops;
            public IntPtr Next;
            public UIntPtr Reserved;
        }
        [DllImport("winmm.dll")] private static extern int waveOutOpen(out IntPtr stream, uint device, ref Format f,
            IntPtr callback, IntPtr state, uint flags);
        [DllImport("winmm.dll")] private static extern int waveOutPrepareHeader(IntPtr stream, IntPtr h, int size);
        [DllImport("winmm.dll")] private static extern int waveOutWrite(IntPtr stream, IntPtr h, int size);
        [DllImport("winmm.dll")] private static extern int waveOutReset(IntPtr stream);
        [DllImport("winmm.dll")] private static extern int waveOutUnprepareHeader(IntPtr stream, IntPtr h, int size);
        [DllImport("winmm.dll")] private static extern int waveOutClose(IntPtr stream);

        private IntPtr stream, header, data;
        private readonly int size = Marshal.SizeOf(typeof(Header));
        private bool prepared;
        public void Start()
        {
            var format = new Format { Tag = 1, Channels = 2, Hz = 48000, ByteRate = 192000, Align = 4, Bits = 16 };
            if (waveOutOpen(out stream, uint.MaxValue, ref format, IntPtr.Zero, IntPtr.Zero, 0) != 0)
                throw new InvalidOperationException("No compatible shared playback device.");
            int bytes = (int)format.ByteRate * 3;
            data = Marshal.AllocHGlobal(bytes);
            Marshal.Copy(new byte[bytes], 0, data, bytes);
            header = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(new Header { Data = data, Length = (uint)bytes }, header, false);
            prepared = waveOutPrepareHeader(stream, header, size) == 0;
            if (!prepared || waveOutWrite(stream, header, size) != 0)
                throw new InvalidOperationException("Cannot queue silent samples.");
        }
        public void Dispose()
        {
            if (stream != IntPtr.Zero)
            {
                waveOutReset(stream);
                if (prepared && waveOutUnprepareHeader(stream, header, size) != 0)
                    throw new InvalidOperationException("Playback driver has not returned our buffer.");
                waveOutClose(stream);
            }
            if (header != IntPtr.Zero) Marshal.FreeHGlobal(header);
            if (data != IntPtr.Zero) Marshal.FreeHGlobal(data);
        }
    }
}
