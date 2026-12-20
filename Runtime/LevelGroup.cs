using UnityEngine;

namespace AweDev.LevelSequence
{
    public sealed class LevelGroup : ScriptableObject
    {
        [Tooltip("Optional stable key for external tools. Membership uses the group asset reference. This key does not set the order.")]
        [SerializeField] private string _groupId;
        [Tooltip("Folder title. Leave empty to use the asset name.")]
        [SerializeField] private string _displayName;
        [Tooltip("Lower values appear first in group previews and menus. Ties follow first appearance. Gameplay order stays unchanged.")]
        [SerializeField] private int _order;

#if UNITY_EDITOR
		[SerializeField, HideInInspector] private Color _accentColor;
		public Color AccentColor => _accentColor;
#endif

        public string GroupId => _groupId;
        public string DisplayName => string.IsNullOrWhiteSpace(_displayName) ? name : _displayName;
        public int Order => _order;
    }
}
