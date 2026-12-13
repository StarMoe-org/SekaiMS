using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.Mysekai.Service;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertUtility
	{
		public static void MoveScreenLayerMysekaiConvert()
		{
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiConvertFurniture);
		}

		public static bool IsReleasedShorten()
		{
			return GetReleasedShortenFixtureLevel() <= GetCurrentConvertFixtureLevel();
		}

		public static int GetReleasedShortenFixtureLevel()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiConvertFixtureLevelRelease(global::Sekai.MysekaiConvertFixtureLevelReleaseType.convert_time_shorten)?.mysekaiConvertFixtureLevel ?? 0;
		}

		public static int GetCurrentConvertFixtureLevel()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata?.mysekaiConvertFixtureLevel ?? 0;
		}

		public static MysekaiConvertFurnitureSlotModel[] CreateConvertFurnitureSlotModels()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel>();
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiConvertFixtureSlot != null)
			{
				int slotNoUpperLimitForMysekaiColorfulPass = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiConvertFixtureSlot.slotNoUpperLimitForMysekaiColorfulPass;
				if (slotNoUpperLimitForMysekaiColorfulPass >= 1)
				{
					int num = 0;
					while (true)
					{
						list.Add(new MysekaiConvertFurnitureSlotModel(num + 1));
						if (slotNoUpperLimitForMysekaiColorfulPass == num + 1)
						{
							break;
						}
						num++;
					}
				}
				return list.ToArray();
			}
			global::CP.LogUtility.LogError("MasterMysekaiConvertFixtureSlotがnullです");
			return global::System.Array.Empty<MysekaiConvertFurnitureSlotModel>();
		}

		public static bool IsExtendedSlotByMysekaiColorfulPass(int slotNo)
		{
			global::Sekai.ApiData.MasterMysekaiConvertFixtureSlot masterMysekaiConvertFixtureSlot = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiConvertFixtureSlot;
			if (masterMysekaiConvertFixtureSlot.slotNoUpperLimit < slotNo)
			{
				return masterMysekaiConvertFixtureSlot.slotNoUpperLimitForMysekaiColorfulPass >= slotNo;
			}
			return false;
		}

		public static int GetOnceConvertibleCount(int slotId, IMysekaiConvertItemModel convertItemModel)
		{
			if (IsExtendedSlotByMysekaiColorfulPass(slotId))
			{
				if (MysekaiUtility.HasMysekaiColorfulPass())
				{
					double totalMinutes = MysekaiUtility.GetRemainingTimeValidMysekaiColorfulPass().TotalMinutes;
					int onceConvertMinutes = convertItemModel.GetOnceConvertMinutes();
					int val;
					if (global::System.Math.Ceiling(totalMinutes / (double)onceConvertMinutes) == double.PositiveInfinity)
					{
						val = int.MinValue;
					}
					else
					{
						double num = global::System.Math.Ceiling(totalMinutes / (double)onceConvertMinutes);
						val = ((num == num) ? ((!(num < 2147483648.0)) ? int.MaxValue : ((num > -2147483648.0) ? ((int)num) : int.MinValue)) : 0);
					}
					return global::System.Math.Min(convertItemModel.OnceConvertibleCount, global::System.Math.Max(1, val));
				}
				return 0;
			}
			return convertItemModel.OnceConvertibleCount;
		}

		public static float GetConvertTimeDecreaseRate()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiColorfulPass().mysekaiConvertFixtureConvertMinutesDecreaseRate;
		}

		public static MysekaiConvertFurnitureItemSelectListCellData[] CreateItemSelectListCellDataList(global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.IMysekaiConvertItemModel> convertItemModelList, IMysekaiConvertItemModel selectedConvertItem, global::System.Action<global::Sekai.Mysekai.IMysekaiConvertItemModel> onSelected)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiConvertFurnitureItemSelectListCellData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiConvertFurnitureItemSelectListCellData>();
			foreach (IMysekaiConvertItemModel convertItemModel in convertItemModelList)
			{
				if (convertItemModel.IsDisplayable())
				{
					list.Add(CreateItemSelectListCellData(convertItemModel, selectedConvertItem, onSelected));
				}
			}
			return list.ToArray();
		}

		private static MysekaiConvertFurnitureItemSelectListCellData CreateItemSelectListCellData(IMysekaiConvertItemModel mysekaiConvertItemModel, IMysekaiConvertItemModel selectedConvertItem, global::System.Action<global::Sekai.Mysekai.IMysekaiConvertItemModel> onSelected)
		{
			return new MysekaiConvertFurnitureItemSelectListCellData(mysekaiConvertItemModel, mysekaiConvertItemModel.Equals(selectedConvertItem), onSelected);
		}

		public static MysekaiConvertFurnitureItemSelectDetailViewModel CreateItemSelectDetailViewModel(int convertSlotId, IMysekaiConvertItemModel convertItemModel, global::System.Action onConvertStart)
		{
			MysekaiConvertFurnitureItemSelectDetailViewModel mysekaiConvertFurnitureItemSelectDetailViewModel = new MysekaiConvertFurnitureItemSelectDetailViewModel(convertSlotId, convertItemModel, onConvertStart);
			mysekaiConvertFurnitureItemSelectDetailViewModel.Setup();
			return mysekaiConvertFurnitureItemSelectDetailViewModel;
		}

		public static global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.IMysekaiConvertItemModel> CreateMysekaiConvertItemModels()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiConvertItems.SelectMany(CreateMysekaiConvertItemModels);
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static IMysekaiConvertItemModel CreateMysekaiConvertItemModel(int mysekaiConvertItemId, int choiceId = 0)
		{
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.IMysekaiConvertItemModel> enumerator = CreateMysekaiConvertItemModels(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiConvertItem(mysekaiConvertItemId)).GetEnumerator();
			IMysekaiConvertItemModel mysekaiConvertItemModel;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					mysekaiConvertItemModel = enumerator.Current;
					if (mysekaiConvertItemModel.ChoiceId == choiceId)
					{
						goto IL_00a7;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00dd;
			}
			ex2 = null;
			IL_00dd:
			if (enumerator != null)
			{
				mysekaiConvertItemModel = null;
				goto IL_00ff;
			}
			mysekaiConvertItemModel = null;
			goto IL_010e;
			IL_00a7:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_00ff;
			}
			ex2 = null;
			IL_010e:
			if (ex2 == null)
			{
				return mysekaiConvertItemModel;
			}
			throw ex2;
			IL_00ff:
			enumerator.Dispose();
			goto IL_010e;
		}

		public static global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.IMysekaiConvertItemModel> CreateMysekaiConvertItemModels(global::Sekai.ApiData.MasterMysekaiConvertItem masterMysekaiConvertItem)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiConvertRecordItemModel> result;
			try
			{
				global::Sekai.MysekaiConvertItemObtainType convertItemObtainType = masterMysekaiConvertItem.ConvertItemObtainType;
				switch (convertItemObtainType)
				{
				case global::Sekai.MysekaiConvertItemObtainType.mysekai_music_record:
					result = CreateMysekaiConvertRecordItemModels(masterMysekaiConvertItem);
					break;
				default:
					throw new global::System.ArgumentOutOfRangeException($"Unknown ConvertItemType : {convertItemObtainType}");
				case global::Sekai.MysekaiConvertItemObtainType.mysekai_blueprint:
					return CreateMysekaiConvertBlueprintItemModels(masterMysekaiConvertItem);
				case global::Sekai.MysekaiConvertItemObtainType.resource_box:
				{
					IMysekaiConvertItemModel[] array = new IMysekaiConvertItemModel[1];
					MysekaiConvertNormalItemModel mysekaiConvertNormalItemModel = new MysekaiConvertNormalItemModel(masterMysekaiConvertItem);
					if (mysekaiConvertNormalItemModel != null)
					{
						array[0] = mysekaiConvertNormalItemModel;
						return array;
					}
					array[0] = mysekaiConvertNormalItemModel;
					return array;
				}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return null;
			}
			return result;
		}

		public static global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiConvertBlueprintItemModel> CreateMysekaiConvertBlueprintItemModels(global::Sekai.ApiData.MasterMysekaiConvertItem masterMysekaiConvertItem)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiConvertBlueprintItemModel> result3;
			try
			{
				global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint masterMysekaiConvertItemObtainMysekaiBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiConvertItemObtainMysekaiBlueprint(masterMysekaiConvertItem.externalId);
				global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint masterMysekaiConvertItemObtainMysekaiBlueprint2 = masterMysekaiConvertItemObtainMysekaiBlueprint;
				if (masterMysekaiConvertItemObtainMysekaiBlueprint2 != null)
				{
					global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType obtainMysekaiBlueprintType = masterMysekaiConvertItemObtainMysekaiBlueprint2.ObtainMysekaiBlueprintType;
					global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiConvertBlueprintItemModel> result;
					switch (obtainMysekaiBlueprintType)
					{
					case global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.random:
					{
						MysekaiConvertBlueprintItemModel[] result2 = new MysekaiConvertBlueprintItemModel[1]
						{
							new MysekaiConvertBlueprintItemModel(masterMysekaiConvertItem, masterMysekaiConvertItemObtainMysekaiBlueprint)
						};
						return result2;
					}
					default:
						throw new global::System.ArgumentOutOfRangeException($"Unknown ObtainMysekaiBlueprintType : {obtainMysekaiBlueprintType}");
					case global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.mysekai_fixture_main_genre_choice:
						result = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiConvertItemObtainMysekaiBlueprintChoices.Select((global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice x) => new MysekaiConvertBlueprintItemModel(masterMysekaiConvertItem, masterMysekaiConvertItemObtainMysekaiBlueprint, x.id));
						break;
					case global::Sekai.MysekaiConvertItemObtainMysekaiBlueprintType.white_blueprint:
						return new MysekaiConvertBlueprintItemModel[1]
						{
							new MysekaiConvertBlueprintItemModel(masterMysekaiConvertItem, masterMysekaiConvertItemObtainMysekaiBlueprint)
						};
					}
					return result;
				}
				global::CP.LogUtility.LogError($"MasterMysekaiConvertItemSurplusBlueprint is null. ConvertItemId : {masterMysekaiConvertItem.externalId}");
				result3 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiConvertBlueprintItemModel>();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return null;
			}
			return result3;
		}

		public static global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiConvertRecordItemModel> CreateMysekaiConvertRecordItemModels(global::Sekai.ApiData.MasterMysekaiConvertItem masterMysekaiConvertItem)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiConvertRecordItemModel> result3;
			try
			{
				global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord masterMysekaiConvertItemObtainMysekaiMusicRecord = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiConvertItemObtainMysekaiMusicRecord(masterMysekaiConvertItem.externalId);
				global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiMusicRecord masterMysekaiConvertItemObtainMysekaiMusicRecord2 = masterMysekaiConvertItemObtainMysekaiMusicRecord;
				if (masterMysekaiConvertItemObtainMysekaiMusicRecord2 != null)
				{
					global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType obtainMysekaiMusicRecordType = masterMysekaiConvertItemObtainMysekaiMusicRecord2.ObtainMysekaiMusicRecordType;
					global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiConvertRecordItemModel> result;
					switch (obtainMysekaiMusicRecordType)
					{
					case global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType.random:
					{
						MysekaiConvertRecordItemModel[] result2 = new MysekaiConvertRecordItemModel[1]
						{
							new MysekaiConvertRecordItemModel(masterMysekaiConvertItem, masterMysekaiConvertItemObtainMysekaiMusicRecord)
						};
						return result2;
					}
					default:
						throw new global::System.ArgumentOutOfRangeException($"Unknown ObtainMysekaiMusicRecordType : {obtainMysekaiMusicRecordType}");
					case global::Sekai.MysekaiConvertItemObtainMysekaiMusicRecordType.mysekai_music_record_category_choice:
						result = from x in GetValidMusicRecordCategories()
							orderby x.seq
							select new MysekaiConvertRecordItemModel(masterMysekaiConvertItem, masterMysekaiConvertItemObtainMysekaiMusicRecord, x.id);
						break;
					}
					return result;
				}
				global::CP.LogUtility.LogError($"MasterMysekaiConvertItemSurplusRecord is null. ConvertItemId : {masterMysekaiConvertItem.externalId}");
				result3 = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiConvertRecordItemModel>();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return null;
			}
			return result3;
		}

		public static MysekaiConvertFixtureItemSelectTab.ConvertFixtureItemSelectTabViewData[] CreateItemSelectTabListCellDataList()
		{
			return (from x in global::System.Linq.Enumerable.Select(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiConvertItemTabs, CreateItemSelectTabListCellData)
				where x != null
				orderby x.Seq
				select x).ToArray();
		}

		private static MysekaiConvertFixtureItemSelectTab.ConvertFixtureItemSelectTabViewData CreateItemSelectTabListCellData(global::Sekai.ApiData.MasterMysekaiConvertItemTab masterMysekaiConvertItemTab)
		{
			if (masterMysekaiConvertItemTab != null)
			{
				return new MysekaiConvertFixtureItemSelectTab.ConvertFixtureItemSelectTabViewData(masterMysekaiConvertItemTab);
			}
			global::CP.LogUtility.LogError("MasterMysekaiConvertItemTab is null.");
			return null;
		}

		public static MysekaiConvertRandomBlueprintSelectCellData[] CreateRandomBlueprintSelectCellDataList(global::System.Action<int> onSelected)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiConvertItemObtainMysekaiBlueprintChoices?.Select((global::Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprintChoice x) => new MysekaiConvertRandomBlueprintSelectCellData(x, onSelected)).ToArray();
		}

		public static MysekaiConvertRandomRecordSelectCellData[] CreateRandomRecordSelectCellDataList(global::System.Action<int> onSelected)
		{
			return (from x in GetValidMusicRecordCategories()
				orderby x.seq
				select new MysekaiConvertRandomRecordSelectCellData(x, onSelected)).ToArray();
		}

		public static global::System.Collections.Generic.IEnumerable<global::Sekai.ApiData.MasterMysekaiMusicRecordCategory> GetValidMusicRecordCategories()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.MasterMysekaiMusicRecordCategories.Where((global::Sekai.ApiData.MasterMysekaiMusicRecordCategory x) => x.MusicTrackType == global::Sekai.MysekaiMusicTrackType.music);
		}

		public static int GetConvertReceivableCount(MysekaiConvertFurnitureSlotModel slotModel)
		{
			int num;
			if (slotModel == null)
			{
				num = 0;
			}
			else
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.UserResource[]> obtainResourcesDictionary = slotModel.GetObtainResourcesDictionary();
				global::System.Collections.Generic.Dictionary<int, global::Sekai.UserResource[]>.Enumerator enumerator = obtainResourcesDictionary.GetEnumerator();
				num = 0;
				try
				{
					while (enumerator.MoveNext())
					{
						global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserResource[]> current = enumerator.Current;
						global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserResource[]> obtainResourcesPair = current;
						num += (IsConvertReceivable(obtainResourcesDictionary.Where((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserResource[]> x) => ((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserResource[]>)obtainResourcesPair).Key >= x.Key).SelectMany((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserResource[]> x) => x.Value).ToArray()) ? 1 : 0);
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return num;
		}

		public static bool IsConvertReceivable(global::Sekai.UserResource[] obtainResources)
		{
			if (!obtainResources.IsNullOrEmpty())
			{
				if (obtainResources.Any((global::Sekai.UserResource x) => x.ResourceType == global::Sekai.Constants.ResourceType.mysekai_fixture))
				{
					int num = obtainResources.Where((global::Sekai.UserResource x) => x.ResourceType == global::Sekai.Constants.ResourceType.mysekai_fixture).Sum((global::Sekai.UserResource x) => x.quantity);
					if (MysekaiUserDataUtility.GetFixtureTotalCount() + num > MysekaiUserDataUtility.GetFixtureMaxCount())
					{
						return false;
					}
				}
				if (obtainResources.Any((global::Sekai.UserResource x) => x.ResourceType == global::Sekai.Constants.ResourceType.mysekai_material))
				{
					int num2 = obtainResources.Where((global::Sekai.UserResource x) => x.ResourceType == global::Sekai.Constants.ResourceType.mysekai_material).Sum((global::Sekai.UserResource x) => x.quantity);
					if (MysekaiUserDataUtility.GetTotalMaterialPossession() + num2 > MysekaiUserDataUtility.GetMaterialMaxCount())
					{
						return false;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		public static void ShowPossessionOverLimitDialog()
		{
			global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "MSG_POSSESSION_OVER_LIMIT", "WORD_TO_CHEST", "WORD_CLOSE", () =>
			{
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiInventory);
			}, null, global::Sekai.DisplayLayerType.Layer_Dialog, global::Sekai.DialogSize.Small);
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteMysekaiConvertStartAPIAsync(int slotId, IMysekaiConvertItemModel convertItemModel)
		{
			bool result;
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiConvertStartAPIService().Execute(slotId, convertItemModel);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					result = false;
					return result;
				}
				throw ex;
			}
			result = true;
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserResource[]> ExecuteMysekaiConvertReceiveAPIAsync(int slotId, int receiveConvertCount)
		{
			global::Sekai.UserResource[] result;
			try
			{
				result = await new global::Sekai.Mysekai.Service.MysekaiConvertReceiveAPIService().Execute(slotId, receiveConvertCount);
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::Sekai.Service.ServiceException))
				{
					throw ex;
				}
				global::CP.LogUtility.LogException(ex);
				result = null;
			}
			return result;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteMysekaiConvertShortenAPIAsync(MysekaiConvertFurnitureSlotModel slotModel)
		{
			bool result;
			try
			{
				await new global::Sekai.Mysekai.Service.MysekaiConvertShortenAPIService().Execute(slotModel);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::CP.LogUtility.LogException(ex);
					result = false;
					return result;
				}
				throw ex;
			}
			result = true;
			return result;
		}
	}
}
