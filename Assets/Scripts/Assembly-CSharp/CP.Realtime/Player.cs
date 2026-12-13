using System.Collections.Generic;

namespace CP.Realtime
{
	public class Player
	{
		protected PlayerProperty property;

		private IProtocol protocol;

		public PlayerProperty Property => property;

		public string UserId { get; protected set; }

		public string NickName { get; protected set; }

		public int Index { get; protected set; }

		public bool IsMasterClient { get; protected set; }

		public Player(string userId, IProtocol protocol, global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> keyMap)
		{
			UserId = userId;
			this.protocol = protocol;
			property = new PlayerProperty(keyMap);
		}

		public void ImportSyncData(RoomSyncPlayer syncData)
		{
			if (!(UserId != syncData.userId))
			{
				Index = syncData.index;
				if (syncData.playerProperty.values != null)
				{
					UnpackProperty(syncData.playerProperty);
				}
			}
		}

		public void ImportSyncData(string userId, DynamicPropertyPayload playerProperty)
		{
			bool flag = UserId != userId;
			if (playerProperty.values != null && !flag)
			{
				UnpackProperty(playerProperty);
			}
		}

		public void ImportSyncData(RoomSyncPlayerMaximal syncData)
		{
			if (!(UserId != syncData.userId))
			{
				Index = syncData.index;
				if (syncData.playerProperty.values != null)
				{
					UnpackProperty(syncData.playerProperty);
				}
			}
		}

		public void UpdateIndex(int index)
		{
			Index = index;
		}

		public void SwitchProperty(PlayerProperty next)
		{
			property = next;
		}

		public void UnpackProperty(byte[] payload)
		{
			property.Unpack(payload);
			if (property.ChageProps.Contains("nickname"))
			{
				NickName = property.Get<string>("nickname");
			}
		}

		public void UnpackProperty(DynamicPropertyPayload payload)
		{
			property.Unpack(payload);
			if (property.ChageProps.Contains("nickname"))
			{
				NickName = property.Get<string>("nickname");
			}
		}

		public void UpdateMasterClient(string ownerUserId)
		{
			IsMasterClient = UserId == ownerUserId;
		}
	}
}
