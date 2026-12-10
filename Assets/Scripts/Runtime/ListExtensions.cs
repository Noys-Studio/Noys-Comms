using System.Collections.Generic;

namespace Noys.Comms
{
    /// <summary>
    /// List helpers used inside Noys Comms. Internal, so they never clash with helpers in your own code.
    /// </summary>
    internal static class ListExtensions
    {
        /// <summary>
        /// Puts the items in a random order (Fisher-Yates shuffle). Uses UnityEngine.Random,
        /// so Random.InitState makes it repeatable.
        /// </summary>
        internal static void Shuffle<T>(this IList<T> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = UnityEngine.Random.Range(0, n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
    }
}
