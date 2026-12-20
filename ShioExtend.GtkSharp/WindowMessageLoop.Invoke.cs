using System.Runtime.CompilerServices;

using RiceTea.Core;
using RiceTea.Core.Helpers;

namespace ShioExtend.GtkSharp;

partial class WindowMessageLoop
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool TryPostInvokeClosure(IInvokeClosure closure)
    {
        InvokeIdleHandler.AddInvoke(closure);
        return TryPostInvokeMessage();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool TryPostInvokeMessage()
    {
        if (Atomics.CompareExchange(ref _invokeBarrier, 1, 0) != 0)
        {
            DebugHelper.WriteLine("Duplicate Invoke call!");
            return Atomics.Read(ref _isStarted) != 0;
        }
        try
        {
            if (Atomics.Read(ref _isStarted) != 0)
            {
                GLib.Idle.Add(priority: GLib.Priority.DefaultIdle, InvokeIdleHandler.HandlerDelegate);
                return true;
            }
            return false;
        }
        finally
        {
            Atomics.Write(ref _invokeBarrier, 0);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ProcessAllInvoke() => InvokeIdleHandler.ProcessAllInvoke();
}
