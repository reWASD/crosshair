using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DiscSoft.NET.Base.Utils
{
    /// <summary>Writes diagnostic messages to the debugger output.</summary>
    public static class Tracer
    {
        /// <summary>Works only in Debug builds.</summary>
        [Conditional("DEBUG")]
        public static void TraceWrite(string message) => Write(message);

        public static void TraceException(Exception exception, [CallerMemberName] string caller = null) =>
            Write($"{caller}: {exception}");

        private static void Write(string message) => Trace.WriteLine($"Crosshair: {DateTime.Now:HH:mm:ss.fff} {message}");
    }
}
