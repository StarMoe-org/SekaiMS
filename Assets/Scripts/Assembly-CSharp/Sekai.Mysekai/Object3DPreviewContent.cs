using System;
using CP;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public sealed class Object3DPreviewContent : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("targetParent")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _targetParent;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("fixtureViewCamera")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera _fixtureViewCamera;

		[global::UnityEngine.SerializeField]
		private float _cameraDistance = 1000f;

		private global::UnityEngine.Transform _targetTransform;

		private Object3DTargetRotator _targetRotator;

		private static int _offsetCounter = -1;

		private static readonly float _offsetAmount = 1000f;

		private global::System.IDisposable _disposeTarget;

		public global::UnityEngine.RenderTexture RenderTexture { get; private set; }

		public global::UnityEngine.Vector3 CameraForward => _fixtureViewCamera.transform.forward;

		public global::System.Action OnExDispose { get; set; }

		public void Setup(global::UnityEngine.Rect rect, global::UnityEngine.GameObject obj, global::UnityEngine.Quaternion rotation, float scale, float minLength, global::System.IDisposable disposeTarget, global::UnityEngine.Vector3? settingPosition)
		{
			OnExDispose = null;
			_fixtureViewCamera.cullingMask = 1 << global::UnityEngine.LayerMask.NameToLayer("Mysekai3DPreview");
			_disposeTarget = disposeTarget;
			if (SetupPreProcess(rect, obj))
			{
				MysekaiUtility.FitObjectToCameraView(_fixtureViewCamera, obj, rotation, scale, minLength, settingPosition);
				SetupPostProcess();
			}
		}

		private bool SetupPreProcess(global::UnityEngine.Rect rect, global::UnityEngine.GameObject obj = null)
		{
			bool flag = obj == null;
			if (!flag)
			{
				_fixtureViewCamera.gameObject.SetActive(value: false);
				if (RenderTexture == null)
				{
					int width;
					if (rect.width == float.PositiveInfinity)
					{
						width = int.MinValue;
					}
					else
					{
						float width2 = rect.width;
						width = ((width2 == width2) ? ((!(width2 < 2.1474836E+09f)) ? int.MaxValue : ((width2 > -2.1474836E+09f) ? ((int)width2) : int.MinValue)) : 0);
					}
					int height;
					if (rect.height == float.PositiveInfinity)
					{
						height = int.MinValue;
					}
					else
					{
						float height2 = rect.height;
						height = ((height2 == height2) ? ((!(height2 < 2.1474836E+09f)) ? int.MaxValue : ((height2 > -2.1474836E+09f) ? ((int)height2) : int.MinValue)) : 0);
					}
					RenderTexture = new global::UnityEngine.RenderTexture(width, height, 24, global::UnityEngine.RenderTextureFormat.ARGB32);
					_fixtureViewCamera.targetTexture = RenderTexture;
				}
				_targetTransform = obj.transform;
				obj.gameObject.SetLayer(global::UnityEngine.LayerMask.NameToLayer("Mysekai3DPreview"));
				obj.transform.SetParent(_targetParent);
			}
			return !flag;
		}

		private void SetupPostProcess()
		{
			if (_fixtureViewCamera.GetComponent<TransparentBlockPreviewCameraHelper>() == null)
			{
				TransparentBlockPreviewCameraHelper transparentBlockPreviewCameraHelper = _fixtureViewCamera.gameObject.AddComponent<TransparentBlockPreviewCameraHelper>();
			}
			_fixtureViewCamera.gameObject.SetActive(value: true);
			int offsetCounter = _offsetCounter;
			_offsetCounter = offsetCounter + 1;
			if (offsetCounter + 1 >= 1001)
			{
				_offsetCounter = 0;
			}
			global::UnityEngine.Transform transform = base.transform;
			int offsetCounter2 = _offsetCounter;
			float offsetAmount = _offsetAmount;
			transform.position = new global::UnityEngine.Vector3
			{
				x = offsetAmount * (float)offsetCounter2
			};
		}

		public void SetupTargetRotator(global::UnityEngine.RectTransform targetRectTransform)
		{
			_targetRotator = new Object3DTargetRotator(_targetTransform.transform, cameraTransform: _fixtureViewCamera.transform, targetParentTransform: _targetParent, targetRectTransform: targetRectTransform);
		}

		public void RemoveTargetRotator()
		{
			_targetRotator = null;
		}

		public void AdjustTarget(global::UnityEngine.Vector3Int boundsSize, global::UnityEngine.Vector3 position = default(global::UnityEngine.Vector3), global::UnityEngine.Quaternion rotation = default(global::UnityEngine.Quaternion))
		{
			_targetParent.localPosition = position;
			_targetParent.localRotation = rotation;
			global::UnityEngine.Transform targetParent = _targetParent;
			float cameraDistance = _cameraDistance;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float x = global::UnityEngine.Vector3.one.x;
			global::UnityEngine.Vector3 localScale = default;
			float num = cameraDistance * x;
			float num2 = ((((!((float)boundsSize.x < (float)boundsSize.y)) ? ((float)boundsSize.x) : ((float)boundsSize.y)) < (float)boundsSize.z) ? ((float)boundsSize.z) : ((!((float)boundsSize.x < (float)boundsSize.y)) ? ((float)boundsSize.x) : ((float)boundsSize.y)));
			float num3 = 0.25f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			localScale.x = num / ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 > num3)) ? num3 : num4))))));
			float num7 = cameraDistance * y;
			float num8 = ((((!((float)boundsSize.x < (float)boundsSize.y)) ? ((float)boundsSize.x) : ((float)boundsSize.y)) < (float)boundsSize.z) ? ((float)boundsSize.z) : ((!((float)boundsSize.x < (float)boundsSize.y)) ? ((float)boundsSize.x) : ((float)boundsSize.y)));
			float num9 = 0.25f;
			float num10 = num8;
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
			uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			localScale.y = num7 / ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 > num9)) ? num9 : num10))))));
			float num13 = cameraDistance * z;
			float num14 = ((((!((float)boundsSize.x < (float)boundsSize.y)) ? ((float)boundsSize.x) : ((float)boundsSize.y)) < (float)boundsSize.z) ? ((float)boundsSize.z) : ((!((float)boundsSize.x < (float)boundsSize.y)) ? ((float)boundsSize.x) : ((float)boundsSize.y)));
			float num15 = 0.25f;
			float num16 = num14;
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			localScale.z = num13 / ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 > num15)) ? num15 : num16))))));
			targetParent.localScale = localScale;
		}

		public void SetTargetParentRotation(global::UnityEngine.Vector3 v3)
		{
			_targetParent.localRotation = global::UnityEngine.Quaternion.Euler(v3.x, v3.y, v3.z);
		}

		private void ReleaseTarget()
		{
			_targetParent.DestroyAllChildren();
		}

		private void OnDestroy()
		{
			global::System.IDisposable disposeTarget = _disposeTarget;
			if (disposeTarget != null)
			{
				disposeTarget.Dispose();
				_disposeTarget = null;
			}
			OnExDispose?.Invoke();
			if (!global::CP.GameObjectUtility.IsNull(RenderTexture))
			{
				RenderTexture.Release();
				RenderTexture = null;
			}
			_fixtureViewCamera.targetTexture = null;
			_targetParent.DestroyAllChildren();
		}

		private void Update()
		{
			_targetRotator?.Update();
		}

		public void ResetRotation()
		{
			_targetRotator?.ResetTarget();
		}

		public void SetCameraForCustomFixture(global::UnityEngine.Vector2 v2)
		{
			_fixtureViewCamera.transform.position = new global::UnityEngine.Vector3
			{
				x = v2.x,
				y = v2.y + 20f
			};
		}

		public void SetCameraPositionOffset(global::UnityEngine.Vector2 offset)
		{
			_fixtureViewCamera.transform.localPosition = new global::UnityEngine.Vector3
			{
				x = offset.x,
				y = offset.y
			};
		}

		public void SetCameraDistance(float distance)
		{
			_cameraDistance = distance;
		}

		public void UpdateCameraZoom(float value)
		{
			if (_fixtureViewCamera.orthographic)
			{
				_fixtureViewCamera.orthographicSize = value;
			}
			else
			{
				global::CP.LogUtility.LogError("cameraがorthographicではありません");
			}
		}
	}
}
