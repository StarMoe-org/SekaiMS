using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CP.Realtime;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MatchingRoom : global::Sekai.Mysekai.Multi.RoomBase
	{
		private global::System.Action onJoined;

		private bool isMatching;

		public new string CachedRoomName { get; protected set; } = string.Empty;

		public void JoinOrCreateRoom(string roomId)
		{
			global::CP.Realtime.DynamicPropertyPayload playerProperty = MyPlayer.Property.PackToObject();
			JoinMysekai(global::CP.BinarySerializer.Serialize(new global::Sekai.Mysekai.Multi.JoinOrCreateMysekaiRoomRequest
			{
				roomId = roomId,
				playerProperty = playerProperty
			}), global::CP.Realtime.Room.RoomSyncType.All);
		}

		public void SetupJoinMysekai(global::System.Action onJoined, global::System.Action onError)
		{
			this.onJoined = onJoined;
			cachedPlayerInfo.Clear();
			CurrentStep = global::Sekai.Mysekai.Multi.MultiplayConst.MatchingStep.SearchRoom;
			OnError = onError;
			CachedRoomName = string.Empty;
			CreateRoomProperty();
			bool flag = CreatePlayerProperties(MyPlayer);
			isMatching = true;
		}

		public void StartComeback(global::System.Action onJoined, global::System.Action onError)
		{
			this.onJoined = onJoined;
			cachedPlayerInfo.Clear();
			CurrentStep = global::Sekai.Mysekai.Multi.MultiplayConst.MatchingStep.SearchRoom;
			OnError = onError;
			CachedRoomName = string.Empty;
			CreateRoomProperty();
			bool flag = CreatePlayerProperties(MyPlayer);
			isMatching = true;
		}

		public static bool CreatePlayerProperties(global::CP.Realtime.Player player)
		{
			player.Property.ClearAll();
			player.Property.ClearSendData();
			global::Sekai.Mysekai.Multi.RoomUserBasicInfo roomUserBasicInfo = new global::Sekai.Mysekai.Multi.RoomUserBasicInfo();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.ExistsInstance && global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information != null)
			{
				try
				{
					int deckId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck;
					global::Sekai.UserDeck userDeck = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.DeckList.userDecks.Where((global::Sekai.UserDeck x) => x.deckId == deckId).FirstOrDefault();
					global::Sekai.UserCard card = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(userDeck.leader);
					global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(card.cardId);
					global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
					int totalPowerIncludeBuff = new global::Sekai.LiveDeckData(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck).TotalPowerIncludeBuff;
					global::System.Collections.Generic.Dictionary<global::Sekai.HonorSlot, global::Sekai.UserProfileHonor> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.HonorSlot, global::Sekai.UserProfileHonor>(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userProfileHonors.Count);
					for (int num = 0; num < global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userProfileHonors.Count; num++)
					{
						global::Sekai.UserProfileHonor userProfileHonor = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userProfileHonors[num];
						dictionary.Add((global::Sekai.HonorSlot)userProfileHonor.seq, userProfileHonor);
					}
					roomUserBasicInfo.CardId = userDeck.leader;
					roomUserBasicInfo.CardLevel = card.level;
					roomUserBasicInfo.CardMasterRank = card.masterRank;
					roomUserBasicInfo.TotalPowerIncludeBuff = totalPowerIncludeBuff;
					roomUserBasicInfo.IsTraining = card.specialTrainingStatus == "done";
					roomUserBasicInfo.DefaultImage = card.defaultImage;
					if (dictionary.TryGetValue(global::Sekai.HonorSlot.main, out var value))
					{
						roomUserBasicInfo.MainHonor = new global::Sekai.Mysekai.Multi.RoomUserHonorInfo(userHonorMission: global::Sekai.HonorUtility.TryFindUserHonorMission(userHonorMissions: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray(), userProfileHonor: value), profileHonor: value);
					}
					else
					{
						roomUserBasicInfo.MainHonor = new global::Sekai.Mysekai.Multi.RoomUserHonorInfo(0, 0, 0);
					}
					global::Sekai.HonorSlot[] array = new global::Sekai.HonorSlot[2];
					int num2 = array.Length;
					array[0] = global::Sekai.HonorSlot.sub1;
					array[1] = global::Sekai.HonorSlot.sub2;
					roomUserBasicInfo.SubHonors = new global::Sekai.Mysekai.Multi.RoomUserHonorInfo[num2];
					if (array.Length >= 1)
					{
						long num3 = 8L;
						long num4 = 0L;
						while (true)
						{
							if (dictionary.TryGetValue(array[(nint)(num3 + -8L)], out var value2))
							{
								global::Sekai.UserHonorMission userHonorMission = global::Sekai.HonorUtility.TryFindUserHonorMission(userHonorMissions: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetHonorMissionMap().Values.ToArray(), userProfileHonor: value2);
								global::Sekai.Mysekai.Multi.RoomUserHonorInfo[] subHonors = roomUserBasicInfo.SubHonors;
								global::Sekai.Mysekai.Multi.RoomUserHonorInfo roomUserHonorInfo = new global::Sekai.Mysekai.Multi.RoomUserHonorInfo(value2, userHonorMission);
								if (subHonors == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (roomUserHonorInfo != null)
								{
									object obj = roomUserHonorInfo;
									if (((!subHonors.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
									{
										throw new global::System.ArrayTypeMismatchException();
									}
								}
								if ((uint)(num3 + -8L) >= (uint)subHonors.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								subHonors[(nint)num4] = roomUserHonorInfo;
							}
							else
							{
								global::Sekai.Mysekai.Multi.RoomUserHonorInfo[] subHonors2 = roomUserBasicInfo.SubHonors;
								global::Sekai.Mysekai.Multi.RoomUserHonorInfo roomUserHonorInfo2 = new global::Sekai.Mysekai.Multi.RoomUserHonorInfo(0, 0, 0);
								if (subHonors2 == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (roomUserHonorInfo2 != null)
								{
									object obj2 = roomUserHonorInfo2;
									if (((!subHonors2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
									{
										throw new global::System.ArrayTypeMismatchException();
									}
								}
								if ((uint)(num3 + -8L) >= (uint)subHonors2.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								subHonors2[(nint)num4] = roomUserHonorInfo2;
							}
							if (num3 + -7L >= array.Length)
							{
								break;
							}
							num3++;
							num4++;
						}
					}
					player.Property.AddSendData("BASIC_INFO", roomUserBasicInfo);
					player.Property.AddSendData("nickname", global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.name);
					global::Sekai.UserAvatar avatar = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatar;
					player.Property.AddSendData("A_CID", ((int?)avatar.avatarCostumeId).HasValue ? avatar.avatarCostumeId.Value : 0);
					player.Property.AddSendData("A_SCID", ((int?)avatar.avatarSkinColorId).HasValue ? avatar.avatarSkinColorId.Value : 0);
					player.Property.AddSendData("A_AID", ((int?)avatar.avatarAccessoryId).HasValue ? avatar.avatarAccessoryId.Value : 0);
					player.Property.AddSendData("A_CDID", ((int?)avatar.avatarCoordinateId).HasValue ? avatar.avatarCoordinateId.Value : 0);
					player.Property.AddSendData("PLAYER_STATUS_ICON_TYPE", 0);
					player.Property.AddSendData("PLACE", 0);
					player.Property.AddSendData("AVATAR_VISIBLE", false);
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					return false;
				}
			}
			else
			{
				roomUserBasicInfo.IsTraining = false;
				roomUserBasicInfo.CardId = 1;
				roomUserBasicInfo.CardLevel = 20;
				roomUserBasicInfo.CardMasterRank = 1;
				roomUserBasicInfo.TotalPowerIncludeBuff = 0;
				roomUserBasicInfo.DefaultImage = "original";
				roomUserBasicInfo.MainHonor = new global::Sekai.Mysekai.Multi.RoomUserHonorInfo(1, 1, 0);
				roomUserBasicInfo.SubHonors = new global::Sekai.Mysekai.Multi.RoomUserHonorInfo[2]
				{
					new global::Sekai.Mysekai.Multi.RoomUserHonorInfo(2, 1, 0),
					new global::Sekai.Mysekai.Multi.RoomUserHonorInfo(3, 1, 0)
				};
				player.Property.AddSendData("BASIC_INFO", roomUserBasicInfo);
				player.Property.AddSendData("A_CID", 1);
				player.Property.AddSendData("A_SCID", 1);
				player.Property.AddSendData("A_AID", 1);
				player.Property.AddSendData("A_CDID", 0);
				player.Property.AddSendData("nickname", "test player");
			}
			return true;
		}

		private void JoinComplete()
		{
			if (ctx.IsCancellationRequested)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MultiplayCore>.Instance.Disconnect();
				return;
			}
			StopSync();
			CachedRoomName = RoomId;
			global::System.Action action = onJoined;
			isMatching = false;
			action?.Invoke();
		}

		private void JoinError()
		{
			global::System.Action onError = OnError;
			isMatching = false;
			CurrentStep = global::Sekai.Mysekai.Multi.MultiplayConst.MatchingStep.JoinFailed;
			onError?.Invoke();
		}

		private void CreateRoomProperty()
		{
			roomProperty.ClearAll();
			roomProperty.ClearSendData();
		}

		protected override void OnRoomSyncComplete()
		{
			CachedRoomName = RoomId;
			if (isMatching)
			{
				JoinComplete();
			}
		}

		protected override void OnCreateRoom()
		{
			JoinComplete();
		}

		protected override void OnCreateRoomFailed()
		{
			global::System.Action onError = OnError;
			isMatching = false;
			CurrentStep = global::Sekai.Mysekai.Multi.MultiplayConst.MatchingStep.JoinFailed;
			onError?.Invoke();
		}

		protected override void OnJoinRoom()
		{
			JoinComplete();
		}

		protected override void OnJoinRoomFailed(global::CP.Realtime.Room.JoinFailedCause cause)
		{
			global::System.Action onError = OnError;
			isMatching = false;
			CurrentStep = global::Sekai.Mysekai.Multi.MultiplayConst.MatchingStep.JoinFailed;
			onError?.Invoke();
		}

		protected override void OnSwitchMasterClient(global::CP.Realtime.Player masterClient)
		{
		}

		protected override void OnRoomSyncError()
		{
		}

		protected new void SetupStatusPreJoining()
		{
			CurrentJoinStatus = global::CP.Realtime.Room.JoinStatus.PreJoining;
			JoinStartTme = global::UnityEngine.Time.realtimeSinceStartup;
		}
	}
}
