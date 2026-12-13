using System;
using System.Collections.Generic;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai.Inventory
{
	public class DisassembleRewardPreview : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_demolitionRewardViewItems")]
		private DisassembleRewardPreviewItem[] _disassembleRewardViewItems;

		private global::Sekai.UI.CustomTextMesh _titleText;

		private RecycleView _recycleView;

		private global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>[] _rewardData;

		public int Setup(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData data, int selectedNum)
		{
			_rewardData = DisassembleUtility.CalcDisassembleReward(data, selectedNum);
			DisassembleRewardPreviewItem[] disassembleRewardViewItems = _disassembleRewardViewItems;
			int num = 0;
			long num2 = 0L;
			int num3 = 0;
			while (num < disassembleRewardViewItems.Length)
			{
				global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>[] rewardData = _rewardData;
				if (rewardData == null)
				{
					throw new global::System.NullReferenceException();
				}
				DisassembleRewardPreviewItem disassembleRewardPreviewItem = disassembleRewardViewItems[(nint)num2];
				int num4 = rewardData.Length;
				global::UnityEngine.GameObject gameObject = disassembleRewardPreviewItem.gameObject;
				if (num < num4)
				{
					gameObject.SetActive(value: true);
					DisassembleRewardPreviewItem[] disassembleRewardViewItems2 = _disassembleRewardViewItems;
					if ((uint)num >= (uint)disassembleRewardViewItems2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>[] rewardData2 = _rewardData;
					if ((uint)num >= (uint)rewardData2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					disassembleRewardViewItems2[(nint)num2].Setup(new global::Sekai.UserResource(((global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>)rewardData2[(nint)num2]).Key, ((global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>)rewardData2[(nint)num2]).Value));
					num3 = ((global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>)_rewardData[(nint)num2]).Value + num3;
				}
				else
				{
					gameObject.SetActive(value: false);
				}
				disassembleRewardViewItems = _disassembleRewardViewItems;
				num2 = (uint)(num + 1);
				num++;
			}
			return num3;
		}
	}
}
