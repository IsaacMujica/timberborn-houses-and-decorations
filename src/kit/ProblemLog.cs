using System;
using System.Collections.Generic;
using UnityEngine;

namespace BuildingKit
{
    /// <summary>Lines in Player.log that start with the mod's name.</summary>
    internal static class ProblemLog
    {
        private static readonly string Mark = "[" + typeof(ProblemLog).Assembly.GetName().Name + "] ";
        private static readonly HashSet<string> Logged = new HashSet<string>();

        internal static void Info(string text) => Debug.Log(Mark + text);

        /// <summary>Reports an error once per place, so that a broken part doesn't fill the log. Main thread only.</summary>
        internal static void Once(string place, Exception error)
        {
            if (Logged.Add(place)) Debug.LogError(Mark + place + ": " + error);
        }
    }
}
