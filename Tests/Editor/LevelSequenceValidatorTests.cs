using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace AweDev.LevelSequence.Editor.Tests
{
    public class LevelSequenceValidatorTests
    {
		private const string LevelsField = "_levels";

        [Test]
        public void FindDuplicateLevelIds_ReturnsDuplicateGroups()
        {
            LevelDefinition first = CreateLevel("duplicate");
            LevelDefinition second = CreateLevel("duplicate");
            LevelSequence sequence = CreateSequence(first, second);

            List<DuplicateLevelIdGroup> groups = LevelSequenceValidator.FindDuplicateLevelIds(sequence);

            Assert.AreEqual(1, groups.Count);
            Assert.AreEqual("duplicate", groups[0].levelId);
            Assert.AreEqual(2, groups[0].levels.Count);
        }

        [Test]
        public void BuildReport_InvalidatesMissingScenePath()
        {
            LevelDefinition level = CreateLevel("missing-scene");
            LevelSequence sequence = CreateSequence(level);

            LevelSequenceBuildSettingsReport report = LevelSequenceBuildSettingsSync.BuildReport(sequence);

            Assert.AreEqual(1, report.invalidLevels.Count);
            Assert.That(report.invalidLevels[0].reason, Does.Contain("no scene path"));
        }

		[Test]
		public void GetAccent_ReorderingPreservesExistingAndCustomColors()
		{
			const string GroupIdField = "_groupId";
			const string OrderField = "_order";
			const string AccentField = "_accentColor";
			const int LaterOrder = 7;
			LevelGroup group = ScriptableObject.CreateInstance<LevelGroup>();
			try
			{
				SetPrivateField(group, GroupIdField, "1");
				Color previous = LevelGroupEditor.GetAccent(group);
				SetPrivateField(group, OrderField, LaterOrder);
				Assert.AreEqual(previous, LevelGroupEditor.GetAccent(group));
				SetPrivateField(group, AccentField, Color.magenta);
				SetPrivateField(group, OrderField, 1);
				Assert.AreEqual(Color.magenta, LevelGroupEditor.GetAccent(group));
			}
			finally
			{
				Object.DestroyImmediate(group);
			}
		}

		[Test]
		public void GetNavigation_UsesAssetIdentityAndCurrentSequenceOrder()
		{
			const string SharedId = "shared-id";
			const string LastId = "last";
			LevelDefinition first = CreateLevel(SharedId);
			LevelDefinition current = CreateLevel(SharedId);
			LevelDefinition last = CreateLevel(LastId);
			LevelSequence main = CreateSequence(first, current, last);
			LevelSequence demo = CreateSequence(current, first);
			try
			{
				var middle = LevelDefinitionEditor.GetNavigation(main, current);
				Assert.AreEqual(2, middle.Position);
				Assert.AreSame(first, middle.Previous);
				Assert.AreSame(last, middle.Next);

				var start = LevelDefinitionEditor.GetNavigation(demo, current);
				Assert.AreEqual(1, start.Position);
				Assert.IsNull(start.Previous);
				Assert.AreSame(first, start.Next);

				SetPrivateField(main, LevelsField, new List<LevelDefinition> { last, first, current });
				var end = LevelDefinitionEditor.GetNavigation(main, current);
				Assert.AreEqual(main.levels.Count, end.Position);
				Assert.AreSame(first, end.Previous);
				Assert.IsNull(end.Next);
			}
			finally
			{
				Object.DestroyImmediate(main);
				Object.DestroyImmediate(demo);
				Object.DestroyImmediate(first);
				Object.DestroyImmediate(current);
				Object.DestroyImmediate(last);
			}
		}

		[Test]
		public void GetNavigation_PreservesMissingSlotsAndHandlesAbsentAssets()
		{
			const string CurrentId = "current";
			const string OtherId = "other";
			LevelDefinition current = CreateLevel(CurrentId);
			LevelDefinition other = CreateLevel(OtherId);
			LevelSequence sequence = CreateSequence(other, null, current, null, other);
			try
			{
				var navigation = LevelDefinitionEditor.GetNavigation(sequence, current);
				Assert.AreEqual(3, navigation.Position);
				Assert.IsNull(navigation.Previous);
				Assert.IsNull(navigation.Next);

				SetPrivateField(sequence, LevelsField, new List<LevelDefinition> { current });
				Assert.AreEqual(0, LevelDefinitionEditor.GetNavigation(sequence, other).Position);
				Assert.AreEqual(0, LevelDefinitionEditor.GetNavigation(null, current).Position);
				Assert.AreEqual(0, LevelDefinitionEditor.GetNavigation(sequence, null).Position);
				var only = LevelDefinitionEditor.GetNavigation(sequence, current);
				Assert.AreEqual(1, only.Position);
				Assert.IsNull(only.Previous);
				Assert.IsNull(only.Next);
			}
			finally
			{
				Object.DestroyImmediate(sequence);
				Object.DestroyImmediate(current);
				Object.DestroyImmediate(other);
			}
		}

        private static LevelDefinition CreateLevel(string levelId)
        {
            LevelDefinition level = ScriptableObject.CreateInstance<LevelDefinition>();
            SetPrivateField(level, "_levelId", levelId);
            return level;
        }

        private static LevelSequence CreateSequence(params LevelDefinition[] levels)
        {
            LevelSequence sequence = ScriptableObject.CreateInstance<LevelSequence>();
            SetPrivateField(sequence, LevelsField, new List<LevelDefinition>(levels));
            return sequence;
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            FieldInfo fieldInfo = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(fieldInfo, $"Missing field {fieldName}.");
            fieldInfo.SetValue(target, value);
        }
    }
}
