using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;

// Minimal stand-ins for the only two UnityEngine APIs the EditMode tests reach.
// Used by Tools/CoreTests only; the game itself never compiles this file (it is outside Assets).
namespace UnityEngine
{
    internal static class Application
    {
        /// <summary>The repository's Assets folder, like Application.dataPath in the editor.</summary>
        public static string dataPath { get; } = FindAssets();

        private static string FindAssets([CallerFilePath] string thisFile = "") =>
            Path.GetFullPath(Path.Combine(Path.GetDirectoryName(thisFile), "..", "..", "..", "Assets"));
    }

    internal static class JsonUtility
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { IncludeFields = true };

        /// <summary>Like Unity's version, malformed JSON raises <see cref="ArgumentException"/>.</summary>
        public static T FromJson<T>(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<T>(json, Options);
            }
            catch (JsonException e)
            {
                throw new ArgumentException(e.Message, e);
            }
        }
    }
}
