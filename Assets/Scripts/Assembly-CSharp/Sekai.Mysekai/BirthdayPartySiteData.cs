using System;
using System.Collections.Generic;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Utility;

namespace Sekai.Mysekai
{
	public class BirthdayPartySiteData
	{
		public readonly global::Sekai.ApiData.MasterBirthdayParty MasterBirthdayParty;

		public readonly float MemberBonus;

		public readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> DropItemModelList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel>();

		public readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> UnSynchronizedDropItemModelList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel>();

		public readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> UnSynchronizedAutoGatherItemModelList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel>();

		private int _synchronizedCostMaterialQuantity;

		private readonly int _deliveryBasePoint;

		private readonly int _rewardLoopRequirement;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.UserBirthdayParty UserBirthdayParty { get; private set; }

		public DeliverySiteDropRangeData DropRangeData { get; private set; }

		public int DropCount
		{
			get
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> dropItemModelList = DropItemModelList;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> unSynchronizedDropItemModelList = UnSynchronizedDropItemModelList;
				int count = dropItemModelList.Count;
				return unSynchronizedDropItemModelList.Count + count;
			}
		}

		public bool IsWithinDropItemLimit => DropCount < MaxDropItemCount;

		public int UnsynchronizedCostMaterialQuantity { get; private set; }

		public int MaxDropItemCount { get; private set; }

		public int SynchronizedDeliveryPoint { get; private set; }

		public int UnsynchronizedDeliveryPoint { get; private set; }

		public int BirthdayDeliveryId => MasterBirthdayParty.id;

		public int CurrentCostItemQuantity => _synchronizedCostMaterialQuantity - UnsynchronizedCostMaterialQuantity;

		public int CurrentDeliveryPoint
		{
			get
			{
				int num = SynchronizedDeliveryPoint;
				return UnsynchronizedDeliveryPoint + num;
			}
		}

