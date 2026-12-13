using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiDeliveryPresenter : global::System.IDisposable
	{
		private ScreenLayerMysekaiDeliveryView _view;

		private ScreenLayerMysekaiDeliveryModel _model;

		public void Setup(ScreenLayerMysekaiDeliveryView view)
		{
			_view = view;
			if (_model == null)
			{
				_model = new ScreenLayerMysekaiDeliveryModel();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.SetupDeliveryScreenLayer, new SetupDeliveryScreenLayerEventData(OnSetup));
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.UpdateBirthdayPartyProgressView, UpdateModel);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.OnCollisionDeliveryObject, OnCollisionDeliveryObject);
			_view.SetActiveDeliveryContents(isActive: false);
			_view.SetActiveInformationButton(isActive: false);
		}

		public void Dispose()
		{
			_view.Dispose();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.UpdateBirthdayPartyProgressView, UpdateModel);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.OnCollisionDeliveryObject, OnCollisionDeliveryObject);
		}

		public void RegisterDeliveryStartAction(global::System.Action<int> action)
		{
			_view.RegisterDeliveryStartAction(() =>
			{
				action?.Invoke(_model.GetSelectedBirthdayDeliveryData().BirthdayDeliveryId);
			});
		}

		public void RegisterDeliveryEndAction(global::System.Action action)
		{
			_view.RegisterDeliveryEndAction(action);
		}

		public void RemoveAllAndAddInformationListener(global::System.Action action)
		{
			_view.RemoveAllAndAddInformationListener(action);
		}

		private void OnSetup(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.BirthdayPartySiteData> siteDataArray)
		{
			_model.Setup(siteDataArray);
			MysekaiBirthdayDeliveryViewData selectedBirthdayDeliveryData = _model.GetSelectedBirthdayDeliveryData();
			if (selectedBirthdayDeliveryData != null)
			{
				SetupView(selectedBirthdayDeliveryData);
			}
			else
			{
				global::UnityEngine.Debug.LogError("ViewDataが取得できませんでした");
			}
		}

		private void SetupView(MysekaiBirthdayDeliveryViewData viewData)
		{
			_view.Setup();
			_view.RegisterCharacterChangeAction(ChangeSelectCharacter);
			ScreenLayerMysekaiDeliveryModel model = _model;
			_view.SetupCellGroup(model.GetCharacterCellViewDataList());
			SetupViewContents(viewData);
		}

		private void ChangeSelectCharacter(int index)
		{
			_model.ChangeSelectedCellIndex(index);
			SetupViewContents(_model.GetSelectedBirthdayDeliveryData());
		}

		private void SetupViewContents(MysekaiBirthdayDeliveryViewData viewData)
		{
			ScreenLayerMysekaiDeliveryView view = _view;
			float deliveryGaugeFill = viewData.GetDeliveryGaugeFill();
			view._deliveryGaugeContents.Setup(deliveryGaugeFill, viewData.AfterRequirePoint, viewData.MemberBonus);
			ScreenLayerMysekaiDeliveryModel model = _model;
			_view.UpdateEnableButtons(model.CurrentActionState, viewData);
		}

		private void UpdateModel(MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is UpdateBirthdayPartyProgressViewEventData && eventData is UpdateBirthdayPartyProgressViewEventData updateBirthdayPartyProgressViewEventData)
			{
				_model.ChangeActionState(updateBirthdayPartyProgressViewEventData.ActionState);
				if (updateBirthdayPartyProgressViewEventData.ActionState == DeliveryActionStateType.Idle)
				{
					_view.HideAddDeliveryText();
				}
				MysekaiBirthdayDeliveryViewData selectedBirthdayDeliveryData = _model.GetSelectedBirthdayDeliveryData();
				ScreenLayerMysekaiDeliveryModel model = _model;
				_view.UpdateEnableButtons(model.CurrentActionState, selectedBirthdayDeliveryData);
				_model.UpdateViewData(updateBirthdayPartyProgressViewEventData);
				if (updateBirthdayPartyProgressViewEventData.IsProgressUpdate)
				{
					ScreenLayerMysekaiDeliveryModel model2 = _model;
					_view.UpdateCellGroup(model2.GetCharacterCellViewDataList());
					ScreenLayerMysekaiDeliveryView view = _view;
					float deliveryGaugeFill = selectedBirthdayDeliveryData.GetDeliveryGaugeFill();
					int currentPoint = selectedBirthdayDeliveryData.CurrentPoint;
					int beforePoint = selectedBirthdayDeliveryData.BeforePoint;
					int addPointInLoop = selectedBirthdayDeliveryData.AddPointInLoop;
					view.UpdateDeliveryGauge(animationTime: selectedBirthdayDeliveryData.AnimationTime, currentGaugeFill: deliveryGaugeFill, beforeRequirePoint: selectedBirthdayDeliveryData.BeforeRequirePoint, afterRequirePoint: selectedBirthdayDeliveryData.AfterRequirePoint, beforeDeliveryPoint: currentPoint - beforePoint - addPointInLoop, afterDeliveryPoint: currentPoint - beforePoint);
					_model.ResetAnimationTime();
				}
			}
		}

		private void OnCollisionDeliveryObject(MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is OnCollisionDeliveryObjectEventData && eventData is OnCollisionDeliveryObjectEventData { DeliveryObjectType: var deliveryObjectType } onCollisionDeliveryObjectEventData)
			{
				switch (deliveryObjectType)
				{
				case DeliveryObjectType.DeliveryPlace:
					_view.SetActiveDeliveryContents(onCollisionDeliveryObjectEventData.OnCollisionType == OnCollisionDeliveryObjectEventData.CollisionType.Enter);
					break;
				case DeliveryObjectType.Information:
					_view.SetActiveInformationButton(onCollisionDeliveryObjectEventData.OnCollisionType == OnCollisionDeliveryObjectEventData.CollisionType.Enter);
					break;
				}
			}
		}
	}
}
