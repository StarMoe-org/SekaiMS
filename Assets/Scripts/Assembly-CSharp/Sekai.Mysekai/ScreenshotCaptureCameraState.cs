using System;
using CP;
using Sekai.FSM;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class ScreenshotCaptureCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private readonly FieldCameraModel _model;

		private readonly float _minPitchAtMaxZoomFrom = 8f;

		private readonly float _minPitchAtMaxZoomTo = 24f;

		private readonly float _gesturedMinDistance = 4.5f;

		public ScreenshotCaptureCameraState(FieldCamera camera)
			: base(camera)
		{
			_model = new FieldCameraModel(camera.Model);
			FieldCameraModel model = _owner.Model;
			FieldCameraModel model2 = _model;
			if (model2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float minPitch = model.MinPitch;
			float maxPitch = model.MaxPitch;
			model2.MinPitch = minPitch;
			model2.MaxPitch = maxPitch;
			model2.Offset = model.Offset;
		}

		public void OnEnter()
		{
			FieldCamera owner = _owner;
			owner.SetLock(isLock: false);
			FieldCameraModel model = _model;
			FieldCameraModel model2 = owner.Model;
			if (model2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float minDistance = model.MinDistance;
			float maxDistance = model.MaxDistance;
			model2.MinDistance = minDistance;
			model2.MaxDistance = maxDistance;
			float minPitch = model.MinPitch;
			float maxPitch = model.MaxPitch;
			model2.MinPitch = minPitch;
			model2.MaxPitch = maxPitch;
			model2.Offset = model.Offset;
			PlayerAvatarPresenter followPlayer = GetFollowPlayer();
			if (followPlayer != null)
			{
				followPlayer.SetVisible(isVisible: true);
				_owner.Model.LookAt = followPlayer.Position;
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.HideObstacleListIfNeeded(global::Sekai.Mysekai.Site.SiteObjectManager.HideMode.None);
			}
			else
			{
				global::CP.LogUtility.LogError("Follow player not found.");
			}
		}

		public void OnExit()
		{
			FieldCameraModel model = _owner.Model;
			FieldCameraModel model2 = _model;
			if (model2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			model2.LookAt = model.LookAt;
			FieldCameraModel model3 = _owner.Model;
			FieldCameraModel model4 = _model;
			model4.Distance = model3.Distance;
			float yaw = model3.Yaw;
			float pitch = model3.Pitch;
			model4.Yaw = yaw;
			model4.Pitch = pitch;
		}

		public void OnUpdate()
		{
			PlayerAvatarPresenter followPlayer = GetFollowPlayer();
			if (followPlayer != null)
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				FieldCameraModel model = _owner.Model;
				float x = model.LookAt.x;
				float y = model.LookAt.y;
				float z = model.LookAt.z;
				global::UnityEngine.Vector3 position = followPlayer.GetViewTransform().transform.position;
				global::UnityEngine.Vector3 lookAt = default;
				float num = position.x - x;
				float num7;
				if (!(deltaTime / (1f / 60f) * 0.1f < 0f))
				{
					float num2 = deltaTime / (1f / 60f) * 0.1f;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				lookAt.x = x + num * num7;
				float num8 = position.y - y;
				float num14;
				if (!(deltaTime / (1f / 60f) * 0.1f < 0f))
				{
					float num9 = deltaTime / (1f / 60f) * 0.1f;
					float num10 = 1f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = 0f;
				}
				lookAt.y = y + num8 * num14;
				float num20;
				if (!(deltaTime / (1f / 60f) * 0.1f < 0f))
				{
					float num15 = deltaTime / (1f / 60f) * 0.1f;
					float num16 = 1f;
					float num17 = num15;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
				}
				else
				{
					num20 = 0f;
				}
				lookAt.z = z + num20 * (position.z - z);
				model.LookAt = lookAt;
			}
			FieldCameraModel model2 = _owner.Model;
			float minDistance = model2.MinDistance;
			float maxDistance = model2.MaxDistance;
			float num21;
			if (minDistance == maxDistance)
			{
				num21 = 0f;
			}
			else
			{
				float distance = model2.Distance;
				if ((distance - minDistance) / (maxDistance - minDistance) < 0f)
				{
					num21 = 0f;
				}
				else
				{
					float num22 = (distance - minDistance) / (maxDistance - minDistance);
					float num23 = 1f;
					float num24 = num22;
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					num21 = ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 < num23)) ? num23 : num24))))));
				}
			}
			float x2 = model2.LookAtBounds.center.x;
			float z2 = model2.LookAtBounds.center.z;
			float x3 = model2.LookAtBounds.extents.x;
			float z3 = model2.LookAtBounds.extents.z;
			float x4 = model2.MaxLookAtBounds.center.x;
			float z4 = model2.MaxLookAtBounds.center.z;
			float x5 = model2.MaxLookAtBounds.extents.x;
			float z5 = model2.MaxLookAtBounds.extents.z;
			float x6 = model2.LookAt.x;
			float z6 = model2.LookAt.z;
			global::UnityEngine.Vector3 lookAt2 = model2.LookAt;
			float num27 = x4 - x5;
			float num28 = num21;
			float num29 = 0f;
			float num30 = num28;
			uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
			uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
			float x7;
			if (!(x6 < num27 + ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 & num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 > num29)) ? num29 : num30)))))) * (x2 - x3 - (x4 - x5))))
			{
				float num33 = x4 + x5;
				float num34 = num21;
				float num35 = 0f;
				float num36 = num34;
				uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
				if (x6 > num33 + ((num36 == num35) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 & num38)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : ((!(num36 > num35)) ? num35 : num36)))))) * (x2 + x3 - (x4 + x5)))
				{
					float num39 = x4 + x5;
					float num40 = num21;
					float num41 = 0f;
					float num42 = num40;
					uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
					uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
					x7 = num39 + ((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 & num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : ((!(num42 > num41)) ? num41 : num42)))))) * (x2 + x3 - (x4 + x5));
				}
				else
				{
					x7 = x6;
				}
			}
			else
			{
				float num45 = x4 - x5;
				float num46 = num21;
				float num47 = 0f;
				float num48 = num46;
				uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
				uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
				x7 = num45 + ((num48 == num47) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 & num50)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : ((!(num48 > num47)) ? num47 : num48)))))) * (x2 - x3 - (x4 - x5));
			}
			lookAt2.x = x7;
			model2.LookAt = lookAt2;
			global::UnityEngine.Vector3 lookAt3 = model2.LookAt;
			float num51 = z4 - z5;
			float num52 = num21;
			float num53 = 0f;
			float num54 = num52;
			uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num54);
			uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
			float z7;
			if (!(z6 < num51 + ((num54 == num53) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 & num56)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : ((!(num54 > num53)) ? num53 : num54)))))) * (z2 - z3 - (z4 - z5))))
			{
				float num57 = z4 + z5;
				float num58 = num21;
				float num59 = 0f;
				float num60 = num58;
				uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
				uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
				if (z6 > num57 + ((num60 == num59) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 & num62)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : ((!(num60 > num59)) ? num59 : num60)))))) * (z2 + z3 - (z4 + z5)))
				{
					float num63 = z4 + z5;
					float num64 = num21;
					float num65 = 0f;
					float num66 = num64;
					uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(num66);
					uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(num65);
					z7 = num63 + ((num66 == num65) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 & num68)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : ((!(num66 > num65)) ? num65 : num66)))))) * (z2 + z3 - (z4 + z5));
				}
				else
				{
					z7 = z6;
				}
			}
			else
			{
				float num69 = z4 - z5;
				float num70 = num21;
				float num71 = 0f;
				float num72 = num70;
				uint num73 = (uint)global::System.BitConverter.SingleToInt32Bits(num72);
				uint num74 = (uint)global::System.BitConverter.SingleToInt32Bits(num71);
				z7 = num69 + ((num72 == num71) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 & num74)) : (((num73 & 0x7FFFFFFF) > 2139095040 && (num73 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040 && (num74 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : ((!(num72 > num71)) ? num71 : num72)))))) * (z2 - z3 - (z4 - z5));
			}
			lookAt3.z = z7;
			model2.LookAt = lookAt3;
			_owner.UpdatePosition();
			FieldCamera owner = _owner;
			global::UnityEngine.Camera viewCamera = owner.ViewCamera;
			FieldCameraModel model3 = owner.Model;
			global::UnityEngine.Transform transform = viewCamera.transform;
			if (transform is null)
			{
				throw new global::System.NullReferenceException();
			}
			float z8 = model3.LookAt.z;
			float z9 = model3.Offset.z;
			float x8 = model3.LookAt.x;
			float y2 = model3.LookAt.y;
			float x9 = model3.Offset.x;
			float y3 = model3.Offset.y;
			transform.LookAt(new global::UnityEngine.Vector3
			{
				x = x8 + x9,
				y = y2 + y3,
				z = z8 + z9
			});
			UpdateHouseDither();
		}

		private global::UnityEngine.Vector2 GetInterpolatedTrackingRange(float minAtMinZoom, float minAtMaxZoom, float maxAtMinZoom, float maxAtMaxZoom, float t)
		{
			global::UnityEngine.Vector2 result = default;
			float num = minAtMinZoom - minAtMaxZoom;
			float num5;
			if (!(t < 0f))
			{
				float num2 = 1f;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num5 = ((t == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(t < num2)) ? num2 : t))))));
			}
			else
			{
				num5 = 0f;
			}
			result.x = num * num5 + minAtMaxZoom;
			float num6 = maxAtMinZoom - maxAtMaxZoom;
			float num10;
			if (!(t < 0f))
			{
				float num7 = 1f;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				num10 = ((t == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(t < num7)) ? num7 : t))))));
			}
			else
			{
				num10 = 0f;
			}
			result.y = num6 * num10 + maxAtMaxZoom;
			return result;
		}

		private PlayerAvatarPresenter GetFollowPlayer()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance?.Player;
		}

		public override void ResetCameraSetting()
		{
		}

		public override void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
			_owner.UpdateAngle(delta.x, delta.y);
			FieldCameraModel model = _owner.Model;
			float minPitchAtMaxZoomFrom = _minPitchAtMaxZoomFrom;
			float minPitchAtMaxZoomTo = _minPitchAtMaxZoomTo;
			float num;
			if (minPitchAtMaxZoomFrom == minPitchAtMaxZoomTo)
			{
				num = 0f;
			}
			else
			{
				float pitch = model.Pitch;
				if ((pitch - minPitchAtMaxZoomFrom) / (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) < 0f)
				{
					num = 0f;
				}
				else
				{
					float num2 = (pitch - minPitchAtMaxZoomFrom) / (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom);
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
			}
			FieldCameraModel model2 = _model;
			float gesturedMinDistance = _gesturedMinDistance;
			float maxDistance = model.MaxDistance;
			float distance = model2.Distance;
			float num7 = num;
			float num8 = 0f;
			float num9 = num7;
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			float distance2;
			if (gesturedMinDistance + ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9)))))) * (maxDistance - gesturedMinDistance) < distance)
			{
				float num12 = num;
				float num13 = 0f;
				float num14 = num12;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				distance2 = gesturedMinDistance + ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 > num13)) ? num13 : num14)))))) * (maxDistance - gesturedMinDistance);
			}
			else
			{
				distance2 = distance;
			}
			model.Distance = distance2;
		}

		public override void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
			float num = addDistanceRatioConfig;
			if (CanSwitchToFpsMode(num * -distance))
			{
				_owner.ChangeState(CameraStateType.ScreenshotCaptureFPS);
				return;
			}
			FieldCameraModel model = _owner.Model;
			float distance2 = model.Distance;
			float minDistance = model.MinDistance;
			float maxDistance = model.MaxDistance;
			_model.Distance = ((num * -distance + distance2 < minDistance) ? minDistance : ((!(num * -distance + distance2 > maxDistance)) ? (num * -distance + distance2) : maxDistance));
			model.Distance = ((num * -distance + distance2 < minDistance) ? minDistance : ((!(num * -distance + distance2 > maxDistance)) ? (num * -distance + distance2) : maxDistance));
			float gesturedMinDistance = _gesturedMinDistance;
			float num2;
			if (gesturedMinDistance == maxDistance)
			{
				num2 = 0f;
			}
			else if ((((num * -distance + distance2 < minDistance) ? minDistance : ((!(num * -distance + distance2 > maxDistance)) ? (num * -distance + distance2) : maxDistance)) - gesturedMinDistance) / (maxDistance - gesturedMinDistance) < 0f)
			{
				num2 = 0f;
			}
			else
			{
				float num3 = (((num * -distance + distance2 < minDistance) ? minDistance : ((!(num * -distance + distance2 > maxDistance)) ? (num * -distance + distance2) : maxDistance)) - gesturedMinDistance) / (maxDistance - gesturedMinDistance);
				float num4 = 1f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num2 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
			}
			float minPitchAtMaxZoomFrom = _minPitchAtMaxZoomFrom;
			float minPitchAtMaxZoomTo = _minPitchAtMaxZoomTo;
			float[] array = new float[3];
			int num8 = array.Length;
			float num9 = moveLookAtRatioConfig;
			float num10 = num2;
			float num11 = 0f;
			float num12 = num10;
			uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
			array[0] = minPitchAtMaxZoomFrom + ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 > num11)) ? num11 : num12)))))) * (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) - num9;
			float num15 = (array[1] = _minPitchAtMaxZoomFrom);
			FieldCameraModel model2 = _model;
			array[2] = model2.MinPitch;
			float num21;
			if (num8 < 2)
			{
				float num16 = num2;
				float num17 = 0f;
				float num18 = num16;
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				num21 = minPitchAtMaxZoomFrom + ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 & num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 > num17)) ? num17 : num18)))))) * (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) - num9;
			}
			else if ((long)(uint)num8 == 2L)
			{
				float num22 = num2;
				float num23 = 0f;
				float num24 = num22;
				uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
				float num27;
				if (num15 > minPitchAtMaxZoomFrom + ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 > num23)) ? num23 : num24)))))) * (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) - num9)
				{
					num27 = num15;
				}
				else
				{
					float num28 = num2;
					float num29 = 0f;
					float num30 = num28;
					uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
					num27 = minPitchAtMaxZoomFrom + ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 & num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 > num29)) ? num29 : num30)))))) * (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) - num9;
				}
				num21 = num27;
			}
			else
			{
				long num33 = (uint)num8 + -2L;
				float num34 = num2;
				float num35 = 0f;
				float num36 = num34;
				uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
				float num39;
				if (num15 > minPitchAtMaxZoomFrom + ((num36 == num35) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 & num38)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : ((!(num36 > num35)) ? num35 : num36)))))) * (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) - num9)
				{
					num39 = num15;
				}
				else
				{
					float num40 = num2;
					float num41 = 0f;
					float num42 = num40;
					uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
					uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
					num39 = minPitchAtMaxZoomFrom + ((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 & num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : ((!(num42 > num41)) ? num41 : num42)))))) * (minPitchAtMaxZoomTo - minPitchAtMaxZoomFrom) - num9;
				}
				float num45 = num39;
				long num46 = num33;
				long num47 = 0L;
				float num48;
				while (true)
				{
					num48 = array[(nint)(num47 + 2L)];
					if (num46 == 1L)
					{
						break;
					}
					long num49 = num47 + 1L;
					long num50 = num46 + -1L;
					num45 = ((!(num48 > num45)) ? num45 : num48);
					num46 = num50;
					num47 = num49;
				}
				num21 = ((!(num48 > num45)) ? num45 : num48);
			}
			FieldCameraModel model3 = _owner.Model;
			float pitch = model3.Pitch;
			float maxPitch = model2.MaxPitch;
			model3.Pitch = ((pitch < num21) ? num21 : ((!(pitch > maxPitch)) ? pitch : maxPitch));
		}

		private bool CanSwitchToFpsMode(float value)
		{
			FieldCameraModel model = _owner.Model;
			float distance = model.Distance;
			float minDistance = model.MinDistance;
			return value < 0f && global::System.Math.Abs(distance - minDistance) < float.Epsilon;
		}
	}
}
