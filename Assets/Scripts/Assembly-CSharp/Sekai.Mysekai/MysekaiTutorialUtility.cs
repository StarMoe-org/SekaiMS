using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiTutorialUtility
	{
		public static bool RequireTutorial
		{
			get
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata != null)
				{
					return !global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.isMysekaiTutorialEnd;
				}
				return true;
			}
		}

		public static void NavigationIconReset()
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			if (!(layerComponent == null))
			{
				layerComponent.VisibleAllNavigateIcon();
			}
		}

		public static void HideNavigationIcon()
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			if (!(layerComponent == null))
			{
				layerComponent.InvisibleAllNavigateIcon();
			}
		}

		public static void FileterNavigateIcon(global::Sekai.MysekaiSiteType siteType)
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			if (!(layerComponent == null))
			{
				layerComponent.FilterTutorialNavigateIconBy(siteType);
			}
		}

		public static void ShowFingerSwipeNavigation(global::Sekai.MysekaiSiteType siteType, GridPosition gridFrom, GridPosition gridTo, global::UnityEngine.Vector3 swipeFrom, global::UnityEngine.Vector3 swipeTo)
		{
			global::Sekai.ScreenLayerMysekaiEditTutorialNavigate layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiEditTutorialNavigate>(global::Sekai.MenuScreenType.MysekaiEditTutorialNavigate);
			if (!(layerComponent == null))
			{
				global::UnityEngine.Camera viewCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera;
				global::UnityEngine.Vector3 vector = gridFrom.ToFieldPosition().ToVector3();
				global::UnityEngine.Vector3 vector2 = gridTo.ToFieldPosition().ToVector3();
				global::UnityEngine.Vector3 position = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(siteType).SiteView.transform.position;
				layerComponent.SwipeNavigate(viewCamera, new global::UnityEngine.Vector3
				{
					x = vector.x + position.x,
					y = vector.y + position.y,
					z = vector.z + position.z
				}, new global::UnityEngine.Vector3
				{
					x = vector2.x + position.x,
					y = vector2.y + position.y,
					z = vector2.z + position.z
				}, new global::UnityEngine.Vector3
				{
					x = swipeFrom.x + position.x,
					y = swipeFrom.y + position.y,
					z = swipeFrom.z + position.z
				}, new global::UnityEngine.Vector3
				{
					x = swipeTo.x + position.x,
					y = swipeTo.y + position.y,
					z = swipeTo.z + position.z
				});
			}
		}

		public static void ShowFingerTapNavigation(global::Sekai.MysekaiSiteType siteType, global::UnityEngine.Vector3 pos)
		{
			global::Sekai.ScreenLayerMysekaiEditTutorialNavigate layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiEditTutorialNavigate>(global::Sekai.MenuScreenType.MysekaiEditTutorialNavigate);
			if (!(layerComponent == null))
			{
				global::UnityEngine.Camera viewCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera;
				global::UnityEngine.Vector3 position = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(siteType).SiteView.transform.position;
				layerComponent.TapNavigate(viewCamera, new global::UnityEngine.Vector3
				{
					x = pos.x + position.x,
					y = pos.y + position.y,
					z = pos.z + position.z
				});
			}
		}

		public static void HideFingerNavigation()
		{
			global::Sekai.ScreenLayerMysekaiEditTutorialNavigate layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiEditTutorialNavigate>(global::Sekai.MenuScreenType.MysekaiEditTutorialNavigate);
			if (!(layerComponent == null))
			{
				layerComponent.StopSwipeNavigate();
			}
		}

		public static void HideAllEditNavigation()
		{
			global::Sekai.ScreenLayerMysekaiEditTutorialNavigate layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiEditTutorialNavigate>(global::Sekai.MenuScreenType.MysekaiEditTutorialNavigate);
			if (!(layerComponent == null))
			{
				layerComponent.StopAllNavigate();
			}
		}

		public static bool CanUseTutorialMissionPanel()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				int sectionId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId;
				MysekaiTutorialManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance;
				if (instance is null)
				{
					throw new global::System.NullReferenceException();
				}
				if ((uint)(sectionId + -1) <= 23u)
				{
					int seq = instance.Seq;
					switch (sectionId + -1)
					{
					case 21:
					case 23:
						if ((uint)(seq + -1) >= 3u)
						{
							break;
						}
						goto IL_0266;
					case 5:
					case 9:
						if ((uint)(seq + -1) > 1u)
						{
							break;
						}
						goto IL_0266;
					case 4:
						if ((seq | 2) != 3)
						{
							break;
						}
						goto IL_0266;
					case 3:
					case 8:
					case 12:
					case 13:
					case 17:
					case 20:
						if (seq == 1)
						{
							goto IL_0266;
						}
						break;
					default:
						if ((uint)(seq + -1) > 2u)
						{
							break;
						}
						goto IL_0266;
					case 1:
					case 2:
					case 6:
					case 10:
					case 14:
					case 16:
					case 18:
					case 22:
						break;
						IL_0266:
						return false;
					}
				}
			}
			return true;
		}

		public static bool CanUseTutorialSiteEditButton()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				int sectionId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId;
				int seq = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq;
				if (sectionId > 11)
				{
					switch (sectionId)
					{
					case 15:
						return true;
					case 19:
					case 23:
						break;
					default:
						return false;
					}
				}
				else
				{
					switch (sectionId)
					{
					default:
						return false;
					case 7:
					case 11:
						break;
					case 5:
						if ((uint)(seq + -2) > 2u)
						{
							return false;
						}
						return true;
					}
				}
				if (seq != 1)
				{
					return false;
				}
				return true;
			}
			return true;
		}

		public static bool CanUseTutorialSiteMapButton()
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				int sectionId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId;
				int seq = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.Seq;
				if (sectionId > 11)
				{
					switch (sectionId)
					{
					case 15:
						if ((uint)(seq + -1) <= 3u)
						{
							return true;
						}
						return false;
					case 19:
					case 23:
						break;
					default:
						return false;
					}
				}
				else
				{
					switch (sectionId)
					{
					default:
						return false;
					case 3:
					case 11:
						break;
					case 2:
						if ((uint)(seq + -1) > 1u)
						{
							return false;
						}
						return true;
					}
				}
				if (seq != 1)
				{
					return false;
				}
				return true;
			}
			return true;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask SetupTutorialEditActionSelector()
		{
			try
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() =>
				{
					ScreenLayerSiteEditMode layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode);
					return !global::CP.GameObjectUtility.IsNull(layerComponent) && layerComponent.ScreenLayerState == global::Sekai.ScreenLayer.State.Playing;
				});
				TutorialSetupEditSelectorEventData eventData = new TutorialSetupEditSelectorEventData(canUseDeleteButton: true, canUseRotateButton: true, canUseDecideButton: true, canUseCancelButton: true);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupEditSelector, eventData);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public static void ResetTutorialEditActionSelector()
		{
			TutorialSetupEditSelectorEventData eventData = new TutorialSetupEditSelectorEventData(canUseDeleteButton: true, canUseRotateButton: true, canUseDecideButton: true, canUseCancelButton: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupEditSelector, eventData);
		}
	}
}
