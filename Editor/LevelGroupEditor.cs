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

		private const string AccentField = "_accentColor";
		private const uint HashMultiplier = 31;
		private const string GroupFilter = "t:LevelGroup";
		private const string DefaultName = "Level Group.asset";
		private static readonly GUIContent AccentLabel = new("Accent Color", "Shared Inspector color, independent of display order.");
		private static readonly Color32[] Palette =
		{
			new(99, 147, 245, 255),
			new(46, 187, 162, 255),
			new(234, 167, 61, 255),
			new(166, 127, 235, 255),
			new(232, 115, 113, 255)
		};

		[MenuItem("Assets/Create/AweDev/Level Sequence/Level Group")]
		private static void CreateGroup()
		{
			LevelGroup group = CreateInstance<LevelGroup>();
			var used = AssetDatabase.FindAssets(GroupFilter)
				.Select(guid => AssetDatabase.LoadAssetAtPath<LevelGroup>(AssetDatabase.GUIDToAssetPath(guid)))
				.Where(asset => asset)
				.Select(asset => (Color32)GetAccent(asset))
				.ToList();
			int index = System.Array.FindIndex(Palette, color => !used.Contains(color));
			SerializedObject data = new(group);
			data.FindProperty(AccentField).colorValue = Palette[index >= 0 ? index : used.Count % Palette.Length];
			data.ApplyModifiedPropertiesWithoutUndo();
			ProjectWindowUtil.CreateAsset(group, DefaultName);
		}

		public static Color GetAccent(LevelGroup group)
		{
			if (group.AccentColor.a > 0f)
			{
				return group.AccentColor;
			}

			// Older groups have no serialized accent. Preview them without dirtying the asset.
			if (int.TryParse(group.GroupId, out int number) && number > 0)
			{
				return Palette[(number - 1) % Palette.Length];
			}

			string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(group));
			uint hash = 0;
			foreach (char digit in guid)
			{
				hash = unchecked(hash * HashMultiplier + digit);
			}
			return Palette[hash % Palette.Length];
		}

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
			EditorGUI.BeginChangeCheck();
			Color accent = EditorGUILayout.ColorField(AccentLabel, GetAccent(group), true, false, false);
			if (EditorGUI.EndChangeCheck())
			{
				accent.a = 1f;
				serializedObject.FindProperty(AccentField).colorValue = accent;
				serializedObject.ApplyModifiedProperties();
			}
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
					LevelGroupPreview.DrawRow(member, row, last: row + 1 == members.Length);
					row++;
				}
				return;
			}

			int assignedCount = _sequence.GetLevelsInGroup(group).Count();
			for (int index = 0; index < _sequence.levels.Count; index++)
			{
				LevelDefinition member = _sequence.levels[index];
				if (!member || member.Group != group)
				{
					continue;
				}
				LevelGroupPreview.DrawRow(member, row, index + 1, row + 1 == assignedCount);
				row++;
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
				LevelGroupPreview.DrawRow(member, row, last: row + 1 == outside.Length);
				row++;
			}
		}
	}
}
