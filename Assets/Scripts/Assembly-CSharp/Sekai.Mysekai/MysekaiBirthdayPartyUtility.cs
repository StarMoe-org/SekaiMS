using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public static class MysekaiBirthdayPartyUtility
	{
		public static bool IsWithinBirthdayTime(global::Sekai.ApiData.MasterBirthdayParty master)
		{
			long startAt = master.startAt;
			long closedAt = master.closedAt;
			if (global::Sekai.TimeUtility.IsWithinTime(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentJoinSceneTimeStamp, startAt, closedAt))
			{
				return true;
			}
			return global::Sekai.TimeUtility.IsWithinCurrentTime(startAt, closedAt);
		}

		public static bool IsWithinBirthdayStartTime(int birthdayPartyId)
		{
			global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayParty(birthdayPartyId);
			if (masterBirthdayParty != null)
			{
				return IsWithinBirthdayStartTime(masterBirthdayParty);
			}
			return false;
		}

		public static bool IsWithinBirthdayStartTime(global::Sekai.ApiData.MasterBirthdayParty master)
		{
			return global::Sekai.TimeUtility.IsWithinCurrentTime(master.birthdayStartAt, master.closedAt);
		}

		public static bool IsVirtualSingerAnniversary(global::Sekai.ApiData.MasterBirthdayParty birthdayParty)
		{
			global::Sekai.MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(birthdayParty.gameCharacterUnitId);
			if (masterGameCharacterUnit == null)
			{
				return false;
			}
			global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterGameCharacterUnit.gameCharacterId);
			if (masterGameCharacter == null)
			{
				return false;
			}
			return masterGameCharacter.UnitType == global::Sekai.UnitType.piapro;
		}

		public static bool IsWithinBirthdayTimeByFixtureId(int fixtureId)
		{
			if (MysekaiFixtureUtility.IsBirthDayCutSceneFixture(fixtureId))
			{
				global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixtureByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixtureByFixtureId(fixtureId);
				if (masterSystemFixtureByFixtureId == null)
				{
					return false;
				}
				global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayParty(masterSystemFixtureByFixtureId.externalId);
				if (masterBirthdayParty == null)
				{
					return false;
				}
				return global::Sekai.TimeUtility.IsWithinCurrentTime(masterBirthdayParty.startAt, masterBirthdayParty.closedAt);
			}
			return false;
		}

		public static bool IsFixtureBirthdayCutSceneActive(int fixtureId)
		{
			if (MysekaiFixtureUtility.IsBirthDayCutSceneFixture(fixtureId))
			{
				global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixtureByFixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixtureByFixtureId(fixtureId);
				if (masterSystemFixtureByFixtureId == null)
				{
					return false;
				}
				return IsWithinBirthdayStartTime(masterSystemFixtureByFixtureId.externalId);
			}
			return false;
		}
	}
}
