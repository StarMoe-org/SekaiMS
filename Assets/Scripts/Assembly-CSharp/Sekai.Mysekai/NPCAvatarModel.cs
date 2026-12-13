using System;
using System.Collections.Generic;
using Sekai.ApiData;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class NPCAvatarModel : global::System.IDisposable
	{
		private global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion _masterMysekaiCharacterTalkMotion;

		private global::System.Collections.Generic.List<global::UnityEngine.Vector3> _overlapPositionList;

		private bool _isWaitingMove;

		private float _lastMoveRestTime;

		private bool _isTweeting;

		public NPCAvatarAIModel AIModel { get; } = new NPCAvatarAIModel();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> _unmovableFixtureList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>();

		private bool _enableStopWhenIdleState = true;

		public int CharacterUnitId { get; private set; }

		public bool IsRestCompleted { get; private set; }

		public string BirthdayLua { get; private set; }

		public bool IsEnableTalk { get; private set; }

		public global::Sekai.MysekaiSiteType CurrentSiteType => AIModel.CurrentSiteType;

		public global::Sekai.MysekaiSiteType TargetMoveSiteType { get; private set; }

		public bool IsCompleteFirstTalk { get; private set; }

		private NPCAvatarMoveSpeedType CurrentMoveSpeedType { get; set; }

		public bool IsWaitingMove
		{
			get
			{
				return _isWaitingMove;
			}
			set
			{
				_isWaitingMove = value;
			}
		}

		public bool IsSiteChanging { get; private set; }

		public bool IsDisposed { get; private set; }

		public bool IsInFixtureTimeline { get; set; }

		public int VisitCount { get; private set; }

		public float LastSomeCharacterCommunicationTime { get; private set; }

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiUniqueID> UnmovableFixtureList => _unmovableFixtureList;

		public bool EnableStopWhenIdleState => _enableStopWhenIdleState;

		public static bool EnableSendReadAPI { get; private set; } = true;

		public bool IsTweeting => _isTweeting;

		public bool IsVisible { get; private set; }

		public void Setup(int characterUnitId, float updateInterval, float pauseSeconds, ITalkCharacter talkCharacter, global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion masterMysekaiCharacterTalkMotion, int visitCount)
		{
			NPCAvatarAIModel nPCAvatarAIModel = AIModel;
			CharacterUnitId = characterUnitId;
			nPCAvatarAIModel.Setup(characterUnitId, updateInterval, pauseSeconds, talkCharacter);
			_masterMysekaiCharacterTalkMotion = masterMysekaiCharacterTalkMotion;
			VisitCount = visitCount;
			CurrentMoveSpeedType = NPCAvatarMoveSpeedType.Walk;
		}

		public void SetVisible(bool state)
		{
			IsVisible = state;
		}

		public void ForceUpdateObjective()
		{
			if (!IsDisposed)
			{
				AIModel.ForceUpdateObjective();
			}
		}

		public void ForceUpdateFixtureCommonTalkObjective()
		{
			AIModel.ChangeFixtureCommonTalkObjective();
		}

		public void ForceUpdateObjectiveImmediatelyTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
		{
			AIModel.ForceUpdateObjectiveByImmediatelyFixtureTimeline(timelineAssetBundleName, timelineAssetName, fixtureUId, mainCharacter, npcAvatarPresenters, fixtureNpcActionLocateDataList);
		}

		public void SetSiteChangeObjective(NPCAvatarPresenter npc)
		{
			AIModel.SetSiteChangeObjective(npc);
		}

		public void CompleteRest()
		{
			IsRestCompleted = true;
		}

		public void ResetMoveRestFlag()
		{
			AIModel.SetRecalcucatePathAndMove(isReCalcucatePathAndMove: true);
		}

		public void SetTalkEnable(bool state)
		{
			IsEnableTalk = state;
		}

		public void UpdateCurrentSiteType(global::Sekai.MysekaiSiteType siteType)
		{
			AIModel.UpdateCurrentSiteType(siteType);
		}

		public void UpdateTargetSiteType(global::Sekai.MysekaiSiteType targetSiteType)
		{
			TargetMoveSiteType = targetSiteType;
		}

		public void ForceUpdateSomeCharacterActionFixtureObjective(NPCAvatarAITalkData talkData)
		{
			AIModel.ForceUpdateSomeCharacterActionFixtureObjective(talkData);
		}

		public void ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType type)
		{
			AIModel.SetSomeCharacterCommunicationStateType(type);
		}

		public void SetSiteChangingFlag(bool isSiteChanging)
		{
			IsSiteChanging = isSiteChanging;
		}

		public bool ForceUpdateNoneTalkObjective()
		{
			return AIModel.ForceUpdateNoneTalkObjective();
		}

		public void ForceUpdateCutSceneObjective()
		{
			AIModel.ForceUpdateCutSceneObjective();
		}

		public void Dispose()
		{
			IsDisposed = true;
		}

		public void SetCompleteFirstTalk()
		{
			IsCompleteFirstTalk = true;
		}

		public void UpdateCurrentMoveSpeedType(NPCAvatarMoveSpeedType moveSpeedType)
		{
			CurrentMoveSpeedType = moveSpeedType;
		}

		public float GetMoveSpeed(NPCAvatarMoveSpeedType moveSpeedType)
		{
			return moveSpeedType switch
			{
				NPCAvatarMoveSpeedType.Walk => _masterMysekaiCharacterTalkMotion.NavMeshWalkSpeed, 
				NPCAvatarMoveSpeedType.Run => _masterMysekaiCharacterTalkMotion.NavMeshRunSpeed, 
				_ => throw new global::System.Exception($"指定された{moveSpeedType}は存在しませんでした"), 
			};
		}

		public string GetCurrentMoveTypeMotionName()
		{
			return CurrentMoveSpeedType switch
			{
				NPCAvatarMoveSpeedType.Walk => _masterMysekaiCharacterTalkMotion.walkMotion, 
				NPCAvatarMoveSpeedType.Run => _masterMysekaiCharacterTalkMotion.runMotion, 
				_ => throw new global::System.Exception("現在currentMoveSpeedTypeは指定されていませんでした"), 
			};
		}

		public void SetLastSomeCharacterCommunicationTime(float lastSomeCharacterCommunicationTime)
		{
			LastSomeCharacterCommunicationTime = lastSomeCharacterCommunicationTime;
		}

		public void ForceUpdateRandomWalkBackTalkData()
		{
			AIModel.ForceUpdateRandomWalkBackTalkData();
		}

		public void TryAddUnmovableFixture(MysekaiUniqueID fixtureId)
		{
			if (!_unmovableFixtureList.Contains(fixtureId))
			{
				_unmovableFixtureList.Add(fixtureId);
			}
		}

		public void ClearUnmovableFixtureList()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> unmovableFixtureList = _unmovableFixtureList;
			int count = unmovableFixtureList.Count;
			unmovableFixtureList.Clear();
		}

		public void ForceUpdateYetReadTalkFixtureTalk()
		{
			AIModel.ForceUpdateYetReadTalkFixtureTalk();
		}

		public void ForceUpdateAlreadyReadTalkFixtureTalk()
		{
			AIModel.ForceUpdateAlreadyReadTalkFixtureTalk();
		}

		public void SetPhotoShotMode(bool isPhotoShotMode)
		{
			AIModel.SetPhotoShotMode(isPhotoShotMode);
		}

		public void SetIsTweeting(bool tweetEventState)
		{
			_isTweeting = tweetEventState;
		}

		public NPCRandomMoveRange GetRandomMoveDistance()
		{
			int minDistance;
			int maxDistance;
			if ((uint)(AIModel.CurrentSiteType + -1) < 3u)
			{
				minDistance = global::Sekai.ClientConfig.Mysekai.CharacterRandomMoveMinDistanceInRoom;
				maxDistance = global::Sekai.ClientConfig.Mysekai.CharacterRandomMoveMaxDistanceInRoom;
			}
			else
			{
				minDistance = global::Sekai.ClientConfig.Mysekai.CharacterRandomMoveMinDistance;
				maxDistance = global::Sekai.ClientConfig.Mysekai.CharacterRandomMoveMaxDistance;
			}
			NPCRandomMoveRange nPCRandomMoveRange = default;
			return new NPCRandomMoveRange(minDistance, maxDistance);
		}

		public void ForceUpdateGeneralTalkObjective()
		{
			AIModel.ForceUpdateGeneralTalkObjective();
		}

		public void SetVisitCount(int visitCount)
		{
			VisitCount = visitCount;
		}

		public void ForceUpdateBirthdayWaitTalk(NPCAvatarPresenter targetNPC)
		{
			AIModel.UpdateObjectiveBirthdayParty(targetNPC);
		}

		public void SetBirthdayLua(string lua)
		{
			BirthdayLua = lua;
		}

		public void SetEnableStopWhenIdleState(bool state)
		{
			_enableStopWhenIdleState = state;
		}
	}
}