		public int TotalDropMysekaiMaterialCount
		{
			get
			{
				int num = SynchronizedDeliveryPoint;
				int num2 = UnsynchronizedDeliveryPoint;
				int rewardLoopRequirement = _rewardLoopRequirement;
				int num3 = num2 + num;
				int num4 = rewardLoopRequirement;
				int num5 = num3;
				return num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				};
			}
		}

		public bool CanDelivery => _synchronizedCostMaterialQuantity - UnsynchronizedCostMaterialQuantity > 0;

		public BirthdayPartySiteData([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterBirthdayParty master)
		{
			MasterBirthdayParty = master;
			MemberBonus = 0f;
			global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus[] masterBirthdayPartyDeliveryPointBonusesByPartyId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayPartyDeliveryPointBonusesByPartyId(master.id);
			if (!masterBirthdayPartyDeliveryPointBonusesByPartyId.IsNullOrEmpty() && masterBirthdayPartyDeliveryPointBonusesByPartyId.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterBirthdayPartyDeliveryPointBonus masterBirthdayPartyDeliveryPointBonus = masterBirthdayPartyDeliveryPointBonusesByPartyId[(nint)num];
					if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(masterBirthdayPartyDeliveryPointBonus.cardId) != null)
					{
						int rate = masterBirthdayPartyDeliveryPointBonus.rate;
						MemberBonus += (float)rate / 100f;
					}
					if (num2 + 1 >= masterBirthdayPartyDeliveryPointBonusesByPartyId.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			_deliveryBasePoint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("birthday_party_delivery_base_point");
			_synchronizedCostMaterialQuantity = global::Sekai.Utility.UserDataUtility.GetHaveQuantity(master.deliveryItemMaterialId, global::Sekai.Constants.ResourceType.material);
			UserBirthdayParty = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserBirthdayParty(master.id);
			SynchronizedDeliveryPoint = UserBirthdayParty?.deliveryTotalPoint ?? 0;
			global::Sekai.ApiData.MasterBirthdayPartyDeliveryReward[] masterBirthdayPartyDeliveryRewardsByPartyId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBirthdayPartyDeliveryRewardsByPartyId(master.id);
			_rewardLoopRequirement = (masterBirthdayPartyDeliveryRewardsByPartyId.IsNullOrEmpty() ? 1 : masterBirthdayPartyDeliveryRewardsByPartyId.Last().requirement);
			MaxDropItemCount = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("birthday_party_delivery_reward_drop_upper_limit");
			DropRangeData = DeliverySiteDropRangeData.CreateAllRangeData();
		}

		public void CalculateDeliveryData(int predicateAddCostCount)
		{
			int synchronizedCostMaterialQuantity = _synchronizedCostMaterialQuantity;
			int num = UnsynchronizedCostMaterialQuantity;
			if (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) < 1)
			{
				return;
			}
			int deliveryBasePoint = _deliveryBasePoint;
			float memberBonus = MemberBonus;
			UnsynchronizedCostMaterialQuantity = (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)) + num;
			double num4;
			if (!((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31))) >= 0f))
			{
				if ((((double)((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))) != global::System.Math.Truncate((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31))))) ? ((double)((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))) - global::System.Math.Truncate((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31))))) : (((double)((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))) == 0.0) ? ((double)((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31))))) : ((!((double)((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num2 = -1.0;
					double num3 = global::System.Math.Truncate((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31))));
					num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))) + num2) : global::System.Math.Truncate((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))));
				}
				else
				{
					num4 = global::System.Math.Ceiling((double)((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))) + -0.5);
				}
			}
			else if ((((double)((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))) != global::System.Math.Truncate((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31))))) ? ((double)((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))) - global::System.Math.Truncate((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31))))) : (((double)((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))) == 0.0) ? ((double)((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31))))) : ((!((double)((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num2 = 1.0;
				double num5 = global::System.Math.Truncate((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31))));
				num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))) + num2) : global::System.Math.Truncate((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))));
			}
			else
			{
				num4 = global::System.Math.Floor((double)((memberBonus + 1f) * (float)(deliveryBasePoint * (((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? (synchronizedCostMaterialQuantity - num) : predicateAddCostCount) & ~((int)((((synchronizedCostMaterialQuantity - num <= predicateAddCostCount) ? ((uint)(synchronizedCostMaterialQuantity - num) >> 31 != 0) : ((uint)predicateAddCostCount >> 31 != 0)) ? 1u : 0u) << 31) >> 31)))) + 0.5);
			}
			int num6 = UnsynchronizedDeliveryPoint;
			int num7;
			if (num4 == double.PositiveInfinity)
			{
				num7 = int.MinValue;
			}
			else
			{
				double num8 = num4;
				num7 = ((num8 == num8) ? ((!(num8 < 2147483648.0)) ? int.MaxValue : ((num8 > -2147483648.0) ? ((int)num8) : int.MinValue)) : 0);
			}
			UnsynchronizedDeliveryPoint = num7 + num6;
		}

		public void UpdateSynchronizedData()
		{
			_synchronizedCostMaterialQuantity = global::Sekai.Utility.UserDataUtility.GetHaveQuantity(MasterBirthdayParty.deliveryItemMaterialId, global::Sekai.Constants.ResourceType.material);
			UserBirthdayParty = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserBirthdayParty(MasterBirthdayParty.id);
			int num = UserBirthdayParty?.deliveryTotalPoint ?? 0;
			UnsynchronizedCostMaterialQuantity = 0;
			SynchronizedDeliveryPoint = num;
			UnsynchronizedDeliveryPoint = 0;
			if (UnSynchronizedDropItemModelList.Any())
			{
				DropItemModelList.AddRange(UnSynchronizedDropItemModelList);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> unSynchronizedDropItemModelList = UnSynchronizedDropItemModelList;
				int count = unSynchronizedDropItemModelList.Count;
				unSynchronizedDropItemModelList.Clear();
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> unSynchronizedAutoGatherItemModelList = UnSynchronizedAutoGatherItemModelList;
			int count2 = unSynchronizedAutoGatherItemModelList.Count;
			unSynchronizedAutoGatherItemModelList.Clear();
			DropRangeData = DeliverySiteDropRangeData.CreateAllRangeData();
		}

		public bool HasDropItem(MysekaiUniqueID uid)
		{
			if (DropItemModelList.Any((MysekaiDropItemModel item) => item.Uid == uid))
			{
				return true;
			}
			return UnSynchronizedDropItemModelList.Any((MysekaiDropItemModel item) => item.Uid == uid);
		}

		public MysekaiDropItemModel GetDropItem(MysekaiUniqueID uid)
		{
			MysekaiDropItemModel mysekaiDropItemModel = DropItemModelList.FirstOrDefault((MysekaiDropItemModel x) => x.Uid == uid);
			if (mysekaiDropItemModel != null)
			{
				return mysekaiDropItemModel;
			}
			return UnSynchronizedDropItemModelList.FirstOrDefault((MysekaiDropItemModel x) => x.Uid == uid);
		}

		public void AddDropItem(MysekaiDropItemModel itemModel, bool isSynchronized)
		{
			if (itemModel != null)
			{
				((!isSynchronized) ? UnSynchronizedDropItemModelList : DropItemModelList).Add(itemModel);
			}
		}

		public void RemoveDropItem(MysekaiUniqueID uid)
		{
			int num = DropItemModelList.RemoveAll((MysekaiDropItemModel item) => item.Uid == uid);
			UnSynchronizedDropItemModelList.RemoveAll((MysekaiDropItemModel item) => item.Uid == uid);
		}

		public void ChangeDropItemRangeData(float baseAngle)
		{
			DeliverySiteDropRangeData deliverySiteDropRangeData = DropRangeData;
			deliverySiteDropRangeData.BaseAngle = baseAngle;
			deliverySiteDropRangeData.MinDistanceRange = 1.5f;
			UpdateDropItemRangeData();
		}

		public void UpdateDropItemRangeData()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> dropItemModelList = DropItemModelList;
			int num = MaxDropItemCount;
			int count = dropItemModelList.Count;
			DeliverySiteDropRangeData deliverySiteDropRangeData = DropRangeData;
			float maxDistanceRange;
			if (num - count > 0)
			{
				int count2 = UnSynchronizedDropItemModelList.Count;
				float num7;
				if (!((float)count2 / (float)(num - count) < 0f))
				{
					float num2 = (float)count2 / (float)(num - count);
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				deliverySiteDropRangeData.AngleRange = num7 * ((float)3.141592653589793 * 17f / 18f) + (float)3.141592653589793 / 18f;
				float num13;
				if (!((float)count2 / (float)(num - count) < 0f))
				{
					float num8 = (float)count2 / (float)(num - count);
					float num9 = 1f;
					float num10 = num8;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
				}
				else
				{
					num13 = 0f;
				}
				maxDistanceRange = num13 + 3f;
			}
			else
			{
				deliverySiteDropRangeData.AngleRange = (float)3.141592653589793;
				maxDistanceRange = 4f;
			}
			deliverySiteDropRangeData.MaxDistanceRange = maxDistanceRange;
		}
	}
}
