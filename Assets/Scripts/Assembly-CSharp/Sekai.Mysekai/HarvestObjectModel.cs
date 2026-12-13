using System.Collections.Generic;
using System.Linq;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class HarvestObjectModel
	{
		private global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> _targetBeforeDropItems;

		public int SiteId { get; private set; }

		public MysekaiUniqueID Uid { get; private set; }

		public global::Sekai.UserMysekaiSiteHarvestFixtureStatus HarvestFixtureStatus { get; private set; }

		public bool IsLastAttack { get; private set; }

		public int Hp { get; private set; }

		public int LastAttackStamina { get; private set; }

		public int PositionX { get; private set; }

		public int PositionZ { get; private set; }

		public int MysekaiSiteAreaFixtureId { get; private set; }

		public global::Sekai.MysekaiSiteHarvestFixtureType MysekaiSiteHarvestFixtureType { get; private set; }

		public int PrevHp { get; private set; }

		public bool IsRareObject { get; private set; }

		public string AssetBundleName { get; private set; }

		public bool IsDestroyedByLastAttack { get; private set; }

		public HarvestObjectModel(int siteId, MysekaiUniqueID uid, int mysekaiSiteAreaFixtureId, int hp, global::Sekai.UserMysekaiSiteHarvestFixtureStatus harvestFixtureStatus, int lastAttackStamina, int positionX, int positionZ, global::Sekai.MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType, bool isRareHarvestFixture, string assetBundleName)
		{
			SiteId = siteId;
			Uid = uid;
			IsRareObject = isRareHarvestFixture;
			MysekaiSiteHarvestFixtureType = mysekaiSiteHarvestFixtureType;
			PrevHp = hp;
			Hp = hp;
			LastAttackStamina = lastAttackStamina;
			HarvestFixtureStatus = harvestFixtureStatus;
			PositionX = positionX;
			PositionZ = positionZ;
			MysekaiSiteAreaFixtureId = mysekaiSiteAreaFixtureId;
			IsLastAttack = hp == 0 && harvestFixtureStatus != global::Sekai.UserMysekaiSiteHarvestFixtureStatus.harvested;
			AssetBundleName = assetBundleName;
			SynchronizedTargetBeforeDropItems();
		}

		private HarvestObjectModel(HarvestObjectModel harvestObjectModel)
		{
			Uid = harvestObjectModel.Uid;
			PrevHp = harvestObjectModel.PrevHp;
			HarvestFixtureStatus = harvestObjectModel.HarvestFixtureStatus;
			int num = harvestObjectModel.Hp;
			int num2 = harvestObjectModel.LastAttackStamina;
			int num3 = harvestObjectModel.PositionX;
			int num4 = harvestObjectModel.PositionZ;
			Hp = num;
			LastAttackStamina = num2;
			PositionX = num3;
			PositionZ = num4;
			int num5 = harvestObjectModel.MysekaiSiteAreaFixtureId;
			global::Sekai.MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType = harvestObjectModel.MysekaiSiteHarvestFixtureType;
			MysekaiSiteAreaFixtureId = num5;
			MysekaiSiteHarvestFixtureType = mysekaiSiteHarvestFixtureType;
			IsLastAttack = harvestObjectModel.IsLastAttack;
			IsRareObject = harvestObjectModel.IsRareObject;
			AssetBundleName = harvestObjectModel.AssetBundleName;
			_targetBeforeDropItems = harvestObjectModel._targetBeforeDropItems;
		}

		public int UpdateHp(int damage)
		{
			int num = (PrevHp = Hp);
			if (num >= 1)
			{
				if (HarvestFixtureStatus != global::Sekai.UserMysekaiSiteHarvestFixtureStatus.harvested)
				{
					if (num - damage > 0)
					{
						Hp = num - damage;
						return damage;
					}
					Hp = 0;
					return num;
				}
				return 0;
			}
			if (num != 0)
			{
				return 0;
			}
			if (HarvestFixtureStatus == global::Sekai.UserMysekaiSiteHarvestFixtureStatus.harvested)
			{
				return 0;
			}
			int result = LastAttackStamina;
			IsLastAttack = true;
			HarvestFixtureStatus = global::Sekai.UserMysekaiSiteHarvestFixtureStatus.harvested;
			return result;
		}

		public void SetDestroyedByLastAttack()
		{
			bool flag = IsLastAttack;
			if (flag)
			{
				flag = Hp < 1;
			}
			IsDestroyedByLastAttack = flag;
		}

		public void SynchronizedTargetBeforeDropItems()
		{
			_targetBeforeDropItems = (from item in HarvestUtility.GetTargetBeforeDrops(SiteId, PositionX, PositionZ)
				where item.hp <= Hp
				select item).ToList();
		}

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> GetDroppingTargetItems()
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop>();
			foreach (global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop targetBeforeDropItem in _targetBeforeDropItems)
			{
				bool flag = IsLastAttack;
				int num = Hp;
				if (flag)
				{
					if (num <= targetBeforeDropItem.hp)
					{
						list.Add(targetBeforeDropItem);
					}
					continue;
				}
				int hp = targetBeforeDropItem.hp;
				if (num < hp && hp <= PrevHp)
				{
					list.Add(targetBeforeDropItem);
				}
			}
			return list;
		}

		public void RemoveTargetBeforeDropItem(global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop droppedItem)
		{
			global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop userMysekaiSiteHarvestResourceDrop = _targetBeforeDropItems.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop x) =>
			{
				global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop userMysekaiSiteHarvestResourceDrop2 = droppedItem;
				return x.seq == userMysekaiSiteHarvestResourceDrop2.seq;
			});
			if (userMysekaiSiteHarvestResourceDrop != null)
			{
				_targetBeforeDropItems.Remove(userMysekaiSiteHarvestResourceDrop);
			}
		}

		public HarvestObjectModel Copy()
		{
			return new HarvestObjectModel(this);
		}
	}
}
