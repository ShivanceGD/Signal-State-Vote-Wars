using System;
using UnityEngine;

namespace SignalState.Narrative
{
    /// <summary>Purpose: the art for comic story panels (<c>#panel:&lt;id&gt;</c> tags), by id.</summary>
    /// <remarks>Usage: one asset (Assets/_Game/Data/Story/ComicPanels.asset). A missing id shows an empty ink frame with its id, so writers can add panels before the art exists.</remarks>
    [CreateAssetMenu(menuName = "Signal State/Comic Panel Library", fileName = "ComicPanels")]
    public class ComicPanelLibrary : ScriptableObject
    {
        [Serializable]
        public struct Entry { public string id; public Texture2D image; }

        [SerializeField] private Entry[] panels = Array.Empty<Entry>();

        public Texture2D Find(string id)
        {
            foreach (var p in panels) if (p.id == id) return p.image;
            return null;
        }
    }
}
