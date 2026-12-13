using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Timeline;

namespace Sekai.Mysekai
{
	public static class NPCFixtureTimelineUtility
	{
		public static async global::Cysharp.Threading.Tasks.UniTask PlaySingleFixtureTimelineAsync(NPCAvatarPresenter presenter, NPCAvatarModel model, global::System.Threading.CancellationToken ct)
		{
			if (!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				return;
			}
			NPCAvatarPresenter npcPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.FirstOrDefault((NPCAvatarPresenter npc) => npc.UniqueID == presenter.UniqueID);
			if (npcPresenter == null)
			{
				return;
			}
			NPCAvatarAITalkData aITalkData = model.AIModel.AITalkData;
			if (aITalkData == null)
			{
				return;
			}
			FixtureController targetFixture = aITalkData.TargetFixture;
			if (targetFixture?.UId == null)
			{
				return;
			}
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(targetFixture.FixtureId);
			if (masterFixture == null)
			{
				return;
			}
			npcPresenter.SetMeshRendererUpdateWhenOffScreen(isEnable: true);
			int num = (aITalkData.IsImmediatelyPlayTimeline ? 1 : 0);
			try
			{
				global::Cysharp.Threading.Tasks.UniTask uniTask2 = default;
				global::Cysharp.Threading.Tasks.UniTask uniTask = default;
				switch (num)
				{
				case 1:
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCFixtureTimelineOccuredMessage(masterFixture.assetbundleName, aITalkData.ImmediatelyPlayTimelineAssetBundleName, targetFixture.UId, aITalkData.NPCAvatarCharacters.Select((NPCAvatarPresenter npc) => npc.CharacterUnitId).ToArray(), aITalkData.FixtureNpcActionLocateDataList, NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload(aITalkData, model.AIModel.TweetId), true);
					string immediatelyPlayTimelineAssetBundleName = aITalkData.ImmediatelyPlayTimelineAssetBundleName;
					string immediatelyPlayTimelineAssetName = aITalkData.ImmediatelyPlayTimelineAssetName;
					global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list2 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
					list2.Add(presenter);
					uniTask2 = global::Sekai.Mysekai.Timeline.FixtureTimelineFactory.ImmediateCreateFixtureTimelineForNPCAsync(immediatelyPlayTimelineAssetBundleName, immediatelyPlayTimelineAssetName, targetFixture, list2, aITalkData.FixtureNpcActionLocateDataList, ct);
					break;
				}
				default:
				{
					global::Sekai.Mysekai.Multi.IMysekaiRoom room = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room;
					global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline targetFixtureTimeline = aITalkData.TargetFixtureTimeline;
					room.SendNPCFixtureTimelineOccuredMessage(masterFixture.assetbundleName, targetFixtureTimeline.assetbundleName, targetFixture.UId, aITalkData.NPCAvatarCharacters.Select((NPCAvatarPresenter npc) => npc.CharacterUnitId).ToArray(), aITalkData.FixtureNpcActionLocateDataList, NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload(aITalkData, model.AIModel.TweetId), false);
					string assetbundleName = aITalkData.TargetFixtureTimeline.assetbundleName;
					string assetbundleName2 = masterFixture.assetbundleName;
					global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter>();
					list.Add(presenter);
					uniTask = global::Sekai.Mysekai.Timeline.FixtureTimelineFactory.CreateFixtureTimelineForNPCAsync(assetbundleName2, assetbundleName, targetFixture, list, aITalkData.MainNpcAvatarCharacter, aITalkData.FixtureNpcActionLocateDataList, startedFixtureTimelineOccured: false, ct);
					goto case 3;
				}
				case 3:
					await uniTask;
					return;
				case 2:
					break;
				}
				await uniTask2;
			}
			finally
			{
				npcPresenter.SetMeshRendererUpdateWhenOffScreen(isEnable: false);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask PlayMultiFixtureTimelineAsync(NPCAvatarPresenter presenter, NPCAvatarModel model, global::System.Threading.CancellationToken ct)
		{
			if (!global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner())
			{
				return;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.FirstOrDefault((NPCAvatarPresenter npc) => npc.UniqueID == presenter.UniqueID) != null)
			{
				NPCAvatarAITalkData aITalkData = model.AIModel.AITalkData;
				if (aITalkData == null)
				{
					return;
				}
				FixtureController targetFixture = aITalkData.TargetFixture;
				if (targetFixture != null)
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(targetFixture.FixtureId);
					if (masterFixture != null)
					{
						global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureTimelinesByGroupId(aITalkData.TargetFixtureTimeline.groupId).FirstOrDefault();
						if (masterMysekaiCharacterTalkFixtureTimeline != null)
						{
							global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> list = MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(targetFixture, aITalkData.MasterMysekaiCharacterTalk.mysekaiGameCharacterUnitGroupId, masterMysekaiCharacterTalkFixtureTimeline);
							global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendNPCFixtureTimelineOccuredMessage(masterFixture.assetbundleName, aITalkData.TargetFixtureTimeline.assetbundleName, targetFixture.UId, aITalkData.NPCAvatarCharacters.Select((NPCAvatarPresenter npc) => npc.CharacterUnitId).ToArray(), list, NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload(aITalkData, model.AIModel.TweetId), false);
							global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline targetFixtureTimeline = aITalkData.TargetFixtureTimeline;
							await global::Sekai.Mysekai.Timeline.FixtureTimelineFactory.CreateFixtureTimelineForNPCAsync(masterFixture.assetbundleName, targetFixtureTimeline.assetbundleName, mainCharacter: aITalkData.MainNpcAvatarCharacter, fixture: targetFixture, actionCharacters: aITalkData.NPCAvatarCharacters, fixtureNpcActionLocateDataList: list, startedFixtureTimelineOccured: false, ct: ct);
						}
						else
						{
							global::CP.LogUtility.LogError("NPCFixtureTimelineUtility: タイムラインが存在しませんでした fixture_id: " + targetFixture.Name);
						}
					}
					else
					{
						global::CP.LogUtility.LogError("NPCFixtureTimelineUtility: 家具マスターが存在しませんでした fixture_id: " + targetFixture.Name);
					}
				}
				else
				{
					global::CP.LogUtility.LogError("NPCFixtureTimelineUtility: 対象の家具が存在しませんでした");
				}
			}
			else
			{
				global::CP.LogUtility.LogError("NPCFixtureTimelineUtility: 対象のキャラクターが存在しませんでした");
			}
		}
	}
}
