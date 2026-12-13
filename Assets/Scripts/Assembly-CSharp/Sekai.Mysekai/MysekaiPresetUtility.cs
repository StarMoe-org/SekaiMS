using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.CustomProfile;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using Sekai.Service;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai.Mysekai
{
	public static class MysekaiPresetUtility
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal struct _003C_003Ec__DisplayClass20_0
		{
			public global::System.Collections.Generic.Dictionary<int, int> customToBaseMap;

			public global::System.Collections.Generic.Dictionary<int, int> baseFixtureCounts;
		}

		private const int PRESET_TEXTURE_WIDTH = 384;

		private const int PRESET_TEXTURE_HEIGHT = 216;

		private static global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest> _changedHousingEditLayoutRequestList = new global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest>();

		private static string CacheDirectoryPath => global::UnityEngine.Application.temporaryCachePath + "/presetThumbnail";

		public static global::System.Collections.Generic.Dictionary<int, global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest> ChangedHousingEditLayoutRequestList => _changedHousingEditLayoutRequestList;

		public static bool IsNeedFetchFromAnotherSite()
		{
			return _changedHousingEditLayoutRequestList.Any();
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<(bool, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse)> ExecutePostUserMysekaiPresetApplyApi(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest> editList, int groupID, int slotID)
		{
			(bool, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse) result;
			try
			{
				result = (true, await new MysekaiPresetService().SendApplyPresetCell(editList, groupID, slotID));
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::Sekai.Service.ServiceException))
				{
					throw ex;
				}
				global::CP.LogUtility.LogException(ex);
				result = (false, null);
			}
			return result;
		}

		public static bool IsCellLock(int slotNo)
		{
			if (IsExtendedSlotByPass(slotNo))
			{
				return !MysekaiUtility.HasMysekaiColorfulPass();
			}
			return false;
		}

		public static bool IsExtendedSlotByPass(int slotNo)
		{
			global::Sekai.ApiData.MasterMysekaiSiteHousingPreset masterMysekaiSiteHousingPreset = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteHousingPreset();
			if (masterMysekaiSiteHousingPreset.slotNoUpperLimit < slotNo)
			{
				return masterMysekaiSiteHousingPreset.slotNoUpperLimitForMysekaiColorfulPass >= slotNo;
			}
			return false;
		}

		public static void ShowSlotLockExpiredPassDialog()
		{
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_HOUSING_PRESET_SLOT_LOCK_EXPIRED_PASS"));
		}

		public static bool HasGrowingPlantFixture(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData)
		{
			bool result;
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiGrowingPlants.Count < 1))
			{
				result = true;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
				result = true;
				try
				{
					while (enumerator.MoveNext())
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
						global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout> mysekaiGrowingPlants = current.mysekaiGrowingPlants;
						int count = mysekaiGrowingPlants.Count;
						if (count + -1 < 0)
						{
							continue;
						}
						int num = count + -1;
						while (true)
						{
							global::Sekai.ApiData.UserMysekaiGrowingPlantLayout userMysekaiGrowingPlantLayout = mysekaiGrowingPlants[num];
							int userGrowingPlantFixtureCount = GetUserGrowingPlantFixtureCount(presetData, userMysekaiGrowingPlantLayout);
							if ((global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(userMysekaiGrowingPlantLayout.mysekaiFixtureId)?.quantity ?? 0) < userGrowingPlantFixtureCount)
							{
								bool flag = current.mysekaiGrowingPlants.Remove(userMysekaiGrowingPlantLayout);
								result = false;
							}
							if (num + -1 < 0)
							{
								break;
							}
							mysekaiGrowingPlants = current.mysekaiGrowingPlants;
							num += -1;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return result;
		}

		public static bool HasRecordJacketFixture(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData)
		{
			bool result;
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixtureRecordJackets.Count < 1))
			{
				result = true;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
				result = true;
				try
				{
					while (enumerator.MoveNext())
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
						int count = current.mysekaiCustomFixtureRecordJackets.Count;
						if (count + -1 < 0)
						{
							continue;
						}
						int num = count + -1;
						while (true)
						{
							global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout layout = current.mysekaiCustomFixtureRecordJackets[num];
							global::Sekai.ApiData.UserMysekaiMusicRecord[] userMysekaiMusicRecords = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMusicRecords;
							if (userMysekaiMusicRecords == null || !userMysekaiMusicRecords.Any((global::Sekai.ApiData.UserMysekaiMusicRecord x) =>
							{
								global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout userMysekaiCustomFixtureRecordJacketLayout = layout;
								return x.mysekaiMusicRecordId == userMysekaiCustomFixtureRecordJacketLayout.mysekaiMusicRecordId;
							}))
							{
								bool flag = current.mysekaiCustomFixtureRecordJackets.Remove(layout);
								result = false;
							}
							if (num + -1 < 0)
							{
								break;
							}
							num += -1;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return result;
		}

		public static bool HasBondsHonorFixture(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData)
		{
			bool result;
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixtureBondsHonors.Count < 1))
			{
				result = true;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
				result = true;
				try
				{
					while (enumerator.MoveNext())
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
						int count = current.mysekaiCustomFixtureBondsHonors.Count;
						if (count + -1 < 0)
						{
							continue;
						}
						int num = count + -1;
						while (true)
						{
							global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout layout = current.mysekaiCustomFixtureBondsHonors[num];
							global::System.Collections.Generic.Dictionary<int, global::Sekai.UserBondsHonor> userBondsHonors = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userBondsHonors;
							if (userBondsHonors == null || !userBondsHonors.Any((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserBondsHonor> x) => layout.bondsHonorId == x.Key))
							{
								bool flag = current.mysekaiCustomFixtureBondsHonors.Remove(layout);
								result = false;
							}
							if (num + -1 < 0)
							{
								break;
							}
							num += -1;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return result;
		}

		public static bool HasHonorFixture(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData)
		{
			bool result;
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixtureHonors.Count < 1))
			{
				result = true;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
				result = true;
				try
				{
					while (enumerator.MoveNext())
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
						int count = current.mysekaiCustomFixtureHonors.Count;
						if (count + -1 < 0)
						{
							continue;
						}
						int num = count + -1;
						while (true)
						{
							global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout layout = current.mysekaiCustomFixtureHonors[num];
							global::System.Collections.Generic.Dictionary<int, global::Sekai.UserHonor> userHonors = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userHonors;
							if (userHonors == null || !userHonors.Any((global::System.Collections.Generic.KeyValuePair<int, global::Sekai.UserHonor> x) => layout.honorId == x.Key))
							{
								bool flag = current.mysekaiCustomFixtureHonors.Remove(layout);
								result = false;
							}
							if (num + -1 < 0)
							{
								break;
							}
							num += -1;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return result;
		}

		public static bool HasPenlightFixture(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData)
		{
			bool result;
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixturePenlights.Count < 1))
			{
				result = true;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
				result = true;
				try
				{
					while (enumerator.MoveNext())
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
						int count = current.mysekaiCustomFixturePenlights.Count;
						if (count + -1 < 0)
						{
							continue;
						}
						int num = count + -1;
						while (true)
						{
							global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout layout = current.mysekaiCustomFixturePenlights[num];
							global::Sekai.UserPenlight[] penlights = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.penlights;
							if (penlights == null || !penlights.Any((global::Sekai.UserPenlight x) =>
							{
								global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout userMysekaiCustomFixturePenlightLayout = layout;
								return x.penlightId == userMysekaiCustomFixturePenlightLayout.penlightId;
							}))
							{
								bool flag = current.mysekaiCustomFixturePenlights.Remove(layout);
								result = false;
							}
							if (num + -1 < 0)
							{
								break;
							}
							num += -1;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return result;
		}

		public static bool HasCollectionFixture(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData)
		{
			bool result;
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixtureCollections.Count < 1))
			{
				result = true;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
				result = true;
				try
				{
					while (enumerator.MoveNext())
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
						global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout> mysekaiCustomFixtureCollections = current.mysekaiCustomFixtureCollections;
						int count = mysekaiCustomFixtureCollections.Count;
						if (count + -1 < 0)
						{
							continue;
						}
						int num = count + -1;
						while (true)
						{
							global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout userMysekaiCustomFixtureCollectionLayout = mysekaiCustomFixtureCollections[num];
							int collectionCount = GetCollectionCount(presetData, userMysekaiCustomFixtureCollectionLayout.customProfileResourceId);
							if ((global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserCustomProfileResource(userMysekaiCustomFixtureCollectionLayout.customProfileResourceId, global::Sekai.CustomProfile.ResourceType.collection)?.quantity ?? 0) < collectionCount)
							{
								bool flag = current.mysekaiCustomFixtureCollections.Remove(userMysekaiCustomFixtureCollectionLayout);
								result = false;
							}
							if (num + -1 < 0)
							{
								break;
							}
							mysekaiCustomFixtureCollections = current.mysekaiCustomFixtureCollections;
							num += -1;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return result;
		}

		private static int GetCollectionCount(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, int resourceId)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout>.Enumerator enumerator2 = enumerator.Current.mysekaiCustomFixtureCollections.GetEnumerator();
					global::System.Exception ex2;
					while (true)
					{
						try
						{
							if (enumerator2.MoveNext())
							{
								if (enumerator2.Current == null)
								{
									throw new global::System.NullReferenceException();
								}
								goto IL_00c7;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							break;
						}
						ex2 = null;
						break;
						IL_00c7:
						num = ((enumerator2.Current.customProfileResourceId == resourceId) ? (num + 1) : num);
					}
					enumerator2.Dispose();
					if (ex2 == null)
					{
						continue;
					}
					throw ex2;
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public static bool RemoveExcessCustomFixturesByBase(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData)
		{
			global::System.Collections.Generic.Dictionary<int, int> customToBaseMap = new global::System.Collections.Generic.Dictionary<int, int>();
			global::System.Collections.Generic.Dictionary<int, int> dictionary = new global::System.Collections.Generic.Dictionary<int, int>();
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
			bool flag = true;
			try
			{
				while (enumerator.MoveNext())
				{
					bool flag2 = CountCustomFixturesByBase(enumerator.Current, customToBaseMap, dictionary);
					flag = flag && flag2;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			foreach (global::System.Collections.Generic.KeyValuePair<int, int> item in dictionary)
			{
				int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(item.Key)?.quantity ?? 0;
				if (num >= item.Value)
				{
					continue;
				}
				flag = false;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator3 = presetData.GetEnumerator();
				int num2 = item.Value - num;
				global::System.Exception ex2;
				while (true)
				{
					try
					{
						if (enumerator3.MoveNext())
						{
							num2 = RemoveByBaseFixtureId(toRemove: RemoveByBaseFixtureId(toRemove: RemoveByBaseFixtureId(toRemove: RemoveByBaseFixtureId(toRemove: RemoveByBaseFixtureId(toRemove: RemoveByBaseFixtureId(enumerator3.Current.mysekaiCustomFixturePhotos, (global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout f) => f.mysekaiCustomFixtureId, item.Key, customToBaseMap, num2), list: enumerator3.Current.mysekaiCustomFixtureCollections, getCustomFixtureId: (global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout f) => f.mysekaiCustomFixtureId, targetBaseFixtureId: item.Key, customToBaseMap: customToBaseMap), list: enumerator3.Current.mysekaiCustomFixturePenlights, getCustomFixtureId: (global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout f) => f.mysekaiCustomFixtureId, targetBaseFixtureId: item.Key, customToBaseMap: customToBaseMap), list: enumerator3.Current.mysekaiCustomFixtureHonors, getCustomFixtureId: (global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout f) => f.mysekaiCustomFixtureId, targetBaseFixtureId: item.Key, customToBaseMap: customToBaseMap), list: enumerator3.Current.mysekaiCustomFixtureBondsHonors, getCustomFixtureId: (global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout f) => f.mysekaiCustomFixtureId, targetBaseFixtureId: item.Key, customToBaseMap: customToBaseMap), list: enumerator3.Current.mysekaiCustomFixtureRecordJackets, getCustomFixtureId: (global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout f) => f.mysekaiCustomFixtureId, targetBaseFixtureId: item.Key, customToBaseMap: customToBaseMap);
							goto IL_0500;
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						break;
					}
					goto IL_051c;
					IL_0500:
					if (num2 > 0)
					{
						continue;
					}
					IL_051c:
					ex2 = null;
					break;
				}
				flag = false;
				enumerator3.Dispose();
				if (ex2 != null)
				{
					flag = false;
					throw ex2;
				}
				flag = false;
			}
			return flag;
		}

		private static bool CountCustomFixturesByBase(global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData data, global::System.Collections.Generic.Dictionary<int, int> customToBaseMap, global::System.Collections.Generic.Dictionary<int, int> baseFixtureCounts)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout> mysekaiCustomFixtureCollections = data.mysekaiCustomFixtureCollections;
			_003C_003Ec__DisplayClass20_0 obj = new _003C_003Ec__DisplayClass20_0
			{
				customToBaseMap = customToBaseMap,
				baseFixtureCounts = baseFixtureCounts
			};
			bool flag = _003CCountCustomFixturesByBase_003Eg__Increment_007C20_0(mysekaiCustomFixtureCollections, _003C_003Ec._003C_003E9._003CCountCustomFixturesByBase_003Eb__20_1, ref obj);
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout> mysekaiCustomFixturePenlights = data.mysekaiCustomFixturePenlights;
			bool flag2 = _003CCountCustomFixturesByBase_003Eg__Increment_007C20_0(mysekaiCustomFixturePenlights, _003C_003Ec._003C_003E9._003CCountCustomFixturesByBase_003Eb__20_2, ref obj);
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout> mysekaiCustomFixtureHonors = data.mysekaiCustomFixtureHonors;
			bool flag3 = _003CCountCustomFixturesByBase_003Eg__Increment_007C20_0(mysekaiCustomFixtureHonors, _003C_003Ec._003C_003E9._003CCountCustomFixturesByBase_003Eb__20_3, ref obj);
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout> mysekaiCustomFixtureBondsHonors = data.mysekaiCustomFixtureBondsHonors;
			bool flag4 = _003CCountCustomFixturesByBase_003Eg__Increment_007C20_0(mysekaiCustomFixtureBondsHonors, _003C_003Ec._003C_003E9._003CCountCustomFixturesByBase_003Eb__20_4, ref obj);
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout> mysekaiCustomFixtureRecordJackets = data.mysekaiCustomFixtureRecordJackets;
			bool flag5 = _003CCountCustomFixturesByBase_003Eg__Increment_007C20_0(mysekaiCustomFixtureRecordJackets, _003C_003Ec._003C_003E9._003CCountCustomFixturesByBase_003Eb__20_5, ref obj);
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout> mysekaiCustomFixturePhotos = data.mysekaiCustomFixturePhotos;
			bool flag6 = _003CCountCustomFixturesByBase_003Eg__Increment_007C20_0(mysekaiCustomFixturePhotos, _003C_003Ec._003C_003E9._003CCountCustomFixturesByBase_003Eb__20_6, ref obj);
			return flag && flag2 && flag3 && flag4 && flag5 && flag6;
		}

		private static bool IncrementBaseFixtureCounts<T>(global::System.Collections.Generic.List<T> list, global::System.Func<T, int> getCustomFixtureId, global::System.Collections.Generic.Dictionary<int, int> customToBaseMap, global::System.Collections.Generic.Dictionary<int, int> baseFixtureCounts)
		{
			//IL_007f: Expected VT, but got Obj
			int count = list.Count;
			bool result;
			if (count + -1 < 0)
			{
				result = true;
			}
			else
			{
				int num = count + -1;
				result = true;
				while (true)
				{
					int num2 = getCustomFixtureId(list[num]);
					int key;
					if (customToBaseMap.TryGetValue(num2, out var value))
					{
						key = value;
					}
					else
					{
						global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(num2);
						if (masterCustomFixture == null)
						{
							global::CP.LogUtility.LogError($"カスタム家具のマスタデータが存在しません > CustomFixtureId : {num2}");
							list.RemoveAt(num);
							result = false;
							goto IL_0190;
						}
						key = (customToBaseMap[num2] = masterCustomFixture.mysekaiFixtureId);
					}
					bool flag = baseFixtureCounts.TryGetValue(key, out var value2);
					baseFixtureCounts[key] = value2 + 1;
					IL_0190:
					if (num + -1 < 0)
					{
						break;
					}
					num += -1;
				}
			}
			return result;
		}

		private static int RemoveByBaseFixtureId<T>(global::System.Collections.Generic.List<T> list, global::System.Func<T, int> getCustomFixtureId, int targetBaseFixtureId, global::System.Collections.Generic.Dictionary<int, int> customToBaseMap, int toRemove)
		{
			//IL_00db: Expected VT, but got Obj
			int count = list.Count;
			if (count + -1 < 0)
			{
				return toRemove;
			}
			if (toRemove < 1)
			{
				return toRemove;
			}
			int num = count + -2;
			bool flag = (uint)(count + -2) >> 31 != 0;
			int num2 = toRemove;
			bool flag2 = flag;
			int num3 = num;
			while (true)
			{
				if (customToBaseMap.TryGetValue(getCustomFixtureId(list[num3 + 1]), out var value) && value == targetBaseFixtureId)
				{
					list.RemoveAt(num3 + 1);
					num2 += -1;
				}
				if (flag2)
				{
					return num2;
				}
				if (num2 <= 0)
				{
					break;
				}
				int num4 = num3 + -1;
				flag2 = (uint)(num3 + -1) >> 31 != 0;
				num3 = num4;
			}
			return num2;
		}

		public static bool HasPhotoFixture(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData)
		{
			bool result;
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixturePhotos.Count < 1))
			{
				result = true;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
				result = true;
				try
				{
					while (enumerator.MoveNext())
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
						int count = current.mysekaiCustomFixturePhotos.Count;
						if (count + -1 < 0)
						{
							continue;
						}
						int num = count + -1;
						while (true)
						{
							global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout layout = current.mysekaiCustomFixturePhotos[num];
							global::Sekai.ApiData.UserMysekaiPhoto[] userMysekaiPhotos = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiPhotos;
							if (userMysekaiPhotos == null || !userMysekaiPhotos.Any((global::Sekai.ApiData.UserMysekaiPhoto x) =>
							{
								global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout userMysekaiCustomFixturePhotoLayout = layout;
								return x.seq == userMysekaiCustomFixturePhotoLayout.userMysekaiPhotoSeq;
							}))
							{
								bool flag = current.mysekaiCustomFixturePhotos.Remove(layout);
								result = false;
							}
							if (num + -1 < 0)
							{
								break;
							}
							num += -1;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return result;
		}

		public static bool HasCanvasFixture(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData)
		{
			bool result;
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCanvases.Count < 1))
			{
				result = true;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
				result = true;
				try
				{
					while (enumerator.MoveNext())
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
						global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout> mysekaiCanvases = current.mysekaiCanvases;
						int count = mysekaiCanvases.Count;
						if (count + -1 < 0)
						{
							continue;
						}
						int num = count + -1;
						while (true)
						{
							global::Sekai.ApiData.UserMysekaiCanvasLayout userMysekaiCanvasLayout = mysekaiCanvases[num];
							int userCanvasCount = GetUserCanvasCount(presetData, userMysekaiCanvasLayout);
							if ((global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiCanvas(userMysekaiCanvasLayout.mysekaiFixtureId, userMysekaiCanvasLayout.cardId, userMysekaiCanvasLayout.isSpecialTraining)?.quantity ?? 0) < userCanvasCount)
							{
								bool flag = current.mysekaiCanvases.Remove(userMysekaiCanvasLayout);
								result = false;
							}
							if (num + -1 < 0)
							{
								break;
							}
							mysekaiCanvases = current.mysekaiCanvases;
							num += -1;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return result;
		}

		public static bool HasNormalFixture(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData)
		{
			bool result;
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiFixtures.Count < 1))
			{
				result = true;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
				result = true;
				try
				{
					while (enumerator.MoveNext())
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
						global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout> mysekaiFixtures = current.mysekaiFixtures;
						int count = mysekaiFixtures.Count;
						if (count + -1 < 0)
						{
							continue;
						}
						int num = count + -1;
						while (true)
						{
							global::Sekai.ApiData.UserMysekaiFixtureLayout userMysekaiFixtureLayout = mysekaiFixtures[num];
							if (!MysekaiFixtureUtility.IsBlock(userMysekaiFixtureLayout.mysekaiFixtureId))
							{
								int userNormalFixtureCount = GetUserNormalFixtureCount(presetData, userMysekaiFixtureLayout);
								if ((global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(userMysekaiFixtureLayout.mysekaiFixtureId, userMysekaiFixtureLayout.textureId)?.quantity ?? 0) < userNormalFixtureCount)
								{
									bool flag = current.mysekaiFixtures.Remove(userMysekaiFixtureLayout);
									result = false;
								}
							}
							if (num + -1 < 0)
							{
								break;
							}
							mysekaiFixtures = current.mysekaiFixtures;
							num += -1;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return result;
		}

		public static void ArrangementGrowingPlantFixtureRequest(int currentSiteId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiGrowingPlants.Count < 1))
			{
				return;
			}
			foreach (global::Sekai.ApiData.UserMysekaiGrowingPlantLayout item in presetData.SelectMany((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiGrowingPlants))
			{
				RemoveGrowingPlantFixtureOtherSiteIfNeed(item, GetGrowingPlantFixturePresetModel(presetData, cloneUserData, item, currentSiteId), currentSiteId, cloneUserData);
			}
		}

		private static MysekaiPresetModel GetGrowingPlantFixturePresetModel(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData, global::Sekai.ApiData.UserMysekaiGrowingPlantLayout fixtureLayoutData, int currentSiteId)
		{
			MysekaiPresetModel mysekaiPresetModel = new MysekaiPresetModel();
			mysekaiPresetModel.SetNeedCount(GetUserGrowingPlantFixtureCount(presetData, fixtureLayoutData));
			if (cloneUserData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num];
					if (userMysekaiSiteHousingLayout.mysekaiSiteId == currentSiteId)
					{
						int currentSiteUseCount = mysekaiPresetModel.CurrentSiteUseCount;
						mysekaiPresetModel.SetCurrentSiteUseCount(GetUserGrowingPlantFixtureCount(userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts, fixtureLayoutData) + currentSiteUseCount);
					}
					else
					{
						int otherSiteUseCount = mysekaiPresetModel.OtherSiteUseCount;
						mysekaiPresetModel.SetOtherSiteUseCount(GetUserGrowingPlantFixtureCount(userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts, fixtureLayoutData) + otherSiteUseCount);
					}
					if (num2 + 1 >= cloneUserData.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return mysekaiPresetModel;
			}
			return mysekaiPresetModel;
		}

		private static int GetUserGrowingPlantFixtureCount(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiGrowingPlantLayout fixtureLayoutData)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
			int num = 0;
			try
			{
				int num3 = default;
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout>.Enumerator enumerator2 = enumerator.Current.mysekaiGrowingPlants.GetEnumerator();
					int num2 = num;
					global::System.Exception ex2;
					while (true)
					{
						try
						{
							num3 = num2;
							if (enumerator2.MoveNext())
							{
								num3 = num2;
								if (enumerator2.Current == null)
								{
									throw new global::System.NullReferenceException();
								}
								num3 = num;
								if (fixtureLayoutData == null)
								{
									throw new global::System.NullReferenceException();
								}
								goto IL_00fa;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							break;
						}
						ex2 = null;
						num3 = num2;
						break;
						IL_00fa:
						num2 = ((enumerator2.Current.mysekaiFixtureId == fixtureLayoutData.mysekaiFixtureId) ? (num2 + 1) : num2);
					}
					num = num3;
					enumerator2.Dispose();
					if (ex2 == null)
					{
						num = num3;
						continue;
					}
					num = num3;
					throw ex2;
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static void RemoveGrowingPlantFixtureOtherSiteIfNeed(global::Sekai.ApiData.UserMysekaiGrowingPlantLayout target, MysekaiPresetModel model, int currentSiteId, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(target.mysekaiFixtureId)?.quantity ?? 0;
			int otherSiteUseCount = model.OtherSiteUseCount;
			if (otherSiteUseCount < 1 || num - otherSiteUseCount >= model.NeedCount || cloneUserData.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			global::System.Func<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout, bool> func2 = default;
			while (true)
			{
				global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num2];
				if (userMysekaiSiteHousingLayout.mysekaiSiteId != currentSiteId)
				{
					foreach (global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData mysekaiSiteHousingLayout in userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts)
					{
						global::System.Func<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout, bool> func = func2;
						global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGrowingPlantLayout> mysekaiGrowingPlants = mysekaiSiteHousingLayout.mysekaiGrowingPlants;
						if (func == null)
						{
							func = (func2 = (global::Sekai.ApiData.UserMysekaiGrowingPlantLayout x) =>
							{
								global::Sekai.ApiData.UserMysekaiGrowingPlantLayout userMysekaiGrowingPlantLayout2 = target;
								return x.mysekaiFixtureId == userMysekaiGrowingPlantLayout2.mysekaiFixtureId;
							});
						}
						global::Sekai.ApiData.UserMysekaiGrowingPlantLayout userMysekaiGrowingPlantLayout = mysekaiGrowingPlants.FirstOrDefault(func);
						if (userMysekaiGrowingPlantLayout == null)
						{
							continue;
						}
						bool flag = mysekaiSiteHousingLayout.mysekaiGrowingPlants.Remove(userMysekaiGrowingPlantLayout);
						AddSettedFixtureToRequestList(userMysekaiSiteHousingLayout);
						return;
					}
				}
				if (num3 + 1 >= cloneUserData.Length)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		public static void ArrangementRecordJacketFixtureRequest(int currentSiteId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixtureRecordJackets.Count < 1))
			{
				return;
			}
			foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout item in presetData.SelectMany((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixtureRecordJackets).ToList())
			{
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(item.mysekaiCustomFixtureId);
				if (masterCustomFixture != null)
				{
					if (!RemoveRecordJacketFixtureOtherSiteIfNeeded(item, presetData, currentSiteId, cloneUserData))
					{
						RemoveCollectionBaseFixtureOtherSiteIfNeeded(masterCustomFixture, currentSiteId, presetData, cloneUserData);
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"カスタム家具存在しません > CustomFixtureId : {item.mysekaiCustomFixtureId}");
				}
			}
		}

		private static bool RemoveRecordJacketFixtureOtherSiteIfNeeded(global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout target, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, int currentSiteId, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(target.mysekaiCustomFixtureId);
			if (masterCustomFixture != null)
			{
				MysekaiPresetModel customFixtureCounts = GetCustomFixtureCounts(presetData, cloneUserData, masterCustomFixture.mysekaiFixtureId, currentSiteId);
				if ((global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(masterCustomFixture.mysekaiFixtureId)?.quantity ?? 0) - customFixtureCounts.OtherSiteUseCount < customFixtureCounts.NeedCount)
				{
					if (cloneUserData.Length < 1)
					{
						return false;
					}
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num];
						if (userMysekaiSiteHousingLayout.mysekaiSiteId != currentSiteId && RemoveRecordJacketFixtureIfExists(userMysekaiSiteHousingLayout, target))
						{
							return true;
						}
						if (num2 + 1 >= cloneUserData.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					return false;
				}
				return false;
			}
			global::CP.LogUtility.LogError($"カスタム家具存在しません > CustomFixtureId : {target.mysekaiCustomFixtureId}");
			return false;
		}

		private static bool RemoveRecordJacketFixtureIfExists(global::Sekai.ApiData.UserMysekaiSiteHousingLayout siteHousingLayout, global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout target)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = siteHousingLayout.mysekaiSiteHousingLayouts.GetEnumerator())
			{
				global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout, bool> func2 = default;
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 6;
						break;
					}
					global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
					global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout, bool> func = func2;
					global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout> mysekaiCustomFixtureRecordJackets = current.mysekaiCustomFixtureRecordJackets;
					if (func == null)
					{
						func = (func2 = (global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout x) =>
						{
							global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout userMysekaiCustomFixtureRecordJacketLayout2 = target;
							if (x.mysekaiCustomFixtureId == userMysekaiCustomFixtureRecordJacketLayout2.mysekaiCustomFixtureId)
							{
								if (x.mysekaiMusicRecordId != userMysekaiCustomFixtureRecordJacketLayout2.mysekaiMusicRecordId)
								{
									return false;
								}
								bool hasValue = ((int?)x.musicAssetVariantId).HasValue;
								int valueOrDefault = ((int?)x.musicAssetVariantId).GetValueOrDefault();
								bool hasValue2 = ((int?)userMysekaiCustomFixtureRecordJacketLayout2.musicAssetVariantId).HasValue;
								return valueOrDefault == ((int?)userMysekaiCustomFixtureRecordJacketLayout2.musicAssetVariantId).GetValueOrDefault() && !hasValue != hasValue2;
							}
							return false;
						});
					}
					global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout userMysekaiCustomFixtureRecordJacketLayout = mysekaiCustomFixtureRecordJackets.FirstOrDefault(func);
					if (userMysekaiCustomFixtureRecordJacketLayout == null)
					{
						continue;
					}
					bool flag2 = current.mysekaiCustomFixtureRecordJackets.Remove(userMysekaiCustomFixtureRecordJacketLayout);
					AddSettedFixtureToRequestList(siteHousingLayout);
					num = 5;
					break;
				}
			}
			return flag && num == 5;
		}

		public static void ArrangementBondHonorFixtureRequest(int currentSiteId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixtureBondsHonors.Count < 1))
			{
				return;
			}
			foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout item in presetData.SelectMany((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixtureBondsHonors).ToList())
			{
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(item.mysekaiCustomFixtureId);
				if (masterCustomFixture != null)
				{
					if (!RemoveBondHonorFixtureOtherSiteIfNeeded(item, presetData, currentSiteId, cloneUserData))
					{
						RemoveCollectionBaseFixtureOtherSiteIfNeeded(masterCustomFixture, currentSiteId, presetData, cloneUserData);
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"カスタム家具存在しません > CustomFixtureId : {item.mysekaiCustomFixtureId}");
				}
			}
		}

		private static bool RemoveBondHonorFixtureOtherSiteIfNeeded(global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout target, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, int currentSiteId, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(target.mysekaiCustomFixtureId);
			if (masterCustomFixture != null)
			{
				MysekaiPresetModel customFixtureCounts = GetCustomFixtureCounts(presetData, cloneUserData, masterCustomFixture.mysekaiFixtureId, currentSiteId);
				if ((global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(masterCustomFixture.mysekaiFixtureId)?.quantity ?? 0) - customFixtureCounts.OtherSiteUseCount < customFixtureCounts.NeedCount)
				{
					if (cloneUserData.Length < 1)
					{
						return false;
					}
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num];
						if (userMysekaiSiteHousingLayout.mysekaiSiteId != currentSiteId && RemoveBondHonorFixtureIfExists(userMysekaiSiteHousingLayout, target))
						{
							return true;
						}
						if (num2 + 1 >= cloneUserData.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					return false;
				}
				return false;
			}
			global::CP.LogUtility.LogError($"カスタム家具存在しません > CustomFixtureId : {target.mysekaiCustomFixtureId}");
			return false;
		}

		private static bool RemoveBondHonorFixtureIfExists(global::Sekai.ApiData.UserMysekaiSiteHousingLayout siteHousingLayout, global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout target)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = siteHousingLayout.mysekaiSiteHousingLayouts.GetEnumerator())
			{
				global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout, bool> func2 = default;
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 6;
						break;
					}
					global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
					global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout, bool> func = func2;
					global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout> mysekaiCustomFixtureBondsHonors = current.mysekaiCustomFixtureBondsHonors;
					if (func == null)
					{
						func = (func2 = (global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout x) =>
						{
							global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout userMysekaiCustomFixtureBondsHonorLayout2 = target;
							if (x.mysekaiCustomFixtureId == userMysekaiCustomFixtureBondsHonorLayout2.mysekaiCustomFixtureId)
							{
								if (x.bondsHonorId != userMysekaiCustomFixtureBondsHonorLayout2.bondsHonorId)
								{
									return false;
								}
								if (x.bondsHonorWordId != userMysekaiCustomFixtureBondsHonorLayout2.bondsHonorWordId)
								{
									return false;
								}
								if (x.isInverse != userMysekaiCustomFixtureBondsHonorLayout2.isInverse)
								{
									return false;
								}
								return x.isUnitVirtualSinger == userMysekaiCustomFixtureBondsHonorLayout2.isUnitVirtualSinger;
							}
							return false;
						});
					}
					global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout userMysekaiCustomFixtureBondsHonorLayout = mysekaiCustomFixtureBondsHonors.FirstOrDefault(func);
					if (userMysekaiCustomFixtureBondsHonorLayout == null)
					{
						continue;
					}
					bool flag2 = current.mysekaiCustomFixtureBondsHonors.Remove(userMysekaiCustomFixtureBondsHonorLayout);
					AddSettedFixtureToRequestList(siteHousingLayout);
					num = 5;
					break;
				}
			}
			return flag && num == 5;
		}

		public static void ArrangementHonorFixtureRequest(int currentSiteId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixtureHonors.Count < 1))
			{
				return;
			}
			foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout item in presetData.SelectMany((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixtureHonors).ToList())
			{
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(item.mysekaiCustomFixtureId);
				if (masterCustomFixture != null)
				{
					if (!RemoveHonorFixtureOtherSiteIfNeeded(item, presetData, currentSiteId, cloneUserData))
					{
						RemoveCollectionBaseFixtureOtherSiteIfNeeded(masterCustomFixture, currentSiteId, presetData, cloneUserData);
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"カスタム家具存在しません > CustomFixtureId : {item.mysekaiCustomFixtureId}");
				}
			}
		}

		private static bool RemoveHonorFixtureOtherSiteIfNeeded(global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout target, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, int currentSiteId, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(target.mysekaiCustomFixtureId);
			if (masterCustomFixture != null)
			{
				MysekaiPresetModel customFixtureCounts = GetCustomFixtureCounts(presetData, cloneUserData, masterCustomFixture.mysekaiFixtureId, currentSiteId);
				if ((global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(masterCustomFixture.mysekaiFixtureId)?.quantity ?? 0) - customFixtureCounts.OtherSiteUseCount < customFixtureCounts.NeedCount)
				{
					if (cloneUserData.Length < 1)
					{
						return false;
					}
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num];
						if (userMysekaiSiteHousingLayout.mysekaiSiteId != currentSiteId && RemoveHonorFixtureIfExists(userMysekaiSiteHousingLayout, target))
						{
							return true;
						}
						if (num2 + 1 >= cloneUserData.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					return false;
				}
				return false;
			}
			global::CP.LogUtility.LogError($"カスタム家具存在しません > CustomFixtureId : {target.mysekaiCustomFixtureId}");
			return false;
		}

		private static bool RemoveHonorFixtureIfExists(global::Sekai.ApiData.UserMysekaiSiteHousingLayout siteHousingLayout, global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout target)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = siteHousingLayout.mysekaiSiteHousingLayouts.GetEnumerator())
			{
				global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout, bool> func2 = default;
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 6;
						break;
					}
					global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
					global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout, bool> func = func2;
					global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout> mysekaiCustomFixtureHonors = current.mysekaiCustomFixtureHonors;
					if (func == null)
					{
						func = (func2 = (global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout x) =>
						{
							global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout userMysekaiCustomFixtureHonorLayout2 = target;
							return x.mysekaiCustomFixtureId == userMysekaiCustomFixtureHonorLayout2.mysekaiCustomFixtureId && x.honorId == userMysekaiCustomFixtureHonorLayout2.honorId;
						});
					}
					global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout userMysekaiCustomFixtureHonorLayout = mysekaiCustomFixtureHonors.FirstOrDefault(func);
					if (userMysekaiCustomFixtureHonorLayout == null)
					{
						continue;
					}
					bool flag2 = current.mysekaiCustomFixtureHonors.Remove(userMysekaiCustomFixtureHonorLayout);
					AddSettedFixtureToRequestList(siteHousingLayout);
					num = 5;
					break;
				}
			}
			return flag && num == 5;
		}

		public static void ArrangementPenlightFixtureRequest(int currentSiteId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixturePenlights.Count < 1))
			{
				return;
			}
			foreach (global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout item in presetData.SelectMany((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixturePenlights).ToList())
			{
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(item.mysekaiCustomFixtureId);
				if (masterCustomFixture != null)
				{
					if (!RemovePenlightOtherSiteIfNeeded(item, presetData, currentSiteId, cloneUserData))
					{
						RemoveCollectionBaseFixtureOtherSiteIfNeeded(masterCustomFixture, currentSiteId, presetData, cloneUserData);
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"カスタム家具存在しません > CustomFixtureId : {item.mysekaiCustomFixtureId}");
				}
			}
		}

		public static void ArrangementCollectionFixtureRequest(int currentSiteId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixtureCollections.Count < 1))
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout> list = presetData.SelectMany((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixtureCollections).ToList();
			foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout item in list)
			{
				RemoveCollectionOtherSiteIfNeeded(item, GetCollectionCounts(list, cloneUserData, item, currentSiteId), currentSiteId, cloneUserData);
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(item.mysekaiCustomFixtureId);
				if (masterCustomFixture != null)
				{
					RemoveCollectionBaseFixtureOtherSiteIfNeeded(masterCustomFixture, currentSiteId, presetData, cloneUserData);
				}
				else
				{
					global::CP.LogUtility.LogError($"カスタム家具存在しません > CustomFixtureId : {item.mysekaiCustomFixtureId}");
				}
			}
		}

		private static void RemoveCollectionBaseFixtureOtherSiteIfNeeded(global::Sekai.ApiData.MasterMysekaiCustomFixture master, int currentSiteId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			MysekaiPresetModel customFixtureCounts = GetCustomFixtureCounts(presetData, cloneUserData, master.mysekaiFixtureId, currentSiteId);
			if ((global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(master.mysekaiFixtureId)?.quantity ?? 0) - customFixtureCounts.OtherSiteUseCount >= customFixtureCounts.NeedCount || cloneUserData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout, bool> func2 = default;
			global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout, bool> func4 = default;
			global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout, bool> func6 = default;
			global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout, bool> func8 = default;
			global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout, bool> func10 = default;
			while (true)
			{
				global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num];
				if (userMysekaiSiteHousingLayout.mysekaiSiteId != currentSiteId)
				{
					foreach (global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData mysekaiSiteHousingLayout in userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts)
					{
						global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout, bool> func = func2;
						global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout> mysekaiCustomFixtureCollections = mysekaiSiteHousingLayout.mysekaiCustomFixtureCollections;
						if (func == null)
						{
							func = (func2 = (global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout x) =>
							{
								global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(x.mysekaiCustomFixtureId);
								int num4;
								bool flag6;
								if (masterCustomFixture != null)
								{
									int mysekaiFixtureId = masterCustomFixture.mysekaiFixtureId;
									int? num3 = null;
									num3 = mysekaiFixtureId;
									bool hasValue = num3.HasValue;
									num4 = num3.GetValueOrDefault();
									flag6 = hasValue;
								}
								else
								{
									flag6 = false;
									num4 = 0;
								}
								int mysekaiFixtureId2 = master.mysekaiFixtureId;
								return flag6 && mysekaiFixtureId2 == num4;
							});
						}
						global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout userMysekaiCustomFixtureCollectionLayout = mysekaiCustomFixtureCollections.FirstOrDefault(func);
						if (userMysekaiCustomFixtureCollectionLayout == null)
						{
							global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout, bool> func3 = func4;
							global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout> mysekaiCustomFixturePenlights = mysekaiSiteHousingLayout.mysekaiCustomFixturePenlights;
							if (func3 == null)
							{
								func3 = (func4 = (global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout x) =>
								{
									global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(x.mysekaiCustomFixtureId);
									int num4;
									bool flag6;
									if (masterCustomFixture != null)
									{
										int mysekaiFixtureId = masterCustomFixture.mysekaiFixtureId;
										int? num3 = null;
										num3 = mysekaiFixtureId;
										bool hasValue = num3.HasValue;
										num4 = num3.GetValueOrDefault();
										flag6 = hasValue;
									}
									else
									{
										flag6 = false;
										num4 = 0;
									}
									int mysekaiFixtureId2 = master.mysekaiFixtureId;
									return flag6 && mysekaiFixtureId2 == num4;
								});
							}
							global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout userMysekaiCustomFixturePenlightLayout = mysekaiCustomFixturePenlights.FirstOrDefault(func3);
							if (userMysekaiCustomFixturePenlightLayout == null)
							{
								global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout, bool> func5 = func6;
								global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout> mysekaiCustomFixtureHonors = mysekaiSiteHousingLayout.mysekaiCustomFixtureHonors;
								if (func5 == null)
								{
									func5 = (func6 = (global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout x) =>
									{
										global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(x.mysekaiCustomFixtureId);
										int num4;
										bool flag6;
										if (masterCustomFixture != null)
										{
											int mysekaiFixtureId = masterCustomFixture.mysekaiFixtureId;
											int? num3 = null;
											num3 = mysekaiFixtureId;
											bool hasValue = num3.HasValue;
											num4 = num3.GetValueOrDefault();
											flag6 = hasValue;
										}
										else
										{
											flag6 = false;
											num4 = 0;
										}
										int mysekaiFixtureId2 = master.mysekaiFixtureId;
										return flag6 && mysekaiFixtureId2 == num4;
									});
								}
								global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout userMysekaiCustomFixtureHonorLayout = mysekaiCustomFixtureHonors.FirstOrDefault(func5);
								if (userMysekaiCustomFixtureHonorLayout == null)
								{
									global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout, bool> func7 = func8;
									global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout> mysekaiCustomFixtureBondsHonors = mysekaiSiteHousingLayout.mysekaiCustomFixtureBondsHonors;
									if (func7 == null)
									{
										func7 = (func8 = (global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout x) =>
										{
											global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(x.mysekaiCustomFixtureId);
											int num4;
											bool flag6;
											if (masterCustomFixture != null)
											{
												int mysekaiFixtureId = masterCustomFixture.mysekaiFixtureId;
												int? num3 = null;
												num3 = mysekaiFixtureId;
												bool hasValue = num3.HasValue;
												num4 = num3.GetValueOrDefault();
												flag6 = hasValue;
											}
											else
											{
												flag6 = false;
												num4 = 0;
											}
											int mysekaiFixtureId2 = master.mysekaiFixtureId;
											return flag6 && mysekaiFixtureId2 == num4;
										});
									}
									global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout userMysekaiCustomFixtureBondsHonorLayout = mysekaiCustomFixtureBondsHonors.FirstOrDefault(func7);
									if (userMysekaiCustomFixtureBondsHonorLayout == null)
									{
										global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout, bool> func9 = func10;
										global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout> mysekaiCustomFixtureRecordJackets = mysekaiSiteHousingLayout.mysekaiCustomFixtureRecordJackets;
										if (func9 == null)
										{
											func9 = (func10 = (global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout x) =>
											{
												global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(x.mysekaiCustomFixtureId);
												int num4;
												bool flag6;
												if (masterCustomFixture != null)
												{
													int mysekaiFixtureId = masterCustomFixture.mysekaiFixtureId;
													int? num3 = null;
													num3 = mysekaiFixtureId;
													bool hasValue = num3.HasValue;
													num4 = num3.GetValueOrDefault();
													flag6 = hasValue;
												}
												else
												{
													flag6 = false;
													num4 = 0;
												}
												int mysekaiFixtureId2 = master.mysekaiFixtureId;
												return flag6 && mysekaiFixtureId2 == num4;
											});
										}
										global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout userMysekaiCustomFixtureRecordJacketLayout = mysekaiCustomFixtureRecordJackets.FirstOrDefault(func9);
										if (userMysekaiCustomFixtureRecordJacketLayout == null)
										{
											continue;
										}
										bool flag = mysekaiSiteHousingLayout.mysekaiCustomFixtureRecordJackets.Remove(userMysekaiCustomFixtureRecordJacketLayout);
										AddSettedFixtureToRequestList(userMysekaiSiteHousingLayout);
										return;
									}
									bool flag2 = mysekaiSiteHousingLayout.mysekaiCustomFixtureBondsHonors.Remove(userMysekaiCustomFixtureBondsHonorLayout);
									AddSettedFixtureToRequestList(userMysekaiSiteHousingLayout);
									return;
								}
								bool flag3 = mysekaiSiteHousingLayout.mysekaiCustomFixtureHonors.Remove(userMysekaiCustomFixtureHonorLayout);
								AddSettedFixtureToRequestList(userMysekaiSiteHousingLayout);
								return;
							}
							bool flag4 = mysekaiSiteHousingLayout.mysekaiCustomFixturePenlights.Remove(userMysekaiCustomFixturePenlightLayout);
							AddSettedFixtureToRequestList(userMysekaiSiteHousingLayout);
							return;
						}
						bool flag5 = mysekaiSiteHousingLayout.mysekaiCustomFixtureCollections.Remove(userMysekaiCustomFixtureCollectionLayout);
						AddSettedFixtureToRequestList(userMysekaiSiteHousingLayout);
						return;
					}
				}
				if (num2 + 1 >= cloneUserData.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private static bool RemovePenlightOtherSiteIfNeeded(global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout target, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, int currentSiteId, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(target.mysekaiCustomFixtureId);
			if (masterCustomFixture != null)
			{
				MysekaiPresetModel customFixtureCounts = GetCustomFixtureCounts(presetData, cloneUserData, masterCustomFixture.mysekaiFixtureId, currentSiteId);
				if ((global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(masterCustomFixture.mysekaiFixtureId)?.quantity ?? 0) - customFixtureCounts.OtherSiteUseCount < customFixtureCounts.NeedCount)
				{
					if (cloneUserData.Length < 1)
					{
						return false;
					}
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num];
						if (userMysekaiSiteHousingLayout.mysekaiSiteId != currentSiteId && RemoveFixtureIfExists(userMysekaiSiteHousingLayout, target))
						{
							return true;
						}
						if (num2 + 1 >= cloneUserData.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					return false;
				}
				return false;
			}
			global::CP.LogUtility.LogError($"カスタム家具存在しません > CustomFixtureId : {target.mysekaiCustomFixtureId}");
			return false;
		}

		private static bool RemoveFixtureIfExists(global::Sekai.ApiData.UserMysekaiSiteHousingLayout siteHousingLayout, global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout target)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = siteHousingLayout.mysekaiSiteHousingLayouts.GetEnumerator())
			{
				global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout, bool> func2 = default;
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 6;
						break;
					}
					global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
					global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout, bool> func = func2;
					global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout> mysekaiCustomFixturePenlights = current.mysekaiCustomFixturePenlights;
					if (func == null)
					{
						func = (func2 = (global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout x) =>
						{
							global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout userMysekaiCustomFixturePenlightLayout2 = target;
							return x.mysekaiCustomFixtureId == userMysekaiCustomFixturePenlightLayout2.mysekaiCustomFixtureId && x.penlightId == userMysekaiCustomFixturePenlightLayout2.penlightId;
						});
					}
					global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout userMysekaiCustomFixturePenlightLayout = mysekaiCustomFixturePenlights.FirstOrDefault(func);
					if (userMysekaiCustomFixturePenlightLayout == null)
					{
						continue;
					}
					bool flag2 = current.mysekaiCustomFixturePenlights.Remove(userMysekaiCustomFixturePenlightLayout);
					AddSettedFixtureToRequestList(siteHousingLayout);
					num = 5;
					break;
				}
			}
			return flag && num == 5;
		}

		private static void RemoveCollectionOtherSiteIfNeeded(global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout target, MysekaiPresetModel collectionModel, int currentSiteId, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			if ((global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserCustomProfileResource(target.customProfileResourceId, global::Sekai.CustomProfile.ResourceType.collection)?.quantity ?? 0) - collectionModel.OtherSiteUseCount >= collectionModel.NeedCount)
			{
				return;
			}
			int num = cloneUserData.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num2];
					if (userMysekaiSiteHousingLayout.mysekaiSiteId != currentSiteId && RemoveFixtureIfExists(userMysekaiSiteHousingLayout, target))
					{
						return;
					}
					num = cloneUserData.Length;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			if (num < 1)
			{
				return;
			}
			long num4 = 0L;
			int num5 = 0;
			while (true)
			{
				global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout2 = cloneUserData[(nint)num4];
				if (userMysekaiSiteHousingLayout2.mysekaiSiteId != currentSiteId)
				{
					if (RemoveFixtureIfExists(userMysekaiSiteHousingLayout2, target, checkOnlyResourceId: true))
					{
						break;
					}
					num = cloneUserData.Length;
				}
				if (num5 + 1 >= num)
				{
					break;
				}
				num4++;
				num5++;
			}
		}

		private static bool RemoveFixtureIfExists(global::Sekai.ApiData.UserMysekaiSiteHousingLayout siteHousingLayout, global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout target, bool checkOnlyResourceId = false)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = siteHousingLayout.mysekaiSiteHousingLayouts.GetEnumerator())
			{
				global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout, bool> func2 = default;
				global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout, bool> func4 = default;
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 9;
						break;
					}
					global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
					global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout userMysekaiCustomFixtureCollectionLayout;
					if (checkOnlyResourceId)
					{
						global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout, bool> func = func2;
						global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout> mysekaiCustomFixtureCollections = current.mysekaiCustomFixtureCollections;
						if (func == null)
						{
							func = (func2 = (global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout x) =>
							{
								global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout userMysekaiCustomFixtureCollectionLayout2 = target;
								return x.customProfileResourceId == userMysekaiCustomFixtureCollectionLayout2.customProfileResourceId;
							});
						}
						userMysekaiCustomFixtureCollectionLayout = mysekaiCustomFixtureCollections.FirstOrDefault(func);
					}
					else
					{
						global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout, bool> func3 = func4;
						global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout> mysekaiCustomFixtureCollections2 = current.mysekaiCustomFixtureCollections;
						if (func3 == null)
						{
							func3 = (func4 = (global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout x) =>
							{
								global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout userMysekaiCustomFixtureCollectionLayout2 = target;
								return x.mysekaiCustomFixtureId == userMysekaiCustomFixtureCollectionLayout2.mysekaiCustomFixtureId && x.customProfileResourceId == userMysekaiCustomFixtureCollectionLayout2.customProfileResourceId;
							});
						}
						userMysekaiCustomFixtureCollectionLayout = mysekaiCustomFixtureCollections2.FirstOrDefault(func3);
					}
					if (userMysekaiCustomFixtureCollectionLayout == null)
					{
						continue;
					}
					bool flag2 = current.mysekaiCustomFixtureCollections.Remove(userMysekaiCustomFixtureCollectionLayout);
					AddSettedFixtureToRequestList(siteHousingLayout);
					num = 8;
					break;
				}
			}
			return flag && num == 8;
		}

		public static void ArrangementPhotoFixtureRequest(int currentSiteId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixturePhotos.Count < 1))
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout> list = presetData.SelectMany((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCustomFixturePhotos).ToList();
			foreach (global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout item in list)
			{
				RemovePhotoFixtureOtherSiteIfNeed(item, GetPhotoFixtureCounts(list, cloneUserData, item, currentSiteId), currentSiteId, cloneUserData);
			}
		}

		private static void RemovePhotoFixtureOtherSiteIfNeed(global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout target, MysekaiPresetModel model, int currentSiteId, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(target.mysekaiCustomFixtureId);
			if (masterCustomFixture != null)
			{
				if (cloneUserData.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout, bool> func2 = default;
					while (true)
					{
						global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num];
						if (userMysekaiSiteHousingLayout.mysekaiSiteId != currentSiteId)
						{
							foreach (global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData mysekaiSiteHousingLayout in userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts)
							{
								global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout, bool> func = func2;
								global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout> mysekaiCustomFixturePhotos = mysekaiSiteHousingLayout.mysekaiCustomFixturePhotos;
								if (func == null)
								{
									func = (func2 = (global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout x) =>
									{
										global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout userMysekaiCustomFixturePhotoLayout3 = target;
										return x.userMysekaiPhotoSeq == userMysekaiCustomFixturePhotoLayout3.userMysekaiPhotoSeq;
									});
								}
								global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout userMysekaiCustomFixturePhotoLayout = mysekaiCustomFixturePhotos.FirstOrDefault(func);
								if (userMysekaiCustomFixturePhotoLayout != null)
								{
									bool flag = mysekaiSiteHousingLayout.mysekaiCustomFixturePhotos.Remove(userMysekaiCustomFixturePhotoLayout);
									AddSettedFixtureToRequestList(userMysekaiSiteHousingLayout);
									model.SetOtherSiteUseCount(model.OtherSiteUseCount + -1);
								}
							}
						}
						if (num2 + 1 >= cloneUserData.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				if ((global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(masterCustomFixture.mysekaiFixtureId)?.quantity ?? 0) - model.OtherSiteUseCount >= model.NeedCount || cloneUserData.Length < 1)
				{
					return;
				}
				long num3 = 0L;
				int num4 = 0;
				global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout, bool> func4 = default;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout2 = cloneUserData[(nint)num3];
					if (userMysekaiSiteHousingLayout2.mysekaiSiteId != currentSiteId)
					{
						foreach (global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData mysekaiSiteHousingLayout2 in userMysekaiSiteHousingLayout2.mysekaiSiteHousingLayouts)
						{
							global::System.Func<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout, bool> func3 = func4;
							global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout> mysekaiCustomFixturePhotos2 = mysekaiSiteHousingLayout2.mysekaiCustomFixturePhotos;
							if (func3 == null)
							{
								func3 = (func4 = (global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout x) =>
								{
									global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout userMysekaiCustomFixturePhotoLayout3 = target;
									return x.mysekaiCustomFixtureId == userMysekaiCustomFixturePhotoLayout3.mysekaiCustomFixtureId;
								});
							}
							global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout userMysekaiCustomFixturePhotoLayout2 = mysekaiCustomFixturePhotos2.FirstOrDefault(func3);
							if (userMysekaiCustomFixturePhotoLayout2 == null)
							{
								continue;
							}
							bool flag2 = mysekaiSiteHousingLayout2.mysekaiCustomFixturePhotos.Remove(userMysekaiCustomFixturePhotoLayout2);
							AddSettedFixtureToRequestList(userMysekaiSiteHousingLayout2);
							return;
						}
					}
					if (num4 + 1 >= cloneUserData.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"カスタム家具存在しません > CustomFixtureId : {target.mysekaiCustomFixtureId}");
			}
		}

		public static void ArrangementNormalFixtureRequest(int currentSiteId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiFixtures.Count < 1))
			{
				return;
			}
			foreach (global::Sekai.ApiData.UserMysekaiFixtureLayout item in presetData.SelectMany((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiFixtures))
			{
				if (!MysekaiFixtureUtility.IsListUncountedFixtures(item.mysekaiFixtureId))
				{
					RemoveNormalFixtureOtherSiteIfNeed(item, GetNormalFixturePresetModel(presetData, cloneUserData, item, currentSiteId), currentSiteId, cloneUserData);
				}
			}
		}

		private static void RemoveNormalFixtureOtherSiteIfNeed(global::Sekai.ApiData.UserMysekaiFixtureLayout target, MysekaiPresetModel model, int currentSiteId, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			global::Sekai.ApiData.UserMysekaiFixtureLayout userMysekaiFixtureLayout = target;
			int num = instance.GetUserMysekaiFixture(userMysekaiFixtureLayout.mysekaiFixtureId, userMysekaiFixtureLayout.textureId)?.quantity ?? 0;
			int otherSiteUseCount = model.OtherSiteUseCount;
			if (otherSiteUseCount < 1 || num - otherSiteUseCount >= model.NeedCount || cloneUserData.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			global::System.Func<global::Sekai.ApiData.UserMysekaiFixtureLayout, bool> func2 = default;
			while (true)
			{
				global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num2];
				if (userMysekaiSiteHousingLayout.mysekaiSiteId != currentSiteId)
				{
					foreach (global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData mysekaiSiteHousingLayout in userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts)
					{
						global::System.Func<global::Sekai.ApiData.UserMysekaiFixtureLayout, bool> func = func2;
						global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout> mysekaiFixtures = mysekaiSiteHousingLayout.mysekaiFixtures;
						if (func == null)
						{
							func = (func2 = (global::Sekai.ApiData.UserMysekaiFixtureLayout x) =>
							{
								global::Sekai.ApiData.UserMysekaiFixtureLayout userMysekaiFixtureLayout3 = target;
								return x.mysekaiFixtureId == userMysekaiFixtureLayout3.mysekaiFixtureId && x.textureId == userMysekaiFixtureLayout3.textureId;
							});
						}
						global::Sekai.ApiData.UserMysekaiFixtureLayout userMysekaiFixtureLayout2 = mysekaiFixtures.FirstOrDefault(func);
						if (userMysekaiFixtureLayout2 == null)
						{
							continue;
						}
						bool flag = mysekaiSiteHousingLayout.mysekaiFixtures.Remove(userMysekaiFixtureLayout2);
						AddSettedFixtureToRequestList(userMysekaiSiteHousingLayout);
						FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(new MysekaiUniqueID(userMysekaiFixtureLayout2.mysekaiUniqueId));
						if (fixture != null)
						{
							RemoveStackedFixture(fixture, mysekaiSiteHousingLayout);
						}
						return;
					}
				}
				if (num3 + 1 >= cloneUserData.Length)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		private static void RemoveStackedFixture(FixtureController removeTarget, global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layerData)
		{
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> stackFixtureUidList = removeTarget.GetStackFixtureUidList();
			if (stackFixtureUidList.IsNullOrEmpty())
			{
				return;
			}
			foreach (MysekaiUniqueID item in stackFixtureUidList)
			{
				FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(item);
				if (fixture == null)
				{
					continue;
				}
				RemoveStackedFixture(fixture, layerData);
				string value = fixture.UId.ToString();
				if (MysekaiFixtureUtility.IsCustomFixture(fixture.FixtureId))
				{
					RemoveStackedCustomFixture(fixture, layerData);
					continue;
				}
				if (MysekaiFixtureUtility.IsCanvasFixture(fixture.FixtureId))
				{
					foreach (global::Sekai.ApiData.UserMysekaiCanvasLayout mysekaiCanvase in layerData.mysekaiCanvases)
					{
						if (!mysekaiCanvase.mysekaiUniqueId.Contains(value))
						{
							continue;
						}
						bool flag = layerData.mysekaiCanvases.Remove(mysekaiCanvase);
						break;
					}
					continue;
				}
				foreach (global::Sekai.ApiData.UserMysekaiFixtureLayout mysekaiFixture in layerData.mysekaiFixtures)
				{
					if (!mysekaiFixture.mysekaiUniqueId.Contains(value))
					{
						continue;
					}
					bool flag2 = layerData.mysekaiFixtures.Remove(mysekaiFixture);
					break;
				}
			}
		}

		private static void RemoveStackedCustomFixture(FixtureController target, global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layerData)
		{
			int customFixtureId = target.CustomData.CustomFixtureId;
			string value = target.UId.ToString();
			if (MysekaiFixtureUtility.IsCustomFixtureCollection(customFixtureId))
			{
				foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout mysekaiCustomFixtureCollection in layerData.mysekaiCustomFixtureCollections)
				{
					if (mysekaiCustomFixtureCollection.mysekaiUniqueId.Contains(value))
					{
						bool flag = layerData.mysekaiCustomFixtureCollections.Remove(mysekaiCustomFixtureCollection);
						break;
					}
				}
				return;
			}
			if (MysekaiFixtureUtility.IsCustomFixturePenlight(customFixtureId))
			{
				foreach (global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout mysekaiCustomFixturePenlight in layerData.mysekaiCustomFixturePenlights)
				{
					if (mysekaiCustomFixturePenlight.mysekaiUniqueId.Contains(value))
					{
						bool flag2 = layerData.mysekaiCustomFixturePenlights.Remove(mysekaiCustomFixturePenlight);
						break;
					}
				}
				return;
			}
			if (MysekaiFixtureUtility.IsCustomFixtureHonor(customFixtureId))
			{
				foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout mysekaiCustomFixtureHonor in layerData.mysekaiCustomFixtureHonors)
				{
					if (mysekaiCustomFixtureHonor.mysekaiUniqueId.Contains(value))
					{
						bool flag3 = layerData.mysekaiCustomFixtureHonors.Remove(mysekaiCustomFixtureHonor);
						break;
					}
				}
				return;
			}
			if (MysekaiFixtureUtility.IsCustomFixtureBondsHonor(customFixtureId))
			{
				foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout mysekaiCustomFixtureBondsHonor in layerData.mysekaiCustomFixtureBondsHonors)
				{
					if (mysekaiCustomFixtureBondsHonor.mysekaiUniqueId.Contains(value))
					{
						bool flag4 = layerData.mysekaiCustomFixtureBondsHonors.Remove(mysekaiCustomFixtureBondsHonor);
						break;
					}
				}
				return;
			}
			if (MysekaiFixtureUtility.IsCustomFixtureRecordJacket(customFixtureId))
			{
				foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout mysekaiCustomFixtureRecordJacket in layerData.mysekaiCustomFixtureRecordJackets)
				{
					if (mysekaiCustomFixtureRecordJacket.mysekaiUniqueId.Contains(value))
					{
						bool flag5 = layerData.mysekaiCustomFixtureRecordJackets.Remove(mysekaiCustomFixtureRecordJacket);
						break;
					}
				}
				return;
			}
			if (!MysekaiFixtureUtility.IsCustomFixturePhoto(customFixtureId))
			{
				return;
			}
			foreach (global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout mysekaiCustomFixturePhoto in layerData.mysekaiCustomFixturePhotos)
			{
				if (!mysekaiCustomFixturePhoto.mysekaiUniqueId.Contains(value))
				{
					continue;
				}
				bool flag6 = layerData.mysekaiCustomFixturePhotos.Remove(mysekaiCustomFixturePhoto);
				break;
			}
		}

		public static void ArrangementCanvasFixtureRequest(int currentSiteId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			if (presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCanvases.Count < 1))
			{
				return;
			}
			foreach (global::Sekai.ApiData.UserMysekaiCanvasLayout item in presetData.SelectMany((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiCanvases))
			{
				RemoveCanvasOtherSiteIfNeed(item, GetCanvasPresetModel(presetData, cloneUserData, item, currentSiteId), currentSiteId, cloneUserData);
			}
		}

		private static void RemoveCanvasOtherSiteIfNeed(global::Sekai.ApiData.UserMysekaiCanvasLayout target, MysekaiPresetModel model, int currentSiteId, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiCanvas(target.mysekaiFixtureId, target.cardId, target.isSpecialTraining)?.quantity ?? 0;
			int otherSiteUseCount = model.OtherSiteUseCount;
			if (otherSiteUseCount < 1 || num - otherSiteUseCount >= model.NeedCount || cloneUserData.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num2];
				if (userMysekaiSiteHousingLayout.mysekaiSiteId != currentSiteId)
				{
					foreach (global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData mysekaiSiteHousingLayout in userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts)
					{
						if (mysekaiSiteHousingLayout.mysekaiCanvases.IsNullOrEmpty())
						{
							continue;
						}
						foreach (global::Sekai.ApiData.UserMysekaiCanvasLayout item in new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout>(mysekaiSiteHousingLayout.mysekaiCanvases))
						{
							if (item.mysekaiFixtureId == target.mysekaiFixtureId && item.cardId == target.cardId && item.isSpecialTraining == target.isSpecialTraining)
							{
								bool flag = mysekaiSiteHousingLayout.mysekaiCanvases.Remove(item);
								AddSettedFixtureToRequestList(userMysekaiSiteHousingLayout);
							}
						}
					}
				}
				if (num3 + 1 >= cloneUserData.Length)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		private static void AddSettedFixtureToRequestList(global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout)
		{
			if (_changedHousingEditLayoutRequestList.TryGetValue(userMysekaiSiteHousingLayout.mysekaiSiteId, out var value))
			{
				value.userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts = userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts;
				return;
			}
			global::Sekai.ApiData.UserMysekaiSiteHousingLayoutEdit userMysekaiSiteHousingLayoutEdit = new global::Sekai.ApiData.UserMysekaiSiteHousingLayoutEdit();
			userMysekaiSiteHousingLayoutEdit.mysekaiSiteHousingLayouts = userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts;
			userMysekaiSiteHousingLayoutEdit.mysekaiFixtureSurfaceAppearances = userMysekaiSiteHousingLayout.mysekaiFixtureSurfaceAppearances;
			global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest userMysekaiHousingEditLayoutRequest = new global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest();
			int mysekaiSiteId = userMysekaiSiteHousingLayout.mysekaiSiteId;
			userMysekaiHousingEditLayoutRequest.userMysekaiSiteHousingLayout = userMysekaiSiteHousingLayoutEdit;
			userMysekaiHousingEditLayoutRequest.mysekaiSiteId = mysekaiSiteId;
			int mysekaiPhenomenaId = userMysekaiSiteHousingLayout.mysekaiPhenomenaId;
			int? num = null;
			userMysekaiHousingEditLayoutRequest.mysekaiPhenomenaId = mysekaiPhenomenaId;
			_changedHousingEditLayoutRequestList.Add(userMysekaiHousingEditLayoutRequest.mysekaiSiteId, userMysekaiHousingEditLayoutRequest);
		}

		public static void ClearChangedHousingEditLayoutRequestList()
		{
			_changedHousingEditLayoutRequestList.Clear();
		}

		public static global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] SortMysekaiSiteHousingLayouts(int currentSiteId, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			return cloneUserData.OrderByDescending((global::Sekai.ApiData.UserMysekaiSiteHousingLayout site) => site.mysekaiSiteId == currentSiteId).ThenByDescending((global::Sekai.ApiData.UserMysekaiSiteHousingLayout site) =>
			{
				global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(site.mysekaiSiteId);
				return masterMysekaiSite != null && masterMysekaiSite.SiteType == global::Sekai.MysekaiSiteType.home_site;
			}).ThenByDescending((global::Sekai.ApiData.UserMysekaiSiteHousingLayout site) => site.mysekaiSiteId)
				.ToArray();
		}

		public static void DeletePresetThumbnailCache(string imagePath)
		{
			if (!string.IsNullOrEmpty(imagePath))
			{
				string path = CacheDirectoryPath + "/" + imagePath;
				if (global::CP.FileUtility.Exists(path))
				{
					global::CP.FileUtility.DeleteFile(path);
				}
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> GetCacheOrDownloadPresetThumbnailTexture(string imagePath, global::System.Threading.CancellationToken ct)
		{
			global::UnityEngine.Texture2D newTexture = null;
			global::UnityEngine.Texture2D saveBuffer = null;
			global::UnityEngine.Texture2D texture2D;
			try
			{
				string filePath = CacheDirectoryPath + "/" + imagePath;
				string path = filePath;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
				string directoryName = global::System.IO.Path.GetDirectoryName(path);
				if (!global::System.IO.Directory.Exists(directoryName))
				{
					global::System.IO.Directory.CreateDirectory(directoryName);
				}
				if (global::CP.FileUtility.Exists(filePath))
				{
					byte[] data = await global::Cysharp.Threading.Tasks.UniTask.RunOnThreadPool(() => global::CP.FileUtility.ReadAllBytes(filePath), configureAwait: true, ct);
					texture2D = new global::UnityEngine.Texture2D(384, 216, global::UnityEngine.TextureFormat.RGB24, mipChain: false);
					texture2D.LoadImage(data);
					texture2D.Apply();
					goto IL_0800;
				}
				global::UnityEngine.Texture2D texture2D2 = await TextureWebRequest(imagePath, ct);
				if (texture2D2 == null)
				{
					global::CP.LogUtility.LogError("texture is null");
					texture2D = null;
					goto IL_0800;
				}
				(int, int) rescaleSize = GetRescaleSize(texture2D2.width, texture2D2.height, 384, 216);
				global::UnityEngine.Color32[] pixels = RescaleTexture(texture2D2.GetPixels32(), texture2D2.width, texture2D2.height, rescaleSize.Item1, rescaleSize.Item2);
				newTexture = new global::UnityEngine.Texture2D(rescaleSize.Item1, rescaleSize.Item2, global::UnityEngine.TextureFormat.RGB24, mipChain: false);
				newTexture.SetPixels32(pixels);
				newTexture.Apply();
				UnityEngine.Object.Destroy(texture2D2);
				saveBuffer = new global::UnityEngine.Texture2D(rescaleSize.Item1, rescaleSize.Item2, global::UnityEngine.TextureFormat.RGB24, mipChain: false);
				saveBuffer.SetPixels32(newTexture.GetPixels32());
				saveBuffer.Apply();
				await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.LastPostLateUpdate, ct);
				global::CP.FileUtility.WriteAllBytes(filePath, saveBuffer.EncodeToPNG());
				await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.LastPostLateUpdate, ct);
				texture2D = null;
			}
			catch (global::System.Exception ex)
			{
				bool flag = ex is global::System.OperationCanceledException;
				if (!flag)
				{
				}
				if (flag)
				{
					texture2D = null;
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"例外発生：{ex}");
					texture2D = null;
				}
			}
			finally
			{
				if (saveBuffer != null)
				{
					UnityEngine.Object.Destroy(saveBuffer);
				}
			}
			texture2D = newTexture;
			IL_0800:
			return texture2D;
		}

		private static async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> TextureWebRequest(string imagePath, global::System.Threading.CancellationToken ct)
		{
			global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
			dictionary.Add("Cookie", global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.SignedCookieSignature);
			global::CP.UnityWebRequestClient client = new global::CP.UnityWebRequestClient();
			global::UnityEngine.Texture2D result;
			try
			{
				client.SetUpRequest(BuildCardThumbnailAccessUrl(imagePath), "GET", null, new global::UnityEngine.Networking.DownloadHandlerTexture(), dictionary);
				client.SendRequest();
				await client.WaitForResponse().ToUniTask(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				global::CP.UnityWebRequestClient unityWebRequestClient = client;
				global::CP.HttpResult resultInfo = unityWebRequestClient.ResultInfo;
				if (resultInfo.HttpStatus == global::CP.HttpResult.Status.Success)
				{
					result = unityWebRequestClient.ResponseTexture;
					goto IL_02f9;
				}
				global::CP.LogUtility.LogError($"Download image failed because of [{resultInfo.StatusCode}]: {client.ResultInfo.ErrorMessage}");
				result = null;
			}
			finally
			{
				((global::System.IDisposable)client)?.Dispose();
			}
			result = null;
			IL_02f9:
			return result;
		}

		private static (int width, int height) GetRescaleSize(int originalWidth, int originalHeight, int newWidth, int newHeight)
		{
			(int, int) result = default;
			int num = originalWidth;
			int num2 = originalHeight;
			int num3 = newHeight;
			int num4 = num2;
			int num5 = num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			};
			int num6 = originalWidth;
			int num7 = newWidth;
			int num8 = num6;
			int num12;
			if (num5 < num7 switch
			{
				0 => 0, 
				-1 => -num8, 
				_ => num8 / num7, 
			})
			{
				int num9 = originalHeight;
				int num10 = newHeight;
				int num11 = num9;
				num12 = num10 switch
				{
					0 => 0, 
					-1 => -num11, 
					_ => num11 / num10, 
				};
			}
			else
			{
				int num13 = originalWidth;
				int num14 = newWidth;
				int num15 = num13;
				num12 = num14 switch
				{
					0 => 0, 
					-1 => -num15, 
					_ => num15 / num14, 
				};
			}
			int num16 = num12;
			int num17 = num;
			int item = num16 switch
			{
				0 => 0, 
				-1 => -num17, 
				_ => num17 / num16, 
			};
			int num18 = originalHeight;
			int num19 = originalHeight;
			int num20 = newHeight;
			int num21 = num19;
			int num22 = num20 switch
			{
				0 => 0, 
				-1 => -num21, 
				_ => num21 / num20, 
			};
			int num23 = originalWidth;
			int num24 = newWidth;
			int num25 = num23;
			int num29;
			if (num22 < num24 switch
			{
				0 => 0, 
				-1 => -num25, 
				_ => num25 / num24, 
			})
			{
				int num26 = originalHeight;
				int num27 = newHeight;
				int num28 = num26;
				num29 = num27 switch
				{
					0 => 0, 
					-1 => -num28, 
					_ => num28 / num27, 
				};
			}
			else
			{
				int num30 = originalWidth;
				int num31 = newWidth;
				int num32 = num30;
				num29 = num31 switch
				{
					0 => 0, 
					-1 => -num32, 
					_ => num32 / num31, 
				};
			}
			int num33 = num29;
			int num34 = num18;
			result = (item, num33 switch
			{
				0 => 0, 
				-1 => -num34, 
				_ => num34 / num33, 
			});
			return result;
		}

		private static global::UnityEngine.Color32[] RescaleTexture(global::UnityEngine.Color32[] originalPixels, int originalWidth, int originalHeight, int newWidth, int newHeight)
		{
			global::UnityEngine.Color32[] array = new global::UnityEngine.Color32[newHeight * newWidth];
			if (newHeight >= 1)
			{
				int num = 0;
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (newWidth >= 1)
					{
						int num4 = 0;
						long num5 = 0L;
						int num6 = num2;
						while (true)
						{
							int num7 = originalPixels.Length;
							int num8;
							if ((float)originalWidth / (float)newWidth * (float)num4 == float.PositiveInfinity)
							{
								num8 = int.MinValue;
							}
							else
							{
								float num9 = (float)originalWidth / (float)newWidth * (float)num4;
								num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
							}
							int num10 = num8;
							int num11;
							if ((float)originalHeight / (float)newHeight * (float)num == float.PositiveInfinity)
							{
								num11 = int.MinValue;
							}
							else
							{
								float num12 = (float)originalHeight / (float)newHeight * (float)num;
								num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
							}
							if ((uint)(num10 + num11 * originalWidth) >= (uint)num7)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)((uint)num2 + num5) >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							int num13;
							if ((float)originalWidth / (float)newWidth * (float)num4 == float.PositiveInfinity)
							{
								num13 = int.MinValue;
							}
							else
							{
								float num14 = (float)originalWidth / (float)newWidth * (float)num4;
								num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
							}
							int num15 = num13;
							int num16;
							if ((float)originalHeight / (float)newHeight * (float)num == float.PositiveInfinity)
							{
								num16 = int.MinValue;
							}
							else
							{
								float num17 = (float)originalHeight / (float)newHeight * (float)num;
								num16 = ((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0);
							}
							array[num6] = originalPixels[num15 + num16 * originalWidth];
							if ((uint)newWidth == num5 + 1L)
							{
								break;
							}
							num4++;
							num5++;
							num6++;
						}
					}
					if (num3 + 1L == (uint)newHeight)
					{
						break;
					}
					num++;
					num2 += newWidth;
					num3++;
				}
				return array;
			}
			return array;
		}

		private static string BuildCardThumbnailAccessUrl(string imagePath)
		{
			return global::System.IO.Path.Combine(path2: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToString("mysekai_site_housing_preset_slot_thumbnail_path_prefix"), path1: global::Sekai.EnvironmentConfig.SekaiGameAPIDomain, path3: imagePath);
		}

		public static global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] CloneUserMysekaiSiteHousingLayout()
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiSiteHousingLayouts.Length;
			global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] array = new global::Sekai.ApiData.UserMysekaiSiteHousingLayout[num];
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiSiteHousingLayouts[(nint)num2].Clone();
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (userMysekaiSiteHousingLayout != null && !(userMysekaiSiteHousingLayout is global::Sekai.ApiData.UserMysekaiSiteHousingLayout))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[(nint)num2] = userMysekaiSiteHousingLayout;
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				return array;
			}
			return array;
		}

		public static global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> CloneUserMysekaiSiteHousingLayoutDatas(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> original)
		{
			int count = original.Count;
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>();
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					list.Add(original[num].Clone());
					list[num].RenewMysekaiUniqueId();
					if (count == num + 1)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> CloneMysekaiFixtureSurfaceAppearanceDatas(global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> dataMysekaiFixtureSurfaceAppearances)
		{
			int count = dataMysekaiFixtureSurfaceAppearances.Count;
			global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData>();
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData data = dataMysekaiFixtureSurfaceAppearances[num];
					bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures.Any((global::Sekai.ApiData.UserMysekaiFixture y) =>
					{
						global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData mysekaiFixtureSurfaceAppearanceData2 = data;
						return y.mysekaiFixtureId == mysekaiFixtureSurfaceAppearanceData2.mysekaiFixtureId && y.textureId == mysekaiFixtureSurfaceAppearanceData2.textureId && y.quantity > 0;
					});
					global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData mysekaiFixtureSurfaceAppearanceData = data;
					if (!flag)
					{
						global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> mysekaiFixtureSurfaceAppearances;
						global::System.Func<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData, bool> predicate;
						if (MysekaiFixtureUtility.IsWallAppearance(mysekaiFixtureSurfaceAppearanceData.mysekaiFixtureId))
						{
							mysekaiFixtureSurfaceAppearances = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiSiteHousingLayouts.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHousingLayout x) => x.mysekaiSiteId == global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId()).mysekaiFixtureSurfaceAppearances;
							predicate = (global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData x) => MysekaiFixtureUtility.IsWallAppearance(x.mysekaiFixtureId);
						}
						else
						{
							if (!MysekaiFixtureUtility.IsFloorAppearance(data.mysekaiFixtureId))
							{
								goto IL_0331;
							}
							mysekaiFixtureSurfaceAppearances = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiSiteHousingLayouts.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHousingLayout x) => x.mysekaiSiteId == global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId()).mysekaiFixtureSurfaceAppearances;
							predicate = (global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData x) => MysekaiFixtureUtility.IsFloorAppearance(x.mysekaiFixtureId);
						}
						mysekaiFixtureSurfaceAppearanceData = mysekaiFixtureSurfaceAppearances.FirstOrDefault(predicate);
						if (mysekaiFixtureSurfaceAppearanceData == null)
						{
							goto IL_0331;
						}
					}
					list.Add(mysekaiFixtureSurfaceAppearanceData.Clone());
					IL_0331:
					if (count == num + 1)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		public static bool IsOverLimitMaxLayout(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> applyPresetData)
		{
			int currentSiteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId();
			int num = applyPresetData.Sum((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData data) => data.GetFixtureLayoutCount());
			int num2 = applyPresetData.Sum((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData data) => data.GetFixtureJointLayoutCount());
			global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] userMysekaiSiteHousingLayouts = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiSiteHousingLayouts;
			int num5;
			if (userMysekaiSiteHousingLayouts.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				num5 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = userMysekaiSiteHousingLayouts[(nint)num3];
					if (userMysekaiSiteHousingLayout.mysekaiSiteId != currentSiteId)
					{
						int num6 = userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts.Sum((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layout) => layout.GetFixtureLayoutCount());
						int num7 = userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts.Sum((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layout) => layout.GetFixtureJointLayoutCount());
						num5 = num6 + num5;
					}
					if (num4 + 1 >= userMysekaiSiteHousingLayouts.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			else
			{
				num5 = 0;
			}
			return SiteEditModeUtility.GetFixturePutLimitPutCost() < num5 + num;
		}

		public static MysekaiPresetModel GetNormalFixturePresetModel(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData, global::Sekai.ApiData.UserMysekaiFixtureLayout fixtureLayoutData, int currentSiteId)
		{
			MysekaiPresetModel mysekaiPresetModel = new MysekaiPresetModel();
			mysekaiPresetModel.SetNeedCount(GetUserNormalFixtureCount(presetData, fixtureLayoutData));
			if (cloneUserData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num];
					if (userMysekaiSiteHousingLayout.mysekaiSiteId == currentSiteId)
					{
						int currentSiteUseCount = mysekaiPresetModel.CurrentSiteUseCount;
						mysekaiPresetModel.SetCurrentSiteUseCount(GetUserNormalFixtureCount(userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts, fixtureLayoutData) + currentSiteUseCount);
					}
					else
					{
						int otherSiteUseCount = mysekaiPresetModel.OtherSiteUseCount;
						mysekaiPresetModel.SetOtherSiteUseCount(GetUserNormalFixtureCount(userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts, fixtureLayoutData) + otherSiteUseCount);
					}
					if (num2 + 1 >= cloneUserData.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return mysekaiPresetModel;
			}
			return mysekaiPresetModel;
		}

		private static int GetUserNormalFixtureCount(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiFixtureLayout fixtureLayoutData)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
			int num = 0;
			try
			{
				int num3 = default;
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>.Enumerator enumerator2 = enumerator.Current.mysekaiFixtures.GetEnumerator();
					int num2 = num;
					global::System.Exception ex2;
					while (true)
					{
						try
						{
							num3 = num2;
							if (enumerator2.MoveNext())
							{
								num3 = num2;
								if (enumerator2.Current == null)
								{
									throw new global::System.NullReferenceException();
								}
								num3 = num;
								if (fixtureLayoutData == null)
								{
									throw new global::System.NullReferenceException();
								}
								goto IL_00fa;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							break;
						}
						ex2 = null;
						num3 = num2;
						break;
						IL_00fa:
						if (enumerator2.Current.mysekaiFixtureId == fixtureLayoutData.mysekaiFixtureId)
						{
							num2 = ((enumerator2.Current.textureId == fixtureLayoutData.textureId) ? (num2 + 1) : num2);
						}
					}
					num = num3;
					enumerator2.Dispose();
					if (ex2 == null)
					{
						num = num3;
						continue;
					}
					num = num3;
					throw ex2;
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static MysekaiPresetModel GetCanvasPresetModel(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData, global::Sekai.ApiData.UserMysekaiCanvasLayout layout, int currentSiteId)
		{
			MysekaiPresetModel mysekaiPresetModel = new MysekaiPresetModel();
			mysekaiPresetModel.SetNeedCount(GetUserCanvasCount(presetData, layout));
			if (cloneUserData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num];
					if (userMysekaiSiteHousingLayout.mysekaiSiteId == currentSiteId)
					{
						int currentSiteUseCount = mysekaiPresetModel.CurrentSiteUseCount;
						mysekaiPresetModel.SetCurrentSiteUseCount(GetUserCanvasCount(userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts, layout) + currentSiteUseCount);
					}
					else
					{
						int otherSiteUseCount = mysekaiPresetModel.OtherSiteUseCount;
						mysekaiPresetModel.SetOtherSiteUseCount(GetUserCanvasCount(userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts, layout) + otherSiteUseCount);
					}
					if (num2 + 1 >= cloneUserData.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return mysekaiPresetModel;
			}
			return mysekaiPresetModel;
		}

		private static int GetUserCanvasCount(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiCanvasLayout layout)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = presetData.GetEnumerator();
			int num = 0;
			try
			{
				int num3 = default;
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCanvasLayout>.Enumerator enumerator2 = enumerator.Current.mysekaiCanvases.GetEnumerator();
					int num2 = num;
					global::System.Exception ex2;
					while (true)
					{
						try
						{
							num3 = num2;
							if (enumerator2.MoveNext())
							{
								num3 = num2;
								if (enumerator2.Current == null)
								{
									throw new global::System.NullReferenceException();
								}
								num3 = num;
								if (layout == null)
								{
									throw new global::System.NullReferenceException();
								}
								goto IL_00fa;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							break;
						}
						ex2 = null;
						num3 = num2;
						break;
						IL_00fa:
						if (enumerator2.Current.cardId == layout.cardId && enumerator2.Current.mysekaiFixtureId == layout.mysekaiFixtureId)
						{
							num2 = ((enumerator2.Current.isSpecialTraining == layout.isSpecialTraining) ? (num2 + 1) : num2);
						}
					}
					num = num3;
					enumerator2.Dispose();
					if (ex2 == null)
					{
						num = num3;
						continue;
					}
					num = num3;
					throw ex2;
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static MysekaiPresetModel GetCustomFixtureCounts(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData, int mysekaiFixtureId, int currentSiteId)
		{
			global::System.Collections.Generic.Dictionary<int, int> customToBaseMap = new global::System.Collections.Generic.Dictionary<int, int>();
			MysekaiPresetModel mysekaiPresetModel = new MysekaiPresetModel();
			mysekaiPresetModel.SetNeedCount(GetUseCustomFixtureCount(presetData, mysekaiFixtureId, customToBaseMap));
			if (cloneUserData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num];
					int useCustomFixtureCount = GetUseCustomFixtureCount(userMysekaiSiteHousingLayout.mysekaiSiteHousingLayouts, mysekaiFixtureId, customToBaseMap);
					if (userMysekaiSiteHousingLayout.mysekaiSiteId == currentSiteId)
					{
						mysekaiPresetModel.SetCurrentSiteUseCount(mysekaiPresetModel.CurrentSiteUseCount + useCustomFixtureCount);
					}
					else
					{
						mysekaiPresetModel.SetOtherSiteUseCount(mysekaiPresetModel.OtherSiteUseCount + useCustomFixtureCount);
					}
					if (num2 + 1 >= cloneUserData.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return mysekaiPresetModel;
			}
			return mysekaiPresetModel;
		}

		private static int GetUseCustomFixtureCount(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, int fixtureId, global::System.Collections.Generic.Dictionary<int, int> customToBaseMap = null)
		{
			global::System.Collections.Generic.Dictionary<int, int> customToBaseMap2 = ((customToBaseMap == null) ? new global::System.Collections.Generic.Dictionary<int, int>() : customToBaseMap);
			global::System.Collections.Generic.Dictionary<int, int> dictionary = new global::System.Collections.Generic.Dictionary<int, int>();
			foreach (global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData presetDatum in presetData)
			{
				bool flag = CountCustomFixturesByBase(presetDatum, customToBaseMap2, dictionary);
			}
			int value;
			return dictionary.TryGetValue(fixtureId, out value) ? value : 0;
		}

		private static MysekaiPresetModel GetCollectionCounts(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout> presetFixtures, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData, global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout layout, int currentSiteId)
		{
			MysekaiPresetModel mysekaiPresetModel = new MysekaiPresetModel();
			foreach (global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout presetFixture in presetFixtures)
			{
				if (presetFixture.customProfileResourceId == layout.customProfileResourceId)
				{
					mysekaiPresetModel.SetNeedCount(mysekaiPresetModel.NeedCount + 1);
				}
			}
			if (cloneUserData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num];
					if (userMysekaiSiteHousingLayout.mysekaiSiteId == currentSiteId)
					{
						int currentSiteUseCount = mysekaiPresetModel.CurrentSiteUseCount;
						mysekaiPresetModel.SetCurrentSiteUseCount(GetCollectionSiteCount(userMysekaiSiteHousingLayout, layout) + currentSiteUseCount);
					}
					else
					{
						int otherSiteUseCount = mysekaiPresetModel.OtherSiteUseCount;
						mysekaiPresetModel.SetOtherSiteUseCount(GetCollectionSiteCount(userMysekaiSiteHousingLayout, layout) + otherSiteUseCount);
					}
					if (num2 + 1 >= cloneUserData.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return mysekaiPresetModel;
			}
			return mysekaiPresetModel;
		}

		private static int GetCollectionSiteCount(global::Sekai.ApiData.UserMysekaiSiteHousingLayout user, global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout layout)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = user.mysekaiSiteHousingLayouts.GetEnumerator();
			int num = 0;
			try
			{
				int num3 = default;
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout>.Enumerator enumerator2 = enumerator.Current.mysekaiCustomFixtureCollections.GetEnumerator();
					int num2 = num;
					global::System.Exception ex2;
					while (true)
					{
						try
						{
							num3 = num2;
							if (enumerator2.MoveNext())
							{
								num3 = num2;
								if (enumerator2.Current == null)
								{
									throw new global::System.NullReferenceException();
								}
								num3 = num;
								if (layout == null)
								{
									throw new global::System.NullReferenceException();
								}
								goto IL_0107;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							break;
						}
						ex2 = null;
						num3 = num2;
						break;
						IL_0107:
						num2 = ((enumerator2.Current.customProfileResourceId == layout.customProfileResourceId) ? (num2 + 1) : num2);
					}
					num = num3;
					enumerator2.Dispose();
					if (ex2 == null)
					{
						num = num3;
						continue;
					}
					num = num3;
					throw ex2;
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static MysekaiPresetModel GetPhotoFixtureCounts(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout> presetFixtures, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData, global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout layout, int currentSiteId)
		{
			MysekaiPresetModel mysekaiPresetModel = new MysekaiPresetModel();
			foreach (global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout presetFixture in presetFixtures)
			{
				if (presetFixture.mysekaiCustomFixtureId == layout.mysekaiCustomFixtureId)
				{
					mysekaiPresetModel.SetNeedCount(mysekaiPresetModel.NeedCount + 1);
				}
			}
			if (cloneUserData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = cloneUserData[(nint)num];
					if (userMysekaiSiteHousingLayout.mysekaiSiteId == currentSiteId)
					{
						int currentSiteUseCount = mysekaiPresetModel.CurrentSiteUseCount;
						mysekaiPresetModel.SetCurrentSiteUseCount(GetPhotoSiteCount(userMysekaiSiteHousingLayout, layout) + currentSiteUseCount);
					}
					else
					{
						int otherSiteUseCount = mysekaiPresetModel.OtherSiteUseCount;
						mysekaiPresetModel.SetOtherSiteUseCount(GetPhotoSiteCount(userMysekaiSiteHousingLayout, layout) + otherSiteUseCount);
					}
					if (num2 + 1 >= cloneUserData.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return mysekaiPresetModel;
			}
			return mysekaiPresetModel;
		}

		private static int GetPhotoSiteCount(global::Sekai.ApiData.UserMysekaiSiteHousingLayout user, global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout layout)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = user.mysekaiSiteHousingLayouts.GetEnumerator();
			int num = 0;
			try
			{
				int num3 = default;
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout>.Enumerator enumerator2 = enumerator.Current.mysekaiCustomFixturePhotos.GetEnumerator();
					int num2 = num;
					global::System.Exception ex2;
					while (true)
					{
						try
						{
							num3 = num2;
							if (enumerator2.MoveNext())
							{
								num3 = num2;
								if (enumerator2.Current == null)
								{
									throw new global::System.NullReferenceException();
								}
								num3 = num;
								if (layout == null)
								{
									throw new global::System.NullReferenceException();
								}
								goto IL_0107;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							break;
						}
						ex2 = null;
						num3 = num2;
						break;
						IL_0107:
						num2 = ((enumerator2.Current.mysekaiCustomFixtureId == layout.mysekaiCustomFixtureId) ? (num2 + 1) : num2);
					}
					num = num3;
					enumerator2.Dispose();
					if (ex2 == null)
					{
						num = num3;
						continue;
					}
					num = num3;
					throw ex2;
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public static bool IsHouseIncludedInLayout(global::Sekai.MysekaiSiteType siteType, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> layouts)
		{
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = layouts.GetEnumerator();
			bool flag = false;
			int num;
			try
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						num = 8;
						break;
					}
					global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
					if (current.LayoutType != MysekaiLayoutType.floor)
					{
						continue;
					}
					global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>.Enumerator enumerator2 = current.mysekaiFixtures.GetEnumerator();
					global::System.Exception ex2;
					while (true)
					{
						global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture;
						try
						{
							if (enumerator2.MoveNext())
							{
								if (!MysekaiFixtureUtility.IsHomeFixture(enumerator2.Current.mysekaiFixtureId))
								{
									continue;
								}
								userMysekaiFixture = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(enumerator2.Current.mysekaiFixtureId, enumerator2.Current.textureId);
								goto IL_0168;
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							num = 0;
							break;
						}
						ex2 = null;
						num = 2;
						break;
						IL_0168:
						if (userMysekaiFixture != null)
						{
							int quantity = userMysekaiFixture.quantity;
							flag = quantity > 0;
							num = 7;
							ex2 = null;
						}
						else
						{
							ex2 = null;
							num = 7;
							flag = false;
						}
						break;
					}
					enumerator2.Dispose();
					if (ex2 != null)
					{
						throw ex2;
					}
					if ((num | 2) == 2)
					{
						continue;
					}
					break;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return flag && num == 7;
		}

		public static global::Sekai.ApiData.MasterMysekaiFixture GetHouseFixtureDataFromLayoutData(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> layouts)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture;
			using (global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = layouts.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						masterMysekaiFixture = null;
						break;
					}
					global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData current = enumerator.Current;
					if (current.LayoutType != MysekaiLayoutType.floor)
					{
						continue;
					}
					using (global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>.Enumerator enumerator2 = current.mysekaiFixtures.GetEnumerator())
					{
						while (true)
						{
							IL_00a4:
							if (enumerator2.MoveNext())
							{
								global::Sekai.ApiData.UserMysekaiFixtureLayout current2 = enumerator2.Current;
								if (!MysekaiFixtureUtility.IsHomeFixture(current2.mysekaiFixtureId))
								{
									continue;
								}
								global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(current2.mysekaiFixtureId, current2.textureId);
								if (userMysekaiFixture == null)
								{
									continue;
								}
								global::Sekai.ApiData.MasterMysekaiFixture[] mysekaiFixtures = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtures();
								int num = mysekaiFixtures.Length;
								if (num < 1)
								{
									continue;
								}
								int num2 = 0;
								long num3 = 0L;
								while (true)
								{
									if (num == num2)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									masterMysekaiFixture = mysekaiFixtures[(nint)num3];
									if (masterMysekaiFixture.id == userMysekaiFixture.mysekaiFixtureId)
									{
										break;
									}
									if (num == num2 + 1)
									{
										goto IL_00a4;
									}
									num3 = (uint)(num2 + 1);
									num2++;
								}
								break;
							}
							masterMysekaiFixture = null;
							goto end_IL_009e;
						}
						break;
						end_IL_009e:;
					}
				}
			}
			return masterMysekaiFixture;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static bool _003CCountCustomFixturesByBase_003Eg__Increment_007C20_0<T>(global::System.Collections.Generic.List<T> list, global::System.Func<T, int> getId, ref _003C_003Ec__DisplayClass20_0 P_2)
		{
			return IncrementBaseFixtureCounts(list, getId, P_2.customToBaseMap, P_2.baseFixtureCounts);
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			internal int _003CCountCustomFixturesByBase_003Eb__20_1(global::Sekai.ApiData.UserMysekaiCustomFixtureCollectionLayout f)
			{
				return f.mysekaiCustomFixtureId;
			}

			internal int _003CCountCustomFixturesByBase_003Eb__20_2(global::Sekai.ApiData.UserMysekaiCustomFixturePenlightLayout f)
			{
				return f.mysekaiCustomFixtureId;
			}

			internal int _003CCountCustomFixturesByBase_003Eb__20_3(global::Sekai.ApiData.UserMysekaiCustomFixtureHonorLayout f)
			{
				return f.mysekaiCustomFixtureId;
			}

			internal int _003CCountCustomFixturesByBase_003Eb__20_4(global::Sekai.ApiData.UserMysekaiCustomFixtureBondsHonorLayout f)
			{
				return f.mysekaiCustomFixtureId;
			}

			internal int _003CCountCustomFixturesByBase_003Eb__20_5(global::Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout f)
			{
				return f.mysekaiCustomFixtureId;
			}

			internal int _003CCountCustomFixturesByBase_003Eb__20_6(global::Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout f)
			{
				return f.mysekaiCustomFixtureId;
			}
		}
	}
}
