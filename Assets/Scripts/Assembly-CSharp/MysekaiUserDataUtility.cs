using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using JetBrains.Annotations;
using Sekai;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Mysekai;

public static class MysekaiUserDataUtility
{
	public static global::System.DateTime LastVisitAt { get; private set; }

	public static int GetMaterialCount(int materialId)
	{
		global::Sekai.ApiData.UserMysekaiMaterial[] userMysekaiMaterials = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials;
		if (!userMysekaiMaterials.IsNullOrEmpty())
		{
			int num = userMysekaiMaterials.Length;
			if (num < 1)
			{
				return 0;
			}
			int num2 = 0;
			long num3 = 0L;
			global::Sekai.ApiData.UserMysekaiMaterial userMysekaiMaterial;
			while (true)
			{
				if (num == num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				userMysekaiMaterial = userMysekaiMaterials[(nint)num3];
				if (userMysekaiMaterial.mysekaiMaterialId == materialId)
				{
					break;
				}
				if (num != num2 + 1)
				{
					num3 = (uint)(num2 + 1);
					num2++;
					continue;
				}
				return 0;
			}
			return userMysekaiMaterial.quantity;
		}
		return 0;
	}

	public static int GetMaterialTotalCount()
	{
		global::Sekai.ApiData.UserMysekaiMaterial[] userMysekaiMaterials = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials;
		if (!userMysekaiMaterials.IsNullOrEmpty())
		{
			int num = userMysekaiMaterials.Length;
			if (num < 1)
			{
				return 0;
			}
			int num2 = 0;
			long num3 = 0L;
			int num4 = 0;
			int quantity;
			while (true)
			{
				if (num == num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				quantity = userMysekaiMaterials[(nint)num3].quantity;
				if (num == num2 + 1)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
				num4 = quantity + num4;
			}
			return quantity + num4;
		}
		return 0;
	}

	public static int GetTotalMaterialPossession()
	{
		return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterialPossession?.quantity ?? 0;
	}

	public static bool IsMaterialReceivableOverPossessionLimit(int mysekaiMaterialId)
	{
		global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(mysekaiMaterialId);
		if (masterMysekaiMaterial != null)
		{
			global::Sekai.MysekaiMaterialType mysekaiMaterialType = masterMysekaiMaterial.MysekaiMaterialType;
			if (mysekaiMaterialType == global::Sekai.MysekaiMaterialType.game_character)
			{
				return masterMysekaiMaterial != null;
			}
			return mysekaiMaterialType == global::Sekai.MysekaiMaterialType.birthday_party;
		}
		global::CP.LogUtility.LogError($"MasterMysekaiMaterialが存在しません. id: {mysekaiMaterialId}");
		return masterMysekaiMaterial != null;
	}

	public static int GetFixtureTotalCount()
	{
		global::Sekai.ApiData.UserMysekaiFixture[] userMysekaiFixtures = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures;
		if (userMysekaiFixtures.IsNullOrEmpty())
		{
			return 0;
		}
		return userMysekaiFixtures.Sum((global::Sekai.ApiData.UserMysekaiFixture x) => x.quantity);
	}

	public static int GetMaterialMaxCount()
	{
		global::Sekai.ApiData.UserMysekaiGamedata userMysekaiGamedata = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata;
		return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiMaterialPossessions.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiMaterialPossession x) =>
		{
			global::Sekai.ApiData.UserMysekaiGamedata userMysekaiGamedata2 = userMysekaiGamedata;
			return x.level == userMysekaiGamedata2.mysekaiMaterialPossessionLevel;
		}).possessionLimit;
	}

