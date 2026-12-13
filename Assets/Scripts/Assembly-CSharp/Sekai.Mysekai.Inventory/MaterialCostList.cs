using System;
using System.Collections.Generic;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class MaterialCostList : global::UnityEngine.MonoBehaviour
	{
		internal sealed class MaterialCostModel
		{
			private readonly int _originalId;

			public int MysekaiMaterialId { get; }

			public int Quantity { get; }

			public bool IsCanvasMaterial { get; }

			private MaterialCostModel(int mysekaiMaterialId, int quantity, bool isCanvasMaterial, int originalId)
			{
				MysekaiMaterialId = mysekaiMaterialId;
				Quantity = quantity;
				IsCanvasMaterial = isCanvasMaterial;
				_originalId = originalId;
			}

			public static MaterialCostModel FromMaterialCost(global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost cost)
			{
				int mysekaiMaterialId = cost.mysekaiMaterialId;
				int quantity = cost.quantity;
				int id = cost.id;
				int id2 = cost.id;
				return new MaterialCostModel(mysekaiMaterialId, quantity, id == MysekaiCanvasUtility.CanvasMaterialId, id);
			}

			public static MaterialCostModel FromTermCost(global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost cost)
			{
				return new MaterialCostModel(cost.mysekaiMaterialId, cost.quantity, isCanvasMaterial: false, 0);
			}

			public global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost ToMaterialCost()
			{
				global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost masterMysekaiBlueprintMysekaiMaterialCost = new global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost();
				masterMysekaiBlueprintMysekaiMaterialCost.id = _originalId;
				masterMysekaiBlueprintMysekaiMaterialCost.mysekaiMaterialId = MysekaiMaterialId;
				masterMysekaiBlueprintMysekaiMaterialCost.quantity = Quantity;
				return masterMysekaiBlueprintMysekaiMaterialCost;
			}
		}

		[global::UnityEngine.SerializeField]
		private MaterialCostCell[] craftNeedItemCells;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _additionalMasterialLine;

		private global::Sekai.UI.CustomTextMesh _titleText;

		private RecycleView _recycleView;

		private global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost> _additionalMaterialCostList;

		private const int MaxMaterialCostCapacity = 5;

		public bool IsEnoughMaterialToCraft { get; private set; }

		public void Setup(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, int craftCount, bool useDummyMaterial, global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost additionalMaterialCost = null, global::Sekai.ApiData.MasterMysekaiBlueprintTerm blueprintTerm = null)
		{
			if (blueprint != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.MaterialCostList.MaterialCostModel> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.MaterialCostList.MaterialCostModel>(5);
				global::UnityEngine.GameObject additionalMasterialLine;
				bool active;
				if (additionalMaterialCost != null)
				{
					list.Add(MaterialCostModel.FromMaterialCost(additionalMaterialCost));
					additionalMasterialLine = _additionalMasterialLine;
					active = true;
				}
				else
				{
					additionalMasterialLine = _additionalMasterialLine;
					active = false;
				}
				additionalMasterialLine.SetActive(active);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.MaterialCostList.MaterialCostModel> list2 = ResolveMaterialCostList(blueprint, blueprintTerm);
				if (list2 != null)
				{
					list.AddRange(list2);
					SetupMaterialCostList(list, craftCount);
					IsEnoughMaterialToCraft = MysekaiUserDataUtility.IsEnoughMaterialToCraft(ToMaterialCostList(list), craftCount, useDummyMaterial);
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "素材のマスタが存在しませんでした。 MysekaiBlueprintMysekaiMaterialCost blueprintId:" + blueprint.id);
				}
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.MaterialCostList.MaterialCostModel> ResolveMaterialCostList(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, global::Sekai.ApiData.MasterMysekaiBlueprintTerm selectedTerm)
		{
			if (selectedTerm != null && selectedTerm.mysekaiBlueprintTermMysekaiMaterialCostGroupId >= 1)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintTermMysekaiMaterialCost> mysekaiBlueprintMysekaiMaterialTermCost = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintMysekaiMaterialTermCost(selectedTerm.mysekaiBlueprintTermMysekaiMaterialCostGroupId);
				if (!mysekaiBlueprintMysekaiMaterialTermCost.IsNullOrEmpty())
				{
					return mysekaiBlueprintMysekaiMaterialTermCost.ConvertAll<MaterialCostModel>(MaterialCostModel.FromTermCost);
				}
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "期間別素材のマスタが存在しない、または空でした。 MasterMysekaiBlueprintTermMysekaiMaterialCost mysekaiBlueprintTermMysekaiMaterialCostGroupId:" + selectedTerm.mysekaiBlueprintTermMysekaiMaterialCostGroupId);
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintMysekaiMaterialCost(blueprint.id)?.ConvertAll<MaterialCostModel>(MaterialCostModel.FromMaterialCost);
		}

		public void SetupAdditionalMaterial(global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost> additionalMaterialCostList, int craftCount)
		{
			_additionalMaterialCostList = additionalMaterialCostList;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.MaterialCostList.MaterialCostModel> materialCostList = additionalMaterialCostList.ConvertAll<MaterialCostModel>(MaterialCostModel.FromMaterialCost);
			_additionalMasterialLine.SetActive(value: false);
			SetupMaterialCostList(materialCostList, craftCount);
			IsEnoughMaterialToCraft = MysekaiUserDataUtility.IsEnoughMaterialToCraft(additionalMaterialCostList, craftCount, useDummyMaterial: false);
		}

		private void SetupMaterialCostList(global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.MaterialCostList.MaterialCostModel> materialCostList, int craftCount)
		{
			if (materialCostList == null)
			{
				return;
			}
			int i = 0;
			MaterialCostCell[] array = craftNeedItemCells;
			int num = 0;
			long num2 = 0L;
			global::System.Func<global::Sekai.ApiData.UserMysekaiMaterial, bool> func2 = default;
			global::Sekai.ApiData.UserMysekaiMaterial userMysekaiMaterial;
			while (true)
			{
				if (num >= array.Length)
				{
					return;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.MaterialCostList.MaterialCostModel> list = materialCostList;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				MaterialCostCell materialCostCell = array[(nint)num2];
				int count = list.Count;
				global::UnityEngine.GameObject gameObject = materialCostCell.gameObject;
				if (num < count)
				{
					gameObject.SetActive(value: true);
					if (materialCostList[i].IsCanvasMaterial)
					{
						craftNeedItemCells[i].SetupCommonCharacterMaterial();
					}
					else
					{
						global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
						global::System.Func<global::Sekai.ApiData.UserMysekaiMaterial, bool> func = func2;
						global::Sekai.ApiData.UserMysekaiMaterial[] userMysekaiMaterials = instance.UserMysekaiMaterials;
						if (func == null)
						{
							func = (func2 = (global::Sekai.ApiData.UserMysekaiMaterial material) =>
							{
								global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.MaterialCostList.MaterialCostModel> list3 = materialCostList;
								int index = i;
								return material.mysekaiMaterialId == list3[index].MysekaiMaterialId;
							});
						}
						userMysekaiMaterial = userMysekaiMaterials.FirstOrDefault(func);
						if (userMysekaiMaterial == null)
						{
							userMysekaiMaterial = new global::Sekai.ApiData.UserMysekaiMaterial();
							userMysekaiMaterial.mysekaiMaterialId = materialCostList[i].MysekaiMaterialId;
							userMysekaiMaterial.quantity = 0;
						}
						global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(userMysekaiMaterial.mysekaiMaterialId);
						if (masterMysekaiMaterial == null)
						{
							break;
						}
						global::Sekai.UserResource resource = new global::Sekai.UserResource(masterMysekaiMaterial, userMysekaiMaterial.quantity);
						MaterialCostCell[] array2 = craftNeedItemCells;
						int num3 = i;
						if ((uint)num3 >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.MaterialCostList.MaterialCostModel> list2 = materialCostList;
						if (list2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						array2[num3].Setup(resource, list2[num3].Quantity * craftCount);
					}
				}
				else
				{
					gameObject.SetActive(value: false);
				}
				int num4 = i;
				i = num4 + 1;
				array = craftNeedItemCells;
				num = num4 + 1;
				num2 = (uint)(num4 + 1);
			}
			global::CP.LogUtility.LogError("素材のマスタが存在しませんでした。 MysekaiMaterialId:" + userMysekaiMaterial.mysekaiMaterialId);
		}

		private static global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiBlueprintMysekaiMaterialCost> ToMaterialCostList(global::System.Collections.Generic.List<global::Sekai.Mysekai.Inventory.MaterialCostList.MaterialCostModel> materialCostList)
		{
			return materialCostList.ConvertAll((MaterialCostModel model) => model.ToMaterialCost());
		}
	}
}
