using System;
using CP;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class PreSiteMoveActionCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		private readonly FieldCameraModel _model;

		public PreSiteMoveActionCameraState(FieldCamera camera)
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
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
			PlayerAvatarPresenter followPlayer = GetFollowPlayer();
			if (!global::CP.GameObjectUtility.IsNull(followPlayer))
			{
				FieldCameraModel model = _owner.Model;
				if (followPlayer == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = model.LookAt.x;
				float y = model.LookAt.y;
				float z = model.LookAt.z;
				global::UnityEngine.Vector3 position = followPlayer.GetViewTransform().transform.position;
				model.LookAt = new global::UnityEngine.Vector3
				{
					x = x + (position.x - x) * 0.1f,
					y = y + (position.y - y) * 0.1f,
					z = z + (position.z - z) * 0.1f
				};
			}
			FieldCameraModel model2 = _owner.Model;
			float minDistance = model2.MinDistance;
			float maxDistance = model2.MaxDistance;
			float num;
			if (minDistance == maxDistance)
			{
				num = 0f;
			}
			else
			{
				float distance = model2.Distance;
				if ((distance - minDistance) / (maxDistance - minDistance) < 0f)
				{
					num = 0f;
				}
				else
				{
					float num2 = (distance - minDistance) / (maxDistance - minDistance);
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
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
			global::UnityEngine.Vector3 lookAt = model2.LookAt;
			float num7 = x4 - x5;
			float num8 = num;
			float num9 = 0f;
			float num10 = num8;
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
			uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			float x7;
			if (!(x6 < num7 + ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 > num9)) ? num9 : num10)))))) * (x2 - x3 - (x4 - x5))))
			{
				float num13 = x4 + x5;
				float num14 = num;
				float num15 = 0f;
				float num16 = num14;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				if (x6 > num13 + ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 > num15)) ? num15 : num16)))))) * (x2 + x3 - (x4 + x5)))
				{
					float num19 = x4 + x5;
					float num20 = num;
					float num21 = 0f;
					float num22 = num20;
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					x7 = num19 + ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 & num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 > num21)) ? num21 : num22)))))) * (x2 + x3 - (x4 + x5));
				}
				else
				{
					x7 = x6;
				}
			}
			else
			{
				float num25 = x4 - x5;
				float num26 = num;
				float num27 = 0f;
				float num28 = num26;
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				x7 = num25 + ((num28 == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 & num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : ((!(num28 > num27)) ? num27 : num28)))))) * (x2 - x3 - (x4 - x5));
			}
			lookAt.x = x7;
			model2.LookAt = lookAt;
			global::UnityEngine.Vector3 lookAt2 = model2.LookAt;
			float num31 = z4 - z5;
			float num32 = num;
			float num33 = 0f;
			float num34 = num32;
			uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
			uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
			float z7;
			if (!(z6 < num31 + ((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 & num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : ((!(num34 > num33)) ? num33 : num34)))))) * (z2 - z3 - (z4 - z5))))
			{
				float num37 = z4 + z5;
				float num38 = num;
				float num39 = 0f;
				float num40 = num38;
				uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
				uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
				if (z6 > num37 + ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 & num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : ((!(num40 > num39)) ? num39 : num40)))))) * (z2 + z3 - (z4 + z5)))
				{
					float num43 = z4 + z5;
					float num44 = num;
					float num45 = 0f;
					float num46 = num44;
					uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
					uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
					z7 = num43 + ((num46 == num45) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 & num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : ((!(num46 > num45)) ? num45 : num46)))))) * (z2 + z3 - (z4 + z5));
				}
				else
				{
					z7 = z6;
				}
			}
			else
			{
				float num49 = z4 - z5;
				float num50 = num;
				float num51 = 0f;
				float num52 = num50;
				uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
				uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
				z7 = num49 + ((num52 == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 & num54)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : ((!(num52 > num51)) ? num51 : num52)))))) * (z2 - z3 - (z4 - z5));
			}
			lookAt2.z = z7;
			model2.LookAt = lookAt2;
			_owner.UpdatePosition();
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
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				return (!global::CP.GameObjectUtility.IsNull(player)) ? player : null;
			}
			return null;
		}

		public override void ResetCameraSetting()
		{
		}

		public override void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
		}
	}
}
