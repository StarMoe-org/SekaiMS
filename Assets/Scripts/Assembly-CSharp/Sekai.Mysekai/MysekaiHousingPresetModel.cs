using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public class MysekaiHousingPresetModel
	{
		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.SitePresetData> _sitePresetDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.SitePresetData>();

		public MysekaiHousingPresetModel()
		{
			Setup();
		}

		private void Setup()
		{
			int num = 1;
			while (true)
			{
				SitePresetData sitePresetData = new SitePresetData(num);
				sitePresetData.Setup();
				_sitePresetDataList.Add(sitePresetData);
				if (num + 1 == 4)
				{
					break;
				}
				num++;
			}
		}

		public SitePresetData GetPresetSlotDataList(int presetGroupId)
		{
			foreach (SitePresetData sitePresetData in _sitePresetDataList)
			{
				if (sitePresetData.PresetGroupId != presetGroupId)
				{
					continue;
				}
				return sitePresetData;
			}
			return null;
		}
	}
}
