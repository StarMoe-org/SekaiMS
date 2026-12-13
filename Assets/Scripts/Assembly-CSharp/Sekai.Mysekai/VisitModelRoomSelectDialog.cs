using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class VisitModelRoomSelectDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown _customDropdown;

		private global::Sekai.ApiData.MasterMysekaiHousingExhibition[] _masterList;

		private int _index;

		public void Setup(global::System.Action<int> onClickOk)
		{
			_masterList = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiHousingExhibitionInSeason();
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			global::Sekai.ApiData.MasterMysekaiHousingExhibition[] masterList = _masterList;
			if (masterList.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					list.Add(masterList[(nint)num].displayUserName);
					if (num2 + 1 >= masterList.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			_customDropdown.Setup(list, 0, OnSelect);
			onClickOK = () =>
			{
				global::System.Action<int> action = onClickOk;
				if (action != null)
				{
					VisitModelRoomSelectDialog visitModelRoomSelectDialog = this;
					action(visitModelRoomSelectDialog._masterList[visitModelRoomSelectDialog._index].id);
				}
			};
		}

		private void OnSelect(int index)
		{
			_index = index;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
		}
	}
}
