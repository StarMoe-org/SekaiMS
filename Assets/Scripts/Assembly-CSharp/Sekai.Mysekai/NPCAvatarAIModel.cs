using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class NPCAvatarAIModel : INPCAvatarAIModel
	{
		private const float TUTORIAL_FIXTURE_ACTION_PERCENT = 50f;

		public const float GOAL_DISTANCE = 0.1f;

		public const float ACTION_POINT_GOAL_DISTANCE = 0.01f;

		public const float MOVEABLE_DISTANCE = 0.3f;

		private const int FIXTURE_COMMON_ACTION_WEIGHT = 20;

		public const float STOP_COLLIDER_DISTANCE = 0.1f;

		private ITalkCharacter _talkCharacter;

		private bool _tutorialForceOccurRandomMove;

		private float _lastPositionUpdateTime;

		private int _defaultTutorialTalkId;

		private NPCHFSMController _hfsmController;

		private NPCAvatarPresenter _hfsmPresenter;

		private NPCAvatarModel _hfsmModel;

		public int CharacterUnitId { get; private set; }

		public float UpdateInterval { get; private set; }

		public bool IsTalking { get; private set; }

		public bool IsOverPrioritySomeCharacter { get; private set; }

		public bool IsResting { get; private set; }

		public bool IsPhotoShotMode { get; private set; }

		public NPCAvatarAITalkData AITalkData { get; private set; }

		public NPCAvatarAITalkData PrevAITalkData { get; private set; }

		public NPCAvatarTweetStateType NpcAvatarTweetStateType { get; private set; }

		public NPCAvatarSomeCharacterCommunicationStateType NpcAvatarSomeCharacterCommunicationStateType { get; private set; }

		public int TweetId { get; private set; }

		public float LastTweetCompletedTime { get; private set; }

		public bool IsEnableGreeting { get; private set; }

		public global::Sekai.MysekaiSiteType CurrentSiteType { get; private set; }

		public NPCAvatarCommunicationWhileDoingWaitType CommunicationWhileDoingWaitType { get; private set; }

		public NPCAvatarInterruptData CanInterruptTalkData { get; private set; }

		public bool IsReCalcucatePathAndMove { get; private set; }

		public float PauseTime { get; private set; }

		public int DefaultTutorialTalkId => _defaultTutorialTalkId;

		public void SetHFSMController(NPCHFSMController controller, NPCAvatarPresenter presenter = null, NPCAvatarModel model = null)
		{
			_hfsmController = controller;
			_hfsmPresenter = presenter;
			_hfsmModel = model;
		}

		public void Setup(int characterUnitId, float updateInterval, float pauseMilliSeconds, ITalkCharacter talkCharacter)
		{
			_talkCharacter = talkCharacter;
			CharacterUnitId = characterUnitId;
			UpdateInterval = updateInterval;
			PauseTime = pauseMilliSeconds;
			IsEnableGreeting = true;
			CurrentSiteType = global::Sekai.MysekaiSiteType.home_site;
		}

		public void ForceUpdateObjectiveByImmediatelyFixtureTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				hfsmController.ForceTransitionToLower(new ImmediatelyTimelineLowerState(_hfsmPresenter, _hfsmModel, null, timelineAssetBundleName, timelineAssetName, fixtureUId, mainCharacter, npcAvatarPresenters, fixtureNpcActionLocateDataList));
				return;
			}
			Reset();
			UpdateObjectiveImmediattelyFixtureTimeline(timelineAssetBundleName, timelineAssetName, fixtureUId, mainCharacter, npcAvatarPresenters, fixtureNpcActionLocateDataList);
		}

		public void ForceUpdateCutSceneObjective()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				hfsmController.ForceTransitionToLower(new CutSceneLowerState(_hfsmPresenter, _hfsmModel, null));
				return;
			}
			Reset();
			UpdateCutSceneObjective();
		}

		private void UpdateCutSceneObjective()
		{
			Reset();
			SetAITalkData(NPCAvatarAITalkData.CreateCutSceneTalkData());
		}

		public void ForceUpdateGreetingObjective(NPCAvatarPresenter target)
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				hfsmController.ForceTransitionToLower(new GreetingLowerState(_hfsmPresenter, _hfsmModel, null));
				return;
			}
			Reset();
			UpdateGreetingObjective(target);
		}

		public void SetPhotoShotMode(bool isPhotoShotMode)
		{
			IsPhotoShotMode = isPhotoShotMode;
		}

		public void ForceUpdatePhotoShotObjective()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				hfsmController.ForceTransitionToLower(new PhotoShotLowerState(_hfsmPresenter, _hfsmModel, null));
				return;
			}
			Reset();
			IsPhotoShotMode = true;
			UpdatePhotoShotObjective();
		}

		public void ForceUpdateObjective()
		{
			if (!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				return;
			}
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				if (!IsOverPrioritySomeCharacter)
				{
					hfsmController.ForceInterrupt(NPCUpperStateType.RandomWalk);
				}
			}
			else
			{
				Reset();
				UpdateObjective();
			}
		}

		public void ForceUpdateGeneralTalkObjective()
		{
			if (!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				return;
			}
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				hfsmController.ForceInterrupt(NPCUpperStateType.MoveToNPC);
				return;
			}
			Reset();
			NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(CharacterUnitId);
			object[] args;
			string formatMessage;
			if (nPCAvatarPresenter != null)
			{
				int num = MysekaiTalkUtility.LotteryGeneralTalkId(nPCAvatarPresenter);
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(num);
				if (masterMysekaiCharacterTalk == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"強制的に会話を汎用会話にしようとしましたがtalkID: {num}は見つかりませんでした");
					return;
				}
				NPCAvatarAITalkData nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateGeneralTalkData(nPCAvatarPresenter.GetAIModelForCreateTalk(), masterMysekaiCharacterTalk, nPCAvatarPresenter);
				if (nPCAvatarAITalkData != null)
				{
					SetTweetId(masterMysekaiCharacterTalk);
					SetAITalkData(nPCAvatarAITalkData);
					SetCanInterruptTalkData(enable: true, NPCObjectiveType.Talk);
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "会話データが生成できませんでした";
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "NPCが見つかりませんでした";
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage, args);
		}

		public void SetSiteChangeObjective(NPCAvatarPresenter presenter)
		{
			if (_hfsmController != null)
			{
				global::UnityEngine.Vector3? currentSiteDoorPosition = GetCurrentSiteDoorPosition();
				if (currentSiteDoorPosition.HasValue)
				{
					_hfsmController.ForceInterruptWithUpperState(new ChangeSiteUpperState(_hfsmPresenter, _hfsmModel, currentSiteDoorPosition.Value));
				}
				return;
			}
			Reset();
			global::Sekai.MysekaiSiteType mysekaiSiteType = CurrentSiteType;
			if (mysekaiSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				if ((uint)(mysekaiSiteType + -1) <= 2u)
				{
					ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(CurrentSiteType);
					if (!global::CP.GameObjectUtility.IsNull(site))
					{
						SetAITalkData(NPCAvatarAITalkData.CreateCharacterChangeSiteTalkData(NPCAvatarAITalkType.ChangeSite, presenter, site.SiteView.Room.DoorActionPoint.position));
					}
				}
			}
			else
			{
				SetAITalkData(NPCAvatarAITalkData.CreateCharacterChangeSiteTalkData(NPCAvatarAITalkType.ChangeSite, presenter, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView().InsideDoorActionPoint.position));
			}
		}

		private global::UnityEngine.Vector3? GetCurrentSiteDoorPosition()
		{
			global::Sekai.MysekaiSiteType mysekaiSiteType = CurrentSiteType;
			global::UnityEngine.Vector3? result;
			if (mysekaiSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				if ((uint)(mysekaiSiteType + -1) <= 2u)
				{
					ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(CurrentSiteType);
					if (global::CP.GameObjectUtility.IsNull(site))
					{
						result = null;
					}
					else
					{
						global::UnityEngine.Vector3 position = site.SiteView.Room.DoorActionPoint.position;
						result = null;
						result = position;
					}
				}
				else
				{
					result = null;
				}
			}
			else
			{
				HouseView houseView = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView();
				if (global::CP.GameObjectUtility.IsNull(houseView))
				{
					result = null;
				}
				else
				{
					global::UnityEngine.Vector3 position = houseView.OutsideDoorActionPoint.position;
					result = null;
					result = position;
				}
			}
			return result;
		}

		private void UpdateObjectiveImmediattelyFixtureTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> characters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
		{
			Reset();
			FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(fixtureUId);
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline = new global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline();
			masterMysekaiCharacterTalkFixtureTimeline.id = 0;
			masterMysekaiCharacterTalkFixtureTimeline.assetbundleName = timelineAssetName;
			masterMysekaiCharacterTalkFixtureTimeline.groupId = 0;
			masterMysekaiCharacterTalkFixtureTimeline.mysekaiCharacterTalkActionPointId = 0;
			NPCAvatarAITalkData nPCAvatarAITalkData = NPCAvatarAITalkData.CreateImmediatelyTimelineTalkData(fixture, timelineAssetBundleName, timelineAssetName, mainCharacter, characters.ToList(), fixtureNpcActionLocateDataList, masterMysekaiCharacterTalkFixtureTimeline);
			SetTweetId(nPCAvatarAITalkData.MasterMysekaiCharacterTalk);
			SetAITalkData(nPCAvatarAITalkData);
		}

		public void UpdateObjectiveBirthdayParty(NPCAvatarPresenter targetCharacter)
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				hfsmController.ForceTransitionToLower(new BirthdayPartyLowerState(_hfsmPresenter, _hfsmModel, null, targetCharacter));
				return;
			}
			Reset();
			SetAITalkData(NPCAvatarAITalkData.CreateBirthdayTalkData(targetCharacter));
			SetCanInterruptTalkData(enable: true, NPCObjectiveType.BirthdayPartyWait);
		}

		private void UpdateObjective(MysekaiUniqueID fixtureUID)
		{
			FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(fixtureUID);
			if (fixture.GetMotionArea().IsOverlap)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"アクションエリアが重なっているため家具反応を実行できません. fixtureUID:{fixtureUID}");
				return;
			}
			int fixtureId = fixture.FixtureId;
			Reset();
			int id = MysekaiTalkUtility.LotteryTalkId(_talkCharacter, fixtureId);
			global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(id);
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterTalk.id);
			global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk someCharacterTalkTimeLine = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMysekaiTalkSomeCharacterTimeline().Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk timeline) =>
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = masterTalk;
				return timeline.mysekaiCharacterTalkId == masterMysekaiCharacterTalk.id;
			}).ToArray()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk timeline) =>
			{
				NPCAvatarAIModel nPCAvatarAIModel = this;
				return timeline.mainGameCharacterUnitId == nPCAvatarAIModel.CharacterUnitId;
			});
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId).FirstOrDefault();
			TweetId = masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkTweetId;
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterTimeline = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId).FirstOrDefault();
			global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk masterMysekaiCharacterTalkSomeCharacterTalk = someCharacterTalkTimeLine;
			NPCAvatarAITalkData aITalkData;
			if (masterMysekaiCharacterTalkSomeCharacterTalk != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters = GetNpcAvatarPresenters(masterMysekaiCharacterTalkSomeCharacterTalk);
				NPCAvatarPresenter nPCAvatarPresenter = npcAvatarPresenters.FirstOrDefault((NPCAvatarPresenter npc) =>
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk masterMysekaiCharacterTalkSomeCharacterTalk2 = someCharacterTalkTimeLine;
					return npc.CharacterUnitId == masterMysekaiCharacterTalkSomeCharacterTalk2.mainGameCharacterUnitId;
				});
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> list = MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(fixture, masterTalk.mysekaiGameCharacterUnitGroupId, masterTimeline);
				global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = list.Find((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => CharacterUnitId == data.index);
				aITalkData = NPCAvatarAITalkDataFactory.CreateSomeCharacterFixtureTimelineAITalkData(nPCAvatarPresenter.CharacterUnitId, fixture, fixtureNpcActionLocateData.index, masterTalk, masterMysekaiCharacterTalkPreActionByTalkId, nPCAvatarPresenter, npcAvatarPresenters, someCharacterTalkTimeLine, list);
			}
			else
			{
				aITalkData = NPCAvatarAITalkDataFactory.CreateFixtureAITalkData(fixtureNpcActionLocateDataList: MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(fixture, masterTalk.mysekaiGameCharacterUnitGroupId, masterTimeline), aiModel: this, targetFixture: fixture, masterTalk: masterTalk, masterPreAction: masterMysekaiCharacterTalkPreActionByTalkId, character: _talkCharacter, isImmediatelyPlayTimeline: false);
			}
			SetAITalkData(aITalkData);
		}

		public void ChangeFixtureCommonTalkObjective()
		{
			Reset();
			(bool, NPCAvatarAITalkData) tuple = NPCAvatarAITalkDataFactory.CreateCommonFixtureActionAITalkData(this, _talkCharacter);
			if (tuple.Item1)
			{
				SetTweetId(tuple.Item2.MasterMysekaiCharacterTalk);
				SetAITalkData(tuple.Item2);
			}
			SetCanInterruptTalkData(enable: true, NPCObjectiveType.Talk);
		}

		private void UpdateGreetingObjective(NPCAvatarPresenter target)
		{
			Reset();
			NPCAvatarAITalkData nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateGreetingTalkData(target);
			SetTweetId(nPCAvatarAITalkData.MasterMysekaiCharacterTalk);
			SetAITalkData(nPCAvatarAITalkData);
		}

		private void UpdatePhotoShotObjective()
		{
			Reset();
			SetAITalkData(NPCAvatarAITalkData.CreatePhotoShotTalkData());
		}

		private void UpdateObjective()
		{
			Reset();
			NPCAvatarAITalkData nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateAITalkData(this, _talkCharacter, 0);
			SetTweetId(nPCAvatarAITalkData.MasterMysekaiCharacterTalk);
			SetAITalkData(nPCAvatarAITalkData);
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> GetNpcAvatarPresenters(global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk someCharacterTalkTimeLine)
		{
			int[] array = someCharacterTalkTimeLine.GetMasterMysekaiCharacterTalk().GetMysekaiGameCharacterUnitGroup().GameCharacterUnitIds.ToArray();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					int characterUnitId = array[(nint)num];
					NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterUnitId);
					if (nPCAvatarPresenter != null)
					{
						list.Add(nPCAvatarPresenter);
					}
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		public void SetIsTalking(bool input)
		{
			IsTalking = input;
		}

		public void Reset()
		{
			CanInterruptTalkData = null;
			TweetId = 0;
			IsTalking = false;
			IsReCalcucatePathAndMove = true;
			IsResting = false;
			ResetAITalkData();
			NpcAvatarTweetStateType = NPCAvatarTweetStateType.Valid;
			NpcAvatarSomeCharacterCommunicationStateType = NPCAvatarSomeCharacterCommunicationStateType.Valid;
			CommunicationWhileDoingWaitType = NPCAvatarCommunicationWhileDoingWaitType.Valid;
			IsOverPrioritySomeCharacter = false;
		}

		public void SetTweetType(NPCAvatarTweetStateType type)
		{
			NpcAvatarTweetStateType = type;
			if (type == NPCAvatarTweetStateType.Done)
			{
				LastTweetCompletedTime = global::UnityEngine.Time.time;
			}
		}

		public void SetSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType type)
		{
			NpcAvatarSomeCharacterCommunicationStateType = type;
		}

		public void SetTweetId(int tweetId)
		{
			TweetId = tweetId;
		}

		public void SetTweetId(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk)
		{
			TweetId = ((masterTalk != null) ? (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterTalk.id)?.mysekaiCharacterTalkTweetId ?? 0) : 0);
		}

		public void SetGreeting(bool isGreeting)
		{
			IsEnableGreeting = isGreeting;
		}

		public void UpdateCurrentSiteType(global::Sekai.MysekaiSiteType siteType)
		{
			CurrentSiteType = siteType;
		}

		public void UpdateCommunicationWhileDoingWaitType(NPCAvatarCommunicationWhileDoingWaitType type)
		{
			CommunicationWhileDoingWaitType = type;
		}

		public void ForceUpdateSomeCharacterActionFixtureObjective(NPCAvatarAITalkData talkData)
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				hfsmController.ForceInterruptWithLowerStateOverride(NPCUpperStateType.MoveToFixture, (NPCUpperStateResult result) =>
				{
					NPCAvatarAIModel nPCAvatarAIModel = this;
					return new MultiFixtureActionLowerState(nPCAvatarAIModel._hfsmPresenter, nPCAvatarAIModel._hfsmModel, result);
				});
				return;
			}
			Reset();
			global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk talk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMysekaiTalkSomeCharacterTimeline().Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk timeline) =>
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = talkData.MasterMysekaiCharacterTalk;
				return timeline.mysekaiCharacterTalkId == masterMysekaiCharacterTalk.id;
			}).ToArray()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk timeline) =>
			{
				NPCAvatarPresenter mainNpcAvatarCharacter = talkData.MainNpcAvatarCharacter;
				return timeline.mainGameCharacterUnitId == mainNpcAvatarCharacter.CharacterUnitId;
			});
			int num = talkData.NPCAvatarCharacters.FindIndex((NPCAvatarPresenter character) =>
			{
				NPCAvatarAIModel nPCAvatarAIModel = this;
				return character.CharacterUnitId == nPCAvatarAIModel.CharacterUnitId;
			});
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList = talkData.FixtureNpcActionLocateDataList;
			if (fixtureNpcActionLocateDataList.Count > num)
			{
				global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = fixtureNpcActionLocateDataList[num];
				NPCAvatarAITalkData nPCAvatarAITalkData = talkData;
				int characterUnitId = CharacterUnitId;
				FixtureController targetFixture = nPCAvatarAITalkData.TargetFixture;
				NPCAvatarAITalkData nPCAvatarAITalkData2 = talkData;
				SetAITalkData(NPCAvatarAITalkDataFactory.CreateSomeCharacterFixtureTimelineAITalkData(masterTalk: nPCAvatarAITalkData2.MasterMysekaiCharacterTalk, mainNpcAvatarPresenter: nPCAvatarAITalkData2.MainNpcAvatarCharacter, npcAvatarPresenters: nPCAvatarAITalkData2.NPCAvatarCharacters, masterPreAction: nPCAvatarAITalkData2.TalkPreAction, fixtureNpcActionLocateDataList: nPCAvatarAITalkData2.FixtureNpcActionLocateDataList, characterUnitId: characterUnitId, targetFixture: targetFixture, actionPointIndex: fixtureNpcActionLocateData.index, talk: talk));
				return;
			}
			global::CP.LogUtility.LogError($"character_unit_id: {CharacterUnitId}のアクションポイントが見つかりませんでした。ロケートデータ数 {talkData.FixtureNpcActionLocateDataList.Count} <= {num}");
			foreach (global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData2 in talkData.FixtureNpcActionLocateDataList)
			{
				global::CP.LogUtility.LogError($"ロケートに登録されているキャラId: {fixtureNpcActionLocateData2.gameCharacterUnitId}");
			}
		}

		public void ForceUpdateCommunicationWhileDoingWaitObjective(NPCAvatarAITalkData talkData)
		{
			Reset();
			if (NPCAvatarAITalkDataFactory.TryCreateWaitingWithCommunicationTalkData(character: talkData.NPCAvatarCharacters.FirstOrDefault((NPCAvatarPresenter npc) => npc.CharacterUnitId == CharacterUnitId), masterTalk: talkData.MasterMysekaiCharacterTalk, targetFixture: talkData.TargetFixture, result: out var result))
			{
				SetAITalkData(result);
			}
		}

		private void SetAITalkData(NPCAvatarAITalkData talkData)
		{
			if (talkData != null)
			{
				AITalkData = talkData;
				if (AITalkData.TargetFixture != null)
				{
					AITalkData.TargetFixture.SetNPCOnlyTalkUsingFlag(isUsing: true, _talkCharacter.CharacterUnitId, AITalkData.NpcAvatarAITalkType);
				}
			}
			else
			{
				NPCAvatarPresenter character = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(CharacterUnitId);
				if (MysekaiTutorialManager.IsTutorial)
				{
					return;
				}
				global::Sekai.MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(CharacterUnitId);
				if (masterGameCharacterUnit == null)
				{
					return;
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, string.Format(arg1: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterGameCharacterUnit.gameCharacterId).FullName, format: "character_unit_id: {0} name: {1}の会話データがnullに設定されました。正しい会話データを設定してください", arg0: CharacterUnitId));
				int id = MysekaiTalkUtility.LotteryGeneralTalkId(character);
				AITalkData = NPCAvatarAITalkDataFactory.CreateGeneralTalkData(this, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(id), character);
			}
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCAITalkData(CharacterUnitId, NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload(talkData, TweetId));
			}
		}

		private void ResetAITalkData()
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = AITalkData;
			if (nPCAvatarAITalkData != null)
			{
				nPCAvatarAITalkData.TargetFixture?.SetNPCOnlyTalkUsingFlag(isUsing: false, _talkCharacter.CharacterUnitId, NPCAvatarAITalkType.None);
				NPCAvatarAITalkData nPCAvatarAITalkData2 = AITalkData;
				if (nPCAvatarAITalkData2 == null)
				{
					PrevAITalkData = AITalkData;
					AITalkData = null;
					return;
				}
				FixtureController targetFixture = nPCAvatarAITalkData2.TargetFixture;
				if (targetFixture == null)
				{
					PrevAITalkData = AITalkData;
					AITalkData = null;
					return;
				}
				targetFixture.ReleaseActionSlot(_talkCharacter.CharacterUnitId);
			}
			PrevAITalkData = AITalkData;
			AITalkData = null;
		}

		public void ClearAITalkData()
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = AITalkData;
			if (nPCAvatarAITalkData != null && nPCAvatarAITalkData.MasterMysekaiCharacterTalk != null)
			{
				PrevAITalkData = nPCAvatarAITalkData;
			}
			AITalkData = null;
			if (MysekaiTutorialManager.IsTutorial && _defaultTutorialTalkId != 0)
			{
				global::Sekai.ApiData.MasterMysekaiTutorialTalk masterMysekaiTutorialCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialCharacterTalk(_defaultTutorialTalkId);
				if (masterMysekaiTutorialCharacterTalk != null)
				{
					AITalkData = NPCAvatarAITalkDataFactory.CreateTutorialFreeWalkTalkData(this, _talkCharacter, masterMysekaiTutorialCharacterTalk);
				}
			}
			if (AITalkData == null && global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.RemoveNPCAITalkData(CharacterUnitId);
			}
		}

		public void SetAITalkDataDirectly(NPCAvatarAITalkData talkData)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = AITalkData;
			if (nPCAvatarAITalkData != null && nPCAvatarAITalkData.MasterMysekaiCharacterTalk != null)
			{
				PrevAITalkData = nPCAvatarAITalkData;
			}
			AITalkData = talkData;
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCAITalkData(CharacterUnitId, NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload(talkData, TweetId));
			}
		}

		private void RetainPrevTalkData()
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = AITalkData;
			if (nPCAvatarAITalkData != null && nPCAvatarAITalkData.MasterMysekaiCharacterTalk != null)
			{
				PrevAITalkData = nPCAvatarAITalkData;
			}
		}

		public bool ForceUpdateNoneTalkObjective()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				hfsmController.ForceTransitionToLower(new IdleLowerState(_hfsmPresenter, _hfsmModel, null));
				return true;
			}
			Reset();
			NPCAvatarAITalkData nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateNoneTalkData(_talkCharacter);
			if (nPCAvatarAITalkData == null)
			{
				return false;
			}
			SetAITalkData(nPCAvatarAITalkData);
			return true;
		}

		public void ForceUpdateWaitingTutorialObjective(int tutorialTalkId, global::System.Action onOverwriteTalk = null, bool restoreRotate = true)
		{
			if (_hfsmController != null)
			{
				if (ShouldNormalizeToIdleBeforeTutorialWait())
				{
					_hfsmPresenter.ChangeState(NPCActionStateType.Idle);
				}
				_defaultTutorialTalkId = tutorialTalkId;
				TutorialWaitLowerState lowerState = new TutorialWaitLowerState(_hfsmPresenter, _hfsmModel, null, tutorialTalkId, onOverwriteTalk, restoreRotate);
				_hfsmController.ForceTransitionToLower(lowerState);
			}
			else
			{
				Reset();
				ITalkCharacter talkCharacter = _talkCharacter;
				_defaultTutorialTalkId = tutorialTalkId;
				SetAITalkData(NPCAvatarAITalkDataFactory.CreateTutorialWaitingTalkData(talkCharacter, tutorialTalkId, talkCharacter.CurrentStateType, onOverwriteTalk, restoreRotate));
			}
		}

		private bool ShouldNormalizeToIdleBeforeTutorialWait()
		{
			if (_hfsmPresenter.CurrentStateType == NPCActionStateType.SomeCharacterCommunication)
			{
				return true;
			}
			return _hfsmPresenter.CurrentStateType == NPCActionStateType.Rest;
		}

		public void ForceUpdateTutorialRandomWalkObjective(int defaultTalkId)
		{
			if (_hfsmController != null)
			{
				_defaultTutorialTalkId = defaultTalkId;
				global::Sekai.ApiData.MasterMysekaiTutorialTalk masterMysekaiTutorialCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialCharacterTalk(defaultTalkId);
				if (masterMysekaiTutorialCharacterTalk != null)
				{
					NPCAvatarAITalkData nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateTutorialFreeWalkTalkData(this, _talkCharacter, masterMysekaiTutorialCharacterTalk);
					SetTweetId(nPCAvatarAITalkData.MasterMysekaiCharacterTalk);
					SetAITalkDataDirectly(nPCAvatarAITalkData);
				}
				_hfsmController.ForceInterrupt(NPCUpperStateType.RandomWalk);
				return;
			}
			Reset();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.IsExistNPC(_talkCharacter.CharacterUnitId))
			{
				_defaultTutorialTalkId = defaultTalkId;
				int num = MysekaiTalkUtility.LotteryTalkId(_talkCharacter, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.TalkList);
				NPCAvatarAITalkData nPCAvatarAITalkData2 = ((num == 0 || UnityEngine.Random.Range(0, 100) < 50 || _tutorialForceOccurRandomMove) ? NPCAvatarAITalkDataFactory.CreateTutorialFreeWalkTalkData(tutorialTalk: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialCharacterTalk(defaultTalkId), npcAvatarAIModel: this, talkCharacter: _talkCharacter) : NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(targetFixture: MysekaiTalkUtility.GetRandomCharacterTalkFixture(num, _talkCharacter), aiModel: this, talkId: num, character: _talkCharacter));
				_tutorialForceOccurRandomMove = false;
				if (nPCAvatarAITalkData2 != null)
				{
					SetTweetId(nPCAvatarAITalkData2.MasterMysekaiCharacterTalk);
					SetAITalkData(nPCAvatarAITalkData2);
				}
			}
		}

		public void SetTutorialForceOccurRandomMove(bool state)
		{
			_tutorialForceOccurRandomMove = state;
		}

		public void ForceSetAITalkData(NPCAvatarAITalkData talkData)
		{
			Reset();
			if (talkData != null)
			{
				SetTweetId(talkData.MasterMysekaiCharacterTalk);
				SetAITalkData(talkData);
			}
		}

		public void SetCanInterruptTalkData(bool enable, NPCObjectiveType type)
		{
			CanInterruptTalkData = new NPCAvatarInterruptData(enable, type);
		}

		public void ForceUpdateRandomWalkBackTalkData()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				hfsmController.ForceInterrupt(NPCUpperStateType.RandomWalk);
				return;
			}
			Reset();
			NPCAvatarAITalkData nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateRandomWalkBackTalkData(this, _talkCharacter);
			SetTweetId(nPCAvatarAITalkData.MasterMysekaiCharacterTalk);
			SetAITalkData(nPCAvatarAITalkData);
		}

		public void ForceUpdateEntrySiteObjective()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				hfsmController.ForceTransitionToLower(new EntrySiteLowerState(_hfsmPresenter, _hfsmModel, null));
				return;
			}
			Reset();
			SetAITalkData(NPCAvatarAITalkDataFactory.CreateEntrySiteTalkData(_talkCharacter));
		}

		public void ForceUpdateYetReadTalkFixtureTalk()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				hfsmController.ForceInterruptWithLowerStateOverride(NPCUpperStateType.MoveToFixture, (NPCUpperStateResult result) => new SingleFixtureActionLowerState(_hfsmPresenter, _hfsmModel, result));
				return;
			}
			Reset();
			int num = MysekaiTalkUtility.LotteryNotYetReadFixtureTalkId(_talkCharacter);
			NPCAvatarAITalkData nPCAvatarAITalkData;
			if (num == 0)
			{
				num = MysekaiTalkUtility.LotteryReadTalkId(_talkCharacter);
				if (num == 0)
				{
					NPCAvatarPresenter character = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(CharacterUnitId);
					int id = MysekaiTalkUtility.LotteryGeneralTalkId(character);
					global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(id);
					SetTweetId(masterMysekaiCharacterTalk);
					nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateGeneralTalkData(this, masterMysekaiCharacterTalk, character);
					goto IL_0250;
				}
			}
			global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition masterMysekaiCharacterTalkCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(num).GetMysekaiCharacterTalkConditions().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkCondition c) => c.CharacterTalkConditionType == global::Sekai.MysekaiCharacterTalkConditionType.mysekai_fixture_id);
			nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(targetFixture: (masterMysekaiCharacterTalkCondition == null) ? null : MysekaiTalkUtility.GetTargetCharacterTalkFixture(num, _talkCharacter, masterMysekaiCharacterTalkCondition), aiModel: this, talkId: num, character: _talkCharacter);
			if (nPCAvatarAITalkData == null)
			{
				return;
			}
			SetTweetId(nPCAvatarAITalkData.MasterMysekaiCharacterTalk);
			IL_0250:
			SetAITalkData(nPCAvatarAITalkData);
		}

		public void ForceUpdateAlreadyReadTalkFixtureTalk()
		{
			NPCHFSMController hfsmController = _hfsmController;
			if (hfsmController != null)
			{
				hfsmController.ForceInterruptWithLowerStateOverride(NPCUpperStateType.MoveToFixture, (NPCUpperStateResult result) => new SingleFixtureActionLowerState(_hfsmPresenter, _hfsmModel, result));
				return;
			}
			Reset();
			int num = MysekaiTalkUtility.LotteryAlreadyReadTalkId(_talkCharacter);
			ITalkCharacter talkCharacter = _talkCharacter;
			NPCAvatarAITalkData nPCAvatarAITalkData;
			if (num == 0)
			{
				int id = MysekaiTalkUtility.LotteryGeneralTalkId(talkCharacter);
				global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(id);
				SetTweetId(masterMysekaiCharacterTalk);
				nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateGeneralTalkData(this, masterMysekaiCharacterTalk, _talkCharacter);
			}
			else
			{
				nPCAvatarAITalkData = NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(targetFixture: MysekaiTalkUtility.GetTargetCharacterTalkFixture(num, talkCharacter), aiModel: this, talkId: num, character: _talkCharacter);
				if (nPCAvatarAITalkData == null)
				{
					return;
				}
				SetTweetId(nPCAvatarAITalkData.MasterMysekaiCharacterTalk);
			}
			SetAITalkData(nPCAvatarAITalkData);
		}

		public bool ForceUpdateReadTalkFixtureTalk([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiCharacterTalk masterTalk)
		{
			if (_hfsmController != null)
			{
				FixtureController randomCharacterTalkFixture = MysekaiTalkUtility.GetRandomCharacterTalkFixture(masterTalk.id, _talkCharacter);
				if (randomCharacterTalkFixture == null)
				{
					return false;
				}
				if (randomCharacterTalkFixture.TryReserve(_hfsmPresenter))
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk masterMysekaiCharacterTalkSomeCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMysekaiTalkSomeCharacterTimeline().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk timeline) =>
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = masterTalk;
						if (timeline.mysekaiCharacterTalkId == masterMysekaiCharacterTalk.id)
						{
							NPCAvatarAIModel nPCAvatarAIModel = this;
							return timeline.mainGameCharacterUnitId == nPCAvatarAIModel.CharacterUnitId;
						}
						return false;
					});
					NPCAvatarAITalkData preTalkData = NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(this, masterTalk.id, _talkCharacter, randomCharacterTalkFixture);
					MoveToFixtureUpperState upperState = new MoveToFixtureUpperState(actionPointPosition: _hfsmPresenter.GetActionPointPositionFromTalkData(randomCharacterTalkFixture, preTalkData), presenter: _hfsmPresenter, model: _hfsmModel, targetFixture: randomCharacterTalkFixture);
					_hfsmController.ForceInterruptWithUpperState(upperState, (masterMysekaiCharacterTalkSomeCharacterTalk == null) ? ((global::System.Func<global::Sekai.Mysekai.NPCUpperStateResult, global::Sekai.Mysekai.NPCLowerStateBase>)((NPCUpperStateResult result) =>
					{
						NPCAvatarAIModel nPCAvatarAIModel = this;
						return new SingleFixtureActionLowerState(nPCAvatarAIModel._hfsmPresenter, nPCAvatarAIModel._hfsmModel, result, masterTalk, preTalkData);
					})) : ((global::System.Func<global::Sekai.Mysekai.NPCUpperStateResult, global::Sekai.Mysekai.NPCLowerStateBase>)((NPCUpperStateResult result) =>
					{
						NPCAvatarAIModel nPCAvatarAIModel = this;
						return new MultiFixtureActionLowerState(nPCAvatarAIModel._hfsmPresenter, nPCAvatarAIModel._hfsmModel, result, masterTalk, preTalkData);
					})));
					return true;
				}
				return false;
			}
			Reset();
			global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction masterMysekaiCharacterTalkPreActionByTalkId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreActionByTalkId(masterTalk.id);
			string message;
			if (masterMysekaiCharacterTalkPreActionByTalkId != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk someCharacterTalkTimeLine = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAllMysekaiTalkSomeCharacterTimeline().Where((global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk timeline) =>
				{
					global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk = masterTalk;
					return timeline.mysekaiCharacterTalkId == masterMysekaiCharacterTalk.id;
				}).ToArray()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk timeline) =>
				{
					NPCAvatarAIModel nPCAvatarAIModel = this;
					return timeline.mainGameCharacterUnitId == nPCAvatarAIModel.CharacterUnitId;
				});
				FixtureController randomCharacterTalkFixture2 = MysekaiTalkUtility.GetRandomCharacterTalkFixture(masterTalk.id, _talkCharacter);
				if (randomCharacterTalkFixture2 != null)
				{
					TweetId = masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkTweetId;
					global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterTimeline = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(masterMysekaiCharacterTalkPreActionByTalkId.mysekaiCharacterTalkFixtureTimelineGroupId).FirstOrDefault();
					global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk masterMysekaiCharacterTalkSomeCharacterTalk2 = someCharacterTalkTimeLine;
					NPCAvatarAITalkData aITalkData;
					if (masterMysekaiCharacterTalkSomeCharacterTalk2 != null)
					{
						global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters = GetNpcAvatarPresenters(masterMysekaiCharacterTalkSomeCharacterTalk2);
						NPCAvatarPresenter nPCAvatarPresenter = npcAvatarPresenters.FirstOrDefault((NPCAvatarPresenter npc) =>
						{
							global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk masterMysekaiCharacterTalkSomeCharacterTalk3 = someCharacterTalkTimeLine;
							return npc.CharacterUnitId == masterMysekaiCharacterTalkSomeCharacterTalk3.mainGameCharacterUnitId;
						});
						global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> list = MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(randomCharacterTalkFixture2, masterTalk.mysekaiGameCharacterUnitGroupId, masterTimeline);
						global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData fixtureNpcActionLocateData = list.Find((global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData data) => CharacterUnitId == data.gameCharacterUnitId);
						aITalkData = NPCAvatarAITalkDataFactory.CreateSomeCharacterFixtureTimelineAITalkData(nPCAvatarPresenter.CharacterUnitId, randomCharacterTalkFixture2, fixtureNpcActionLocateData.index, masterTalk, masterMysekaiCharacterTalkPreActionByTalkId, nPCAvatarPresenter, npcAvatarPresenters, someCharacterTalkTimeLine, list);
					}
					else
					{
						aITalkData = NPCAvatarAITalkDataFactory.CreateFixtureAITalkData(fixtureNpcActionLocateDataList: MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(randomCharacterTalkFixture2, masterTalk.mysekaiGameCharacterUnitGroupId, masterTimeline), aiModel: this, targetFixture: randomCharacterTalkFixture2, masterTalk: masterTalk, masterPreAction: masterMysekaiCharacterTalkPreActionByTalkId, character: _talkCharacter, isImmediatelyPlayTimeline: false);
					}
					SetAITalkData(aITalkData);
					return true;
				}
				message = "対象の家具が存在しません";
			}
			else
			{
				message = "会話前アクションが存在しません";
			}
			throw new global::System.Exception(message);
		}

		public void ForceUpdateNoneTalkFixtureActionObjective(global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)
		{
			if (_hfsmController != null)
			{
				ForceInterruptNoneTalkFixtureAction(actionData);
				return;
			}
			Reset();
			SetAITalkData(NPCAvatarAITalkDataFactory.CreateNoneTalkData(_talkCharacter, actionData));
			SetCanInterruptTalkData(enable: true, NPCObjectiveType.Talk);
		}

		private void ForceInterruptNoneTalkFixtureAction(global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)
		{
			if (actionData == null)
			{
				return;
			}
			ITalkCharacter talkCharacter = _talkCharacter;
			NPCAvatarAITalkData preTalkData;
			global::System.Exception exception;
			try
			{
				preTalkData = NPCAvatarAITalkDataFactory.CreateNoneTalkData(talkCharacter, actionData);
			}
			catch (global::System.Exception ex)
			{
				exception = ex;
				global::CP.LogUtility.LogError($"会話無し家具反応のTalkData生成で例外が発生しました character_unit_id: {CharacterUnitId}, actionData.id: {actionData.id}");
				goto IL_02e8;
			}
			NPCAvatarAITalkData nPCAvatarAITalkData = preTalkData;
			if (nPCAvatarAITalkData == null)
			{
				return;
			}
			FixtureController targetFixture = nPCAvatarAITalkData.TargetFixture;
			if (targetFixture == null || targetFixture == _hfsmPresenter.LastActionFixture || !_hfsmPresenter.CanReachAssignedActionPoint(targetFixture, preTalkData))
			{
				return;
			}
			MoveToFixtureUpperState upperState = new MoveToFixtureUpperState(actionPointPosition: _hfsmPresenter.GetActionPointPositionFromTalkData(targetFixture, preTalkData), presenter: _hfsmPresenter, model: _hfsmModel, targetFixture: targetFixture);
			if (!targetFixture.TryReserve(_hfsmPresenter))
			{
				return;
			}
			NPCHFSMController hfsmController = _hfsmController;
			try
			{
				hfsmController.ForceInterruptWithUpperState(upperState, (NPCUpperStateResult result) =>
				{
					NPCAvatarAIModel nPCAvatarAIModel = this;
					return new NoneTalkFixtureActionLowerState(nPCAvatarAIModel._hfsmPresenter, nPCAvatarAIModel._hfsmModel, result, preTalkData);
				});
			}
			catch (global::System.Exception ex2)
			{
				exception = ex2;
				targetFixture.Unreserve(_hfsmPresenter);
				global::CP.LogUtility.LogError($"会話無し家具反応の割り込みで例外が発生しました character_unit_id: {CharacterUnitId}, actionData.id: {actionData.id}, fixtureId: {targetFixture.FixtureId}");
				goto IL_02e8;
			}
			_hfsmPresenter.ActionModel?.SetSkipNextRest(skip: true);
			return;
			IL_02e8:
			global::CP.LogUtility.LogException(exception);
		}

		public void ForceUpdateHighPriorityFixtureReactionObjective(global::Sekai.ApiData.MasterMysekaiCharacterTalk talk = null, FixtureController targetFixture = null)
		{
			if (targetFixture != null && _hfsmController != null && targetFixture.TryReserve(_hfsmPresenter))
			{
				IsOverPrioritySomeCharacter = true;
				NPCAvatarAITalkData nPCAvatarAITalkData = ((talk == null) ? null : NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(this, talk.id, _talkCharacter, targetFixture));
				global::UnityEngine.Vector3? actionPointPositionFromTalkData = _hfsmPresenter.GetActionPointPositionFromTalkData(targetFixture, nPCAvatarAITalkData);
				_hfsmPresenter.ActionModel?.SetPendingTalkData(nPCAvatarAITalkData);
				_hfsmController.ForceTransitionToLower(new HighPriorityFixtureReactionLowerState(_hfsmPresenter, _hfsmModel, null, talk, targetFixture, actionPointPositionFromTalkData));
			}
		}

		public void ForceUpdateAfterEditReactionObjective()
		{
			_hfsmController?.ForceTransitionToLower(new AfterEditReactionLowerState(_hfsmPresenter, _hfsmModel, null));
		}

		public void SetIsOverPrioritySomeCharacter(bool isOverPrioritySomeCharacter)
		{
			IsOverPrioritySomeCharacter = isOverPrioritySomeCharacter;
		}

		public void SetRecalcucatePathAndMove(bool isReCalcucatePathAndMove)
		{
			IsReCalcucatePathAndMove = isReCalcucatePathAndMove;
		}
	}
}
