using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CP.Extensions;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Utility;

namespace Sekai.Mysekai
{
	public sealed class MysekaiSecretShopResourceItemModel : MysekaiSecretShopItemModelBase
	{
		public readonly int MysekaiShopId;

		public readonly global::Sekai.MysekaiShopType ShopType;

		public readonly int Seq;

		public readonly global::Sekai.MasterResourceBox ResourceBox;

		public readonly global::Sekai.MysekaiShopExchangeLimitType LimitType;

		public readonly int ExchangeLimitValue;

		public readonly global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.MasterMysekaiShopCost> Costs;

		public readonly int ExchangedCount;

		public readonly int TotalExchangedCount;

		private readonly int _consumeJewelQuantity;

		private readonly int _materialQuantityPerExchange;

		public override int ConsumeJewelQuantity => _consumeJewelQuantity;

		public override bool IsAvailable
		{
			get
			{
				if (LimitType != global::Sekai.MysekaiShopExchangeLimitType.none)
				{
					return ExchangedCount < ExchangeLimitValue;
				}
				return true;
			}
		}

		public int RemainingExchangeCount
		{
			get
			{
				if (LimitType != global::Sekai.MysekaiShopExchangeLimitType.none)
				{
					return global::System.Math.Max(0, ExchangeLimitValue - ExchangedCount);
				}
				return 0;
			}
		}

		public bool IsUnlimited => LimitType == global::Sekai.MysekaiShopExchangeLimitType.none;

		public bool IsToolCategory => ShopType == global::Sekai.MysekaiShopType.tool;

		public int MaterialQuantityPerExchange => _materialQuantityPerExchange;

		public global::Sekai.ResourceBoxDetail RepresentativeDetail => ResourceBox.details.First();

		public override string ShopItemName => global::Sekai.Utility.ResourceBoxUtility.GetResourceName(RepresentativeDetail.resourceId, RepresentativeDetail.ResourceType);

		public MysekaiSecretShopResourceItemModel(global::Sekai.ApiData.MasterMysekaiShop masterMysekaiShop)
		{
			if (masterMysekaiShop != null)
			{
				MysekaiShopId = masterMysekaiShop.id;
				Seq = masterMysekaiShop.seq;
				ShopType = (global::System.Enum.TryParse<global::Sekai.MysekaiShopType>(masterMysekaiShop.mysekaiShopType, out var result) ? result : global::Sekai.MysekaiShopType.material);
				ResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("mysekai_shop", masterMysekaiShop.resourceBoxId);
				global::Sekai.MasterResourceBox resourceBox = ResourceBox;
				object arg;
				string format;
				if (resourceBox != null)
				{
					if (resourceBox.IsExistDetails())
					{
						LimitType = ((!global::System.Enum.TryParse<global::Sekai.MysekaiShopExchangeLimitType>(masterMysekaiShop.mysekaiShopExchangeLimitType, out var result2)) ? global::Sekai.MysekaiShopExchangeLimitType.none : result2);
						ExchangeLimitValue = masterMysekaiShop.mysekaiShopExchangeLimitValue;
						global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost> list = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiShopCosts(MysekaiShopId);
						if (list == null)
						{
							list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiShopCost>();
						}
						Costs = list;
						int consumeJewelQuantity = Costs.Where((global::Sekai.ApiData.MasterMysekaiShopCost x) => x.resourceType.TryGetEnum(global::Sekai.Constants.ResourceType.none) == global::Sekai.Constants.ResourceType.jewel).Sum((global::Sekai.ApiData.MasterMysekaiShopCost x) => x.quantity);
						global::Sekai.MasterResourceBox resourceBox2 = ResourceBox;
						_consumeJewelQuantity = consumeJewelQuantity;
						_materialQuantityPerExchange = CalculateMaterialQuantityPerExchange(resourceBox2);
						global::Sekai.ApiData.UserMysekaiShop userMysekaiShop = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiShop(MysekaiShopId);
						int totalExchangedCount;
						if (userMysekaiShop != null)
						{
							ExchangedCount = userMysekaiShop.count;
							totalExchangedCount = userMysekaiShop.totalCount;
						}
						else
						{
							ExchangedCount = 0;
							totalExchangedCount = 0;
						}
						TotalExchangedCount = totalExchangedCount;
						return;
					}
					arg = masterMysekaiShop.resourceBoxId;
					format = "id:{0}のResourceBoxに内容物が存在しません.";
				}
				else
				{
					arg = masterMysekaiShop.resourceBoxId;
					format = "id:{0}のResourceBoxマスタが存在しません.";
				}
				throw new global::System.ArgumentException(string.Format(format, arg));
			}
			throw new global::System.ArgumentNullException("masterMysekaiShop");
		}

		public bool CanAfford(int count)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.ApiData.MasterMysekaiShopCost> enumerator = Costs.GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			bool result;
			try
			{
				global::Sekai.ApiData.MasterMysekaiShopCost current;
				int ownedResourceCount;
				do
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					current = enumerator.Current;
					ownedResourceCount = GetOwnedResourceCount(current);
				}
				while ((long)current.quantity * (long)count <= ownedResourceCount);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (enumerator != null)
				{
					result = true;
					enumerator.Dispose();
					goto IL_012d;
				}
				result = true;
				goto IL_012d;
			}
			if (enumerator != null)
			{
				result = !flag;
				ex2 = null;
				enumerator.Dispose();
			}
			else
			{
				result = !flag;
				ex2 = null;
			}
			IL_012d:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
		}

		private static int CalculateMaterialQuantityPerExchange(global::Sekai.MasterResourceBox resourceBox)
		{
			global::Sekai.ResourceBoxDetail[] details = resourceBox.details;
			int num3;
			if (details.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				num3 = 0;
				while (true)
				{
					global::Sekai.ResourceBoxDetail resourceBoxDetail = details[(nint)num];
					if (resourceBoxDetail.ResourceType == global::Sekai.Constants.ResourceType.mysekai_material && !MysekaiUserDataUtility.IsMaterialReceivableOverPossessionLimit(resourceBoxDetail.resourceId))
					{
						num3 = resourceBoxDetail.resourceQuantity + num3;
					}
					if (num2 + 1 >= details.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				num3 = 0;
			}
			return num3;
		}

		private static int GetOwnedResourceCount(global::Sekai.ApiData.MasterMysekaiShopCost cost)
		{
			global::Sekai.Constants.ResourceType resourceType = cost.resourceType.TryGetEnum(global::Sekai.Constants.ResourceType.none);
			switch (resourceType)
			{
			case global::Sekai.Constants.ResourceType.paid_jewel:
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentPaidJewel;
			default:
				if ((uint)(resourceType + -41) < 3u)
				{
					return MysekaiSecretShopUtility.GetOwnedResourceItemCount(resourceType, cost.resourceId);
				}
				return int.MaxValue;
			case global::Sekai.Constants.ResourceType.jewel:
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentTotalJewel;
			}
		}
	}
}
