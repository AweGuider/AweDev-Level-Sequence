using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AweDev.LevelSequence
{
    [CreateAssetMenu(fileName = "Level Sequence", menuName = "AweDev/Level Sequence/Level Sequence")]
    public class LevelSequence : ScriptableObject
    {
        [Tooltip("First scene when syncing Build Settings. Leave empty to use the first valid entry.")]
        [SerializeField] private LevelDefinition _buildStartLevel;
        [SerializeField] private List<LevelDefinition> _levels = new();

        public LevelDefinition buildStartLevel => _buildStartLevel;
        public IReadOnlyList<LevelDefinition> levels => _levels;

        public IEnumerable<LevelGroup> GetGroups()
        {
            return _levels.Where(level => level && level.Group)
                .Select(level => level.Group)
                .Distinct()
                .OrderBy(group => group.Order);
        }

        public IEnumerable<LevelDefinition> GetLevelsInGroup(LevelGroup group)
        {
            return _levels.Where(level => level && level.Group == group);
        }

        public LevelDefinition GetEffectiveBuildStartLevel()
        {
            if (_buildStartLevel) return _buildStartLevel;

            foreach (LevelDefinition level in _levels)
            {
                if (level) return level;
            }

            return null;
        }
    }
}
