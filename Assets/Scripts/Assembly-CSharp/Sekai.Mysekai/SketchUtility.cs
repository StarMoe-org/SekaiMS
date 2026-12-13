using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Constants;

using Sekai.Mysekai.Multi;

using Sekai.Mysekai.Site;
using Sekai.Service;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class SketchUtility
	{
		public static global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> GetCollideFixtureControllers()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();
			foreach (ICollisionObject item in from x in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.GetCollideObjectList()
				where x.CollisionType == MysekaiCollisionType.Fixture
				select x)
			{
				if (item != null)
				{
					bool flag = item is FixtureView;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					FixtureView fixtureView = item as FixtureView;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture((item as FixtureView).UniqueId);
				if (fixture != null && global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == fixture.LocatedSiteType && IsFixtureHasBluePrint(fixture.FixtureId))
				{
					list.Add(fixture);
				}
			}
			global::UnityEngine.Vector3 playerPos = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.transform.position;
			list.Sort((FixtureController a, FixtureController b) =>
			{
				global::UnityEngine.Vector3 globalPosition = a.GlobalPosition;
				float xLocal2 = playerPos.x;
				float y = playerPos.y;
				float z = playerPos.z;
				global::UnityEngine.Vector3 globalPosition2 = b.GlobalPosition;
				float x2 = playerPos.x;
				float y2 = playerPos.y;
				float z2 = playerPos.z;
				return (!((float)global::System.Math.Sqrt((globalPosition.z - z) * (globalPosition.z - z) + ((globalPosition.x - xLocal2) * (globalPosition.x - xLocal2) + (globalPosition.y - y) * (globalPosition.y - y))) < (float)global::System.Math.Sqrt((globalPosition2.z - z2) * (globalPosition2.z - z2) + ((globalPosition2.x - x2) * (globalPosition2.x - x2) + (globalPosition2.y - y2) * (globalPosition2.y - y2))))) ? 1 : (-1);
			});
			global::System.Collections.Generic.HashSet<int> seenIds = new global::System.Collections.Generic.HashSet<int>();
			int num = list.RemoveAll((FixtureController fixtureController) => !seenIds.Add(fixtureController.FixtureId));
			return list;
		}

		private static bool IsFixtureHasBluePrint(int fixtureId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintByFixtureId(fixtureId) != null;
		}

		public static bool IsFixtureCanSketch(int fixtureId, out global::Sekai.ApiData.MasterMysekaiBlueprint outBlueprint)
		{
			global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint = (outBlueprint = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintByFixtureId(fixtureId));
			if (masterMysekaiBlueprint != null)
			{
				return masterMysekaiBlueprint.isEnableSketch;
			}
			return false;
		}

		public static bool HasTargetBluePrint(int bluePrintID)
		{
			global::Sekai.ApiData.UserMysekaiBlueprint[] userMysekaiBlueprints = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiBlueprints;
			if (userMysekaiBlueprints != null)
			{
				return userMysekaiBlueprints.FirstOrDefault((global::Sekai.ApiData.UserMysekaiBlueprint x) => x.mysekaiBlueprintId == bluePrintID) != null;
			}
			return false;
		}

		public static bool IsSketchAvailable()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.UserId != global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.UserMysekaiSiteHousingLayouts == null)
				{
					return false;
				}
				global::Sekai.ApiData.MasterMysekaiItem masterWhiteBlueprintMysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItems()?.FirstOrDefault((global::Sekai.ApiData.MasterMysekaiItem x) => x.MysekaiItemType == global::Sekai.MysekaiItemType.white_blueprint);
				global::Sekai.ApiData.UserMysekaiItem userMysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiItems.FirstOrDefault((global::Sekai.ApiData.UserMysekaiItem x) =>
				{
					global::Sekai.ApiData.MasterMysekaiItem masterMysekaiItem = masterWhiteBlueprintMysekaiItem;
					int mysekaiItemId = x.mysekaiItemId;
					bool flag;
					int num;
					if (masterMysekaiItem == null)
					{
						flag = false;
						num = 0;
					}
					else
					{
						int id = masterMysekaiItem.id;
						int? num2 = null;
						num2 = id;
						bool hasValue = num2.HasValue;
						num = num2.GetValueOrDefault();
						flag = hasValue;
					}
					return flag && mysekaiItemId == num;
				});
				if (userMysekaiItem == null)
				{
					return false;
				}
				return userMysekaiItem.quantity > 0;
			}
			return false;
		}

		public static bool HasSketchAbleFixtureAtCurrentSite()
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingLayout userMysekaiSiteHousingLayout = SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel.SiteId);
			if (userMysekaiSiteHousingLayout != null)
			{
				if (!userMysekaiSiteHousingLayout.HasAnyFixtures())
				{
					return false;
				}
				return HasSketchAbleFixture(userMysekaiSiteHousingLayout);
			}
			return false;
		}

		private static bool HasSketchAbleFixture(global::Sekai.ApiData.UserMysekaiSiteHousingLayout housingLayout)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>.Enumerator enumerator = housingLayout.mysekaiSiteHousingLayouts.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 6;
						break;
					}
					if (!enumerator.Current.mysekaiFixtures.Any((global::Sekai.ApiData.UserMysekaiFixtureLayout fixture) => IsAbleToSketchFixture(fixture.mysekaiFixtureId)))
					{
						continue;
					}
					num = 5;
					break;
				}
			}
			return flag && num == 5;
		}

		private static bool IsAbleToSketchFixture(int fixtureId)
		{
			if (IsFixtureCanSketch(fixtureId, out var outBlueprint))
			{
				return !HasTargetBluePrint(outBlueprint?.id ?? 0);
			}
			return false;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ExecutePostUserMysekaiSketchApi(int fixtureID, global::System.Action<int> onSuccess, global::System.Action onCancel)
		{
			try
			{
				if (MysekaiMultiplayController.IsExhibitionMode())
				{
					await new MysekaiSketchService().SendExhibitionSketchApi(fixtureID, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.MysekaiHousingExhibitionId, (global::Sekai.APIState apiState, int mysekaiBlueprintId) =>
					{
						SendResult(apiState, mysekaiBlueprintId, onSuccess);
					}, onCancel);
					return;
				}
				{
					await new MysekaiSketchService().SendSketchApi(fixtureID, (global::Sekai.APIState apiState, int mysekaiBlueprintId) =>
					{
						SendResult(apiState, mysekaiBlueprintId, onSuccess);
					}, onCancel);
					return;
				}
				
				
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonMediumDialog, "WORD_ERROR", "MSG_ERROR", "WORD_OK", null);
					global::CP.LogUtility.LogException(ex);
					return;
				}
				throw ex;
			}
		}

		private static void SendResult(global::Sekai.APIState currentState, int mysekaiBlueprintId, global::System.Action<int> onSucsessApi)
		{
			if (currentState == global::Sekai.APIState.SuccessComplete)
			{
				onSucsessApi?.Invoke(mysekaiBlueprintId);
			}
			else
			{
				global::CP.LogUtility.LogError("スケッチ失敗");
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowSketchResultDialog(int mysekaiBlueprintId, global::System.Action onClose)
		{
			global::Sekai.UserResource resource = new global::Sekai.UserResource(mysekaiBlueprintId, global::Sekai.Constants.ResourceType.mysekai_blueprint, 0, 1);
			global::System.Delegate obj = global::System.Delegate.Combine(onClose, new global::System.Action(ShowBluePrintEmptyDialogIfNeed));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				onClose = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				onClose = null;
			}
			await global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<MysekaiGetResourceSubWindowDialog>(null, onClose, allowCloseExternal: true, global::Sekai.DialogType.MysekaiGetResourceSubWindowDialog).Setup(resource);
		}

		public static void ShowBluePrintEmptyDialogIfNeed()
		{
			if (new MysekaiItemModel(global::Sekai.MysekaiItemType.white_blueprint).Quantity <= 0)
			{
				global::Sekai.ScreenManager.Instance.Show2ButtonDialog<MysekaiNotEnoughWhiteBluePrintDialog>(global::Sekai.DialogType.MysekaiNotEnoughWhiteBluePrintDialog, OnClickOk, OnClickCancel).Setup();
			}
			static void OnClickCancel()
			{
				global::Sekai.ScreenManager.Instance.BackUIScreen();
			}
			static void OnClickOk()
			{
				
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
			}
		}
	}
}
