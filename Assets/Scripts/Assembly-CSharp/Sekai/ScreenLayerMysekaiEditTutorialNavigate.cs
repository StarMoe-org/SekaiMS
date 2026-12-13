using System;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiEditTutorialNavigate : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private ScreenLayerMysekaiEditTutorialNavigateView _view;

		protected override void OnBoot(BootArgBase bootArg)
		{
			_view.Initialize(ScreenManager.Instance.ContentSize);
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}

		public void SwipeNavigate(global::UnityEngine.Camera camera, global::UnityEngine.Vector3 gridPos1, global::UnityEngine.Vector3 gridPos2, global::UnityEngine.Vector3 swipePos1, global::UnityEngine.Vector3 swipePos2)
		{
			global::UnityEngine.Camera renderCamera = ScreenManager.Instance.RenderCamera;
			global::UnityEngine.Vector3 vector = camera.WorldToScreenPoint(gridPos1);
			global::UnityEngine.Transform transform = base.transform;
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle((transform is null) ? null : (transform as global::UnityEngine.RectTransform), new global::UnityEngine.Vector2
			{
				x = vector.x,
				y = vector.y
			}, renderCamera, out var localPoint);
			global::UnityEngine.Vector3 vector2 = camera.WorldToScreenPoint(gridPos2);
			global::UnityEngine.Transform transform2 = base.transform;
			bool flag2 = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle((transform2 is not null) ? (transform2 as global::UnityEngine.RectTransform) : null, new global::UnityEngine.Vector2
			{
				x = vector2.x,
				y = vector2.y
			}, renderCamera, out var localPoint2);
			global::UnityEngine.Vector3 vector3 = camera.WorldToScreenPoint(swipePos1);
			global::UnityEngine.Transform transform3 = base.transform;
			bool flag3 = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle((transform3 is not null) ? (transform3 as global::UnityEngine.RectTransform) : null, new global::UnityEngine.Vector2
			{
				x = vector3.x,
				y = vector3.y
			}, renderCamera, out var localPoint3);
			global::UnityEngine.Vector3 vector4 = camera.WorldToScreenPoint(swipePos2);
			global::UnityEngine.Transform transform4 = base.transform;
			bool flag4 = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle((transform4 is not null) ? (transform4 as global::UnityEngine.RectTransform) : null, new global::UnityEngine.Vector2
			{
				x = vector4.x,
				y = vector4.y
			}, renderCamera, out var localPoint4);
			SetupRect(localPoint.x + (localPoint2.x - localPoint.x) * 0.5f, localPoint.y + (localPoint2.y - localPoint.y) * 0.5f, global::System.Math.Abs(localPoint2.x - localPoint.x), global::System.Math.Abs(localPoint2.y - localPoint.y));
			_view.PlaySwipeNavigate(localPoint3, localPoint4);
		}

		public void TapNavigate(global::UnityEngine.Camera camera, global::UnityEngine.Vector3 tapPos)
		{
			global::UnityEngine.Camera renderCamera = ScreenManager.Instance.RenderCamera;
			global::UnityEngine.Vector3 vector = camera.WorldToScreenPoint(tapPos);
			global::UnityEngine.Transform transform = base.transform;
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null, new global::UnityEngine.Vector2
			{
				x = vector.x,
				y = vector.y
			}, renderCamera, out var localPoint);
			_view.SetupCircle(localPoint);
			_view.PlayTapNavigate(localPoint);
		}

		public void SetupRect(float x, float y, float width, float height)
		{
			_view.SetupRect(new global::UnityEngine.Rect(x, y, width, height));
		}

		public void PlaySwipeNavigate(global::UnityEngine.Vector2 from, global::UnityEngine.Vector2 to)
		{
			_view.PlaySwipeNavigate(from, to);
		}

		public void StopSwipeNavigate()
		{
			_view.StopFingerNavigate();
		}

		public void StopAllNavigate()
		{
			_view.Reset();
		}
	}
}
