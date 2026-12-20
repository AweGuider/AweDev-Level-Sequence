using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AweDev.LevelSequence.Editor
{
    [CustomEditor(typeof(LevelGroup))]
    public sealed class LevelGroupEditor : UnityEditor.Editor
    {
        private LevelSequence _sequence;
        private LevelDefinition[] _levels;
        private bool _showOutside;

        private void OnEnable()
        {
            LevelSequenceEditorSettings.TryGetActiveLevelSequence(out _sequence, out _);
            Refresh();
            EditorApplication.projectChanged += Refresh;
            Undo.undoRedoPerformed += Refresh;
        }

        private void OnDisable()
        {
            EditorApplication.projectChanged -= Refresh;
            Undo.undoRedoPerformed -= Refresh;
        }

        private void Refresh()
        {
            _levels = AssetDatabase.FindAssets("t:LevelDefinition")
                .Select(guid => AssetDatabase.LoadAssetAtPath<LevelDefinition>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(level => level)
                .OrderBy(level => level.name)
                .ToArray();
            Repaint();
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            LevelGroup group = (LevelGroup)target;
            LevelDefinition[] members = _levels.Where(level => level && level.Group == group).ToArray();
            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField($"Assigned levels ({members.Length})", EditorStyles.boldLabel);
            _sequence = (LevelSequence)EditorGUILayout.ObjectField(
                new GUIContent("Sequence", "Filters this list only. Clear to see all assignments."),
                _sequence, typeof(LevelSequence), false);

            if (members.Length == 0)
            {
                EditorGUILayout.HelpBox("Assign this group on a Level Definition to see it here.", MessageType.Info);
                return;
            }

            if (!_sequence)
            {
                foreach (LevelDefinition member in members)
                {
                    DrawLink(member);
                }
                return;
            }

            int count = 0;
            for (int index = 0; index < _sequence.levels.Count; index++)
            {
                LevelDefinition member = _sequence.levels[index];
                if (!member || member.Group != group) continue;
                DrawLink(member, index + 1);
                count++;
            }

            if (count == 0)
            {
                EditorGUILayout.LabelField("No assigned levels in this sequence.", EditorStyles.miniLabel);
            }

            LevelDefinition[] outside = members.Where(level => !_sequence.levels.Contains(level)).ToArray();
            if (outside.Length == 0) return;
            _showOutside = EditorGUILayout.Foldout(_showOutside, $"Outside this sequence ({outside.Length})", true);
            if (!_showOutside) return;
            foreach (LevelDefinition member in outside)
            {
                DrawLink(member);
            }
        }

        internal static void DrawLink(LevelDefinition level, int position = 0)
        {
            string title = string.IsNullOrWhiteSpace(level.displayName) ? level.name : level.displayName;
            string label = position > 0 ? $"{position:00}   {title}" : title;
            GUIContent content = new(label, AssetDatabase.GetAssetPath(level));
            if (GUILayout.Button(content, EditorStyles.linkLabel))
            {
                Selection.activeObject = level;
                EditorGUIUtility.PingObject(level);
            }
        }
    }
}
