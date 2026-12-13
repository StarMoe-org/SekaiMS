using System;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public class ScreenLayerMysekaiDeliveryInformationModel
	{
		private readonly global::Sekai.ApiData.MasterBirthdayParty[] _currentMasterBirthdayPartyList;

		private global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[] _currentMasterBirthdayPartyMysekaiFixtures;

		private global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[] _currentMasterBirthdayPartyDeliveryTotalRewards;

		private int _selectedIndex;

		public global::Sekai.ApiData.MasterBirthdayParty[] CurrentMasterBirthdayPartyList => _currentMasterBirthdayPartyList;

		public global::Sekai.ApiData.MasterBirthdayPartyMysekaiFixture[] CurrentMasterBirthdayPartyMysekaiFixtures => _currentMasterBirthdayPartyMysekaiFixtures;

		public global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[] CurrentMasterBirthdayPartyDeliveryTotalRewards => _currentMasterBirthdayPartyDeliveryTotalRewards;

		public ScreenLayerMysekaiDeliveryInformationModel(int[] birthdayPartyIds)
		{
			_currentMasterBirthdayPartyList = birthdayPartyIds.Select((int id) => global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayParty(id)).ToArray();
		}

		public void LoadFixtures()
		{
			_currentMasterBirthdayPartyMysekaiFixtures = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayPartyMysekaiFixturesByPartyId(GetCurrentMasterBirthdayParty().id);
		}

		public void LoadRewards()
		{
			_currentMasterBirthdayPartyDeliveryTotalRewards = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayPartyDeliveryTotalRewardsByPartyId(GetCurrentMasterBirthdayParty().id);
		}

		public global::Sekai.ApiData.MasterBirthdayParty GetCurrentMasterBirthdayParty()
		{
			return _currentMasterBirthdayPartyList[_selectedIndex];
		}

		public void SetSelectedIndex(int index)
		{
			_selectedIndex = ((index >= 1) ? 1 : index) & ~((int)(((index < 1 && (uint)index >> 31 != 0) ? 1u : 0u) << 31) >> 31);
		}

		public string GetTutorialSlideBundleName()
		{
			MasterRuleSlide masterRuleSlideByType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRuleSlideByType("MYSEKAI_BIRTHDAY");
			if (masterRuleSlideByType == null)
			{
				throw new global::System.NullReferenceException();
			}
			return string.Format(masterRuleSlideByType.assetbundleName, _currentMasterBirthdayPartyList[_selectedIndex].assetbundleName);
		}
	}
}
