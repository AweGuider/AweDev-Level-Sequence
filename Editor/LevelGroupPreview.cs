using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AweDev.LevelSequence.Editor
{
    public sealed class LevelGroupPreview
    {
        public const float RowHeight = 44f;
        private static readonly string[] Views = { "Sequence", "Group preview" };
        private int _view;

        public bool Draw(LevelSequence sequence, Func<LevelDefinition, bool> include = null)
        {
            var entries = sequence.levels.Select((level, index) => new { Level = level, Position = index + 1 })
                .Where(entry => entry.Level && (include == null || include(entry.Level))).ToArray();
            int ungrouped = entries.Count(entry => !entry.Level.Group);
            LevelGroup[] groups = sequence.GetGroups().Where(group => entries.Any(entry => entry.Level.Group == group)).ToArray();
            _view = GUILayout.Toolbar(_view, Views);
            EditorGUILayout.LabelField($"{entries.Length} levels    {groups.Length} groups    {ungrouped} ungrouped", EditorStyles.miniLabel);
            if (_view == 0) return false;

            EditorGUILayout.HelpBox("Read-only preview. Numbers show positions in the original sequence.", MessageType.Info);
            foreach (LevelGroup group in groups)
            {
                var members = entries.Where(entry => entry.Level.Group == group).ToArray();
                Rect header = EditorGUILayout.GetControlRect();
                DrawStripe(header, group);
                header.xMin += 9f;
                if (GUI.Button(header, new GUIContent($"{group.DisplayName}  ({members.Length})", "Select group"), EditorStyles.boldLabel))
                {
                    Selection.activeObject = group;
                    EditorGUIUtility.PingObject(group);
                }

                foreach (var member in members)
                {
                    LevelGroupEditor.DrawLink(member.Level, member.Position);
                }
                EditorGUILayout.Space(6f);
            }

            if (ungrouped > 0)
            {
                EditorGUILayout.LabelField(groups.Length == 0 ? "Sequence order" : "Ungrouped", EditorStyles.boldLabel);
                if (include != null && groups.Length > 0)
                {
                    EditorGUILayout.HelpBox("These levels are hidden in the grouped menu.", MessageType.Warning);
                }
                foreach (var entry in entries.Where(item => !item.Level.Group))
                {
                    LevelGroupEditor.DrawLink(entry.Level, entry.Position);
                }
            }

            return true;
        }

        public static void DrawMembership(Rect row, LevelDefinition level)
        {
            if (!level) return;
            LevelGroup group = level.Group;
            if (group)
            {
                row.xMin -= 6f;
                DrawStripe(row, group);
            }

            Rect label = new(row.x + 8f, row.y + EditorGUIUtility.singleLineHeight + 4f, row.width - 8f, EditorGUIUtility.singleLineHeight);
            if (!group)
            {
                EditorGUI.LabelField(label, "Ungrouped", EditorStyles.miniLabel);
                return;
            }

            GUIContent content = new(group.DisplayName, $"Group order {group.Order}. Click to select {group.name}.");
            if (GUI.Button(label, content, EditorStyles.linkLabel))
            {
                Selection.activeObject = group;
                EditorGUIUtility.PingObject(group);
            }
        }

        private static void DrawStripe(Rect rect, LevelGroup group)
        {
            if (Event.current.type != EventType.Repaint) return;
            float hue = Mathf.Repeat(group.Order * 0.618034f, 1f);
            Color color = Color.HSVToRGB(hue, 0.62f, EditorGUIUtility.isProSkin ? 0.93f : 0.64f);
            EditorGUI.DrawRect(new Rect(rect.x, rect.y + 2f, 3f, rect.height - 4f), color);
            color.a = EditorGUIUtility.isProSkin ? 0.08f : 0.12f;
            EditorGUI.DrawRect(new Rect(rect.x + 3f, rect.y + 2f, rect.width - 3f, rect.height - 4f), color);
        }
    }
}
