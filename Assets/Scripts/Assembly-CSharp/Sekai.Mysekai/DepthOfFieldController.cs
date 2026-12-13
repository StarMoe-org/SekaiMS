using System;
using Sekai.Rendering.Mysekai;
using Sekai.Rendering.Mysekai.Volumes;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class DepthOfFieldController
	{
		private bool _isDofActive;

		private global::UnityEngine.Transform[] _focusTargets = new global::UnityEngine.Transform[0];

		private float _focusDepth;

		private float _targetDepth;

		private float _focusSpeed = 4f;

		private bool _isSetup;

		private EnvironmentPostProcessingView _view;

		public void Setup(EnvironmentPostProcessingView view)
		{
			if (!_isSetup)
			{
				_view = view;
				_isSetup = true;
				_ = view == null;
			}
		}

		public void SetFocus(global::UnityEngine.Transform target)
		{
			global::UnityEngine.Transform[] array = new global::UnityEngine.Transform[1];
			if (target is not null)
			{
				array[0] = target;
				_focusTargets = array;
			}
			else
			{
				array[0] = target;
				_focusTargets = array;
			}
		}

		public void SetFocus(global::UnityEngine.Transform[] targets)
		{
			_focusTargets = targets;
		}

		public void OnUpdate(float deltaTime, FieldCamera fieldCamera)
		{
			if (_isSetup && !(_view == null))
			{
				UpdateFocus(ref _focusDepth, deltaTime, fieldCamera);
				UpdateDof();
				UpdateFxaa();
			}
		}

		private void UpdateFxaa()
		{
			if (_view.GetOrAddComponent<global::Sekai.Rendering.Mysekai.Volumes.FXAAVolume>(out var component))
			{
				component.qualityLevel.Override(global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.FXAAQualityLevel);
				component.enable.Override(global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.IsFXAAEnable);
			}
		}

		private void UpdateDof()
		{
			if (_view.GetOrAddComponent<global::Sekai.Rendering.Mysekai.FastDofVolume>(out var component))
			{
				global::Sekai.Rendering.Mysekai.DepthOfFieldOverrideData depthOfField = global::Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.DepthOfField;
				bool isActive = depthOfField.IsActive;
				component.active = isActive;
				component.intensity.Override(depthOfField.Indensity);
			}
		}

		private void UpdateFocus(ref float focusDepth, float deltaTime, FieldCamera fieldCamera)
		{
			global::UnityEngine.Transform[] focusTargets = _focusTargets;
			if (focusTargets == null || focusTargets.Length == 0 || fieldCamera == null || fieldCamera.ViewCamera == null)
			{
				return;
			}
			global::UnityEngine.Vector3 centerPosition = GetCenterPosition(_focusTargets);
			global::UnityEngine.Vector3 vector = fieldCamera.ViewCamera.WorldToViewportPoint(centerPosition);
			_targetDepth = vector.z;
			float focusSpeed = _focusSpeed;
			float num = focusDepth;
			if (global::System.Math.Abs(num - vector.z) < focusSpeed * deltaTime + focusSpeed * deltaTime)
			{
				focusDepth = vector.z;
			}
			else if (!(num < vector.z - focusSpeed * deltaTime))
			{
				if (num > vector.z + focusSpeed * deltaTime)
				{
					focusDepth = num - focusSpeed * deltaTime;
				}
			}
			else
			{
				focusDepth = num + focusSpeed * deltaTime;
			}
		}

		private global::UnityEngine.Vector3 GetCenterPosition(global::UnityEngine.Transform[] transforms)
		{
			float x;
			float y;
			float z;
			if (transforms != null)
			{
				if (transforms.Length != 0)
				{
					if (transforms.Length >= 1)
					{
						float num = global::UnityEngine.Vector3.zero.y;
						float num2 = global::UnityEngine.Vector3.zero.z;
						float num3 = global::UnityEngine.Vector3.zero.x;
						long num4 = 0L;
						int num5 = 0;
						while (true)
						{
							global::UnityEngine.Transform transform = transforms[(nint)num4];
							if (!(transform == null))
							{
								global::UnityEngine.Vector3 position = transform.position;
								int num6 = num5 + 1;
								float num7 = num3 + position.x;
								float num8 = num + position.y;
								num2 += position.z;
								num = num8;
								num3 = num7;
								num5 = num6;
							}
							if (num4 + 1L >= transforms.Length)
							{
								break;
							}
							num4++;
						}
						if (num5 == 0)
						{
							x = global::UnityEngine.Vector3.zero.x;
							y = global::UnityEngine.Vector3.zero.y;
							z = global::UnityEngine.Vector3.zero.z;
						}
						else
						{
							x = num3 / (float)num5;
							y = num / (float)num5;
							z = num2 / (float)num5;
						}
					}
					else
					{
						x = global::UnityEngine.Vector3.zero.x;
						y = global::UnityEngine.Vector3.zero.y;
						z = global::UnityEngine.Vector3.zero.z;
					}
				}
				else
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}
	}
}
