using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class Object3DTargetRotator
	{
		private readonly float _rotationSpeed = 0.5f;

		private readonly global::UnityEngine.Transform _targetTransform;

		private readonly global::UnityEngine.Transform _targetParentTransform;

		private readonly global::UnityEngine.Transform _cameraTransform;

		private readonly global::UnityEngine.RectTransform _targetRectTransform;

		private bool _isInputting;

		private global::UnityEngine.Vector3 _startPosition;

		public Object3DTargetRotator(global::UnityEngine.Transform targetTransform, global::UnityEngine.Transform targetParentTransform, global::UnityEngine.Transform cameraTransform, global::UnityEngine.RectTransform targetRectTransform)
		{
			_targetTransform = targetTransform;
			_targetParentTransform = targetParentTransform;
			_cameraTransform = cameraTransform;
			_targetRectTransform = targetRectTransform;
			_isInputting = false;
		}

		public void Update()
		{
			if (global::UnityEngine.Input.GetMouseButtonDown(0))
			{
				if (IsMouseOverTargetImage())
				{
					_isInputting = true;
					_startPosition = global::UnityEngine.Input.mousePosition;
				}
			}
			else if (global::UnityEngine.Input.GetMouseButton(0))
			{
				if (!_isInputting)
				{
					return;
				}
				global::UnityEngine.Vector3 mousePosition = global::UnityEngine.Input.mousePosition;
				float x = _startPosition.x;
				float y = _startPosition.y;
				float z = _startPosition.z;
				_startPosition = mousePosition;
				if ((float)global::System.Math.Sqrt((mousePosition.x - x) * (mousePosition.x - x) + (mousePosition.y - y) * (mousePosition.y - y) + (mousePosition.z - z) * (mousePosition.z - z)) > 0f)
				{
					MoveTarget(new global::UnityEngine.Vector3
					{
						x = mousePosition.x - x,
						y = mousePosition.y - y,
						z = mousePosition.z - z
					});
				}
			}
			if (global::UnityEngine.Input.GetMouseButtonUp(0))
			{
				_isInputting = false;
			}
		}

		private bool IsMouseOverTargetImage()
		{
			global::UnityEngine.RectTransform targetRectTransform = _targetRectTransform;
			global::UnityEngine.Vector3 mousePosition = global::UnityEngine.Input.mousePosition;
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(cam: global::Sekai.ScreenManager.Instance.GetUICamera(), rect: targetRectTransform, screenPoint: new global::UnityEngine.Vector2
			{
				x = mousePosition.x,
				y = mousePosition.y
			}, localPoint: out var localPoint);
			global::UnityEngine.Rect rect = _targetRectTransform.rect;
			if (!(localPoint.y >= rect.y))
			{
				return false;
			}
			if (!(localPoint.x >= rect.x))
			{
				return false;
			}
			if (!(localPoint.x < rect.x + rect.width))
			{
				return false;
			}
			return localPoint.y < rect.y + rect.height;
		}

		private void MoveTarget(global::UnityEngine.Vector3 direction)
		{
			if (_targetTransform != null)
			{
				global::UnityEngine.Transform targetTransform = _targetTransform;
				_targetParentTransform.RotateAround(targetTransform.position, _targetTransform.up, _rotationSpeed * -direction.x);
			}
		}

		public void ResetTarget()
		{
			if (_targetTransform != null)
			{
				_targetParentTransform.rotation = global::UnityEngine.Quaternion.identity;
				_targetParentTransform.localPosition = global::UnityEngine.Vector3.zero;
			}
		}
	}
}
