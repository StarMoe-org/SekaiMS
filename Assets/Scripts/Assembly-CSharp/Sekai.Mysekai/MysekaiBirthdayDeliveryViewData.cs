using System;
using CP;
using ReSekai.Decompiler;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiBirthdayDeliveryViewData
	{
		private readonly global::Sekai.ApiData.MasterBirthdayParty _masterBirthdayParty;

		private readonly global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[] _masterBirthdayPartyDeliveryRewards;

		private readonly int _memberBonus;

		private readonly int _maxDeliveryPoint;

		private int _currentMaterialQuantity;

		private float _deliveryGaugeFill;

		private int _remainingCount;

		private float _animationTime;

		public int BirthdayDeliveryId => _masterBirthdayParty.id;

		public int CharacterUnitId => _masterBirthdayParty.gameCharacterUnitId;

		public int MaterialItemId => _masterBirthdayParty.deliveryItemMaterialId;

		public int CurrentPoint { get; private set; }

		public int BeforePoint { get; private set; }

		public int AddPointInLoop { get; private set; }

		public int BeforeRequirePoint { get; private set; }

		public int AfterRequirePoint { get; private set; }

		public bool CanDelivery => _currentMaterialQuantity > 0;

		public float AnimationTime => _animationTime;

		public int MemberBonus => _memberBonus;

		public MysekaiDeliveryCharacterCell.ViewData CellViewData { get; private set; }

		public MysekaiBirthdayDeliveryViewData(BirthdayPartySiteData siteData, global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[] masterBirthdayPartyDeliveryRewards)
		{
			_masterBirthdayParty = siteData.MasterBirthdayParty;
			_masterBirthdayPartyDeliveryRewards = masterBirthdayPartyDeliveryRewards;
			_memberBonus = GetMemberBonusAmount();
			_maxDeliveryPoint = GetMaxDeliveryPoint();
			_currentMaterialQuantity = siteData.CurrentCostItemQuantity;
			CellViewData = new MysekaiDeliveryCharacterCell.ViewData
			{
				MaterialId = _masterBirthdayParty.deliveryItemMaterialId,
				Quantity = _currentMaterialQuantity
			};
			int currentDeliveryPoint = siteData.CurrentDeliveryPoint;
			int maxDeliveryPoint = _maxDeliveryPoint;
			int num = currentDeliveryPoint;
			int num2 = currentDeliveryPoint;
			int num3 = maxDeliveryPoint;
			int num4 = num2;
			CurrentPoint = num - num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			} * maxDeliveryPoint;
			int num5 = maxDeliveryPoint;
			int num6 = currentDeliveryPoint;
			int num7 = currentDeliveryPoint;
			int num8 = maxDeliveryPoint;
			int num9 = num7;
			AfterRequirePoint = num5 - (num6 - num8 switch
			{
				0 => 0, 
				-1 => -num9, 
				_ => num9 / num8, 
			} * maxDeliveryPoint);
		}

		public void UpdateViewData(UpdateBirthdayPartyProgressViewEventData eventData)
		{
			_animationTime = ((eventData.ActionState == DeliveryActionStateType.InDelivery) ? (_animationTime + eventData.AnimationTime) : 0f);
			if (eventData.IsProgressUpdate)
			{
				int currentMaterialQuantity = eventData.CurrentMaterialQuantity;
				MysekaiDeliveryCharacterCell.ViewData viewData = CellViewData;
				_currentMaterialQuantity = currentMaterialQuantity;
				viewData.Quantity = currentMaterialQuantity;
				int addBirthdayDeliveryPoint = eventData.AddBirthdayDeliveryPoint;
				int maxDeliveryPoint = _maxDeliveryPoint;
				AddPointInLoop = addBirthdayDeliveryPoint;
				int beforeBirthdayDeliveryPoint = eventData.BeforeBirthdayDeliveryPoint;
				int num = (CurrentPoint = eventData.CurrentBirthdayDeliveryPoint);
				BeforePoint = beforeBirthdayDeliveryPoint;
				int num2 = maxDeliveryPoint;
				int num3 = 0 - (num - addBirthdayDeliveryPoint);
				int num4 = num - addBirthdayDeliveryPoint;
				int num5 = maxDeliveryPoint;
				int num6 = num4;
				BeforeRequirePoint = num2 + (num3 + num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				} * maxDeliveryPoint);
				int num7 = maxDeliveryPoint;
				int num8 = 0 - num;
				int num9 = num;
				int num10 = maxDeliveryPoint;
				int num11 = num9;
				AfterRequirePoint = num7 + (num8 + num10 switch
				{
					0 => 0, 
					-1 => -num11, 
					_ => num11 / num10, 
				} * maxDeliveryPoint);
			}
		}

		public void UpdateMaterialQuantity(int materialQuantity)
		{
			MysekaiDeliveryCharacterCell.ViewData viewData = CellViewData;
			_currentMaterialQuantity = materialQuantity;
			viewData.Quantity = materialQuantity;
		}

		public void ResetAnimationTime()
		{
			_animationTime = 0f;
		}

		public float GetDeliveryGaugeFill()
		{
			int maxDeliveryPoint = _maxDeliveryPoint;
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(CurrentPoint, maxDeliveryPoint);
			float result;
			if (!(num / (float)maxDeliveryPoint < 0f))
			{
				float num2 = num / (float)maxDeliveryPoint;
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				result = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		private int GetMemberBonusAmount()
		{
			global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[] masterBirthdayPartyDeliveryPointBonusesByPartyId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayPartyDeliveryPointBonusesByPartyId(_masterBirthdayParty.id);
			int num;
			if (!masterBirthdayPartyDeliveryPointBonusesByPartyId.IsNullOrEmpty())
			{
				if (masterBirthdayPartyDeliveryPointBonusesByPartyId.Length < 1)
				{
					num = 0;
				}
				else
				{
					long num2 = 0L;
					int num3 = 0;
					num = 0;
					while (true)
					{
						global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus masterBirthdayPartyDeliveryPointBonus = masterBirthdayPartyDeliveryPointBonusesByPartyId[(nint)num2];
						if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(masterBirthdayPartyDeliveryPointBonus.cardId) != null)
						{
							num = masterBirthdayPartyDeliveryPointBonus.rate + num;
						}
						if (num3 + 1 >= masterBirthdayPartyDeliveryPointBonusesByPartyId.Length)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		private int GetMaxDeliveryPoint()
		{
			if (_masterBirthdayPartyDeliveryRewards.IsNullOrEmpty())
			{
				global::UnityEngine.Debug.LogWarning("MasterBirthdayPartyDeliveryRewardsがありません");
				return 0;
			}
			return _masterBirthdayPartyDeliveryRewards.Last().requirement;
		}
	}
}
