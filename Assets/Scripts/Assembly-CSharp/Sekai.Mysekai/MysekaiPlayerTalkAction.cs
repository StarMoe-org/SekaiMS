using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.API;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Talk;
using Sekai.Mysekai.Timeline;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiPlayerTalkAction
	{
		private static void SendRoomAfterTalk(NPCAvatarPresenter presenter)
		{
			if (!MysekaiTutorialManager.IsTutorial)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCTalkEndRequest(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId, presenter.CharacterUnitId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayNPCController>.Instance.UpdateTalkingNPC(presenter.CharacterUnitId, null);
				presenter.SetEnableSyncTransformRotate(enable: true);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask OnClickPlayerTalkAction(NPCAvatarPresenter presenter)
		{
			if (!MysekaiTutorialManager.IsTutorial && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.HidePlayerInfo();
			}
			NPCAvatarAITalkData talkData = presenter.TalkData;
			if (talkData != null)
			{
				if (IsTutorialTalk(presenter))
				{
					if (IsOverwiteTalk(presenter))
					{
						presenter.TalkData.OnTutorialOverwiteTalk?.Invoke();
						return;
					}
					NPCActionStateType stateTypeForDecision = GetStateTypeForDecision(presenter);
					NPCAvatarPresenter presenter2;
					if (stateTypeForDecision != NPCActionStateType.Walk && stateTypeForDecision != NPCActionStateType.Idle)
					{
						presenter2 = presenter;
						if (stateTypeForDecision != NPCActionStateType.AutoMove && stateTypeForDecision != NPCActionStateType.Rest)
						{
							if (PlayableDefaultTalkId(presenter2))
							{
								await PlayTutorialDefaultTalk(presenter, sendReadTalkApi: false);
							}
							else if (!HasMasterCharacterTalk(presenter))
							{
								await PlayTutorialDefaultTalk(presenter, sendReadTalkApi: false);
							}
							else
							{
								await PlaySetTalk(presenter, sendReadTalkApi: false);
							}
							goto IL_1167;
						}
					}
					else
					{
						presenter2 = presenter;
					}
					await PlayTutorialDefaultTalk(presenter2, sendReadTalkApi: false);
				}
				else if (IsAfterEditLayoutTalk(presenter))
				{
					await PlayGeneralTalk(presenter);
				}
				else if (IsRandomWalk(presenter))
				{
					await PlayGeneralTalk(presenter);
				}
				else if (IsCommunicationWhileDoingWait(presenter))
				{
					await PlaySetTalk(presenter);
				}
				else if (IsCommonSomeCharacterWaiting(presenter))
				{
					await PlaySetTalk(presenter);
				}
				else if (IsPlayingSomeCharacterTalkFixture(presenter))
				{
					await PlaySomeCharacterTalkFixture(presenter);
				}
				else if (IsWaitingBirthdayParty(presenter))
				{
					if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday))
					{
						string birthDayLua = presenter.BirthDayLua;
						NPCAvatarPresenter[] array = new NPCAvatarPresenter[1];
						NPCAvatarPresenter nPCAvatarPresenter = presenter;
						if (nPCAvatarPresenter == null)
						{
							nPCAvatarPresenter = null;
						}
						array[0] = nPCAvatarPresenter;
						await PlayAsync("mysekai/talk/scenario/talk", birthDayLua, array);
					}
					else
					{
						global::CP.LogUtility.LogError("誕生日が有効ではないのに誕生日の会話を再生しようとしました、汎用会話を再生します");
						await PlayGeneralTalk(presenter);
					}
				}
				else if (IsPlayingSingleCharacterFixtureTalk(presenter))
				{
					await PlaySetTalk(presenter);
				}
				else
				{
					NPCActionStateType stateTypeForDecision2 = GetStateTypeForDecision(presenter);
					NPCAvatarPresenter presenter3;
					if (stateTypeForDecision2 != NPCActionStateType.Walk && stateTypeForDecision2 != NPCActionStateType.Idle)
					{
						presenter3 = presenter;
						if (stateTypeForDecision2 != NPCActionStateType.AutoMove && stateTypeForDecision2 != NPCActionStateType.Rest)
						{
							if (IsPlayingNoneTalkFixtureAction(presenter3))
							{
								await PlayPlayingFixtureTalk(presenter);
							}
							else
							{
								NPCActionStateType stateTypeForDecision3 = GetStateTypeForDecision(presenter);
								if (stateTypeForDecision3 == NPCActionStateType.FixtureActionIdle)
								{
									await PlayPlayingFixtureTalk(presenter);
								}
								else
								{
									NPCActionStateType stateTypeForDecision4 = GetStateTypeForDecision(presenter);
									if (stateTypeForDecision4 != NPCActionStateType.Tweet)
									{
										await PlayGeneralTalk(presenter);
									}
									else
									{
										await PlaySetTalk(presenter);
									}
								}
							}
							goto IL_1167;
						}
					}
					else
					{
						presenter3 = presenter;
					}
					await PlayGeneralTalk(presenter3);
				}
			}
			else
			{
				await PlayGeneralTalk(presenter);
				SendRoomAfterTalk(presenter);
				return;
			}
			IL_1167:
			SendRoomAfterTalk(presenter);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ForceBirthdayPartyTalk([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty, int seq)
		{
			global::Sekai.ApiData.MasterBirthdayPartyScenario masterBirthdayScenario = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayScenario(masterBirthdayParty.id, seq);
			if (masterBirthdayScenario != null)
			{
				NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(masterBirthdayParty.gameCharacterUnitId);
				if (nPCAvatarPresenter != null)
				{
					await PlayAsync("mysekai/talk/scenario/talk", masterBirthdayScenario.lua, nPCAvatarPresenter);
				}
				else
				{
					global::CP.LogUtility.LogError("誕生日のカットシーンを再生しようとしましたが、キャラクターが見つかりませんでした。");
				}
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ForcePlayTutorialTalk(NPCAvatarPresenter presenter, int tutorialTalkId)
		{
			global::Sekai.ApiData.MasterMysekaiTutorialTalk masterMysekaiTutorialCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialCharacterTalk(tutorialTalkId);
			ChangeAvatarsStatusToTalk(presenter);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Talk);
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			list.Add(presenter.HipTransform);
			global::UnityEngine.Transform viewTransform = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform();
			list.Add(viewTransform);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ShowTalkCameraPosition, new global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData(MysekaiEventType.ShowTalkCameraPosition, list, viewTransform));
			if (masterMysekaiTutorialCharacterTalk != null)
			{
				await PlayAsync(masterMysekaiTutorialCharacterTalk.assetbundleName, masterMysekaiTutorialCharacterTalk.lua, presenter);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
			ChangeIdleState(presenter);
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PlayTutorialDefaultTalk(NPCAvatarPresenter presenter, bool sendReadTalkApi)
		{
			int defaultTutorialTalkId = presenter.GetAIModelForCreateTalk().DefaultTutorialTalkId;
			global::Sekai.ApiData.MasterMysekaiTutorialTalk masterMysekaiTutorialCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialCharacterTalk(defaultTutorialTalkId);
			if (masterMysekaiTutorialCharacterTalk != null)
			{
				ChangeAvatarsStatusToTalk(presenter);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Talk);
				global::UnityEngine.Vector3 vector = presenter.GetViewTransform().rotation.eulerAngles;
				global::UnityEngine.Vector3 backupRotation = vector;
				global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
				list.Add(presenter.HipTransform);
				global::UnityEngine.Transform transform = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.transform;
				list.Add(transform);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ShowTalkCameraPosition, new global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData(MysekaiEventType.ShowTalkCameraPosition, list, transform));
				await PlayAsync(masterMysekaiTutorialCharacterTalk.assetbundleName, masterMysekaiTutorialCharacterTalk.lua, presenter);
				if (sendReadTalkApi)
				{
					await SendAlreadyReadTalkAsync(presenter.TalkData.MasterMysekaiCharacterTalk.id);
				}
				if (presenter.TalkData.IsRestoreRotationAfterTalk)
				{
					presenter.DOLocalRotateAsync(backupRotation, default, global::DG.Tweening.RotateMode.Fast, 0.75f).Forget();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
				presenter.ChangeState(presenter.TalkData.TutorialNextActionStateType);
				presenter.HideEmoticonAsync().Forget();
				presenter.ResetFacial();
			}
		}

		private static bool PlayableDefaultTalkId(NPCAvatarPresenter presenter)
		{
			if (presenter.TalkData == null)
			{
				return false;
			}
			if (presenter.TalkData.MasterMysekaiTutorialTalk != null)
			{
				NPCActionStateType currentStateType = presenter.CurrentStateType;
				if ((uint)currentStateType < 10u && ((547u >> (int)currentStateType) & 1) != 0)
				{
					return true;
				}
				return (currentStateType == NPCActionStateType.Rest) | (currentStateType == NPCActionStateType.SomeCharacterCommunication);
			}
			return false;
		}

		private static bool IsOverwiteTalk(NPCAvatarPresenter presenter)
		{
			if (presenter.TalkData == null)
			{
				return false;
			}
			return presenter.TalkData.OnTutorialOverwiteTalk != null;
		}

		private static bool IsFreeWalkingTutorialTalk(NPCAvatarPresenter presenter)
		{
			if (presenter.TalkData == null)
			{
				return false;
			}
			return presenter.TalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.TutorialFreeWalking;
		}

		private static bool IsTutorialTalk(NPCAvatarPresenter presenter)
		{
			if (presenter.TalkData == null)
			{
				return false;
			}
			return MysekaiTutorialManager.IsTutorial;
		}

		private static bool HasMasterCharacterTalk(NPCAvatarPresenter presenter)
		{
			NPCAvatarAITalkData talkData = presenter.TalkData;
			if (talkData == null)
			{
				return false;
			}
			return talkData.MasterMysekaiCharacterTalk != null;
		}

		private static bool IsAfterEditLayoutTalk(NPCAvatarPresenter presenter)
		{
			return presenter.TalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.AfterEditLayout;
		}

		private static bool IsRandomWalk(NPCAvatarPresenter presenter)
		{
			return presenter.TalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.RandomWalk;
		}

		private static bool IsCommunicationWhileDoingWait(NPCAvatarPresenter presenter)
		{
			if (presenter.TalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.CommunicationWhileDoingWait)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList = presenter.TalkData.FixtureNpcActionLocateDataList;
				foreach (NPCAvatarPresenter nPCAvatarCharacter in presenter.TalkData.NPCAvatarCharacters)
				{
					NPCAvatarPresenter npc = nPCAvatarCharacter;
					NPCAvatarPresenter nPCAvatarPresenter = npc;
					if (nPCAvatarPresenter == null || nPCAvatarPresenter.TalkData == null)
					{
						continue;
					}
					global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = fixtureNpcActionLocateDataList.FirstOrDefault((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => npc.CharacterUnitId == data.gameCharacterUnitId);
					if (!fixtureNpcActionLocateData.Equals(null))
					{
						FixtureAttachPoint fixtureAttachPoint = presenter.TalkData.TargetFixture.ActionPoints[fixtureNpcActionLocateData.index];
						global::UnityEngine.Vector3 position = npc.Position;
						NPCAvatarAITalkData talkData = npc.TalkData;
						float x = talkData.TargetPosition.x;
						float y = talkData.TargetPosition.y;
						float z = talkData.TargetPosition.z;
						if ((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) < 0.1f)
						{
							list.Add(npc);
						}
					}
				}
				return list.Count == fixtureNpcActionLocateDataList.Count;
			}
			return false;
		}

		private static bool IsCommonSomeCharacterWaiting(NPCAvatarPresenter presenter)
		{
			if (presenter.TalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.CommonSomeCharacter)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = presenter.TalkData.NPCAvatarCharacters;
				if (nPCAvatarCharacters == null)
				{
					return false;
				}
				if (nPCAvatarCharacters.Count == 0)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>.Enumerator enumerator = nPCAvatarCharacters.GetEnumerator();
				int num;
				while (true)
				{
					global::UnityEngine.Vector3 position;
					NPCAvatarAITalkData talkData;
					try
					{
						if (enumerator.MoveNext())
						{
							if (enumerator.Current == null || enumerator.Current.TalkData == null)
							{
								num = 10;
								goto IL_027f;
							}
							position = enumerator.Current.Position;
							talkData = enumerator.Current.TalkData;
							if (talkData == null)
							{
								throw new global::System.NullReferenceException();
							}
							goto IL_01a8;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							num = 0;
							break;
						}
						throw;
					}
					num = 11;
					IL_027f:
					enumerator.Dispose();
					break;
					IL_01a8:
					float x = talkData.TargetPosition.x;
					float y = talkData.TargetPosition.y;
					float z = talkData.TargetPosition.z;
					if (!((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) >= 0.1f))
					{
						continue;
					}
					num = 10;
					goto IL_027f;
				}
				return num != 10;
			}
			return false;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PlaySomeCharacterTalkFixture(NPCAvatarPresenter presenter)
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.TryGetNPCFixtureTimelineData(presenter.CharacterUnitId, out var data))
			{
				return;
			}
			NPCAvatarPresenter mainCharacter = data.MainCharacter;
			if (mainCharacter == null)
			{
				return;
			}
			int id = mainCharacter.TalkData.MasterMysekaiCharacterTalk.id;
			int talkId = id;
			LogTalkDecision(presenter, "複数人家具反応", id);
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(talkId);
			if (ExistsCharacters(masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId))
			{
				NPCAvatarPresenter[] characters = GetAppearCharacters(masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId).ToArray();
				ChangeAvatarsStatusToTalk(characters);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Talk);
				PublishShowTalkCameraPosition(presenter, masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId);
				NPCAvatarPresenter nPCAvatarPresenter = characters.FirstOrDefault((NPCAvatarPresenter npc) =>
				{
					global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> nPCAvatarCharacters = npc.TalkData.NPCAvatarCharacters;
					return nPCAvatarCharacters != null && nPCAvatarCharacters.Count > 1;
				});
				if (nPCAvatarPresenter != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TweetUI, new TweetHUDEvent(MysekaiEventType.TweetUI, nPCAvatarPresenter.CharacterUnitId, "", state: false, null, nPCAvatarPresenter.CurrentSiteType));
				}
				NPCAvatarPresenter[] array = characters;
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						NPCAvatarPresenter nPCAvatarPresenter2 = array[(nint)num];
						if (nPCAvatarPresenter2.CurrentStateType == NPCActionStateType.Talk || nPCAvatarPresenter2.CurrentStateType == NPCActionStateType.FixtureActionIdle || nPCAvatarPresenter2.CurrentStateType == NPCActionStateType.FixtureAction)
						{
							nPCAvatarPresenter2.SetIKTarget(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.transform);
						}
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				await PlayAsync(masterMysekaiCharacterTalk, mainCharacter.TalkData.TargetFixture, characters);
				SendAlreadyReadTalkAsync(talkId).Forget();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
				ChangeAvatarsStatusToFixtureActionIdle(characters);
				data.Controller.ChangeLoopFlag(state: false);
			}
			else
			{
				global::UnityEngine.Debug.LogError("会話を始めようとしましたが、対象のキャラクターがいませんでした talkID: " + talkId);
			}
		}

		private static bool IsPlayingSomeCharacterTalkFixture(NPCAvatarPresenter presenter)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.TryGetNPCFixtureTimelineData(presenter.CharacterUnitId, out var data))
			{
				if (data.ActionPresenters.Count <= 1)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		private static bool IsWaitingFixtureTimelineState(NPCAvatarPresenter presenter)
		{
			return GetStateTypeForDecision(presenter) == NPCActionStateType.Tweet;
		}

		private static bool IsPlayingSingleCharacterFixtureTalk(NPCAvatarPresenter presenter)
		{
			if (presenter.TalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.SingleCharacterFixture)
			{
				NPCActionStateType stateTypeForDecision = GetStateTypeForDecision(presenter);
				return (stateTypeForDecision == NPCActionStateType.FixtureAction) | (stateTypeForDecision == NPCActionStateType.AutoMove);
			}
			return false;
		}

		private static bool IsWaitingBirthdayParty(NPCAvatarPresenter presenter)
		{
			return presenter.TalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.BirthdayParty;
		}

		private static bool IsPlayingFixtureState(NPCAvatarPresenter presenter)
		{
			return GetStateTypeForDecision(presenter) == NPCActionStateType.FixtureActionIdle;
		}

		private static bool IsPlayingNoneTalkFixtureAction(NPCAvatarPresenter presenter)
		{
			return presenter.TalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.NoneTalk;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PlayPlayingFixtureTalk(NPCAvatarPresenter presenter)
		{
			int talkId = MysekaiTalkUtility.LotteryGeneralTalkId(presenter);
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(talkId);
			if (masterMysekaiCharacterTalk == null)
			{
				return;
			}
			if (ExistsCharacters(masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId))
			{
				NPCAvatarPresenter[] characters = GetAppearCharacters(masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId).ToArray();
				AvatarDataStore instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance;
				if (instance is null)
				{
					throw new global::System.NullReferenceException();
				}
				NPCAvatarPresenter[] array = characters;
				if (array.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				PlayerAvatarPresenter player = instance.Player;
				if (player == null)
				{
					throw new global::System.NullReferenceException();
				}
				array[0].SetIKTarget(player.GetViewTransform());
				NPCAvatarPresenter[] array2 = characters;
				NPCAvatarPresenter nPCAvatarPresenter = array2[0];
				if (nPCAvatarPresenter.IsEnableTalkIK)
				{
					nPCAvatarPresenter.SetIKEnabled(isOn: true);
					array2 = characters;
				}
				ChangeAvatarsStatusToTalk(array2);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Talk);
				PublishShowTalkCameraPosition(presenter, masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId);
				await PlayAsync(masterMysekaiCharacterTalk, presenter.TalkData.TargetFixture, characters);
				SendAlreadyReadTalkAsync(talkId).Forget();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
				characters[0].SetIKTarget(null);
				characters[0].SetIKEnabled(isOn: false);
				characters[0].ChangeState(NPCActionStateType.FixtureActionIdle);
			}
			else
			{
				global::UnityEngine.Debug.LogError("会話を始めようとしましたが、対象のキャラクターがいませんでした talkID: " + talkId);
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PlaySetTalk(NPCAvatarPresenter presenter, bool sendReadTalkApi = true)
		{
			int id = presenter.TalkData.MasterMysekaiCharacterTalk.id;
			int talkId = id;
			LogTalkDecision(presenter, "設定会話", id);
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(talkId);
			if (ExistsCharacters(masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId))
			{
				NPCAvatarPresenter[] characters = GetAppearCharacters(masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId).ToArray();
				ChangeAvatarsStatusToTalk(characters);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Talk);
				PublishShowTalkCameraPosition(presenter, masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId);
				await PlayAsync(masterMysekaiCharacterTalk, presenter.TalkData?.TargetFixture, characters);
				if (sendReadTalkApi)
				{
					await SendAlreadyReadTalkAsync(talkId);
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
				ChangeIdleState(characters);
			}
			else
			{
				global::CP.LogUtility.LogError("会話を始めようとしましたが、対象のキャラクターがいませんでした talkID: " + talkId);
			}
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PlayGeneralTalk(NPCAvatarPresenter presenter)
		{
			int talkId = MysekaiTalkUtility.LotteryGeneralTalkId(presenter);
			if (presenter.TalkData != null && presenter.TalkData.MasterMysekaiCharacterTalk != null && presenter.TalkData.NpcAvatarAITalkType == NPCAvatarAITalkType.Common)
			{
				MysekaiTalkData mysekaiTalkData = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList.FirstOrDefault((MysekaiTalkData data) =>
				{
					NPCAvatarPresenter nPCAvatarPresenter = presenter;
					return data.MysekaiMasterCharacterTalkId == nPCAvatarPresenter.TalkData.MasterMysekaiCharacterTalk.id;
				});
				if (mysekaiTalkData != null && MysekaiTalkUtility.IsGeneralTalk(mysekaiTalkData))
				{
					talkId = presenter.TalkData.MasterMysekaiCharacterTalk.id;
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(talkId);
			if (masterMysekaiCharacterTalk != null)
			{
				if (ExistsCharacters(masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId))
				{
					NPCAvatarPresenter[] characters = GetAppearCharacters(masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId).ToArray();
					ChangeAvatarsStatusToTalk(characters);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Talk);
					PublishShowTalkCameraPosition(presenter, masterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId);
					await PlayAsync(masterMysekaiCharacterTalk, null, characters);
					SendAlreadyReadTalkAsync(talkId).Forget();
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
					ChangeIdleState(characters);
				}
				else
				{
					global::UnityEngine.Debug.LogError("会話を始めようとしましたが、対象のキャラクターがいませんでした talkID: " + talkId);
				}
			}
		}

		private static bool IsGeneralTalkState(NPCAvatarPresenter presenter)
		{
			NPCActionStateType stateTypeForDecision = GetStateTypeForDecision(presenter);
			if (stateTypeForDecision != NPCActionStateType.Idle && stateTypeForDecision != NPCActionStateType.Walk)
			{
				return (stateTypeForDecision == NPCActionStateType.Rest) | (stateTypeForDecision == NPCActionStateType.AutoMove);
			}
			return true;
		}

		private static void LogTalkDecision(NPCAvatarPresenter presenter, string branch, int talkId)
		{
		}

		private static NPCActionStateType GetStateTypeForDecision(NPCAvatarPresenter presenter)
		{
			if (presenter.CurrentStateType == NPCActionStateType.Talk)
			{
				return presenter.BeforeStateType;
			}
			return presenter.CurrentStateType;
		}

		private static bool ExistsCharacters(int masterTalkMysekaiCharacterTalkTermId)
		{
			return MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(masterTalkMysekaiCharacterTalkTermId).All((int characterType) => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Any((NPCAvatarPresenter npc) => npc.CharacterUnitId == characterType));
		}

		public static void ChangeIdleState(params NPCAvatarPresenter[] npcs)
		{
			if (npcs.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				NPCAvatarPresenter nPCAvatarPresenter = npcs[(nint)num];
				if (nPCAvatarPresenter != null)
				{
					ChangeStateBasedOnBeforeState(nPCAvatarPresenter);
					nPCAvatarPresenter.HideEmoticonAsync().Forget();
					nPCAvatarPresenter.ResetFacial();
				}
				if (num + 1L >= npcs.Length)
				{
					break;
				}
				num++;
			}
		}

		public static void ChangeStateBasedOnBeforeState(NPCAvatarPresenter npc)
		{
			npc.ChangeState(((uint)(npc.BeforeStateType + -11) < 2u) ? NPCActionStateType.FixtureActionIdle : NPCActionStateType.Idle);
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PlayAsync(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMySekaiTalk, FixtureController targetFixture, params NPCAvatarPresenter[] characterArray)
		{
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiTalk);
			ScreenLayerMysekaiTalk talkUI = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiTalk>(global::Sekai.MenuScreenType.MysekaiTalk);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)talkUI.ScreenLayerState > 2u);
			talkUI.ResetTexts();
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player == null)
			{
				return;
			}
			global::UnityEngine.Transform iKTarget = player.GetViewTransform();
			if (targetFixture != null && !global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixtureCharacter2ds(targetFixture.FixtureId).IsNullOrEmpty())
			{
				iKTarget = targetFixture.ViewObject.transform;
			}
			if (characterArray.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					characterArray[(nint)num].SetIKTarget(iKTarget);
					if (num2 + 1 >= characterArray.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			using (global::Sekai.Mysekai.Talk.MySekaiTalkEngine mysekaiEngine = new global::Sekai.Mysekai.Talk.MySekaiTalkEngine())
			{
				await mysekaiEngine.InitializeInMysekaiAsync(talkUI, characterArray, masterMySekaiTalk, targetFixture);
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::Sekai.ScreenManager.Instance.IsUILayerWorking);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::Sekai.ScreenManager.Instance.IsPlayFading);
			global::Sekai.ScreenManager.Instance.BackUIScreen();
		}

		private static async global::Cysharp.Threading.Tasks.UniTask PlayAsync(string assetBundleName, string lua, params NPCAvatarPresenter[] characterArray)
		{
			ChangeAvatarsStatusToTalk(characterArray);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Talk);
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiTalk);
			ScreenLayerMysekaiTalk talkUI = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiTalk>(global::Sekai.MenuScreenType.MysekaiTalk);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)talkUI.ScreenLayerState > 2u);
			talkUI.ResetTexts();
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			list.AddRange(characterArray.Select((NPCAvatarPresenter npc) => npc.HipTransform));
			global::UnityEngine.Transform viewTransform = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform();
			list.Add(viewTransform);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ShowTalkCameraPosition, new global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData(MysekaiEventType.ShowTalkCameraPosition, list, viewTransform));
			global::Sekai.Mysekai.Talk.MySekaiTalkEngine mysekaiEngine = new global::Sekai.Mysekai.Talk.MySekaiTalkEngine();
			try
			{
				await mysekaiEngine.InitializeAsync(talkUI, characterArray.ToList(), assetBundleName, lua, null);
			}
			finally
			{
				((global::System.IDisposable)mysekaiEngine)?.Dispose();
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::Sekai.ScreenManager.Instance.IsUILayerWorking);
			global::Sekai.ScreenManager.Instance.BackUIScreen();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
			if (characterArray.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					NPCAvatarPresenter nPCAvatarPresenter = characterArray[(nint)num];
					nPCAvatarPresenter.HideEmoticonAsync().Forget();
					nPCAvatarPresenter.ResetFacial();
					if (num2 + 1 >= characterArray.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			ChangeIdleState(characterArray);
		}

		private static async global::Cysharp.Threading.Tasks.UniTask SendAlreadyReadTalkAsync(int masterMySekaiTalkId)
		{
			if (MysekaiTutorialManager.IsTutorial || !global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner() || !NPCAvatarModel.EnableSendReadAPI)
			{
				return;
			}
			global::Sekai.ApiData.UserMysekaiCharacterTalkReadResponse userMysekaiCharacterTalkReadResponse = await new global::Sekai.Mysekai.API.NPCTalkFinishReadService().ExecuteTalkReadTalkApi(masterMySekaiTalkId);
			if (userMysekaiCharacterTalkReadResponse != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.MarkTalkAsRead(masterMySekaiTalkId);
				if (userMysekaiCharacterTalkReadResponse.obtainedResources.IsNullOrEmpty())
				{
					return;
				}
				{
					foreach (global::Sekai.UserResource obtainedResource in userMysekaiCharacterTalkReadResponse.obtainedResources)
					{
						MysekaiResourceUtility.NoticeCollectItem(obtainedResource.resourceType, obtainedResource.resourceId, obtainedResource.quantity);
					}
					return;
				}
			}
			global::CP.LogUtility.LogError("masterMySekaiTalkIdに該当するデータがありませんでした ID:。" + masterMySekaiTalkId);
		}

		private static void ChangeAvatarsStatusToTalk(params NPCAvatarPresenter[] presenters)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Talk);
			if (presenters.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				presenters[(nint)num].ChangeState(NPCActionStateType.Talk);
				if (num2 + 1 >= presenters.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private static void ChangeAvatarsStatusToFixtureActionIdle(global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> presenters)
		{
			foreach (NPCAvatarPresenter presenter in presenters)
			{
				presenter.SetIKTarget(null);
				presenter.ChangeState(NPCActionStateType.FixtureActionIdle);
			}
		}

		private static global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.NPCAvatarPresenter> GetAppearCharacters(int characterGroupId)
		{
			global::System.Collections.Generic.IEnumerable<int> characterTypes = MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(characterGroupId);
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.Where((NPCAvatarPresenter npc) => characterTypes.Contains(npc.CharacterUnitId));
		}

		private static void PublishShowTalkCameraPosition(NPCAvatarPresenter presenter, int mysekaiGameCharacterUnitGroupId)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = (from character in GetAppearCharacters(mysekaiGameCharacterUnitGroupId).ToArray()
				select character.HipTransform).ToList();
			global::UnityEngine.Transform viewTransform = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform();
			list.Add(viewTransform);
			NPCAvatarAITalkData talkData = presenter.TalkData;
			if (talkData != null)
			{
				FixtureController targetFixture = talkData.TargetFixture;
				if (targetFixture == null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ShowTalkCameraPosition, new global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData(MysekaiEventType.ShowTalkCameraPosition, list, viewTransform));
					return;
				}
				if (((global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixtureCharacter2ds(targetFixture.FixtureId).Any() ? 1 : 0) & ((presenter.CurrentStateType == NPCActionStateType.FixtureActionIdle) ? 1 : (((presenter.CurrentStateType == NPCActionStateType.FixtureAction) ? 1 : 0) & 1))) == 0)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ShowTalkCameraPosition, new global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData(MysekaiEventType.ShowTalkCameraPosition, list, viewTransform));
					return;
				}
				list.Add(targetFixture.ViewObject.transform);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ShowTalkCameraPosition, new global::Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData(MysekaiEventType.ShowTalkCameraPosition, list, viewTransform));
		}
	}
}
