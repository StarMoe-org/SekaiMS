using System;
using CP;
using DG.Tweening;
using ReSekai.Decompiler;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public abstract class FieldCameraStateBase
	{
		protected FieldCamera _owner;

		protected float addDistanceRatioConfig;

		protected float moveLookAtRatioConfig;

		private const float HOUSE_DITHER_ENABLE_DISTANCE = 4f;

		private const float HOUSE_DITHER_TRANSPARENT_DISTANCE = 2f;

		private float CAMERA_COLLISION_MOVE_SPEED = 0.6f;

		private bool _isHouseDitherEnable;

		private const global::DG.Tweening.Ease EASE_BASIC = global::DG.Tweening.Ease.OutQuad;

		public FieldCameraStateBase(FieldCamera owner)
		{
			_owner = owner;
			addDistanceRatioConfig = global::Sekai.ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
			moveLookAtRatioConfig = global::Sekai.ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
		}

		public abstract void ResetCameraSetting();

		public abstract void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta);

		public abstract void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta);

		public abstract void OnPinch(float distance);

		protected void MoveLookAt(global::UnityEngine.Vector2 delta)
		{
			global::UnityEngine.Camera viewCamera = _owner.ViewCamera;
			global::UnityEngine.Vector3 forward = viewCamera.transform.forward;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0f * (forward.y * 0f))) > 1E-05f)
			{
				float num = forward.x / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0f * (forward.y * 0f)));
				float num2 = forward.y * 0f / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0f * (forward.y * 0f)));
				num3 = forward.z / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + forward.y * 0f * (forward.y * 0f)));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num5 = global::UnityEngine.Vector3.zero.x;
				num4 = global::UnityEngine.Vector3.zero.y;
				num3 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Vector3 right = viewCamera.transform.right;
			FieldCamera owner = _owner;
			FieldCameraModel model = owner.Model;
			CameraSetting setting = owner.Setting;
			if (setting is null)
			{
				throw new global::System.NullReferenceException();
			}
			float distance = model.Distance;
			float distance2 = setting.distance;
			float x = model.LookAt.x;
			float y = model.LookAt.y;
			float z = model.LookAt.z;
			model.LookAt = new global::UnityEngine.Vector3
			{
				x = x + (num5 * delta.y + right.x * delta.x) * (distance / distance2),
				y = y + (num4 * delta.y + right.y * delta.x) * (distance / distance2),
				z = (delta.y * num3 + delta.x * right.z) * (distance / distance2) + z
			};
		}

		protected void ClampCameraLookAtToFloorBounds()
		{
			ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
			_owner.Model.LookAt = currentSite.SiteModel.ClampToFloorBounds(_owner.Model.LookAt);
		}

		protected void AddDistance(float delta)
		{
			FieldCameraModel model = _owner.Model;
			float distance = model.Distance;
			float minDistance = model.MinDistance;
			float maxDistance = model.MaxDistance;
			model.Distance = ((distance + delta < minDistance) ? minDistance : ((!(distance + delta > maxDistance)) ? (distance + delta) : maxDistance));
		}

		protected void DoTweenRotate(global::UnityEngine.Vector2 rotation, float duration)
		{
			if (!global::CP.GameObjectUtility.IsNull(_owner.Model.CurrentAction))
			{
				KillTween();
			}
			FieldCameraModel model = _owner.Model;
			float yaw = model.Yaw;
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(model.Pitch, 360f);
			float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(yaw, 360f);
			global::UnityEngine.Vector2 start = new global::UnityEngine.Vector2
			{
				x = ((((!(num > 180f)) ? num : (num + -360f)) < -180f) ? (((!(num > 180f)) ? num : (num + -360f)) + 360f) : ((!(num > 180f)) ? num : (num + -360f))),
				y = ((((!(num2 > 180f)) ? num2 : (num2 + -360f)) < -180f) ? (((!(num2 > 180f)) ? num2 : (num2 + -360f)) + 360f) : ((!(num2 > 180f)) ? num2 : (num2 + -360f)))
			};
			float num3 = global::ReSekai.Decompiler.NativeImports.fmodf(rotation.x, 360f);
			float num4 = global::ReSekai.Decompiler.NativeImports.fmodf(rotation.y, 360f);
			float num5 = global::ReSekai.Decompiler.NativeImports.fmodf(((((!(num3 > 180f)) ? num3 : (num3 + -360f)) < -180f) ? (((!(num3 > 180f)) ? num3 : (num3 + -360f)) + 360f) : ((!(num3 > 180f)) ? num3 : (num3 + -360f))) - ((((!(num > 180f)) ? num : (num + -360f)) < -180f) ? (((!(num > 180f)) ? num : (num + -360f)) + 360f) : ((!(num > 180f)) ? num : (num + -360f))), 360f);
			float num6 = global::ReSekai.Decompiler.NativeImports.fmodf(((((!(num4 > 180f)) ? num4 : (num4 + -360f)) < -180f) ? (((!(num4 > 180f)) ? num4 : (num4 + -360f)) + 360f) : ((!(num4 > 180f)) ? num4 : (num4 + -360f))) - ((((!(num2 > 180f)) ? num2 : (num2 + -360f)) < -180f) ? (((!(num2 > 180f)) ? num2 : (num2 + -360f)) + 360f) : ((!(num2 > 180f)) ? num2 : (num2 + -360f))), 360f);
			_owner.Model.CurrentAction = global::DG.Tweening.DOTween.To(() => start, SetRotate, new global::UnityEngine.Vector2
			{
				x = ((((!(num > 180f)) ? num : (num + -360f)) < -180f) ? (((!(num > 180f)) ? num : (num + -360f)) + 360f) : ((!(num > 180f)) ? num : (num + -360f))) + ((((!(num5 > 180f)) ? num5 : (num5 + -360f)) < -180f) ? (((!(num5 > 180f)) ? num5 : (num5 + -360f)) + 360f) : ((!(num5 > 180f)) ? num5 : (num5 + -360f))),
				y = ((((!(num2 > 180f)) ? num2 : (num2 + -360f)) < -180f) ? (((!(num2 > 180f)) ? num2 : (num2 + -360f)) + 360f) : ((!(num2 > 180f)) ? num2 : (num2 + -360f))) + ((((!(num6 > 180f)) ? num6 : (num6 + -360f)) < -180f) ? (((!(num6 > 180f)) ? num6 : (num6 + -360f)) + 360f) : ((!(num6 > 180f)) ? num6 : (num6 + -360f)))
			}, duration).SetEase(global::DG.Tweening.Ease.OutQuad);
		}

		protected void DoMoveAndRotate(global::UnityEngine.Vector3 to, global::UnityEngine.Vector2 toRotate, float duration)
		{
			if (!global::CP.GameObjectUtility.IsNull(_owner.Model.CurrentAction))
			{
				KillTween();
			}
			global::UnityEngine.Vector3 prevLockAt = _owner.Model.LookAt;
			_owner.Model.CurrentAction = global::DG.Tweening.DOTween.Sequence().Append(global::DG.Tweening.DOTween.To(() => prevLockAt, (global::UnityEngine.Vector3 value) =>
			{
				_owner.Model.LookAt = value;
			}, to, duration).SetEase(global::DG.Tweening.Ease.OutQuad)).Join(global::DG.Tweening.DOTween.To(() =>
			{
				FieldCameraModel model = _owner.Model;
				float yaw = model.Yaw;
				float pitch = model.Pitch;
				return new global::UnityEngine.Vector2
				{
					x = pitch,
					y = yaw
				};
			}, SetRotate, toRotate, duration).SetEase(global::DG.Tweening.Ease.OutQuad));
		}

		protected internal void DoTweenCameraSetting(global::UnityEngine.Vector3 to, global::UnityEngine.Vector2 toRotate, float toFov, float distance, float duration, global::DG.Tweening.Ease animationCurve, global::System.Action onCompleted = null)
		{
			if (!global::CP.GameObjectUtility.IsNull(_owner.Model.CurrentAction))
			{
				KillTween();
			}
			global::UnityEngine.Vector3 prevLockAt = _owner.Model.LookAt;
			float prevFov = _owner.ViewCamera.fieldOfView;
			FieldCameraModel model = _owner.Model;
			float prevDistance = model.Distance;
			float yaw = model.Yaw;
			float pitch = model.Pitch;
			global::UnityEngine.Vector2 prevEuler = new global::UnityEngine.Vector2
			{
				x = pitch,
				y = yaw
			};
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(toRotate.x - pitch, 360f);
			float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(toRotate.y - yaw, 360f);
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = sequence.Append(global::DG.Tweening.DOTween.To(() => prevLockAt, (global::UnityEngine.Vector3 value) =>
			{
				_owner.Model.LookAt = value;
			}, to, duration).SetEase(animationCurve)).Join(global::DG.Tweening.DOTween.To(() => prevFov, (float value) =>
			{
				_owner.ViewCamera.fieldOfView = value;
			}, toFov, duration).SetEase(animationCurve)).Join(global::DG.Tweening.DOTween.To(() => prevEuler, SetRotate, new global::UnityEngine.Vector2
			{
				x = ((((!(num > 180f)) ? num : (num + -360f)) < -180f) ? (((!(num > 180f)) ? num : (num + -360f)) + 360f) : ((!(num > 180f)) ? num : (num + -360f))) + pitch,
				y = ((((!(num2 > 180f)) ? num2 : (num2 + -360f)) < -180f) ? (((!(num2 > 180f)) ? num2 : (num2 + -360f)) + 360f) : ((!(num2 > 180f)) ? num2 : (num2 + -360f))) + yaw
			}, duration).SetEase(animationCurve))
				.Join(global::DG.Tweening.DOTween.To(() => prevDistance, (float value) =>
				{
					_owner.Model.Distance = value;
				}, distance, duration).SetEase(animationCurve))
				.OnComplete(() =>
				{
					onCompleted?.Invoke();
				});
			_owner.Model.CurrentAction = sequence;
		}

		private global::UnityEngine.Vector2 GetToRotation(global::UnityEngine.Vector2 from, global::UnityEngine.Vector2 to)
		{
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(to.x - from.x, 360f);
			float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(to.y - from.y, 360f);
			return new global::UnityEngine.Vector2
			{
				x = from.x + ((((!(num > 180f)) ? num : (num + -360f)) < -180f) ? (((!(num > 180f)) ? num : (num + -360f)) + 360f) : ((!(num > 180f)) ? num : (num + -360f))),
				y = from.y + ((((!(num2 > 180f)) ? num2 : (num2 + -360f)) < -180f) ? (((!(num2 > 180f)) ? num2 : (num2 + -360f)) + 360f) : ((!(num2 > 180f)) ? num2 : (num2 + -360f)))
			};
		}

		private global::UnityEngine.Vector2 ConvertAngle180(global::UnityEngine.Vector2 angle)
		{
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(angle.x, 360f);
			float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(angle.y, 360f);
			return new global::UnityEngine.Vector2
			{
				x = ((((!(num > 180f)) ? num : (num + -360f)) < -180f) ? (((!(num > 180f)) ? num : (num + -360f)) + 360f) : ((!(num > 180f)) ? num : (num + -360f))),
				y = ((((!(num2 > 180f)) ? num2 : (num2 + -360f)) < -180f) ? (((!(num2 > 180f)) ? num2 : (num2 + -360f)) + 360f) : ((!(num2 > 180f)) ? num2 : (num2 + -360f)))
			};
		}

		protected internal void DoTweenCameraSetting(global::UnityEngine.Vector3 to, global::UnityEngine.Vector2 toRotate, float toFov, float distance, float duration, global::System.Action onCompleted = null)
		{
			if (!global::CP.GameObjectUtility.IsNull(_owner.Model.CurrentAction))
			{
				KillTween();
			}
			global::UnityEngine.Vector3 prevLockAt = _owner.Model.LookAt;
			float prevFov = _owner.ViewCamera.fieldOfView;
			FieldCameraModel model = _owner.Model;
			float prevDistance = model.Distance;
			float yaw = model.Yaw;
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(model.Pitch, 360f);
			float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(yaw, 360f);
			global::UnityEngine.Vector2 prevEuler = new global::UnityEngine.Vector2
			{
				x = ((((!(num > 180f)) ? num : (num + -360f)) < -180f) ? (((!(num > 180f)) ? num : (num + -360f)) + 360f) : ((!(num > 180f)) ? num : (num + -360f))),
				y = ((((!(num2 > 180f)) ? num2 : (num2 + -360f)) < -180f) ? (((!(num2 > 180f)) ? num2 : (num2 + -360f)) + 360f) : ((!(num2 > 180f)) ? num2 : (num2 + -360f)))
			};
			float num3 = global::ReSekai.Decompiler.NativeImports.fmodf(toRotate.x - ((((!(num > 180f)) ? num : (num + -360f)) < -180f) ? (((!(num > 180f)) ? num : (num + -360f)) + 360f) : ((!(num > 180f)) ? num : (num + -360f))), 360f);
			float num4 = global::ReSekai.Decompiler.NativeImports.fmodf(toRotate.y - ((((!(num2 > 180f)) ? num2 : (num2 + -360f)) < -180f) ? (((!(num2 > 180f)) ? num2 : (num2 + -360f)) + 360f) : ((!(num2 > 180f)) ? num2 : (num2 + -360f))), 360f);
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = sequence.Append(global::DG.Tweening.DOTween.To(() => prevLockAt, (global::UnityEngine.Vector3 value) =>
			{
				_owner.Model.LookAt = value;
			}, to, duration).SetEase(global::DG.Tweening.Ease.OutQuad)).Join(global::DG.Tweening.DOTween.To(() => prevFov, (float value) =>
			{
				_owner.ViewCamera.fieldOfView = value;
			}, toFov, duration).SetEase(global::DG.Tweening.Ease.OutQuad)).Join(global::DG.Tweening.DOTween.To(() => prevEuler, SetRotate, new global::UnityEngine.Vector2
			{
				x = ((((!(num > 180f)) ? num : (num + -360f)) < -180f) ? (((!(num > 180f)) ? num : (num + -360f)) + 360f) : ((!(num > 180f)) ? num : (num + -360f))) + ((((!(num3 > 180f)) ? num3 : (num3 + -360f)) < -180f) ? (((!(num3 > 180f)) ? num3 : (num3 + -360f)) + 360f) : ((!(num3 > 180f)) ? num3 : (num3 + -360f))),
				y = ((((!(num2 > 180f)) ? num2 : (num2 + -360f)) < -180f) ? (((!(num2 > 180f)) ? num2 : (num2 + -360f)) + 360f) : ((!(num2 > 180f)) ? num2 : (num2 + -360f))) + ((((!(num4 > 180f)) ? num4 : (num4 + -360f)) < -180f) ? (((!(num4 > 180f)) ? num4 : (num4 + -360f)) + 360f) : ((!(num4 > 180f)) ? num4 : (num4 + -360f)))
			}, duration).SetEase(global::DG.Tweening.Ease.OutQuad))
				.Join(global::DG.Tweening.DOTween.To(() => prevDistance, (float value) =>
				{
					_owner.Model.Distance = value;
				}, distance, duration).SetEase(global::DG.Tweening.Ease.OutQuad))
				.OnComplete(() =>
				{
					onCompleted?.Invoke();
				});
			_owner.Model.CurrentAction = sequence;
		}

		protected internal void SetRotate(global::UnityEngine.Vector2 value)
		{
			FieldCameraModel model = _owner.Model;
			model.Yaw = value.y;
			model.Pitch = value.x;
		}

		protected void UpdateHouseDither()
		{
			HouseView houseView = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView();
			if (!(houseView == null))
			{
				houseView.UpdateDitherAlpha(_owner.ViewCamera);
			}
		}

		protected void UpdateCameraCollision(float modelMinDistance)
		{
			FieldCameraModel model = _owner.Model;
			float yaw = model.Yaw;
			float pitch = model.Pitch;
			float x = model.LookAt.x;
			global::UnityEngine.Vector3 lookAt = model.LookAt;
			float y = model.LookAt.y;
			float z = model.LookAt.z;
			float x2 = model.Offset.x;
			float y2 = model.Offset.y;
			float z2 = model.Offset.z;
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(pitch, yaw, 0f);
			float distance = _owner.Model.Distance;
			global::UnityEngine.Vector3 vector = quaternion * new global::UnityEngine.Vector3
			{
				z = -distance
			};
			float z3;
			float y3;
			float x3;
			if ((float)global::System.Math.Sqrt((z + z2 + vector.z - z) * (z + z2 + vector.z - z) + ((x + x2 + vector.x - x) * (x + x2 + vector.x - x) + (y + y2 + vector.y - y) * (y + y2 + vector.y - y))) > 1E-05f)
			{
				float num = (x + x2 + vector.x - x) / (float)global::System.Math.Sqrt((z + z2 + vector.z - z) * (z + z2 + vector.z - z) + ((x + x2 + vector.x - x) * (x + x2 + vector.x - x) + (y + y2 + vector.y - y) * (y + y2 + vector.y - y)));
				float num2 = (y + y2 + vector.y - y) / (float)global::System.Math.Sqrt((z + z2 + vector.z - z) * (z + z2 + vector.z - z) + ((x + x2 + vector.x - x) * (x + x2 + vector.x - x) + (y + y2 + vector.y - y) * (y + y2 + vector.y - y)));
				z3 = (z + z2 + vector.z - z) / (float)global::System.Math.Sqrt((z + z2 + vector.z - z) * (z + z2 + vector.z - z) + ((x + x2 + vector.x - x) * (x + x2 + vector.x - x) + (y + y2 + vector.y - y) * (y + y2 + vector.y - y)));
				y3 = num2;
				x3 = num;
			}
			else
			{
				x3 = global::UnityEngine.Vector3.zero.x;
				y3 = global::UnityEngine.Vector3.zero.y;
				z3 = global::UnityEngine.Vector3.zero.z;
			}
			if (global::UnityEngine.Physics.Raycast(layerMask: 1 << global::UnityEngine.LayerMask.NameToLayer("MysekaiNavMeshBuildTarget"), origin: lookAt, direction: new global::UnityEngine.Vector3
			{
				x = x3,
				y = y3,
				z = z3
			}, hitInfo: out var hitInfo, maxDistance: (float)global::System.Math.Sqrt((z + z2 + vector.z - z) * (z + z2 + vector.z - z) + ((x + x2 + vector.x - x) * (x + x2 + vector.x - x) + (y + y2 + vector.y - y) * (y + y2 + vector.y - y)))))
			{
				global::UnityEngine.RaycastHit raycastHit = hitInfo;
				if (raycastHit.transform.gameObject.layer == global::UnityEngine.LayerMask.NameToLayer("MysekaiNavMeshBuildTarget"))
				{
					float distance2 = raycastHit.distance;
					global::UnityEngine.Vector3 vector2 = quaternion * new global::UnityEngine.Vector3
					{
						z = -((!(distance2 + -0.1f > modelMinDistance)) ? modelMinDistance : (distance2 + -0.1f))
					};
					global::UnityEngine.Transform transform = _owner.ViewCamera.transform;
					global::UnityEngine.Vector3 position = _owner.ViewCamera.transform.position;
					float cAMERA_COLLISION_MOVE_SPEED = CAMERA_COLLISION_MOVE_SPEED;
					global::UnityEngine.Vector3 position2 = default;
					float x4 = position.x;
					float num3 = x + x2 + vector2.x - position.x;
					float num8;
					if (!(cAMERA_COLLISION_MOVE_SPEED < 0f))
					{
						float num4 = 1f;
						float num5 = cAMERA_COLLISION_MOVE_SPEED;
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
					}
					else
					{
						num8 = 0f;
					}
					position2.x = x4 + num3 * num8;
					float y4 = position.y;
					float num9 = y + y2 + vector2.y - position.y;
					float num14;
					if (!(cAMERA_COLLISION_MOVE_SPEED < 0f))
					{
						float num10 = 1f;
						float num11 = cAMERA_COLLISION_MOVE_SPEED;
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
						uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
					}
					else
					{
						num14 = 0f;
					}
					position2.y = y4 + num9 * num14;
					float z4 = position.z;
					float num15 = z + z2 + vector2.z - position.z;
					float num20;
					if (!(cAMERA_COLLISION_MOVE_SPEED < 0f))
					{
						float num16 = 1f;
						float num17 = cAMERA_COLLISION_MOVE_SPEED;
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
						uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
					}
					else
					{
						num20 = 0f;
					}
					position2.z = z4 + num15 * num20;
					transform.position = position2;
				}
				else
				{
					MoveCameraToDesiredPosition(new global::UnityEngine.Vector3
					{
						x = x + x2 + vector.x,
						y = y + y2 + vector.y,
						z = z + z2 + vector.z
					});
				}
			}
			else
			{
				MoveCameraToDesiredPosition(new global::UnityEngine.Vector3
				{
					x = x + x2 + vector.x,
					y = y + y2 + vector.y,
					z = z + z2 + vector.z
				});
			}
		}

		private void MoveCameraToDesiredPosition(global::UnityEngine.Vector3 desiredCameraPosition)
		{
			global::UnityEngine.Transform transform = _owner.ViewCamera.transform;
			global::UnityEngine.Vector3 position = _owner.ViewCamera.transform.position;
			float cAMERA_COLLISION_MOVE_SPEED = CAMERA_COLLISION_MOVE_SPEED;
			global::UnityEngine.Vector3 position2 = default;
			float x = position.x;
			float num = desiredCameraPosition.x - position.x;
			float num6;
			if (!(cAMERA_COLLISION_MOVE_SPEED < 0f))
			{
				float num2 = 1f;
				float num3 = cAMERA_COLLISION_MOVE_SPEED;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				num6 = 0f;
			}
			position2.x = x + num * num6;
			float y = position.y;
			float num7 = desiredCameraPosition.y - position.y;
			float num12;
			if (!(cAMERA_COLLISION_MOVE_SPEED < 0f))
			{
				float num8 = 1f;
				float num9 = cAMERA_COLLISION_MOVE_SPEED;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
			}
			else
			{
				num12 = 0f;
			}
			position2.y = y + num7 * num12;
			float z = position.z;
			float num13 = desiredCameraPosition.z - position.z;
			float num18;
			if (!(cAMERA_COLLISION_MOVE_SPEED < 0f))
			{
				float num14 = 1f;
				float num15 = cAMERA_COLLISION_MOVE_SPEED;
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
			}
			else
			{
				num18 = 0f;
			}
			position2.z = z + num13 * num18;
			transform.position = position2;
		}

		protected void ResetHouseDither(bool forceReset = false)
		{
			if (_isHouseDitherEnable | forceReset)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView().ResetHouseDither();
				_isHouseDitherEnable = false;
			}
		}

		private void KillTween()
		{
			DG.Tweening.Tween currentAction = _owner.Model.CurrentAction;
			if (currentAction != null && currentAction.IsActive())
			{
				currentAction.Kill();
				_owner.Model.CurrentAction = null;
			}
		}
	}
}
