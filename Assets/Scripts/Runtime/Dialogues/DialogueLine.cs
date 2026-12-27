using System;

namespace Etru.Dialogues
{
    /// <summary>One subtitle. Both fields are localization keys.</summary>
    [Serializable]
    public struct DialogueLine
    {
        public string speakerKey;
        public string textKey;
    }
}
