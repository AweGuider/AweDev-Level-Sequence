using System.Linq;

using UnityEditor;
using UnityEngine;

namespace AweDev.LevelSequence.Editor
{
	[CustomEditor(typeof(LevelGroup))]
	public sealed class LevelGroupEditor : UnityEditor.Editor
	{
		private const float SectionSpace = 8f;
		private const float ListSpace = 4f;
		private const float FoldoutSpace = 6f;
		private const string LevelFilter = "t:LevelDefinition";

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
			_levels = AssetDatabase.FindAssets(LevelFilter)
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
			EditorGUILayout.Space(SectionSpace);
			EditorGUILayout.LabelField($"Assigned levels ({members.Length})", EditorStyles.boldLabel);
			_sequence = (LevelSequence)EditorGUILayout.ObjectField(
				new GUIContent("Sequence", "Filters this list only. Clear to see all assignments."),
				_sequence, typeof(LevelSequence), false);

			if (members.Length == 0)
			{
				EditorGUILayout.HelpBox("Assign this group on a Level Definition to see it here.", MessageType.Info);
				return;
			}

			EditorGUILayout.Space(ListSpace);
			int row = 0;
			if (!_sequence)
			{
				foreach (LevelDefinition member in members)
				{
					LevelGroupPreview.DrawRow(member, row++);
				}
				return;
			}

			LevelGroupPreview.DrawPositionHint();
			for (int index = 0; index < _sequence.levels.Count; index++)
			{
				LevelDefinition member = _sequence.levels[index];
				if (!member || member.Group != group)
				{
					continue;
				}
				LevelGroupPreview.DrawRow(member, row++, index + 1);
			}

			if (row == 0)
			{
				EditorGUILayout.LabelField("No assigned levels in this sequence.", EditorStyles.miniLabel);
			}

			LevelDefinition[] outside = members.Where(level => !_sequence.levels.Contains(level)).ToArray();
			if (outside.Length == 0)
			{
				return;
			}
			EditorGUILayout.Space(FoldoutSpace);
			_showOutside = EditorGUILayout.Foldout(_showOutside, $"Outside this sequence ({outside.Length})", true);
			if (!_showOutside)
			{
				return;
			}
			row = 0;
			foreach (LevelDefinition member in outside)
			{
				LevelGroupPreview.DrawRow(member, row++);
			}
		}
	}
}
