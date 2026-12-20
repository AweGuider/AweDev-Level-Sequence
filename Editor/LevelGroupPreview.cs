using System;
using System.Collections.Generic;
using System.Linq;

using UnityEditor;
using UnityEngine;

namespace AweDev.LevelSequence.Editor
{
	public sealed class LevelGroupPreview
	{
		public const float RowHeight = 44f;
		private static readonly string[] Views = { "Sequence", "Group preview" };
		private const float IndexWidth = 34f;
		private const float PreviewRowHeight = 28f;
		private const float NarrowInspector = 300f;
		private const float SummaryHeight = 40f;
		private const float MetricCount = 3f;
		private const float MetricLineStep = 17f;
		private const float CellPadding = 8f;
		private const float VerticalPadding = 5f;
		private const float Gap = 6f;
		private const float RowSpacing = 2f;
		private const float Inset = 4f;
		private const float TitleInset = 10f;
		private const float TitleFraction = 0.42f;
		private const float Half = 0.5f;
		private const float HueStep = 0.618034f;
		private const float Saturation = 0.62f;
		private const string PlayableLabel = "Playable";
		private const string LevelsLabel = "Levels";
		private const string GroupsLabel = "Groups";
		private const string UngroupedLabel = "Ungrouped";
		private const string PositionFormat = "00";
		private const float StripeWidth = 3f;
		private const float ButtonWidth = 50f;
		private const float CountWidth = 36f;
		private const int BandPeriod = 2;
		private const float DarkThemeValue = 0.93f;
		private const float LightThemeValue = 0.64f;
		private const float DarkThemeTint = 0.08f;
		private const float LightThemeTint = 0.12f;
		private static readonly Color DividerColor = new(0.5f, 0.5f, 0.5f, 0.45f);
		private static readonly Color DarkBand = new(0f, 0f, 0f, 0.14f);
		private static readonly Color LightBand = new(0f, 0f, 0f, 0.06f);

		private readonly HashSet<LevelGroup> _collapsed = new();
		private GUIStyle _countStyle;
		private GUIStyle _headerStyle;
		private int _view;

		public bool Draw(LevelSequence sequence, Func<LevelDefinition, bool> include = null)
		{
			var entries = sequence.levels.Select((level, index) => new { Level = level, Position = index + 1 })
				.Where(entry => entry.Level && (include == null || include(entry.Level))).ToArray();
			int ungrouped = entries.Count(entry => !entry.Level.Group);
			LevelGroup[] groups = sequence.GetGroups().Where(group => entries.Any(entry => entry.Level.Group == group)).ToArray();
			_view = GUILayout.Toolbar(_view, Views);
			DrawSummary(entries.Length, groups.Length, ungrouped, include != null);
			if (_view == 0)
			{
				return false;
			}

			DrawPositionHint();
			foreach (LevelGroup group in groups)
			{
				var members = entries.Where(entry => entry.Level.Group == group).ToArray();
				if (!DrawHeader(group, members.Length))
				{
					continue;
				}
				for (int index = 0; index < members.Length; index++)
				{
					DrawRow(members[index].Level, index, members[index].Position);
				}
				EditorGUILayout.Space(Gap);
			}

			if (ungrouped > 0)
			{
				EditorGUILayout.LabelField(groups.Length == 0 ? "Sequence order" : UngroupedLabel, EditorStyles.boldLabel);
				if (include != null && groups.Length > 0)
				{
					EditorGUILayout.HelpBox("These levels are hidden in the grouped menu.", MessageType.Warning);
				}
				int row = 0;
				foreach (var entry in entries.Where(item => !item.Level.Group))
				{
					DrawRow(entry.Level, row++, entry.Position);
				}
			}

			return true;
		}

		private static void DrawSummary(int levels, int groups, int ungrouped, bool playable)
		{
			EditorGUILayout.Space(VerticalPadding);
			if (EditorGUIUtility.currentViewWidth < NarrowInspector)
			{
				EditorGUILayout.LabelField(playable ? PlayableLabel : LevelsLabel, levels.ToString());
				EditorGUILayout.LabelField(GroupsLabel, groups.ToString());
				EditorGUILayout.LabelField(UngroupedLabel, ungrouped.ToString());
				EditorGUILayout.Space(VerticalPadding);
				return;
			}

			Rect strip = EditorGUILayout.GetControlRect(false, SummaryHeight);
			GUI.Box(strip, GUIContent.none, EditorStyles.helpBox);
			float width = strip.width / MetricCount;
			DrawMetric(strip.x, playable ? PlayableLabel : LevelsLabel, levels);
			DrawMetric(strip.x + width, GroupsLabel, groups);
			DrawMetric(strip.x + width + width, UngroupedLabel, ungrouped);
			EditorGUILayout.Space(VerticalPadding);

			void DrawMetric(float x, string label, int value)
			{
				if (x > strip.x)
				{
					EditorGUI.DrawRect(new Rect(x, strip.y + Gap, 1f, strip.height - Gap - Gap), DividerColor);
				}
				Rect cell = new(x + CellPadding, strip.y + RowSpacing, width - CellPadding - RowSpacing, EditorGUIUtility.singleLineHeight);
				GUI.Label(cell, label, EditorStyles.label);
				cell.y += MetricLineStep;
				GUI.Label(cell, value.ToString(), EditorStyles.boldLabel);
			}
		}

