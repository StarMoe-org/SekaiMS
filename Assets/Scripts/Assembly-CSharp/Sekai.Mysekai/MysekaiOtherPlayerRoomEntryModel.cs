using System.Collections.Generic;
using System.Linq;
using Sekai.ApiData;


namespace Sekai.Mysekai
{
	public class MysekaiOtherPlayerRoomEntryModel
	{
		

		private global::System.Collections.Generic.List<global::Sekai.UserHonor> _userHonors;

		private global::System.Collections.Generic.List<global::Sekai.UserBondsHonor> _userBondsHonors;

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayout> UserMysekaiSiteHousingLayouts { get; private set; }

		public global::System.Collections.Generic.List<int> PublishedMysekaiSiteIds { get; private set; }

		public int MysekaiRank { get; private set; }

		public string MysekaiUserName { get; private set; }

		public global::Sekai.ApiData.UserMysekaiGate UserMysekaiGateData { get; private set; }

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting> UserMysekaiMusicPlayFixtureSettings { get; private set; }

		public int MysekaiHousingExhibitionId { get; private set; }

		public global::Sekai.ApiData.UserMysekaiPhoto[] UserMysekaiPhotos { get; private set; }

		public bool IsPublishedSite(int siteId)
		{
			return PublishedMysekaiSiteIds?.Contains(siteId) ?? false;
		}

		public MysekaiOtherPlayerRoomEntryModel(global::Sekai.ApiData.UserMysekaiRoomEntryResponse res)
		{
			UserMysekaiSiteHousingLayouts = res.userMysekaiSiteHousingLayouts;
			MysekaiRank = res.mysekaiRank;
			MysekaiUserName = res.userName;
			UserMysekaiMusicPlayFixtureSettings = res.userMysekaiMusicPlayFixtureSettings;
			UserMysekaiGateData = res.userMysekaiGate;
			UserMysekaiPhotos = res.userMysekaiPhotos.ToArray();
			_userHonors = res.userHonors.Select((global::Sekai.ApiData.UserHonorForMysekai x) =>
			{
				global::Sekai.UserHonor userHonor = new global::Sekai.UserHonor();
				int id = x.id;
				int level = x.level;
				userHonor.honorId = id;
				userHonor.level = level;
				return userHonor;
			}).ToList();
			_userBondsHonors = res.userBondsHonors.Select((global::Sekai.ApiData.UserHonorForMysekai x) =>
			{
				global::Sekai.UserBondsHonor userBondsHonor = new global::Sekai.UserBondsHonor();
				int id = x.id;
				int level = x.level;
				userBondsHonor.bondsHonorId = id;
				userBondsHonor.level = level;
				return userBondsHonor;
			}).ToList();
		}

		public MysekaiOtherPlayerRoomEntryModel(global::Sekai.ApiData.UserMysekaiHousingExhibitionEntryResponse res)
		{
			UserMysekaiSiteHousingLayouts = res.userMysekaiSiteHousingLayouts;
			MysekaiRank = res.mysekaiRank;
			MysekaiUserName = res.displayUserName;
			UserMysekaiMusicPlayFixtureSettings = res.userMysekaiMusicPlayFixtureSettings;
			global::Sekai.ApiData.UserMysekaiGate userMysekaiGate = new global::Sekai.ApiData.UserMysekaiGate();
			global::Sekai.ApiData.MysekaiHousingExhibitionMysekaiGate mysekaiHousingExhibitionMysekaiGate = res.mysekaiHousingExhibitionMysekaiGate;
			int mysekaiGateId = mysekaiHousingExhibitionMysekaiGate.mysekaiGateId;
			int mysekaiGateSkinId = mysekaiHousingExhibitionMysekaiGate.mysekaiGateSkinId;
			userMysekaiGate.mysekaiGateId = mysekaiGateId;
			userMysekaiGate.mysekaiGateSkinId = mysekaiGateSkinId;
			UserMysekaiGateData = userMysekaiGate;
			MysekaiHousingExhibitionId = res.mysekaiHousingExhibitionId;
		}

		

		public void SetUserMysekaiMusicPlayFixtureSettings(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiMusicPlayFixtureSetting> settings)
		{
			UserMysekaiMusicPlayFixtureSettings = settings;
		}

		public global::Sekai.UserBondsHonor GetUserBondsHonor(int honorId)
		{
			return _userBondsHonors.FirstOrDefault((global::Sekai.UserBondsHonor x) => x.bondsHonorId == honorId);
		}

		public global::Sekai.UserHonor GetUserHonor(int honorId)
		{
			return _userHonors.FirstOrDefault((global::Sekai.UserHonor x) => x.honorId == honorId);
		}
	}
}
