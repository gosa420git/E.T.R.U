using System;
using System.Collections.Generic;

namespace Etru.Tutorial
{
    /// <summary>
    /// Which tips of the prologue the player has already met, and which ones wait to be shown. A tip is shown once:
    /// the first time the thing it explains happens. It turns into one line of text for PlayerPrefs.
    /// </summary>
    public sealed class TutorialLog
    {
        private const char Separator = ',';

        private readonly HashSet<string> _seen = new();
        private readonly Queue<string> _waiting = new();

        public int WaitingCount => _waiting.Count;

        public bool HasSeen(string id) => _seen.Contains(id);

        /// <summary>Puts the tip in the queue the first time. Returns false when it was already met.</summary>
        public bool Raise(string id)
        {
            if (string.IsNullOrEmpty(id) || id.IndexOf(Separator) >= 0 || !_seen.Add(id))
            {
                return false;
            }

            _waiting.Enqueue(id);
            return true;
        }

        public bool TryNext(out string id) => _waiting.TryDequeue(out id);

        public void Clear()
        {
            _seen.Clear();
            _waiting.Clear();
        }

        /// <summary>Only the tips already met are kept. One that waited unseen counts as met.</summary>
        public string ToText() => string.Join(Separator.ToString(), _seen);

        public static TutorialLog FromText(string text)
        {
            var log = new TutorialLog();
            if (string.IsNullOrEmpty(text))
            {
                return log;
            }

            foreach (string id in text.Split(new[] { Separator }, StringSplitOptions.RemoveEmptyEntries))
            {
                log._seen.Add(id.Trim());
            }

            return log;
        }
    }
}
