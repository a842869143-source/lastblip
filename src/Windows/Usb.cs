using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;

namespace LastBlip
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct PropertyKey
    {
        public Guid Format;
        public uint Number;
        public PropertyKey(string guid, uint number) { Format = new Guid(guid); Number = number; }
    }

    internal sealed class UsbWatcher : IDisposable
    {
        // CM_NOTIFY_FILTER's largest union member is WCHAR InstanceId[200].
        [StructLayout(LayoutKind.Sequential, Size = 416)]
        private struct Filter
        {
            public uint Size, Flags, FilterType, Reserved;
            public Guid ClassGuid;
        }
        private delegate uint Notify(IntPtr source, IntPtr context, uint action, IntPtr data, uint size);
        [DllImport("cfgmgr32.dll")] private static extern uint CM_Register_Notification(
            ref Filter filter, IntPtr context, Notify callback, out IntPtr registration);
        [DllImport("cfgmgr32.dll")] private static extern uint CM_Unregister_Notification(IntPtr registration);
        [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
        private static extern uint CM_Locate_DevNodeW(out uint node, string instance, uint flags);
        [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
        private static extern uint CM_Get_DevNode_PropertyW(uint node, ref PropertyKey key, out uint type,
            [Out] byte[] value, ref uint length, uint flags);
        private static readonly Guid UsbDevice = new Guid("a5dcbf10-6530-11d2-901f-00c04fb951ed");
        private static readonly Regex Product = new Regex(@"^VID_([0-9A-F]{4})&PID_([0-9A-F]{4})(?:&|$)",
            RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
        private readonly Notify handler;
        private readonly Action<PointEvent> send;
        private IntPtr registration;
        private volatile bool stopped;
        public bool Available { get { return registration != IntPtr.Zero; } }

        public UsbWatcher(Action<PointEvent> send)
        {
            this.send = send;
            handler = Changed;
            var filter = new Filter { Size = (uint)Marshal.SizeOf(typeof(Filter)), ClassGuid = UsbDevice };
            if (CM_Register_Notification(ref filter, IntPtr.Zero, handler, out registration) != 0)
                registration = IntPtr.Zero;
        }
        private uint Changed(IntPtr source, IntPtr context, uint action, IntPtr data, uint size)
        {
            // CM_NOTIFY_EVENT_DATA starts with two DWORDs and a GUID.
            if (stopped || action > 1 || data == IntPtr.Zero || size < 26 || size > 8192) return 0;
            try
            {
                long at = Clock.Now;
                string link = Marshal.PtrToStringUni(IntPtr.Add(data, 24), (int)(size - 24) / 2).TrimEnd('\0');
                ThreadPool.QueueUserWorkItem(delegate
                {
                    if (stopped) return;
                    try
                    {
                        Subject product = Describe(link, true);
                        if (!stopped && product != null)
                            send(new PointEvent(at, action == 0 ? Kind.UsbIn : Kind.UsbOut, product));
                    }
                    catch (Exception) { /* Device vanished during lookup. */ }
                });
            }
            catch (Exception) { /* Never propagate a managed exception through a native callback. */ }
            return 0;
        }

        // Only the model is retained. Two identical models intentionally have the same alias.
        public static Subject Describe(string link, bool resolve)
        {
            if (string.IsNullOrEmpty(link) || !link.StartsWith(@"\\?\USB#", StringComparison.OrdinalIgnoreCase))
                return null;
            var parts = link.Split('#');
            if (parts.Length < 3) return null;
            Match m = Product.Match(parts[1]);
            string model = m.Success ? (m.Groups[1].Value + ":" + m.Groups[2].Value).ToUpperInvariant() : "USB";
            string name = "";
            if (resolve)
            {
                uint node;
                string instance = @"USB\" + parts[1] + @"\" + parts[2];
                // CM_LOCATE_DEVNODE_PHANTOM also looks for recently disconnected devices.
                if (CM_Locate_DevNodeW(out node, instance, 1) == 0)
                {
                    var key = new PropertyKey("540b947e-8b40-45bc-a8a2-6a0b89c0bda2", 4);
                    var bytes = new byte[1024];
                    uint length = (uint)bytes.Length, type;
                    if (CM_Get_DevNode_PropertyW(node, ref key, out type, bytes, ref length, 0) == 0 &&
                        type == 18 && length <= bytes.Length)
                        name = Names.Clean(System.Text.Encoding.Unicode.GetString(bytes, 0, (int)length));
                }
            }
            return new Subject("usb" + model, (name == "" ? "" : name + " · ") + model);
        }
        public void Dispose()
        {
            stopped = true;
            if (Available) CM_Unregister_Notification(registration);
            registration = IntPtr.Zero;
            GC.KeepAlive(handler);
        }
    }
}