	public static int GetMaterialMaxCount(int level)
	{
		return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiMaterialPossessions.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiMaterialPossession x) => x.level == level).possessionLimit;
	}

	/// <summary>
	/// SekaiMS: every fixture is owned ×9999 (about 29 million in all), far past the game's chest (99,999 at the top level),
	/// which would keep the workbench from making anything ("WORD_TOTAL_FURNITURE_IS_CREATED"). The chest has no limit here.
	/// </summary>
	public const int CreativeFixtureCapacity = 100000000;

	public static int GetFixtureMaxCount()
	{
		return CreativeFixtureCapacity;
	}

	public static int GetRemainingFixtureCapacity()
	{
		int fixtureMaxCount = GetFixtureMaxCount();
		int fixtureTotalCount = GetFixtureTotalCount();
		return (fixtureMaxCount - fixtureTotalCount) & ~((int)((uint)(fixtureMaxCount - fixtureTotalCount) >> 31 << 31) >> 31);
	}

	public static int GetFixtureMaxCount(int level)
	{
		return CreativeFixtureCapacity;
	}

	public static bool IsReachedPossessionLimit()
	{
		if (GetMaterialMaxCount() > GetTotalMaterialPossession())
		{
			return GetFixtureMaxCount() <= GetFixtureTotalCount();
		}
		return true;
	}

	public static bool IsReachedMaterialPossessionLimit()
	{
		return GetMaterialMaxCount() <= GetTotalMaterialPossession();
	}

	public static int GetRemainingMaterialCapacity()
	{
		int materialMaxCount = GetMaterialMaxCount();
		int totalMaterialPossession = GetTotalMaterialPossession();
		return (materialMaxCount - totalMaterialPossession) & ~((int)((uint)(materialMaxCount - totalMaterialPossession) >> 31 << 31) >> 31);
	}

	public static bool IsReachedFixturePossessionLimit()
	{
		return GetFixtureMaxCount() <= GetFixtureTotalCount();
	}

	public static bool IsTutorialCreateCountLimit([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiBlueprint blueprint)
	{
		if (global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial)
		{
			return (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(blueprint.craftTargetId)?.quantity ?? 0) >= GetTutorialCraftCountLimit(blueprint);
		}
		return false;
	}

	public static int GetTutorialCraftCountLimit(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint)
	{
		return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialUseResourceByResourceId(global::Sekai.Constants.ResourceType.mysekai_fixture, blueprint.id)?.possessionLimit ?? 0;
	}

	public static bool IsTotalFixtureCreateCountLimit()
	{
		return GetFixtureMaxCount() - GetFixtureTotalCount() < 1;
	}

	public static bool IsCreateCountLimit([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, int textureId, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = null)
	{
		if (blueprint != null)
		{
			if (IsAcrossColorCreateCountLimit(blueprint, term))
			{
				return true;
			}
			return (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(blueprint.craftTargetId, textureId)?.quantity ?? 0) >= GetCraftCountLimit(blueprint);
		}
		global::CP.LogUtility.LogError("IsCreateCountLimitが呼ばれましたが、blueprintがnullです");
		return false;
	}

	public static bool IsAcrossColorCreateCountLimit([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term)
	{
		if (blueprint != null)
		{
			if (term != null)
			{
				if (term.MysekaiBlueprintTermTabType != global::Sekai.MysekaiBlueprintTermTabType.limited_term)
				{
					return false;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMysekaiBlueprintLendCraftCount(term.id) >= GetCraftCountLimit(blueprint);
			}
			return false;
		}
		string text2;
		string text3;
		if (term != null)
		{
			string text = term.id.ToString();
			text2 = term.MysekaiBlueprintTermTabType.ToString();
			text3 = ((text != null) ? text : "null");
		}
		else
		{
			text2 = null;
			text3 = "null";
		}
		global::CP.LogUtility.LogError("IsAcrossColorCreateCountLimitが呼ばれましたが、blueprintがnullです. termId=" + text3 + ", tabType=" + ((text2 != null) ? text2 : "null"));
		return true;
	}

	public static bool IsAcrossColorCraftLimit(global::Sekai.ApiData.MasterMysekaiBlueprintTerm term)
	{
		if (term == null)
		{
			return false;
		}
		return term.MysekaiBlueprintTermTabType == global::Sekai.MysekaiBlueprintTermTabType.limited_term;
	}

	public static int GetCraftCountLimit(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint)
	{
		int craftCountLimit = blueprint.craftCountLimit;
		int num = GetFixtureMaxCount() - GetFixtureTotalCount();
		num &= ~((int)((uint)num >> 31 << 31) >> 31);
		return (num < blueprint.craftCountLimit) ? num : ((craftCountLimit != 0) ? craftCountLimit : int.MaxValue);
	}

	private static int GetOwnedCountAllColors(int craftTargetId)
	{
		global::Sekai.ApiData.UserMysekaiFixture[] userMysekaiFixtures = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures;
		int num2;
		if (userMysekaiFixtures != null)
		{
			int num = userMysekaiFixtures.Length;
			if (num < 1)
			{
				num2 = 0;
			}
			else
			{
				long num3 = 0L;
				int num4 = 0;
				num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = userMysekaiFixtures[(nint)num3];
					if (userMysekaiFixture.mysekaiFixtureId == craftTargetId)
					{
						num2 = userMysekaiFixture.quantity + num2;
					}
					if (num4 + 1 >= num)
					{
						break;
					}
					num3++;
					num4++;
				}
			}
		}
		else
		{
			num2 = 0;
		}
		return num2;
	}

	public static int? GetBlueprintCraftRemaining(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term)
	{
		int? result;
		if (blueprint != null)
		{
			int craftCountLimit = GetCraftCountLimit(blueprint);
			if (craftCountLimit == int.MaxValue)
			{
				result = null;
			}
			else
			{
				int num = ((term == null) ? GetOwnedCountAllColors(blueprint.craftTargetId) : ((term.MysekaiBlueprintTermTabType == global::Sekai.MysekaiBlueprintTermTabType.limited_term) ? global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMysekaiBlueprintLendCraftCount(term.id) : GetOwnedCountAllColors(blueprint.craftTargetId)));
				result = null;
				result = (craftCountLimit - num) & ~((int)((uint)(craftCountLimit - num) >> 31 << 31) >> 31);
			}
		}
		else
		{
			global::CP.LogUtility.LogError("GetBlueprintCraftRemainingが呼ばれましたが、blueprintがnullです");
			result = null;
		}
		return result;
	}

	public static int GetTermCraftRemaining(global::Sekai.ApiData.MasterMysekaiBlueprintTerm term)
	{
		if (term != null)
		{
			if (term.craftLimit < 1)
			{
				return int.MaxValue;
			}
			int mysekaiBlueprintLendCraftCount = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMysekaiBlueprintLendCraftCount(term.id);
			int craftLimit = term.craftLimit;
			return (craftLimit - mysekaiBlueprintLendCraftCount) & ~((int)((uint)(craftLimit - mysekaiBlueprintLendCraftCount) >> 31 << 31) >> 31);
		}
		return int.MaxValue;
	}

	public static bool IsTermCraftCountLimit(global::Sekai.ApiData.MasterMysekaiBlueprintTerm term)
	{
		return GetTermCraftRemaining(term) < 1;
	}

	public static bool IsNewMaterial(int materialId)
	{
		global::Sekai.ApiData.UserMysekaiMaterial[] userMysekaiMaterials = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials;
		if (userMysekaiMaterials != null)
		{
			int num = userMysekaiMaterials.Length;
			if (num < 1)
			{
				return true;
			}
			long num2 = 0L;
			int num3 = 0;
			int mysekaiMaterialId;
			while (true)
			{
				mysekaiMaterialId = userMysekaiMaterials[(nint)num2].mysekaiMaterialId;
				if (num3 + 1 >= num)
				{
					break;
				}
				if (mysekaiMaterialId != materialId)
				{
					num2++;
					num3++;
					continue;
				}
				return mysekaiMaterialId != materialId;
			}
			return mysekaiMaterialId != materialId;
		}
		return true;
	}

	public static global::Sekai.ApiData.UserMysekaiTool GetUserTool(int toolId)
	{
		global::Sekai.ApiData.UserMysekaiTool[] userMysekaiTools = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools;
		global::Sekai.ApiData.UserMysekaiTool userMysekaiTool;
		if (userMysekaiTools != null)
		{
			int num = userMysekaiTools.Length;
			if (num < 1)
			{
				userMysekaiTool = null;
			}
			else
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					userMysekaiTool = userMysekaiTools[(nint)num2];
					if (userMysekaiTool.mysekaiToolId == toolId)
					{
						break;
					}
					if (num3 + 1 < num)
					{
						num2++;
						num3++;
						continue;
					}
					userMysekaiTool = null;
					break;
				}
			}
		}
		else
		{
			userMysekaiTool = null;
		}
		return userMysekaiTool;
	}

	public static int GetToolDurability(int toolId)
	{
		return GetUserTool(toolId)?.durability ?? 0;
	}

	public static global::Sekai.ApiData.UserMysekaiSiteHarvestFixture GetHarvestSiteFixture(int siteId, int id, int posX, int posZ)
	{
		global::Sekai.ApiData.UserMysekaiHarvestMap[] userMysekaiHarvestMaps = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiHarvestMaps;
		if (!userMysekaiHarvestMaps.IsNullOrEmpty())
		{
			return userMysekaiHarvestMaps.FirstOrDefault((global::Sekai.ApiData.UserMysekaiHarvestMap x) => x.mysekaiSiteId == siteId)?.userMysekaiSiteHarvestFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHarvestFixture x) => x.mysekaiSiteHarvestFixtureId == id && x.positionX == posX && x.positionZ == posZ);
		}
		return null;
	}

	public static int GetHarvestSiteFixtureHP(int siteId, int id, int posX, int posZ)
	{
		return GetHarvestSiteFixture(siteId, id, posX, posZ)?.hp ?? 0;
	}

	public static bool IsCanCraft(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, int textureId, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = null)
	{
		if (blueprint != null)
		{
			if (!IsTutorialCreateCountLimit(blueprint))
			{
				if (term != null && term.craftLimit >= 1 && term.MysekaiBlueprintTermTabType == global::Sekai.MysekaiBlueprintTermTabType.limited_term)
				{
					if (GetTermCraftRemaining(term) <= 0)
					{
						return false;
					}
				}
				else if (IsCreateCountLimit(blueprint, textureId, term))
				{
					return false;
				}
				if (IsReachedPossessionLimitToCraft(blueprint, textureId, term))
				{
					return false;
				}
				return IsEnoughMaterialToCraft(blueprint, 1, useDummyMaterial: true, term);
			}
		}
		else
		{
			global::CP.LogUtility.LogError("IsCanCraftが呼ばれましたが、blueprintがnullです");
		}
		return false;
	}

	public static bool IsCanCraftAnyColor(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = null)
	{
		if (IsCanCraft(blueprint, 1, term))
		{
			return true;
		}
		global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(blueprint.craftTargetId);
		if (masterFixture != null)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor> anotherColors = masterFixture.AnotherColors;
			if (anotherColors.IsNullOrEmpty())
			{
				return false;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor>.Enumerator enumerator = anotherColors.GetEnumerator();
			bool flag;
			int num;
			while (true)
			{
				bool flag2;
				try
				{
					flag = enumerator.MoveNext();
					if (flag)
					{
						flag2 = IsCanCraft(blueprint, enumerator.Current.textureId, term);
						goto IL_0162;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						flag = false;
						num = 0;
						break;
					}
					throw;
				}
				num = 8;
				IL_0198:
				enumerator.Dispose();
				break;
				IL_0162:
				if (!flag2)
				{
					continue;
				}
				num = 7;
				goto IL_0198;
			}
			return flag && num == 7;
		}
		return false;
	}

	public static bool IsAllColorCreated(global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint)
	{
		global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(selectedBlueprint.craftTargetId);
		if (masterFixture == null)
		{
			return false;
		}
		if (IsCreateCountLimit(selectedBlueprint, 1))
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor> anotherColors = masterFixture.AnotherColors;
			if (anotherColors.IsNullOrEmpty())
			{
				return false;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor>.Enumerator enumerator = anotherColors.GetEnumerator();
			int num;
			while (true)
			{
				bool flag;
				try
				{
					if (enumerator.MoveNext())
					{
						flag = IsCreateCountLimit(selectedBlueprint, enumerator.Current.textureId);
						goto IL_0156;
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator.Dispose();
					if (ex == null)
					{
						num = 0;
						break;
					}
					throw;
				}
				num = 8;
				IL_0189:
				enumerator.Dispose();
				break;
				IL_0156:
				if (flag)
				{
					continue;
				}
				num = 7;
				goto IL_0189;
			}
			return num != 7;
		}
		return false;
	}

	public static bool IsReachedPossessionLimitToCraft(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, int textureId, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = null)
	{
		if (blueprint != null)
		{
			if ((blueprint.MysekaiCraftType | global::Sekai.MysekaiCraftType.mysekai_canvas) != global::Sekai.MysekaiCraftType.mysekai_canvas)
			{
				return false;
			}
			if (IsCreateCountLimit(blueprint, textureId, term))
			{
				return true;
			}
			return GetFixtureMaxCount() <= GetFixtureTotalCount();
		}
		global::CP.LogUtility.LogError("設計図マスタが存在しません。");
		return false;
	}

	public static int GetCanCraftCount(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost additionalMaterialCost = null)
	{
		if (blueprint != null)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost> mysekaiBlueprintMysekaiMaterialCost = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintMysekaiMaterialCost(blueprint.id);
			if (mysekaiBlueprintMysekaiMaterialCost != null && mysekaiBlueprintMysekaiMaterialCost.Count != 0)
			{
				if (additionalMaterialCost != null)
				{
					mysekaiBlueprintMysekaiMaterialCost.Add(additionalMaterialCost);
				}
				if (blueprint.craftCountLimit == 1)
				{
					return 1;
				}
				int craftableCountByMaterials = GetCraftableCountByMaterials(mysekaiBlueprintMysekaiMaterialCost.Select((global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost cost) =>
				{
					int mysekaiMaterialId = cost.mysekaiMaterialId;
					int quantity = cost.quantity;
					(int, int) tuple = default;
					return (mysekaiMaterialId: mysekaiMaterialId, quantity: quantity);
				}));
				if (craftableCountByMaterials < 1)
				{
					return 0;
				}
				int fixtureMaxCount = GetFixtureMaxCount();
				int fixtureTotalCount = GetFixtureTotalCount();
				int num = fixtureMaxCount - fixtureTotalCount;
				num &= ~((int)((uint)num >> 31 << 31) >> 31);
				if (!global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial)
				{
					return (craftableCountByMaterials >= num) ? num : craftableCountByMaterials;
				}
				global::Sekai.ApiData.MasterMysekaiTutorialUseResource masterMysekaiTutorialUseResourceByResourceId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiTutorialUseResourceByResourceId(global::Sekai.Constants.ResourceType.mysekai_fixture, blueprint.id);
				if (masterMysekaiTutorialUseResourceByResourceId == null)
				{
					return (craftableCountByMaterials >= num) ? num : craftableCountByMaterials;
				}
				int num2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(blueprint.craftTargetId)?.quantity ?? 0;
				int num3 = fixtureMaxCount - fixtureTotalCount;
				num3 &= ~((int)((uint)num3 >> 31 << 31) >> 31);
				int possessionLimit = masterMysekaiTutorialUseResourceByResourceId.possessionLimit;
				return (((craftableCountByMaterials >= num3) ? num3 : craftableCountByMaterials) >= possessionLimit - num2) ? (possessionLimit - num2) : ((craftableCountByMaterials >= num3) ? num3 : craftableCountByMaterials);
			}
			global::CP.LogUtility.LogError($"設計図素材マスタが存在しません。{blueprint.id}");
			return 0;
		}
		return 0;
	}

	public static int GetCanCraftCountByTerm(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term)
	{
		if (blueprint != null)
		{
			if (term != null)
			{
				if (term.mysekaiBlueprintTermMysekaiMaterialCostGroupId <= 0)
				{
					return GetCanCraftCount(blueprint);
				}
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost> mysekaiBlueprintMysekaiMaterialTermCost = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintMysekaiMaterialTermCost(term.mysekaiBlueprintTermMysekaiMaterialCostGroupId);
				if (mysekaiBlueprintMysekaiMaterialTermCost.IsNullOrEmpty())
				{
					return GetCanCraftCount(blueprint);
				}
				if (blueprint.craftCountLimit == 1)
				{
					return 1;
				}
				int craftableCountByMaterials = GetCraftableCountByMaterials(mysekaiBlueprintMysekaiMaterialTermCost.Select((global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost cost) =>
				{
					int mysekaiMaterialId = cost.mysekaiMaterialId;
					int quantity = cost.quantity;
					(int, int) tuple = default;
					return (mysekaiMaterialId: mysekaiMaterialId, quantity: quantity);
				}));
				if (craftableCountByMaterials < 1)
				{
					return 0;
				}
				int num = GetFixtureMaxCount() - GetFixtureTotalCount();
				num &= ~((int)((uint)num >> 31 << 31) >> 31);
				return (craftableCountByMaterials >= num) ? num : craftableCountByMaterials;
			}
			return GetCanCraftCount(blueprint);
		}
		return 0;
	}

	private static int GetCraftableCountByMaterials(global::System.Collections.Generic.IEnumerable<(int mysekaiMaterialId, int quantity)> costs)
	{
		int num;
		using (global::System.Collections.Generic.IEnumerator<(int, int)> enumerator = costs.GetEnumerator())
		{
			num = int.MaxValue;
			num = int.MaxValue;
			while (enumerator.MoveNext())
			{
				(int mysekaiMaterialId, int quantity) cost;
				(int, int) tuple = (cost = enumerator.Current);
				if (tuple.Item2 > 0)
				{
					global::Sekai.ApiData.UserMysekaiMaterial userMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMaterial material) => material.mysekaiMaterialId == cost.mysekaiMaterialId);
					if (userMysekaiMaterial == null)
					{
						num = 0;
						break;
					}
					int quantity = userMysekaiMaterial.quantity;
					int item = cost.quantity;
					int num2 = num;
					int num3 = quantity;
					int num4 = item;
					int num5 = num3;
					int num6;
					if (num2 < num4 switch
					{
						0 => 0, 
						-1 => -num5, 
						_ => num5 / num4, 
					})
					{
						num6 = num;
					}
					else
					{
						int num7 = quantity;
						int num8 = item;
						int num9 = num7;
						num6 = num8 switch
						{
							0 => 0, 
							-1 => -num9, 
							_ => num9 / num8, 
						};
					}
					num = num6;
					continue;
				}
				global::CP.LogUtility.LogError($"素材コストの必要個数が不正です。ゼロ除算回避のため作成不可扱いにします。 mysekaiMaterialId:{tuple.Item1} quantity:{cost.quantity}");
				num = 0;
				break;
			}
		}
		return num;
	}

	public static int GetCanCraftCount(global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost additionalMaterialCost)
	{
		global::Sekai.ApiData.UserMysekaiMaterial userMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMaterial material) =>
		{
			global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost masterMysekaiBlueprintMysekaiMaterialCost2 = additionalMaterialCost;
			return material.mysekaiMaterialId == masterMysekaiBlueprintMysekaiMaterialCost2.mysekaiMaterialId;
		});
		if (userMysekaiMaterial == null)
		{
			return 0;
		}
		global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost masterMysekaiBlueprintMysekaiMaterialCost = additionalMaterialCost;
		int quantity = userMysekaiMaterial.quantity;
		int quantity2 = masterMysekaiBlueprintMysekaiMaterialCost.quantity;
		int num = quantity;
		int num2 = quantity2;
		int num3 = num;
		return num2 switch
		{
			0 => 0, 
			-1 => -num3, 
			_ => num3 / num2, 
		};
	}

	public static bool IsEnoughMaterialToCraft(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, int craftCount, bool useDummyMaterial, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = null)
	{
		if (blueprint != null)
		{
			if (term != null && term.mysekaiBlueprintTermMysekaiMaterialCostGroupId >= 1)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost> mysekaiBlueprintMysekaiMaterialTermCost = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintMysekaiMaterialTermCost(term.mysekaiBlueprintTermMysekaiMaterialCostGroupId);
				if (!mysekaiBlueprintMysekaiMaterialTermCost.IsNullOrEmpty())
				{
					return IsEnoughMaterialToCraft(mysekaiBlueprintMysekaiMaterialTermCost, craftCount);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost> mysekaiBlueprintMysekaiMaterialCost = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintMysekaiMaterialCost(blueprint.id);
			if (mysekaiBlueprintMysekaiMaterialCost != null && mysekaiBlueprintMysekaiMaterialCost.Count != 0)
			{
				return IsEnoughMaterialToCraft(mysekaiBlueprintMysekaiMaterialCost, craftCount, useDummyMaterial);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"MysekaiBlueprintMysekaiMaterialCostが存在しません。blueprintId = {blueprint.id}");
		}
		return false;
	}

	public static bool IsEnoughMaterialToCraft(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost> termCostList, int craftCount)
	{
		if (termCostList.IsNullOrEmpty())
		{
			return false;
		}
		global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost>.Enumerator enumerator = termCostList.GetEnumerator();
		int num;
		while (true)
		{
			global::Sekai.ApiData.UserMysekaiMaterial userMysekaiMaterial;
			global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost masterMysekaiBlueprintTermMysekaiMaterialCost;
			try
			{
				if (enumerator.MoveNext())
				{
					global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost cost = enumerator.Current;
					userMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMaterial material) =>
					{
						global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost masterMysekaiBlueprintTermMysekaiMaterialCost2 = cost;
						return material.mysekaiMaterialId == masterMysekaiBlueprintTermMysekaiMaterialCost2.mysekaiMaterialId;
					});
					if (userMysekaiMaterial == null)
					{
						num = 6;
						goto IL_019d;
					}
					masterMysekaiBlueprintTermMysekaiMaterialCost = cost;
					goto IL_013f;
				}
			}
			catch (global::System.Exception ex)
			{
				enumerator.Dispose();
				if (ex == null)
				{
					num = 0;
					break;
				}
				throw;
			}
			num = 7;
			IL_019d:
			enumerator.Dispose();
			break;
			IL_013f:
			int quantity = masterMysekaiBlueprintTermMysekaiMaterialCost.quantity;
			if (userMysekaiMaterial.quantity >= quantity * craftCount)
			{
				continue;
			}
			num = 6;
			goto IL_019d;
		}
		return num != 6;
	}

	public static bool IsEnoughMaterialToCraft(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost> materialCostList, int craftCount, bool useDummyMaterial)
	{
		if (!materialCostList.IsNullOrEmpty())
		{
			if (materialCostList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost cost = materialCostList[num];
					global::Sekai.ApiData.UserMysekaiMaterial userMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMaterial material) =>
					{
						global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost masterMysekaiBlueprintMysekaiMaterialCost = cost;
						return material.mysekaiMaterialId == masterMysekaiBlueprintMysekaiMaterialCost.mysekaiMaterialId;
					});
					if (!useDummyMaterial || cost.id != -1)
					{
						if (userMysekaiMaterial == null)
						{
							return false;
						}
						int quantity = cost.quantity;
						if (userMysekaiMaterial.quantity < quantity * craftCount)
						{
							return false;
						}
					}
					if (num + 1 >= materialCostList.Count)
					{
						break;
					}
					num++;
				}
				return true;
			}
			return true;
		}
		return false;
	}

	public static bool IsFirstCraft(global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint)
	{
		global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = selectedBlueprint;
		if (masterMysekaiBlueprint == null)
		{
			return false;
		}
		return masterMysekaiBlueprint.MysekaiCraftType switch
		{
			global::Sekai.MysekaiCraftType.mysekai_canvas => global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases.FirstOrDefault((global::Sekai.ApiData.UserMysekaiCanvas v) =>
			{
				global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint2 = selectedBlueprint;
				int mysekaiFixtureId = v.mysekaiFixtureId;
				bool flag;
				int num;
				if (masterMysekaiBlueprint2 == null)
				{
					flag = false;
					num = 0;
				}
				else
				{
					int craftTargetId = masterMysekaiBlueprint2.craftTargetId;
					int? num2 = null;
					num2 = craftTargetId;
					bool hasValue = num2.HasValue;
					num = num2.GetValueOrDefault();
					flag = hasValue;
				}
				return flag && mysekaiFixtureId == num;
			}) == null, 
			global::Sekai.MysekaiCraftType.mysekai_fixture => global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(selectedBlueprint.craftTargetId) == null, 
			_ => false, 
		};
	}

	public static int GetReactionCount(global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint)
	{
		if (selectedBlueprint != null)
		{
			if (selectedBlueprint.MysekaiCraftType != global::Sekai.MysekaiCraftType.mysekai_fixture)
			{
				return 0;
			}
			return global::Sekai.Mysekai.MysekaiFixtureUtility.GetReactionCharacterCount(selectedBlueprint.craftTargetId);
		}
		return 0;
	}
}
