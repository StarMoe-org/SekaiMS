using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class DeliverySiteModel : MysekaiSiteModel
	{
		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.BirthdayPartySiteData> _birthdayPartySiteDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.BirthdayPartySiteData>();

		private DeliveryActionStateType _currentDeliveryActionState;

		public readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID> CollisionDropItemUidList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiUniqueID>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel> _gatherDropItemStackList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDropItemModel>();

		private float _minDeliveryCostCountPerSecond;

		private float _maxDeliveryCostCountPerSecond;

		private float _deliveryCostCountAcceleration;

		private float _carryOverCostCountPerExecuteLoop;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.BirthdayPartySiteData> BirthdayPartySiteDataList => _birthdayPartySiteDataList;

		public float CurrentDeliveryCostCountPerSecond { get; set; }

		public bool IsEnableDelivery { get; private set; }

		public bool IsExecuteDelivery { get; set; }

		public DeliveryActionStateType CurrentDeliveryActionState => _currentDeliveryActionState;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.MysekaiDropItemModel> GatherDropItemStackList => _gatherDropItemStackList;

		public float BirthdayDeliveryStartWaitTime { get; private set; }

		public void SetupDeliveryData([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterBirthdayParty[] masterBirthdayParties)
		{
			if (_birthdayPartySiteDataList.Any())
			{
				int num = _birthdayPartySiteDataList.RemoveAll((BirthdayPartySiteData data) => !masterBirthdayParties.Any((global::Sekai.ApiData.MasterBirthdayParty x) =>
				{
					BirthdayPartySiteData birthdayPartySiteData = data;
					return x.id == birthdayPartySiteData.BirthdayDeliveryId;
				}));
			}
			global::Sekai.ApiData.MasterBirthdayParty[] array = masterBirthdayParties;
			if (array.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty = array[(nint)num2];
					if (!_birthdayPartySiteDataList.Any((BirthdayPartySiteData data) => data.BirthdayDeliveryId == masterBirthdayParty.id))
					{
						_birthdayPartySiteDataList.Add(new BirthdayPartySiteData(masterBirthdayParty));
					}
					if (num2 + 1L >= array.Length)
					{
						break;
					}
					num2++;
				}
			}
			_minDeliveryCostCountPerSecond = global::Sekai.ClientConfig.Mysekai.MinBirthdayDeliveryCostCountPerSecond;
			_maxDeliveryCostCountPerSecond = global::Sekai.ClientConfig.Mysekai.MaxBirthdayDeliveryCostCountPerSecond;
			_deliveryCostCountAcceleration = global::Sekai.ClientConfig.Mysekai.BirthdayDeliveryCostCountAcceleration;
			BirthdayDeliveryStartWaitTime = (float)global::Sekai.ClientConfig.Mysekai.BirthdayDeliveryStartWaitFrame / 60f;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public BirthdayPartySiteData GetBirthdayPartySiteData(int birthdayDeliveryId)
		{
			return _birthdayPartySiteDataList?.FirstOrDefault((BirthdayPartySiteData data) => data.BirthdayDeliveryId == birthdayDeliveryId);
		}

		public int[] GetBirthdayPartyIdList()
		{
			return _birthdayPartySiteDataList?.Select((BirthdayPartySiteData data) => data.BirthdayDeliveryId).ToArray();
		}

		public void StartDeliveryExecute()
		{
			IsEnableDelivery = true;
		}

		public void SetExecuteDeliveryData()
		{
			float minDeliveryCostCountPerSecond = _minDeliveryCostCountPerSecond;
			_carryOverCostCountPerExecuteLoop = 0f;
			CurrentDeliveryCostCountPerSecond = minDeliveryCostCountPerSecond;
		}

		public void EndDeliveryExecute()
		{
			IsEnableDelivery = false;
		}

		public void SetCurrentDeliveryActionState(DeliveryActionStateType state)
		{
			_currentDeliveryActionState = state;
		}

		public void CalculateDeliveryData(int birthdayDeliveryId, float deltaTime)
		{
			BirthdayPartySiteData birthdayPartySiteData = GetBirthdayPartySiteData(birthdayDeliveryId);
			if (birthdayPartySiteData == null)
			{
				return;
			}
			int predicateAddCostCount;
			if (birthdayPartySiteData.UnsynchronizedCostMaterialQuantity >= 1)
			{
				float num = CurrentDeliveryCostCountPerSecond;
				float carryOverCostCountPerExecuteLoop = _carryOverCostCountPerExecuteLoop;
				float num2 = carryOverCostCountPerExecuteLoop + num * deltaTime;
				int num3;
				if ((float)global::System.Math.Floor(carryOverCostCountPerExecuteLoop + num * deltaTime) == float.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					float num4 = (float)global::System.Math.Floor(carryOverCostCountPerExecuteLoop + num * deltaTime);
					num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				_carryOverCostCountPerExecuteLoop = num2 - (float)num3;
				int num5;
				if ((float)global::System.Math.Floor(carryOverCostCountPerExecuteLoop + num * deltaTime) == float.PositiveInfinity)
				{
					num5 = int.MinValue;
				}
				else
				{
					float num6 = (float)global::System.Math.Floor(carryOverCostCountPerExecuteLoop + num * deltaTime);
					num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
				predicateAddCostCount = num5;
			}
			else
			{
				predicateAddCostCount = 1;
			}
			birthdayPartySiteData.CalculateDeliveryData(predicateAddCostCount);
		}

		public void UpdateDeliveryCostCountPerSecond(float deltaTime)
		{
			float num = CurrentDeliveryCostCountPerSecond;
			float maxDeliveryCostCountPerSecond = _maxDeliveryCostCountPerSecond;
			if (!(num >= maxDeliveryCostCountPerSecond))
			{
				float deliveryCostCountAcceleration = _deliveryCostCountAcceleration;
				CurrentDeliveryCostCountPerSecond = ((!(num + deliveryCostCountAcceleration * deltaTime < maxDeliveryCostCountPerSecond)) ? maxDeliveryCostCountPerSecond : (num + deliveryCostCountAcceleration * deltaTime));
			}
		}

		public void UpdateSynchronizedData()
		{
			foreach (BirthdayPartySiteData birthdayPartySiteData in _birthdayPartySiteDataList)
			{
				birthdayPartySiteData.UpdateSynchronizedData();
			}
		}

		public MysekaiDropItemModel GetDropItem(MysekaiUniqueID uid)
		{
			MysekaiDropItemModel mysekaiDropItemModel;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.BirthdayPartySiteData>.Enumerator enumerator = _birthdayPartySiteDataList.GetEnumerator())
			{
				do
				{
					if (!enumerator.MoveNext())
					{
						mysekaiDropItemModel = null;
						break;
					}
					mysekaiDropItemModel = enumerator.Current.GetDropItem(uid);
				}
				while (mysekaiDropItemModel == null);
			}
			return mysekaiDropItemModel;
		}

		public void AddDropItem(int birthdayPartyId, MysekaiDropItemModel itemModel, bool isSynchronized)
		{
			GetBirthdayPartySiteData(birthdayPartyId)?.AddDropItem(itemModel, isSynchronized);
		}

		public void RemoveDropItem(MysekaiUniqueID uid)
		{
			foreach (BirthdayPartySiteData birthdayPartySiteData in _birthdayPartySiteDataList)
			{
				if (!birthdayPartySiteData.HasDropItem(uid))
				{
					continue;
				}
				birthdayPartySiteData.RemoveDropItem(uid);
				break;
			}
		}

		public void AddGatherStack([global::JetBrains.Annotations.NotNullAttribute] MysekaiDropItemModel gatherItemModel)
		{
			if (!_gatherDropItemStackList.Any((MysekaiDropItemModel x) =>
			{
				MysekaiDropItemModel mysekaiDropItemModel = gatherItemModel;
				return x.Uid == mysekaiDropItemModel.Uid;
			}))
			{
				_gatherDropItemStackList.Add(gatherItemModel);
			}
		}

		public void RemoveGatherStack([global::JetBrains.Annotations.NotNullAttribute] MysekaiDropItemModel gatherItemModel)
		{
			_gatherDropItemStackList.Remove(gatherItemModel);
		}

		public float GetFirstAnimationTime()
		{
			float minDeliveryCostCountPerSecond = _minDeliveryCostCountPerSecond;
			float deliveryCostCountAcceleration = _deliveryCostCountAcceleration;
			return ((float)global::System.Math.Sqrt(minDeliveryCostCountPerSecond * minDeliveryCostCountPerSecond + deliveryCostCountAcceleration * 4f) - minDeliveryCostCountPerSecond) / deliveryCostCountAcceleration;
		}
	}
}
