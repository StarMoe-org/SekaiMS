using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Timeline;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class NPCAvatarAITalkData
	{
		private FixtureController _targetFixture;

		private global::UnityEngine.Vector3 _TargetPosition;

		public global::Sekai.ApiData.MasterMysekaiCharacterTalk MasterMysekaiCharacterTalk { get; private set; }

		public string ForceLua { get; private set; }

		public global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline TargetFixtureTimeline { get; private set; }

		public string ImmediatelyPlayTimelineAssetBundleName { get; private set; }

		public string ImmediatelyPlayTimelineAssetName { get; private set; }

		public FixtureController TargetFixture
		{
			get
			{
				FixtureController targetFixture = _targetFixture;
				if (targetFixture == null)
				{
					return null;
				}
				if (targetFixture.IsDisposed)
				{
					return null;
				}
				return _targetFixture;
			}
			private set
			{
				_targetFixture = value;
			}
		}

		public global::UnityEngine.Vector3 TargetPosition
		{
			get
			{
				return _TargetPosition;
			}
			private set
			{
				_TargetPosition = value;
			}
		}

		public global::UnityEngine.Quaternion LocatorRotation { get; private set; }

		public NPCAvatarAITalkType NpcAvatarAITalkType { get; private set; }

		public NPCAvatarPresenter MainNpcAvatarCharacter { get; private set; }

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> NPCAvatarCharacters { get; private set; }

		public global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk MasterMysekaiSomeCharacterTalkData { get; private set; }

		public bool HasFixutureTimeline => TargetFixtureTimeline != null;

		public bool HasPreAction => TalkPreAction != null;

		public ITalkPreAction TalkPreAction { get; private set; }

		public bool IsSomeNpcFixtureAction
		{
			get
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = NPCAvatarCharacters;
				if (list != null)
				{
					return list.Count > 1;
				}
				return false;
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> FixtureNpcActionLocateDataList { get; private set; } = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData>();

		public bool IsImmediatelyPlayTimeline { get; private set; }

		public bool WaitWithCommunication { get; private set; }

		public global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActions { get; private set; }

		public global::Sekai.ApiData.MasterMysekaiTutorialTalk MasterMysekaiTutorialTalk { get; private set; }

		public bool IsRestoreRotationAfterTalk { get; private set; }

		public NPCActionStateType TutorialNextActionStateType { get; private set; }

		public global::System.Action OnTutorialOverwiteTalk { get; private set; }

		public void ReplaceNPCAvatarCharacters(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> characters)
		{
			NPCAvatarCharacters = ((characters == null) ? new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>() : new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>(characters));
		}

		private NPCAvatarAITalkData()
		{
		}

		public static NPCAvatarAITalkData CreateCharacterTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, global::UnityEngine.Vector3 targetPosition, ITalkPreAction preAction, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline, NPCAvatarPresenter mainAvatarPresenter, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, bool isImmediatelyPlayTimeline)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NpcAvatarAITalkType;
			nPCAvatarAITalkData._targetFixture = fixtureController;
			nPCAvatarAITalkData.MasterMysekaiCharacterTalk = masterMysekaiCharacterTalk;
			nPCAvatarAITalkData.TalkPreAction = preAction;
			nPCAvatarAITalkData._TargetPosition = targetPosition;
			nPCAvatarAITalkData.TargetFixtureTimeline = masterMysekaiCharacterTalkFixtureTimeline;
			nPCAvatarAITalkData.MainNpcAvatarCharacter = mainAvatarPresenter;
			nPCAvatarAITalkData.NPCAvatarCharacters = npcAvatarPresenters;
			nPCAvatarAITalkData.FixtureNpcActionLocateDataList = fixtureNpcActionLocateDataList;
			nPCAvatarAITalkData.IsImmediatelyPlayTimeline = isImmediatelyPlayTimeline;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateImmediatelyTimelineTalkData(FixtureController fixtureController, string immediatelyPlayTimelineAssetBundleName, string immediatelyPlayTimelineAssetName, NPCAvatarPresenter mainAvatarPresenter, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline fixtureTimeline)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NPCAvatarAITalkType.ImmediatelyFixture;
			nPCAvatarAITalkData._targetFixture = fixtureController;
			nPCAvatarAITalkData.ImmediatelyPlayTimelineAssetBundleName = immediatelyPlayTimelineAssetBundleName;
			nPCAvatarAITalkData.ImmediatelyPlayTimelineAssetName = immediatelyPlayTimelineAssetName;
			nPCAvatarAITalkData.MainNpcAvatarCharacter = mainAvatarPresenter;
			nPCAvatarAITalkData.NPCAvatarCharacters = npcAvatarPresenters;
			nPCAvatarAITalkData.FixtureNpcActionLocateDataList = fixtureNpcActionLocateDataList;
			nPCAvatarAITalkData.IsImmediatelyPlayTimeline = true;
			nPCAvatarAITalkData.TargetFixtureTimeline = fixtureTimeline;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateBirthdayTalkData(NPCAvatarPresenter targetCharacter)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NPCAvatarAITalkType.BirthdayParty;
			nPCAvatarAITalkData.MainNpcAvatarCharacter = targetCharacter;
			nPCAvatarAITalkData.IsImmediatelyPlayTimeline = true;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateCharacterGeneralTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, global::UnityEngine.Vector3 targetPosition, ITalkPreAction preAction, NPCAvatarPresenter mainAvatarPresenter, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NpcAvatarAITalkType;
			nPCAvatarAITalkData.MasterMysekaiCharacterTalk = masterMysekaiCharacterTalk;
			nPCAvatarAITalkData._TargetPosition = targetPosition;
			nPCAvatarAITalkData.TalkPreAction = preAction;
			nPCAvatarAITalkData.MainNpcAvatarCharacter = mainAvatarPresenter;
			nPCAvatarAITalkData.NPCAvatarCharacters = npcAvatarPresenters;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateSomeCharacterFixtureActionTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, FixtureController fixtureController, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, global::UnityEngine.Vector3 targetPosition, global::UnityEngine.Quaternion locatorRotation, ITalkPreAction preAction, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline, NPCAvatarPresenter mainNpcAvatarPresenter, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters, global::Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk talk, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NpcAvatarAITalkType;
			nPCAvatarAITalkData._targetFixture = fixtureController;
			nPCAvatarAITalkData.MasterMysekaiCharacterTalk = masterMysekaiCharacterTalk;
			nPCAvatarAITalkData._TargetPosition = targetPosition;
			nPCAvatarAITalkData.LocatorRotation = locatorRotation;
			nPCAvatarAITalkData.TargetFixtureTimeline = masterMysekaiCharacterTalkFixtureTimeline;
			nPCAvatarAITalkData.TalkPreAction = preAction;
			nPCAvatarAITalkData.MainNpcAvatarCharacter = mainNpcAvatarPresenter;
			nPCAvatarAITalkData.NPCAvatarCharacters = npcAvatarPresenters;
			nPCAvatarAITalkData.MasterMysekaiSomeCharacterTalkData = talk;
			nPCAvatarAITalkData.FixtureNpcActionLocateDataList = fixtureNpcActionLocateDataList;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateCharacterChangeSiteTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, NPCAvatarPresenter mainPresenter, global::UnityEngine.Vector3 targetPosition)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.MainNpcAvatarCharacter = mainPresenter;
			nPCAvatarAITalkData.NpcAvatarAITalkType = NpcAvatarAITalkType;
			nPCAvatarAITalkData._TargetPosition = targetPosition;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			list.Add(mainPresenter);
			nPCAvatarAITalkData.NPCAvatarCharacters = list;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateCharacterRestTalkData(NPCAvatarAITalkType NpcAvatarAITalkType)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NpcAvatarAITalkType;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateCharacterRandomWalkTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, global::UnityEngine.Vector3 randomPosition)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NpcAvatarAITalkType;
			nPCAvatarAITalkData._TargetPosition = randomPosition;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateCharacterFixtureCommonTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, FixtureController targetFixture, global::UnityEngine.Vector3 targetPosition, NPCAvatarPresenter mainAvatarPresenter, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NpcAvatarAITalkType;
			nPCAvatarAITalkData.MasterMysekaiCharacterTalk = masterMysekaiCharacterTalk;
			nPCAvatarAITalkData._targetFixture = targetFixture;
			nPCAvatarAITalkData._TargetPosition = targetPosition;
			nPCAvatarAITalkData.MainNpcAvatarCharacter = mainAvatarPresenter;
			nPCAvatarAITalkData.NPCAvatarCharacters = npcAvatarPresenters;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateWaitingWithCommunicationTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, FixtureController targetFixture, global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, ITalkPreAction preAction, global::UnityEngine.Vector3 targetPosition, global::UnityEngine.Quaternion locatorRotation, NPCAvatarPresenter mainAvatarPresenter, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NpcAvatarAITalkType;
			nPCAvatarAITalkData.MasterMysekaiCharacterTalk = masterMysekaiCharacterTalk;
			nPCAvatarAITalkData._targetFixture = targetFixture;
			nPCAvatarAITalkData.TalkPreAction = preAction;
			nPCAvatarAITalkData._TargetPosition = targetPosition;
			nPCAvatarAITalkData.LocatorRotation = locatorRotation;
			nPCAvatarAITalkData.MainNpcAvatarCharacter = mainAvatarPresenter;
			nPCAvatarAITalkData.NPCAvatarCharacters = npcAvatarPresenters;
			nPCAvatarAITalkData.FixtureNpcActionLocateDataList = fixtureNpcActionLocateDataList;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateCommonSomeCharacterTalkData(global::Sekai.ApiData.MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, ITalkPreAction preAction, global::UnityEngine.Vector3 targetPosition, NPCAvatarPresenter mainAvatarPresenter, global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NPCAvatarAITalkType.CommonSomeCharacter;
			nPCAvatarAITalkData.MasterMysekaiCharacterTalk = masterMysekaiCharacterTalk;
			nPCAvatarAITalkData.TalkPreAction = preAction;
			nPCAvatarAITalkData._TargetPosition = targetPosition;
			nPCAvatarAITalkData.MainNpcAvatarCharacter = mainAvatarPresenter;
			nPCAvatarAITalkData.NPCAvatarCharacters = npcAvatarPresenters;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateGreetingTalkData(global::Sekai.ApiData.MasterMysekaiCharacterTalk greetingTalkData, NPCAvatarPresenter character)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.MasterMysekaiCharacterTalk = greetingTalkData;
			nPCAvatarAITalkData.NpcAvatarAITalkType = NPCAvatarAITalkType.Greeting;
			global::UnityEngine.Vector3 position = character.Position;
			nPCAvatarAITalkData.MainNpcAvatarCharacter = character;
			nPCAvatarAITalkData._TargetPosition = position;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			list.Add(character);
			nPCAvatarAITalkData.NPCAvatarCharacters = list;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreatePhotoShotTalkData()
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NPCAvatarAITalkType.PhotoShot;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateNoneTalkData(NPCAvatarAITalkType npcAvatarAITalkType, FixtureController targetFixture, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline targetFixtureTimelineId, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction mysekaiCharacterTalkNoTalkMysekaiFixtureActions, global::UnityEngine.Vector3 targetPosition, global::UnityEngine.Quaternion locatorRotation, NPCAvatarPresenter talkCharacter, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = npcAvatarAITalkType;
			nPCAvatarAITalkData.TargetFixtureTimeline = targetFixtureTimelineId;
			nPCAvatarAITalkData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActions = mysekaiCharacterTalkNoTalkMysekaiFixtureActions;
			nPCAvatarAITalkData._targetFixture = targetFixture;
			nPCAvatarAITalkData._TargetPosition = targetPosition;
			nPCAvatarAITalkData.LocatorRotation = locatorRotation;
			nPCAvatarAITalkData.MainNpcAvatarCharacter = talkCharacter;
			nPCAvatarAITalkData.FixtureNpcActionLocateDataList = fixtureNpcActionLocateDataList;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			list.Add(talkCharacter);
			nPCAvatarAITalkData.NPCAvatarCharacters = list;
			nPCAvatarAITalkData.ImmediatelyPlayTimelineAssetBundleName = "mysekai/fixture_timeline/" + global::Sekai.Mysekai.Timeline.FixtureTimelineFactory.TimelineExtractFixtureName(targetFixtureTimelineId.assetbundleName);
			nPCAvatarAITalkData.ImmediatelyPlayTimelineAssetName = targetFixtureTimelineId.assetbundleName;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateTutorialWaitingTalkData(NPCAvatarAITalkType tutorial, ITalkCharacter character, global::UnityEngine.Vector3 position, global::Sekai.ApiData.MasterMysekaiTutorialTalk tutorialTalk, NPCActionStateType nextActionStateType, global::System.Action onOverwiteTalk = null, bool restoreRotate = true)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = tutorial;
			nPCAvatarAITalkData._TargetPosition = position;
			if (character != null)
			{
				bool flag = character is NPCAvatarPresenter;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				NPCAvatarPresenter nPCAvatarPresenter = character as NPCAvatarPresenter;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			NPCAvatarPresenter nPCAvatarPresenter2 = (nPCAvatarAITalkData.MainNpcAvatarCharacter = character as NPCAvatarPresenter);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			if (nPCAvatarPresenter2 != null)
			{
				bool flag2 = character is NPCAvatarPresenter;
				if (!flag2)
				{
					throw new global::System.InvalidCastException();
				}
				NPCAvatarPresenter nPCAvatarPresenter3 = character as NPCAvatarPresenter;
				if (!flag2)
				{
					throw new global::System.InvalidCastException();
				}
			}
			list.Add(nPCAvatarPresenter2);
			nPCAvatarAITalkData.NPCAvatarCharacters = list;
			nPCAvatarAITalkData.MasterMysekaiTutorialTalk = tutorialTalk;
			nPCAvatarAITalkData.TutorialNextActionStateType = nextActionStateType;
			nPCAvatarAITalkData.IsRestoreRotationAfterTalk = restoreRotate;
			nPCAvatarAITalkData.OnTutorialOverwiteTalk = onOverwiteTalk;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateAfterEditTalkData(ITalkCharacter character, global::UnityEngine.Vector3 characterPosition)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData._TargetPosition.x = characterPosition.x;
			nPCAvatarAITalkData._TargetPosition.y = characterPosition.y;
			nPCAvatarAITalkData.NpcAvatarAITalkType = NPCAvatarAITalkType.AfterEditLayout;
			nPCAvatarAITalkData._TargetPosition.z = characterPosition.z;
			if (character != null)
			{
				bool flag = character is NPCAvatarPresenter;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				NPCAvatarPresenter nPCAvatarPresenter = character as NPCAvatarPresenter;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			NPCAvatarPresenter nPCAvatarPresenter2 = (nPCAvatarAITalkData.MainNpcAvatarCharacter = character as NPCAvatarPresenter);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			if (nPCAvatarPresenter2 != null)
			{
				bool flag2 = character is NPCAvatarPresenter;
				if (!flag2)
				{
					throw new global::System.InvalidCastException();
				}
				NPCAvatarPresenter nPCAvatarPresenter3 = character as NPCAvatarPresenter;
				if (!flag2)
				{
					throw new global::System.InvalidCastException();
				}
			}
			list.Add(nPCAvatarPresenter2);
			nPCAvatarAITalkData.NPCAvatarCharacters = list;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateHighPriorityTalkData(NPCAvatarPresenter mainCharacter, global::UnityEngine.Vector3 targetPosition, global::Sekai.ApiData.MasterMysekaiCharacterTalk highPriorityTalk, FixtureController targetFixture)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.MasterMysekaiCharacterTalk = highPriorityTalk;
			nPCAvatarAITalkData.MainNpcAvatarCharacter = mainCharacter;
			nPCAvatarAITalkData.NpcAvatarAITalkType = NPCAvatarAITalkType.HighPriorityTalk;
			nPCAvatarAITalkData._TargetPosition = targetPosition;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			list.Add(mainCharacter);
			nPCAvatarAITalkData.NPCAvatarCharacters = list;
			nPCAvatarAITalkData._targetFixture = targetFixture;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateTutorialFreeWalkData(ITalkCharacter talkCharacter, global::UnityEngine.Vector3 position, global::Sekai.ApiData.MasterMysekaiTutorialTalk tutorialTalk)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData._TargetPosition.x = position.x;
			nPCAvatarAITalkData._TargetPosition.y = position.y;
			nPCAvatarAITalkData.NpcAvatarAITalkType = NPCAvatarAITalkType.TutorialFreeWalking;
			nPCAvatarAITalkData._TargetPosition.z = position.z;
			if (talkCharacter != null)
			{
				bool flag = talkCharacter is NPCAvatarPresenter;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				NPCAvatarPresenter nPCAvatarPresenter = talkCharacter as NPCAvatarPresenter;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			NPCAvatarPresenter nPCAvatarPresenter2 = (nPCAvatarAITalkData.MainNpcAvatarCharacter = talkCharacter as NPCAvatarPresenter);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			if (nPCAvatarPresenter2 != null)
			{
				bool flag2 = talkCharacter is NPCAvatarPresenter;
				if (!flag2)
				{
					throw new global::System.InvalidCastException();
				}
				NPCAvatarPresenter nPCAvatarPresenter3 = talkCharacter as NPCAvatarPresenter;
				if (!flag2)
				{
					throw new global::System.InvalidCastException();
				}
			}
			list.Add(nPCAvatarPresenter2);
			nPCAvatarAITalkData.NPCAvatarCharacters = list;
			nPCAvatarAITalkData.MasterMysekaiTutorialTalk = tutorialTalk;
			return nPCAvatarAITalkData;
		}

		public static global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload(NPCAvatarAITalkData data, int tweetId)
		{
			global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload nPCAvatarAITalkDataPayload;
			if (data != null)
			{
				nPCAvatarAITalkDataPayload = new global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload();
				nPCAvatarAITalkDataPayload.NpcAvatarAITalkType = data.NpcAvatarAITalkType;
				nPCAvatarAITalkDataPayload.MasterMysekaiCharacterTalkId = data.MasterMysekaiCharacterTalk?.id ?? 0;
				nPCAvatarAITalkDataPayload.ForceLua = data.ForceLua;
				nPCAvatarAITalkDataPayload.TargetFixtureTimelineId = data.TargetFixtureTimeline?.id ?? 0;
				FixtureController targetFixture = data._targetFixture;
				nPCAvatarAITalkDataPayload.TargetFixtureId = ((targetFixture == null) ? null : ((!targetFixture.IsDisposed) ? data._targetFixture?.UId.ToString() : null));
				nPCAvatarAITalkDataPayload.TargetPosition = data._TargetPosition;
				nPCAvatarAITalkDataPayload.MainNpcAvatarCharacterId = data.MainNpcAvatarCharacter?.CharacterUnitId ?? 0;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = data.NPCAvatarCharacters;
				global::System.Collections.Generic.List<int> nPCAvatarCharacterIds;
				if (list != null)
				{
					nPCAvatarCharacterIds = list.Select((NPCAvatarPresenter c) => c.CharacterUnitId).ToList();
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				else
				{
					nPCAvatarCharacterIds = null;
				}
				nPCAvatarAITalkDataPayload.NPCAvatarCharacterIds = nPCAvatarCharacterIds;
				nPCAvatarAITalkDataPayload.MasterMysekaiSomeCharacterTalkDataId = data.MasterMysekaiSomeCharacterTalkData?.id ?? 0;
				ITalkPreAction talkPreAction = data.TalkPreAction;
				if (talkPreAction != null && talkPreAction is global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction)
				{
					int id = (talkPreAction as global::Sekai.ApiData.MasterMysekaiCharacterTalkPreAction).id;
					int? num = null;
					nPCAvatarAITalkDataPayload.MasterMysekaiCharacterTalkPreActionId = id;
				}
				nPCAvatarAITalkDataPayload.FixtureNpcActionLocateDataList = data.FixtureNpcActionLocateDataList;
				nPCAvatarAITalkDataPayload.IsImmediatelyPlayTimeline = data.IsImmediatelyPlayTimeline;
				nPCAvatarAITalkDataPayload.WaitWithCommunication = data.WaitWithCommunication;
				nPCAvatarAITalkDataPayload.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId = data.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActions?.id ?? 0;
				nPCAvatarAITalkDataPayload.TweetId = tweetId;
			}
			else
			{
				nPCAvatarAITalkDataPayload = null;
			}
			return nPCAvatarAITalkDataPayload;
		}

		public static NPCAvatarAITalkData ConvertNPCAvatarAITalkDataPayloadToNPCAvatarAITalkData(global::Sekai.Mysekai.Multi.NPCAvatarAITalkDataPayload payload)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData;
			if (payload != null)
			{
				nPCAvatarAITalkData = new NPCAvatarAITalkData();
				nPCAvatarAITalkData.NpcAvatarAITalkType = payload.NpcAvatarAITalkType;
				nPCAvatarAITalkData.ForceLua = payload.ForceLua;
				nPCAvatarAITalkData._TargetPosition = payload.TargetPosition;
				nPCAvatarAITalkData.FixtureNpcActionLocateDataList = payload.FixtureNpcActionLocateDataList;
				nPCAvatarAITalkData.IsImmediatelyPlayTimeline = payload.IsImmediatelyPlayTimeline;
				nPCAvatarAITalkData.WaitWithCommunication = payload.WaitWithCommunication;
				nPCAvatarAITalkData.MainNpcAvatarCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(payload.MainNpcAvatarCharacterId);
				if (payload.MasterMysekaiCharacterTalkId != 0)
				{
					nPCAvatarAITalkData.MasterMysekaiCharacterTalk = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(payload.MasterMysekaiCharacterTalkId);
				}
				if (payload.TargetFixtureTimelineId != 0)
				{
					nPCAvatarAITalkData.TargetFixtureTimeline = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimeline(payload.TargetFixtureTimelineId);
				}
				if (payload.TargetFixtureId != null)
				{
					nPCAvatarAITalkData._targetFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(MysekaiUniqueID.Build(payload.TargetFixtureId));
				}
				if (!payload.NPCAvatarCharacterIds.IsNullOrEmpty())
				{
					nPCAvatarAITalkData.NPCAvatarCharacters = (from id in payload.NPCAvatarCharacterIds
						select global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(id) into npc
						where npc != null
						select npc).ToList();
				}
				if (payload.MasterMysekaiSomeCharacterTalkDataId != 0)
				{
					nPCAvatarAITalkData.MasterMysekaiSomeCharacterTalkData = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkSomeCharacterTalk(payload.MasterMysekaiSomeCharacterTalkDataId);
				}
				if (((int?)payload.MasterMysekaiCharacterTalkPreActionId).HasValue)
				{
					nPCAvatarAITalkData.TalkPreAction = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalkPreAction(payload.MasterMysekaiCharacterTalkPreActionId.Value);
				}
				if (payload.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId != 0)
				{
					nPCAvatarAITalkData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActions = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkNoTalkMysekaiFixtureAction(payload.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActionsId);
				}
			}
			else
			{
				nPCAvatarAITalkData = null;
			}
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateRandomWalkTalkData(ITalkCharacter talkCharacter, global::UnityEngine.Vector3 position)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData._TargetPosition.x = position.x;
			nPCAvatarAITalkData._TargetPosition.y = position.y;
			nPCAvatarAITalkData.NpcAvatarAITalkType = NPCAvatarAITalkType.RandomWalk;
			nPCAvatarAITalkData._TargetPosition.z = position.z;
			if (talkCharacter != null)
			{
				bool flag = talkCharacter is NPCAvatarPresenter;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				NPCAvatarPresenter nPCAvatarPresenter = talkCharacter as NPCAvatarPresenter;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			NPCAvatarPresenter nPCAvatarPresenter2 = (nPCAvatarAITalkData.MainNpcAvatarCharacter = talkCharacter as NPCAvatarPresenter);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			if (nPCAvatarPresenter2 != null)
			{
				bool flag2 = talkCharacter is NPCAvatarPresenter;
				if (!flag2)
				{
					throw new global::System.InvalidCastException();
				}
				NPCAvatarPresenter nPCAvatarPresenter3 = talkCharacter as NPCAvatarPresenter;
				if (!flag2)
				{
					throw new global::System.InvalidCastException();
				}
			}
			list.Add(nPCAvatarPresenter2);
			nPCAvatarAITalkData.NPCAvatarCharacters = list;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateEntrySiteTalkData(ITalkCharacter talkCharacter)
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NPCAvatarAITalkType.EntrySite;
			if (talkCharacter != null)
			{
				bool flag = talkCharacter is NPCAvatarPresenter;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				NPCAvatarPresenter nPCAvatarPresenter = talkCharacter as NPCAvatarPresenter;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			NPCAvatarPresenter nPCAvatarPresenter2 = (nPCAvatarAITalkData.MainNpcAvatarCharacter = talkCharacter as NPCAvatarPresenter);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
			if (nPCAvatarPresenter2 != null)
			{
				bool flag2 = talkCharacter is NPCAvatarPresenter;
				if (!flag2)
				{
					throw new global::System.InvalidCastException();
				}
				NPCAvatarPresenter nPCAvatarPresenter3 = talkCharacter as NPCAvatarPresenter;
				if (!flag2)
				{
					throw new global::System.InvalidCastException();
				}
			}
			list.Add(nPCAvatarPresenter2);
			nPCAvatarAITalkData.NPCAvatarCharacters = list;
			return nPCAvatarAITalkData;
		}

		public static NPCAvatarAITalkData CreateCutSceneTalkData()
		{
			NPCAvatarAITalkData nPCAvatarAITalkData = new NPCAvatarAITalkData();
			nPCAvatarAITalkData.NpcAvatarAITalkType = NPCAvatarAITalkType.CutScene;
			return nPCAvatarAITalkData;
		}
	}
}
