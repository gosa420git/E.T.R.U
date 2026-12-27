using System;
using System.Collections.Generic;
using UnityEngine;

namespace Etru.Dialogues
{
    /// <summary>Lines that are spoken one after another. Voices will be added to the same lines.</summary>
    [CreateAssetMenu(menuName = "E.T.R.U/Dialogue/Script", fileName = "Dialogue")]
    public sealed class DialogueScript : ScriptableObject
    {
        [SerializeField] private DialogueLine[] lines = Array.Empty<DialogueLine>();

        public IReadOnlyList<DialogueLine> Lines => lines;
    }
}