		private bool DrawHeader(LevelGroup group, int count)
		{
			Rect header = EditorGUILayout.GetControlRect(false, PreviewRowHeight);
			DrawStripe(header, group);
			Rect button = new(header.xMax - ButtonWidth - Inset, header.y + VerticalPadding, ButtonWidth, EditorGUIUtility.singleLineHeight);
			if (GUI.Button(button, new GUIContent("Select", "Select the group asset"), EditorStyles.miniButton))
			{
				SelectAsset(group);
			}

			Rect total = new(button.x - CountWidth - Gap, button.y, CountWidth, button.height);
			_countStyle ??= new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleRight };
			GUI.Label(total, count.ToString(), _countStyle);
			Rect title = new(header.x + TitleInset, button.y, Mathf.Max(0f, total.x - header.x - TitleInset), button.height);
			_headerStyle ??= new GUIStyle(EditorStyles.foldout) { fontStyle = FontStyle.Bold };
			bool expanded = EditorGUI.Foldout(title, !_collapsed.Contains(group), group.DisplayName, true, _headerStyle);
			if (expanded)
			{
				_collapsed.Remove(group);
			}
			else
			{
				_collapsed.Add(group);
			}
			return expanded;
		}

		internal static void DrawPositionHint()
		{
			EditorGUILayout.LabelField("Read-only   |   Sequence positions", EditorStyles.label);
			EditorGUILayout.Space(RowSpacing);
		}

		internal static void DrawRow(LevelDefinition level, int rowIndex, int position = 0)
		{
			Rect row = EditorGUILayout.GetControlRect(false, PreviewRowHeight);
			if (rowIndex % BandPeriod == 0)
			{
				EditorGUI.DrawRect(row, EditorGUIUtility.isProSkin ? DarkBand : LightBand);
			}

			float height = EditorGUIUtility.singleLineHeight;
			float y = row.center.y - height * Half;
			float left = row.x + Gap;
			if (position > 0)
			{
				GUI.Label(new Rect(left, y, IndexWidth, height), position.ToString(PositionFormat), EditorStyles.label);
				left += IndexWidth;
			}

			float available = Mathf.Max(0f, row.xMax - left - Gap);
			float split = available * TitleFraction;
			string title = string.IsNullOrWhiteSpace(level.displayName) ? level.name : level.displayName;
			GUI.Label(new Rect(left, y, Mathf.Max(0f, split - Gap), height), new GUIContent(title, title), EditorStyles.label);
			Rect field = new(left + split, y, available - split, height);
			GUIContent asset = new(level.name, AssetPreview.GetMiniThumbnail(level), AssetDatabase.GetAssetPath(level));
			EditorGUIUtility.AddCursorRect(field, MouseCursor.Link);
			if (GUI.Button(field, asset, EditorStyles.objectField))
			{
				SelectAsset(level);
			}
		}

		private static void SelectAsset(UnityEngine.Object asset)
		{
			Selection.activeObject = asset;
			EditorGUIUtility.PingObject(asset);
		}

		public static void DrawMembership(Rect row, LevelDefinition level)
		{
			if (!level)
			{
				return;
			}
			LevelGroup group = level.Group;
			if (group)
			{
				Rect highlight = row;
				highlight.xMin -= Gap;
				DrawStripe(highlight, group);
			}

			Rect label = new(row.x + IndexWidth, row.y + EditorGUIUtility.singleLineHeight + Inset,
				Mathf.Max(0f, row.width - IndexWidth), EditorGUIUtility.singleLineHeight);
			if (!group)
			{
				using (new EditorGUI.DisabledScope(true))
				{
					GUI.Label(label, UngroupedLabel, EditorStyles.label);
				}
				return;
			}

			GUIContent content = new(group.DisplayName, $"Group order {group.Order}. Click to select {group.name}.");
			EditorGUIUtility.AddCursorRect(label, MouseCursor.Link);
			if (GUI.Button(label, content, EditorStyles.label))
			{
				SelectAsset(group);
			}
		}

		private static void DrawStripe(Rect rect, LevelGroup group)
		{
			if (Event.current.type != EventType.Repaint)
			{
				return;
			}
			float hue = Mathf.Repeat(group.Order * HueStep, 1f);
			Color color = Color.HSVToRGB(hue, Saturation, EditorGUIUtility.isProSkin ? DarkThemeValue : LightThemeValue);
			EditorGUI.DrawRect(new Rect(rect.x, rect.y + RowSpacing, StripeWidth, rect.height - RowSpacing - RowSpacing), color);
			color.a = EditorGUIUtility.isProSkin ? DarkThemeTint : LightThemeTint;
			EditorGUI.DrawRect(
				new Rect(rect.x + StripeWidth, rect.y + RowSpacing, rect.width - StripeWidth, rect.height - RowSpacing - RowSpacing),
				color);
		}
	}
}
