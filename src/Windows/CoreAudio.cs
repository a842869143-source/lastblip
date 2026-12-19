// The prefix of each Core Audio vtable used by LastBlip. Omitted signatures
// reserve slots only. There is no capture client, audio buffer or waveform.
using System;
using System.Runtime.InteropServices;

namespace LastBlip.Audio
{
    [ComImport, Guid("bcde0395-e52f-467c-8e3d-c4579291692e")]
    internal class EnumeratorClass { }

    [ComImport, Guid("a95664d2-9614-4f35-a746-de8db63617e6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IDevices
    {
        void UnusedEnum();
        [PreserveSig] int GetDefaultAudioEndpoint(int flow, int role, out IDevice device);
    }

    [ComImport, Guid("d666063f-1587-4e43-81f1-b948e807363f"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IDevice
    {
        [PreserveSig] int Activate(ref Guid id, int context, IntPtr parameters,
            [MarshalAs(UnmanagedType.IUnknown)] out object result);
        [PreserveSig] int OpenPropertyStore(int mode, out IStore store);
        [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);
    }

    [StructLayout(LayoutKind.Explicit, Size = 24)]
    internal struct Variant
    {
        [FieldOffset(0)] public ushort Type;
        [FieldOffset(8)] public IntPtr Text;
    }

    [ComImport, Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IStore
    {
        void UnusedCount();
        void UnusedAt();
        [PreserveSig] int GetValue(ref PropertyKey key, out Variant value);
    }

    [ComImport, Guid("77aa99a0-1bd6-484f-8bc7-2c654c9a9b6f"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IManager
    {
        void UnusedControl();
        void UnusedVolume();
        [PreserveSig] int GetSessionEnumerator(out ISessions list);
        [PreserveSig] int RegisterSessionNotification([MarshalAs(UnmanagedType.Interface)] ISessionNotice listener);
        [PreserveSig] int UnregisterSessionNotification([MarshalAs(UnmanagedType.Interface)] ISessionNotice listener);
    }

    [ComVisible(true), Guid("641dd20b-4d41-49cc-aba3-174b9477bb08"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface ISessionNotice
    {
        [PreserveSig] int OnSessionCreated(IntPtr borrowed);
    }

    [ComImport, Guid("e2f5bb11-0570-40ca-acdd-3aa01277dee8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ISessions
    {
        [PreserveSig] int GetCount(out int count);
        [PreserveSig] int GetSession(int index, out IControl session);
    }

    [ComImport, Guid("f4b1a599-7266-4319-a8ca-e70acb11e8cd"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IControl
    {
        [PreserveSig] int GetState(out int state);
    }

    [ComImport, Guid("bfb7ff88-7239-4fc9-8fa2-07c950be9c6d"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IControl2
    {
        void UnusedState();
        void UnusedDisplay();
        void UnusedSetDisplay();
        void UnusedIcon();
        void UnusedSetIcon();
        void UnusedGroup();
        void UnusedSetGroup();
        void UnusedRegister();
        void UnusedUnregister();
        void UnusedId();
        void UnusedInstanceId();
        [PreserveSig] int GetProcessId(out uint pid);
        [PreserveSig] int IsSystemSoundsSession();
    }

    [ComImport, Guid("c02216f6-8c67-4b5b-9d00-d008e73e0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IMeter
    {
        [PreserveSig] int GetPeakValue(out float level);
    }
}
