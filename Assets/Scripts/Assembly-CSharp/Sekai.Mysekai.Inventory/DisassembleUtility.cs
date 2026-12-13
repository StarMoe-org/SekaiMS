using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai.Inventory
{
	public static class DisassembleUtility
	{
		public static global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>[] CalcDisassembleReward(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData data, int selectedNum)
		{
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = data;
			if (fixtureThumbnailData.MasterFixture.isAssembled)
			{
				return CalcDisassembleRewardFromBlueprint(fixtureThumbnailData, selectedNum);
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial> list = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixtureOnlyDisassembleMaterials().Where((global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial x) =>
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = data.MasterFixture;
				return x.mysekaiFixtureId == masterFixture.id;
			}).ToList();
			if (list.Count != 0)
			{
				return CalcDisassembleRewardFromFixtureOnlyDisassembleMaterials(selectedNum, list);
			}
			return global::System.Array.Empty<global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>>();
		}

		private static global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>[] CalcDisassembleRewardFromBlueprint(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData data, int selectedNum)
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint[] mysekaiBlueprints = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprints();
			global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>[] array;
			if (mysekaiBlueprints != null)
			{
				global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiBlueprint> enumerable = mysekaiBlueprints.Where((global::Sekai.ApiData.MasterMysekaiBlueprint blueprint) => blueprint.MysekaiCraftType == global::Sekai.MysekaiCraftType.mysekai_fixture);
				if (enumerable == null)
				{
					array = global::System.Array.Empty<global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>>();
				}
				else
				{
					global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = enumerable.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiBlueprint blueprint) =>
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture = data.MasterFixture;
						return blueprint.craftTargetId == masterFixture.id;
					});
					if (masterMysekaiBlueprint == null)
					{
						array = global::System.Array.Empty<global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>>();
					}
					else
					{
						global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost> mysekaiBlueprintMysekaiMaterialCost = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintMysekaiMaterialCost(masterMysekaiBlueprint.id);
						if (mysekaiBlueprintMysekaiMaterialCost == null)
						{
							array = global::System.Array.Empty<global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>>();
						}
						else
						{
							float masterConfigToFloat = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("mysekai_fixture_disassemble_material_rate");
							array = new global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>[mysekaiBlueprintMysekaiMaterialCost.Count];
							if (mysekaiBlueprintMysekaiMaterialCost.Count >= 1)
							{
								int num = 0;
								long num2 = 0L;
								while (true)
								{
									global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(mysekaiBlueprintMysekaiMaterialCost[num].mysekaiMaterialId);
									int quantity = mysekaiBlueprintMysekaiMaterialCost[num].quantity;
									global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int> keyValuePair = default;
									int num3;
									if ((float)global::System.Math.Floor(masterConfigToFloat * (float)quantity) == float.PositiveInfinity)
									{
										num3 = int.MinValue;
									}
									else
									{
										float num4 = (float)global::System.Math.Floor(masterConfigToFloat * (float)quantity);
										num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
									}
									keyValuePair = new global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>(masterMysekaiMaterial, num3 * selectedNum);
									array[(nint)num2] = keyValuePair;
									if (num2 + 1L >= mysekaiBlueprintMysekaiMaterialCost.Count)
									{
										break;
									}
									num++;
									num2++;
								}
							}
						}
					}
				}
			}
			else
			{
				array = global::System.Array.Empty<global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>>();
			}
			return array;
		}

		public static global::Sekai.UserResource CalcDisassembleRewardFromDisassembleMaster(global::Sekai.ApiData.MasterMysekaiFixtureDisassembleResource data, int selectedNum)
		{
			global::Sekai.ResourceBoxDetail resourceBoxDetail = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox("mysekai_fixture_disassemble_resource", data.resourceBoxId).details.First();
			return new global::Sekai.UserResource(resourceBoxDetail.resourceId, resourceBoxDetail.ResourceType, 0, resourceBoxDetail.resourceQuantity * selectedNum);
		}

		private static global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>[] CalcDisassembleRewardFromFixtureOnlyDisassembleMaterials(int selectedNum, global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureOnlyDisassembleMaterial> list)
		{
			global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>[] array = new global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>[list.Count];
			if (list.Count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(list[num].mysekaiMaterialId);
					int quantity = list[num].quantity;
					global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int> keyValuePair = default;
					array[(nint)num2] = new global::System.Collections.Generic.KeyValuePair<global::Sekai.ApiData.MasterMysekaiMaterial, int>(masterMysekaiMaterial, quantity * selectedNum);
					if (num2 + 1L >= list.Count)
					{
						break;
					}
					num++;
					num2++;
				}
				return array;
			}
			return array;
		}
	}
}
