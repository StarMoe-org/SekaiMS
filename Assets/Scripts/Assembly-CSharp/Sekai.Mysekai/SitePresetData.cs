using System.Collections.Generic;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class SitePresetData
	{
		private int _presetGroupId;

		private readonly global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot> _slotDataList = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot>();

		public int PresetGroupId => _presetGroupId;

		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot> SlotDataList => _slotDataList;

		public SitePresetData(int groupId)
		{
			_presetGroupId = groupId;
		}

		public void Setup()
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot[] userMysekaiSiteHousingPresetSlots = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiSiteHousingPresetSlots;
			if (userMysekaiSiteHousingPresetSlots == null || userMysekaiSiteHousingPresetSlots.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot userMysekaiSiteHousingPresetSlot = userMysekaiSiteHousingPresetSlots[(nint)num];
				if (userMysekaiSiteHousingPresetSlot.mysekaiSiteHousingPresetGroupId == _presetGroupId)
				{
					_slotDataList.Add(userMysekaiSiteHousingPresetSlot);
				}
				if (num2 + 1 >= userMysekaiSiteHousingPresetSlots.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}
	}
}
