using System.Diagnostics;
using System;

namespace ConstructCaptureCubes
{
    static class ModLog
    {
        [Conditional("DEBUG")]
        public static void Debug(string x)
        {
            Verse.Log.Message(x);
        }

        public static void Log(string msg)
        {
            Verse.Log.Message($"<color=#1c6beb>[Construct Capture Cubes]</color> {msg ?? "<null>"}");
        }

        public static void Warn(string msg)
        {
            Verse.Log.Warning($"<color=#1c6beb>[Construct Capture Cubes]</color> {msg ?? "<null>"}");
        }

        public static void Error(string msg, Exception e = null)
        {
            Verse.Log.Error($"<color=#1c6beb>[Construct Capture Cubes]</color> {msg ?? "<null>"}");
            if (e != null)
            {
                Verse.Log.Error(e.ToString());
            }
        }

    }
}