using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Mysekai;


namespace Sekai
{
	public class MysekaiBootData
	{
		

		public MenuScreenType ScreenType { get; set; }

		public global::Sekai.Mysekai.GameStateType GameStateType { get; set; }

		public MysekaiSiteType SiteType { get; set; }

		public global::Sekai.ApiData.UserMysekaiGate UserMysekaiGate { get; set; }

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> UserMysekaiGateCharacters { get; set; }

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> TalkIds { get; set; }

		public bool IsOfflineMode { get; set; }

		public bool IsRefreshed { get; set; }

		public MysekaiVisitType VisitType { get; set; }

		public bool HasReturnedFromOtherRoom { get; set; }

		public long EnabledMysekaiOwnerId { get; set; }

		public int HousingExhibitionId { get; }

		public bool IsExhibitionMode => HousingExhibitionId != 0;

		

		public MysekaiBootData(global::Sekai.ApiData.UserMysekaiGate userMysekaiGate, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> userMysekaiGateCharacters, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> talkIds = null, MenuScreenType screenType = MenuScreenType.MysekaiHome, MysekaiSiteType siteType = MysekaiSiteType.home_site, global::Sekai.Mysekai.GameStateType gameStateType = global::Sekai.Mysekai.GameStateType.Normal, bool isOfflineMode = false, MysekaiVisitType visitType = MysekaiVisitType.id_search, bool isRefreshed = false, bool hasReturnedFromOtherRoom = false, int housingExhibitionId = 0)
		{
			UserMysekaiGateCharacters = userMysekaiGateCharacters;
			GameStateType = gameStateType;
			SiteType = siteType;
			ScreenType = screenType;
			UserMysekaiGate = userMysekaiGate;
			TalkIds = talkIds;
			VisitType = visitType;
			IsOfflineMode = isOfflineMode;
			IsRefreshed = isRefreshed;
			HasReturnedFromOtherRoom = hasReturnedFromOtherRoom;
			HousingExhibitionId = housingExhibitionId;
		}

		

		public void AddGateCharacters([global::JetBrains.Annotations.NotNullAttribute] global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.UserMysekaiGateCharacter> charactersToAdd)
		{
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>(UserMysekaiGateCharacters.Select((global::Sekai.ApiData.UserMysekaiGateCharacter c) => c.mysekaiGameCharacterUnitGroupId));
			foreach (global::Sekai.ApiData.UserMysekaiGateCharacter item in charactersToAdd)
			{
				if (hashSet.Add(item.mysekaiGameCharacterUnitGroupId))
				{
					UserMysekaiGateCharacters.Add(item);
				}
			}
		}
	}
}
