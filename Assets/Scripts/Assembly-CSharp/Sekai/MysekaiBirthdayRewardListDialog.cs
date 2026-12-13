using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class MysekaiBirthdayRewardListDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.RectTransform _listViewContentsRoot;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.VerticalLayoutGroup _contentLayoutGroup;

		[global::UnityEngine.SerializeField]
		protected UIPartsRewardListCell _cellPrefab;

		private readonly global::System.Collections.Generic.List<global::Sekai.UIPartsRewardListCell> _rewardCells = new global::System.Collections.Generic.List<global::Sekai.UIPartsRewardListCell>();

		public void Setup(int birthdayPartyId, global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward[] masterTotalRewardList)
		{
			string format = WordingManager.Get("WORD_BIRTHDAY_MISSION_REWARD_TITLE");
			global::Sekai.ApiData.UserBirthdayParty userBirthdayParty = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserBirthdayParty(birthdayPartyId);
			int num = masterTotalRewardList.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					UIPartsRewardListCell cellPrefab = _cellPrefab;
					if (cellPrefab is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Sekai.ApiData.MasterBirthdayPartyDeliveryTotalReward masterBirthdayPartyDeliveryTotalReward = masterTotalRewardList[(nint)num3];
					UIPartsRewardListCell uIPartsRewardListCell = global::CP.GameObjectUtility.Instantiate<UIPartsRewardListCell>(cellPrefab.gameObject, _listViewContentsRoot);
					string title = string.Format(format, masterBirthdayPartyDeliveryTotalReward.requirement);
					int requirement = masterBirthdayPartyDeliveryTotalReward.requirement;
					int num5;
					bool flag;
					if (userBirthdayParty != null)
					{
						int obtainedMysekaiMaterialCount = userBirthdayParty.obtainedMysekaiMaterialCount;
						int? num4 = null;
						num4 = obtainedMysekaiMaterialCount;
						bool hasValue = num4.HasValue;
						num5 = num4.GetValueOrDefault();
						flag = hasValue;
					}
					else
					{
						flag = false;
						num5 = 0;
					}
					SetupRewardResources(uIPartsRewardListCell, masterBirthdayPartyDeliveryTotalReward.resourceBoxId, title, flag && requirement <= num5);
					_rewardCells.Add(uIPartsRewardListCell);
					num = masterTotalRewardList.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				SetFocusCell();
			}
			else
			{
				SetFocusCell();
			}
		}

		private void SetupRewardResources(UIPartsRewardListCell rankObj, int resourceBoxId, string title, bool isShowGetIcon)
		{
			rankObj.CreateCell("birthday_party_delivery_total_reward", resourceBoxId, title, isShowGetIcon);
		}

		private void SetFocusCell()
		{
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(_listViewContentsRoot);
			global::System.Collections.Generic.List<global::Sekai.UIPartsRewardListCell>.Enumerator enumerator = _rewardCells.GetEnumerator();
			float num = 0f;
			try
			{
				while (enumerator.MoveNext())
				{
					UIPartsRewardListCell current = enumerator.Current;
					if (!current.IsGetEnable)
					{
						break;
					}
					num += current.CellHeight + _contentLayoutGroup.spacing;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			global::UnityEngine.Vector2 anchoredPosition = _listViewContentsRoot.anchoredPosition;
			global::UnityEngine.UI.VerticalLayoutGroup contentLayoutGroup = _contentLayoutGroup;
			global::UnityEngine.RectTransform listViewContentsRoot = _listViewContentsRoot;
			float spacing = contentLayoutGroup.spacing;
			global::UnityEngine.Vector2 offsetMin = listViewContentsRoot.offsetMin;
			_listViewContentsRoot.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = ((num + spacing >= -offsetMin.y) ? (-offsetMin.y) : (anchoredPosition.y + (num + spacing)))
			};
		}

		private void OnDestroy()
		{
			foreach (UIPartsRewardListCell rewardCell in _rewardCells)
			{
				if (!(rewardCell == null))
				{
					UnityEngine.Object.Destroy(rewardCell.gameObject);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.UIPartsRewardListCell> rewardCells = _rewardCells;
			int count = rewardCells.Count;
			rewardCells.Clear();
		}
	}
}
