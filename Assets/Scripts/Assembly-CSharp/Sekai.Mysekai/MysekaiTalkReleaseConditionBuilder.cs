using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public sealed class MysekaiTalkReleaseConditionBuilder
	{
		public string CreateReleaseConditionText([global::System.Diagnostics.CodeAnalysis.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, int fixtureCount)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] array = masterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions()?.ToArray();
			object arg;
			string format;
			if (array.IsNullOrEmpty())
			{
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件が存在しません";
			}
			else
			{
				if (IsAllPhenomenaCondition(array))
				{
					return CreateReleaseConditionTextForPhenomena(masterMysekaiCharacterTalk);
				}
				if (IsAllCharacterVisitCountCondition(array))
				{
					return CreateReleaseConditionTextForCharacterVisitCount(masterMysekaiCharacterTalk);
				}
				if (IsAllReadEventStoryEpisodeCondition(array))
				{
					return CreateReleaseConditionTextForReadEventStoryEpisode(masterMysekaiCharacterTalk);
				}
				if (IsAllUseFixtureCondition(array))
				{
					return CreateReleaseConditionTextForUseFixture(masterMysekaiCharacterTalk, fixtureCount);
				}
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件が不正です";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, string.Format(format, arg));
			return string.Empty;
		}

		private string CreateReleaseConditionTextForPhenomena([global::System.Diagnostics.CodeAnalysis.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] array = masterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions()?.ToArray();
			object arg;
			string format;
			if (array.IsNullOrEmpty())
			{
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件が存在しません";
			}
			else
			{
				if (IsAllPhenomenaCondition(array))
				{
					string text = string.Join(global::Sekai.WordingManager.Get("WORD_MYSEKAI_TALK_RELEASE_CONDITION_SEPARATOR"), array.Select((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition x) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(x.mysekaiCharacterTalkConditionTypeValue)?.name));
					string characterNames = GetCharacterNames(masterMysekaiCharacterTalk.AppearanceCharacterUnitIds);
					object[] array2 = new object[2] { text, null };
					if (characterNames != null)
					{
						array2[1] = characterNames;
						return global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_TALK_RELEASE_CONDITION_PHENOMENA_FORMAT", array2);
					}
					array2[1] = characterNames;
					return global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_TALK_RELEASE_CONDITION_PHENOMENA_FORMAT", array2);
				}
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件が天気ではありません";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, string.Format(format, arg));
			return string.Empty;
		}

		private string CreateReleaseConditionTextForCharacterVisitCount([global::System.Diagnostics.CodeAnalysis.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] array = masterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions()?.ToArray();
			object arg;
			string format;
			if (array.IsNullOrEmpty())
			{
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件が存在しません";
			}
			else if (IsAllCharacterVisitCountCondition(array))
			{
				int mysekaiCharacterTalkConditionTypeValue = array.First().mysekaiCharacterTalkConditionTypeValue;
				if (mysekaiCharacterTalkConditionTypeValue > 0)
				{
					string characterNames = GetCharacterNames(masterMysekaiCharacterTalk.AppearanceCharacterUnitIds);
					if (mysekaiCharacterTalkConditionTypeValue == 1)
					{
						object[] array2 = new object[1];
						if (characterNames != null)
						{
							array2[0] = characterNames;
							return global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_TALK_RELEASE_CONDITION_CHARACTER_VISIT_COUNT_ONCE_FORMAT", array2);
						}
						array2[0] = characterNames;
						return global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_TALK_RELEASE_CONDITION_CHARACTER_VISIT_COUNT_ONCE_FORMAT", array2);
					}
					object[] array3 = new object[2] { mysekaiCharacterTalkConditionTypeValue, null };
					if (characterNames != null)
					{
						array3[1] = characterNames;
						return global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_TALK_RELEASE_CONDITION_CHARACTER_VISIT_COUNT_FORMAT", array3);
					}
					array3[1] = characterNames;
					return global::Sekai.WordingManager.GetFormat("MSG_MYSEKAI_TALK_RELEASE_CONDITION_CHARACTER_VISIT_COUNT_FORMAT", array3);
				}
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件の来訪回数が不正です";
			}
			else
			{
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件がキャラクター来訪回数ではありません";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, string.Format(format, arg));
			return string.Empty;
		}

		private string CreateReleaseConditionTextForReadEventStoryEpisode([global::System.Diagnostics.CodeAnalysis.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] array = masterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions()?.ToArray();
			object arg;
			string format;
			if (array.IsNullOrEmpty())
			{
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件が存在しません";
			}
			else if (IsAllReadEventStoryEpisodeCondition(array))
			{
				int mysekaiCharacterTalkConditionTypeValue = array.First().mysekaiCharacterTalkConditionTypeValue;
				
				
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件に対応するイベントストーリーエピソードが存在しません";
			}
			else
			{
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件がイベントストーリーエピソード既読ではありません";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, string.Format(format, arg));
			return string.Empty;
		}

		private string CreateReleaseConditionTextForUseFixture([global::System.Diagnostics.CodeAnalysis.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, int fixtureCount)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] array = masterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions()?.ToArray();
			object arg;
			string format;
			if (array.IsNullOrEmpty())
			{
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件が存在しません";
			}
			else if (IsAllUseFixtureCondition(array))
			{
				global::Sekai.ApiData.MasterMysekaiFixture[] reactiveFixtureList = masterMysekaiCharacterTalk.GetReactiveFixtureList();
				if (!reactiveFixtureList.IsNullOrEmpty())
				{
					string characterNames = GetCharacterNames(masterMysekaiCharacterTalk.AppearanceCharacterUnitIds);
					object[] array2;
					string key;
					if (fixtureCount > 1)
					{
						array2 = new object[1];
						if (characterNames != null)
						{
							if (!(characterNames is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array2[0] = characterNames;
							key = "MSG_MYSEKAI_TALK_RELEASE_CONDITION_FIXTURE_MULTI_FORMAT";
						}
						else
						{
							array2[0] = characterNames;
							key = "MSG_MYSEKAI_TALK_RELEASE_CONDITION_FIXTURE_MULTI_FORMAT";
						}
					}
					else
					{
						array2 = new object[2];
						if (characterNames != null && !(characterNames is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array2[0] = characterNames;
						string name = reactiveFixtureList.First().name;
						if (name != null)
						{
							if (!(name is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array2[1] = name;
							key = "MSG_MYSEKAI_TALK_RELEASE_CONDITION_FIXTURE_SINGLE_FORMAT";
						}
						else
						{
							array2[1] = name;
							key = "MSG_MYSEKAI_TALK_RELEASE_CONDITION_FIXTURE_SINGLE_FORMAT";
						}
					}
					return global::Sekai.WordingManager.GetFormat(key, array2);
				}
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件に対応する家具が存在しません";
			}
			else
			{
				arg = masterMysekaiCharacterTalk.id;
				format = "masterMysekaiCharacterTalk:{0}の解放条件が家具使用ではありません";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, string.Format(format, arg));
			return string.Empty;
		}

		private bool IsAllPhenomenaCondition([global::System.Diagnostics.CodeAnalysis.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] conditions)
		{
			return conditions.All((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition x) => x.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_phenomena_id);
		}

		private bool IsAllCharacterVisitCountCondition([global::System.Diagnostics.CodeAnalysis.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] conditions)
		{
			return conditions.All((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition x) => x.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_character_visit_count);
		}

		private bool IsAllReadEventStoryEpisodeCondition([global::System.Diagnostics.CodeAnalysis.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] conditions)
		{
			return conditions.All((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition x) => x.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.read_event_story_episode_id);
		}

		private bool IsAllUseFixtureCondition([global::System.Diagnostics.CodeAnalysis.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition[] conditions)
		{
			return conditions.All((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition x) => x.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
		}

		private string GetCharacterNames(int[] characterUnitIds)
		{
			if (characterUnitIds.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "characterUnitIdsがnullまたは空です");
				return string.Empty;
			}
			return string.Join(global::Sekai.WordingManager.Get("WORD_MYSEKAI_TALK_RELEASE_CONDITION_SEPARATOR"), characterUnitIds.OrderBy((int x) => x).Select(global::Sekai.CharacterUtility.GetCharacterName));
		}
	}
}
