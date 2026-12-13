using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai.Timeline
{
	public static class FixtureTimelineFactory
	{
		private enum FixtureHeightType
		{
			None = -1,
			GROUND,
			LOW_TABLE,
			TABLE
		}

		private const int TIMEOUT_TIME = 30;

		private const int MAX_TIMEOUT_TIME = 100000000;

		public const float LOW_TABLE_HEIGHT = 0.22f;

		public const float TABLE_HEIGHT = 0.35f;

		public const string GROUND_SUFFIX = "-ground";

		public const string LOW_TABLE_SUFFIX = "-low";

		public static async global::Cysharp.Threading.Tasks.UniTask CreateFixtureTimelineForNPCAsync(string fixtureAssetBundleName, string fixtureTimelineAssetName, global::Sekai.Mysekai.FixtureController fixture, global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters, global::Sekai.Mysekai.NPCAvatarPresenter mainCharacter, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, bool startedFixtureTimelineOccured, global::System.Threading.CancellationToken ct, global::System.Action onEndCallback = null)
		{
			string text = TimelineExtractFixtureName(fixtureTimelineAssetName);
			string text2 = "mdl_" + text;
			if (fixture == null)
			{
				return;
			}
			string timelineFileName = fixtureTimelineAssetName;
			if (fixture.ViewObject == null)
			{
				return;
			}
			global::UnityEngine.Vector3 localPosition = fixture.ViewObject.transform.localPosition;
			int num;
			if (global::System.Math.Abs(localPosition.y) < float.Epsilon)
			{
				num = 0;
			}
			else if (global::System.Math.Abs(localPosition.y + -0.22f) < float.Epsilon)
			{
				num = 1;
			}
			else
			{
				if (!(global::System.Math.Abs(localPosition.y + -0.35f) < float.Epsilon))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"家具の高さが不正です。fixtureName:{fixture.Name} 高さ:{fixture.ViewObject.transform.localPosition.y}");
					return;
				}
				num = 2;
			}
			if (fixture.PutType == global::Sekai.MysekaiFixturePutType.put_target)
			{
				string text3 = num switch
				{
					2 => text, 
					1 => text + "-low", 
					_ => text + "-ground", 
				};
				if (text3.Any() && fixtureTimelineAssetName.Contains(text))
				{
					timelineFileName = fixtureTimelineAssetName.Replace(text, text3);
				}
			}
			NPCFixtureTimelineController fixtureTimelineController = new NPCFixtureTimelineController();
			await fixtureTimelineController.SetupAsync("mysekai/fixture_timeline/" + text2, timelineFileName, fixture, actionCharacters, mainCharacter, fixtureNpcActionLocateDataList, onEndCallback);
			NPCFixtureTimelineController nPCFixtureTimelineController = fixtureTimelineController;
			if (nPCFixtureTimelineController.IsInValid)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, fixtureTimelineController.ErrorMessage + "\n 指定した家具反応ができませんでした." + fixtureTimelineAssetName + ", Character: " + mainCharacter.Name);
			}
			else
			{
				await nPCFixtureTimelineController.MoveAndPlayTimelineAsync(30f, startedFixtureTimelineOccured, ct);
			}
		}

		public static string TimelineExtractFixtureName(string fixtureTimelineAssetName)
		{
			if (!string.IsNullOrEmpty(fixtureTimelineAssetName))
			{
				int num = fixtureTimelineAssetName.IndexOf('_');
				if (num == -1)
				{
					return string.Empty;
				}
				int num2 = fixtureTimelineAssetName.IndexOf('_', num + 1);
				if (num2 == -1)
				{
					return string.Empty;
				}
				int num3 = fixtureTimelineAssetName.IndexOf('_', num2 + 1);
				if (num3 == -1)
				{
					return string.Empty;
				}
				int num4 = fixtureTimelineAssetName.IndexOf('_', num3 + 1);
				if (num4 == -1)
				{
					return string.Empty;
				}
				return fixtureTimelineAssetName.Substring(num + 1, num4 + ~num);
			}
			return string.Empty;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ImmediateCreateFixtureTimelineForNPCAsync(string fixtureTimelineAssetBunleName, string fixtureTimelineAssetName, global::Sekai.Mysekai.FixtureController fixture, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> actionCharacters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, global::System.Threading.CancellationToken ct, global::System.Action onEndCallback = null)
		{
			NPCFixtureTimelineController fixtureTimelineController = new NPCFixtureTimelineController();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			list.AddRange(actionCharacters);
			await fixtureTimelineController.SetupAsync(fixtureTimelineAssetBunleName, fixtureTimelineAssetName, fixture, list, list.First(), fixtureNpcActionLocateDataList, onEndCallback, ct);
			NPCFixtureTimelineController nPCFixtureTimelineController = fixtureTimelineController;
			if (nPCFixtureTimelineController.IsInValid)
			{
				global::CP.LogUtility.LogError(nPCFixtureTimelineController.ErrorMessage);
				return;
			}
			nPCFixtureTimelineController.SkipTrackOffsetSanitize();
			await fixtureTimelineController.SetAndPlayTimelineAsync(100000000f, ct);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ImmediateCreateFixtureTimelineForWithoutNPCAsync(string fixtureTimelineAssetBunleName, string fixtureTimelineAssetName, global::Sekai.Mysekai.FixtureController fixture, global::System.Threading.CancellationToken ct, global::System.Action onEndCallback = null)
		{
			using NPCFixtureTimelineController fixtureTimelineController = new NPCFixtureTimelineController();
			await fixtureTimelineController.SetupWithoutNPCAsync(fixtureTimelineAssetBunleName, fixtureTimelineAssetName, fixture, onEndCallback, ct);
			NPCFixtureTimelineController nPCFixtureTimelineController = fixtureTimelineController;
			if (nPCFixtureTimelineController.IsInValid)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "指定した家具反応は家具に存在しませんでした" + fixtureTimelineAssetName);
				return;
			}
			nPCFixtureTimelineController.SkipTrackOffsetSanitize();
			await fixtureTimelineController.SetAndPlayTimelineWithoutNPCAsync(100000000f, ct);
		}
	}
}
