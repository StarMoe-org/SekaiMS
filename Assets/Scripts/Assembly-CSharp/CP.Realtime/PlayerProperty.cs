using System.Collections.Generic;

namespace CP.Realtime
{
	public class PlayerProperty : SyncProperty
	{
		public const string RESERVE_PROP_NAME_NICKNAME = "nickname";

		public const ushort RESERVE_PROP_ID_NICKNAME = 255;

		public PlayerProperty(global::System.Collections.Generic.Dictionary<string, global::CP.Realtime.SyncProperty.Meta> keyMap)
		{
			if (!keyMap.ContainsKey("nickname"))
			{
				Meta meta = default;
				keyMap.Add("nickname", new Meta(255, 4));
			}
			ImportKeyMap(keyMap);
		}
	}
}
