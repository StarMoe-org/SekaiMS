using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public abstract class LayoutEditorStateBase
	{
		protected global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.EditActionType, global::System.Action> editActionList;

		protected internal SiteLayoutEditor Owner { get; private set; }

		protected LayoutEditData EditTarget { get; set; }

		protected LayoutEditorStateBase(SiteLayoutEditor controller)
		{
			Owner = controller;
			SetupEditAction();
		}

		public abstract void Initialize();

		public void SelectFixtureIfNeeded(global::UnityEngine.Ray ray)
		{
			FixtureController touchedFixture = GetTouchedFixture(ray);
			if (global::CP.GameObjectUtility.IsNull(touchedFixture))
			{
				UnSelectFixture();
				UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, UpdateEditActionSelectorEventData.ContentListSetType.Hide);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
			}
			else
			{
				SelectFixture(touchedFixture);
			}
		}

		public virtual void SelectFixture(FixtureController fixtureController)
		{
		}

		public void UnSelectFixture()
		{
			LayoutEditData layoutEditData = EditTarget;
			if (layoutEditData != null)
			{
				MysekaiLayoutType putLayoutType = MysekaiFixtureUtility.GetPutLayoutType(layoutEditData.Fixture.FixtureId);
				RemoveFixtureIfNeeded();
				LayoutEditEventData eventData = new LayoutEditEventData(EditActionType.Unselect);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, eventData);
				EditTarget = null;
				SetFocus(putLayoutType, canPlaceFixture: true);
			}
		}

		private void RemoveFixtureIfNeeded()
		{
			LayoutEditData layoutEditData = EditTarget;
			if (layoutEditData != null)
			{
				SiteLayoutEditor siteLayoutEditor = Owner;
				FixtureController fixture = layoutEditData.Fixture;
				if (BitUtility.HasFlag(siteLayoutEditor.Model.GetPlacedLayoutType(fixture.UId), MysekaiLayoutType.none))
				{
					SiteLayoutEditor siteLayoutEditor2 = Owner;
					FixtureController fixture2 = EditTarget.Fixture;
					siteLayoutEditor2.View.RemoveFixture(fixture2.UId);
				}
			}
		}

		public abstract FixtureController GetTouchedFixture(global::UnityEngine.Ray ray);

		public void SetFocus(MysekaiLayoutType layoutType, bool canPlaceFixture = false, FixtureController fixture = null)
		{
			SiteLayoutEditor siteLayoutEditor = Owner;
			siteLayoutEditor.GridController.SetFocus(siteLayoutEditor, layoutType, canPlaceFixture, fixture);
		}

		public void SetFocus(global::System.Collections.Generic.IList<global::Sekai.Mysekai.GridBound> highlightBounds, MysekaiLayoutType layoutType, bool canPlaceFixture = false)
		{
			if (!highlightBounds.IsNullOrEmpty())
			{
				SiteLayoutEditor siteLayoutEditor = Owner;
				siteLayoutEditor.GridController.SetFocus(siteLayoutEditor, highlightBounds, layoutType, canPlaceFixture);
			}
		}

		public void FillHidedFixtureGrid(MysekaiLayoutType layoutType)
		{
			Owner.FillHidedFixtureGrid(layoutType);
		}

		public void LockCamera(bool isLock)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.SetLock(isLock);
		}

		public void OnReceiveGesture(GestureEventData data)
		{
			switch (data.Gesture)
			{
			case GestureType.LONG_TOUCH:
				OnReceiveLongTapEventData(data);
				break;
			case GestureType.PINCH:
				OnReceivePinchInOutEventData(data);
				break;
			case GestureType.DUO_DRAG:
				OnReceiveDuoDragEventData(data);
				break;
			case GestureType.DRAG:
				OnReceiveDragEventData(data);
				break;
			case GestureType.DUO_TAP:
				OnReceiveDuoTapEventData(data);
				break;
			case GestureType.TAP:
				OnReceiveTapEventData(data);
				break;
			}
		}

		private void OnReceiveTapEventData(GestureEventData eventData)
		{
			global::UnityEngine.Camera view = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.View;
			float x = eventData.Position.x;
			int width = global::UnityEngine.Screen.width;
			float y = eventData.Position.y;
			int height = global::UnityEngine.Screen.height;
			OnTap(eventData, view.ViewportPointToRay(new global::UnityEngine.Vector3
			{
				x = x / (float)width,
				y = y / (float)height
			}));
		}

		private void OnReceiveLongTapEventData(GestureEventData eventData)
		{
			global::UnityEngine.Camera view = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.View;
			float x = eventData.Position.x;
			int width = global::UnityEngine.Screen.width;
			float y = eventData.Position.y;
			int height = global::UnityEngine.Screen.height;
			OnLongTap(eventData, view.ViewportPointToRay(new global::UnityEngine.Vector3
			{
				x = x / (float)width,
				y = y / (float)height
			}));
		}

		private void OnReceiveDragEventData(GestureEventData data)
		{
			global::UnityEngine.Camera view = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.View;
			float x = data.Position.x;
			int width = global::UnityEngine.Screen.width;
			float y = data.Position.y;
			int height = global::UnityEngine.Screen.height;
			global::UnityEngine.Ray ray = view.ViewportPointToRay(new global::UnityEngine.Vector3
			{
				x = x / (float)width,
				y = y / (float)height
			});
			switch (data.State)
			{
			case InputState.BEGAN:
				OnDragStart(ray);
				break;
			case InputState.UPDATE:
				OnDrag(ray, data);
				break;
			case InputState.END:
				OnDragEnd(ray);
				break;
			}
		}

		public void OnReceiveLayoutEditAction(LayoutEditEventData eventData)
		{
			if (!editActionList.IsNullOrEmpty() && editActionList.ContainsKey(eventData.ActionType))
			{
				editActionList[eventData.ActionType]();
			}
		}

		protected void RegisterLayoutCheckCallback()
		{
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = (bool _) =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, new LayoutEditEventData(EditActionType.LayoutCheck));
			};
		}

		protected abstract void SetupEditAction();

		public abstract global::Cysharp.Threading.Tasks.UniTask OnClickFixtureSelectCell(FixtureSelectorEventData eventData, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken));

		public abstract void OnPushLayoutCheckButton();

		public abstract void OnClickDecideButton();

		public abstract void OnClickCancelButton();

		public abstract void RemoveFixture();

		public abstract void RemoveFixtureAll();

		protected abstract void OnTap(GestureEventData eventData, global::UnityEngine.Ray ray);

		protected abstract void OnLongTap(GestureEventData eventData, global::UnityEngine.Ray ray);

		protected abstract void OnDragStart(global::UnityEngine.Ray ray);

		protected abstract void OnDrag(global::UnityEngine.Ray ray, GestureEventData data);

		protected abstract void OnDragEnd(global::UnityEngine.Ray ray);

		protected virtual void OnReceivePinchInOutEventData(GestureEventData data)
		{
		}

		protected virtual void OnReceiveDuoDragEventData(GestureEventData data)
		{
		}

		protected virtual void OnReceiveDuoTapEventData(GestureEventData data)
		{
		}

		protected void CantPutFixture(FixtureController fixtureController)
		{
			string messageBody = global::Sekai.WordingManager.Get("WORD_MYSEKAI_INVALID_PUT_SPACE");
			global::Sekai.SubWindowDialog subWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(messageBody);
			fixtureController.SetVisible(visible: false);
			bool flag = Owner.View.Fixtures.Remove(fixtureController);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.RemoveFixture(fixtureController);
		}

		protected bool IsAllowedToApplyPlacementInTutorial(FixtureController target)
		{
			if (IsTutorialGuid())
			{
				if (CanFinishTutorialGuide(target))
				{
					return true;
				}
				return !IsTutorialNotAnimationNavigation();
			}
			return true;
		}

		protected bool IsTutorialGuid()
		{
			SiteLayoutEditor siteLayoutEditor = Owner;
			if (siteLayoutEditor != null)
			{
				TutorialGuideController tutorialGuideController = siteLayoutEditor.TutorialGuideController;
				if (tutorialGuideController == null)
				{
					return false;
				}
				bool value = tutorialGuideController.IsTutorialGuid();
				bool? flag = null;
				flag = value;
				return (uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u;
			}
			return false;
		}

		protected bool IsTutorialNotAnimationNavigation()
		{
			SiteLayoutEditor siteLayoutEditor = Owner;
			if (siteLayoutEditor != null)
			{
				TutorialGuideController tutorialGuideController = siteLayoutEditor.TutorialGuideController;
				if (tutorialGuideController == null)
				{
					return false;
				}
				bool value = tutorialGuideController.IsNotAnimation();
				bool? flag = null;
				flag = value;
				return (uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u;
			}
			return false;
		}

		protected bool CanFinishTutorialGuide(FixtureController target)
		{
			SiteLayoutEditor siteLayoutEditor = Owner;
			if (siteLayoutEditor != null)
			{
				TutorialGuideController tutorialGuideController = siteLayoutEditor.TutorialGuideController;
				if (tutorialGuideController == null)
				{
					return false;
				}
				bool value = tutorialGuideController.CanFinishTutorialGuide(target);
				bool? flag = null;
				flag = value;
				return (uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u;
			}
			return false;
		}
	}
}
