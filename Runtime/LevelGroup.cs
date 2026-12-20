using UnityEngine;

namespace AweDev.LevelSequence
{
    [CreateAssetMenu(fileName = "Level Group", menuName = "AweDev/Level Sequence/Level Group")]
    public sealed class LevelGroup : ScriptableObject
    {
        [SerializeField] private string _groupId;
        [SerializeField] private string _displayName;
        [SerializeField] private int _order;

        public string GroupId => _groupId;
        public string DisplayName => string.IsNullOrWhiteSpace(_displayName) ? name : _displayName;
        public int Order => _order;
    }
}
