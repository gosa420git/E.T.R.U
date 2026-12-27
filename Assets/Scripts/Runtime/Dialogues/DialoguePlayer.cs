using System;
using System.Collections.Generic;

namespace Etru.Dialogues
{
    /// <summary>Goes through a dialogue line by line. The player can skip a line that is already read.</summary>
    public sealed class DialoguePlayer
    {
        private readonly ReadingPace _pace;
        private readonly Func<string, string> _translate;
        private IReadOnlyList<DialogueLine> _lines = Array.Empty<DialogueLine>();
        private int _index;
        private float _remaining;

        /// <param name="translate">Turns a localization key into the text on the screen.</param>
        public DialoguePlayer(ReadingPace pace, Func<string, string> translate)
        {
            _pace = pace;
            _translate = translate;
        }

        public bool IsPlaying => _index < _lines.Count;

        /// <summary>The line on the screen, or null when nobody speaks.</summary>
        public DialogueLine? Current => IsPlaying ? _lines[_index] : null;

        public void Play(IReadOnlyList<DialogueLine> lines)
        {
            _lines = lines;
            _index = 0;
            StartLine();
        }

        public void Skip()
        {
            if (IsPlaying)
            {
                _index++;
                StartLine();
            }
        }

        public void Tick(float deltaTime)
        {
            _remaining -= deltaTime;
            if (_remaining <= 0f)
            {
                Skip();
            }
        }

        private void StartLine() =>
            _remaining = IsPlaying ? _pace.SecondsFor(_translate(_lines[_index].textKey)) : 0f;
    }
}
