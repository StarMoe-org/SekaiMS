using System;
using CP;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class FieldCameraRollingBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public FieldCameraRollingClip Clip;

		private global::UnityEngine.Vector3 _prev;

		private global::UnityEngine.Vector3 _to;

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.ExistsInstance)
			{
				return;
			}
			global::Sekai.Mysekai.FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			if (!(fieldCamera == null))
			{
				if (fieldCamera is null)
				{
					throw new global::System.NullReferenceException();
				}
				FieldCameraRollingClip clip = Clip;
				FieldCameraRollingData rollingData = clip.RollingData;
				float z;
				float x;
				float y;
				if (rollingData.IsUseStart)
				{
					z = rollingData.StartRolling.z;
					x = rollingData.StartRolling.x;
					y = rollingData.StartRolling.y;
				}
				else
				{
					global::Sekai.Mysekai.FieldCameraModel model = fieldCamera.Model;
					x = model.Yaw;
					y = model.Pitch;
					z = 0f;
				}
				_prev = new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
				_to = clip.RollingData.EndRolling;
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.ExistsInstance)
			{
				return;
			}
			global::Sekai.Mysekai.FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			if (!(fieldCamera == null))
			{
				global::Sekai.Mysekai.FieldCameraModel model = fieldCamera.Model;
				double time = playable.GetTime();
				double duration = playable.GetDuration();
				float num = Clip.Easing.Evaluate((float)(time / duration));
				if (model == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = _prev.x;
				float x2 = _to.x;
				float y = _to.y;
				float y2 = _prev.y;
				float num2 = x2 - x;
				float num7;
				if (!(num < 0f))
				{
					float num3 = 1f;
					float num4 = num;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = 0f;
				}
				model.Yaw = x + num2 * num7;
				float num8 = y - y2;
				float num13;
				if (!(num < 0f))
				{
					float num9 = 1f;
					float num10 = num;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
				}
				else
				{
					num13 = 0f;
				}
				model.Pitch = y2 + num8 * num13;
				fieldCamera.UpdatePosition();
				global::UnityEngine.Transform transform = fieldCamera.ViewCamera.transform;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				float z = model.LookAt.z;
				float z2 = model.Offset.z;
				float x3 = model.LookAt.x;
				float y3 = model.LookAt.y;
				float x4 = model.Offset.x;
				float y4 = model.Offset.y;
				transform.LookAt(new global::UnityEngine.Vector3
				{
					x = x3 + x4,
					y = y3 + y4,
					z = z + z2
				});
			}
		}
	}
}
