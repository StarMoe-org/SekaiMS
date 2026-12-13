using System;
using CP;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class FieldCameraDistanceBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public FieldCameraDistanceClip Clip;

		private float _prevDistance;

		private float _toDistance;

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
				FieldCameraDistanceData distanceData = Clip.DistanceData;
				_prevDistance = ((!distanceData.IsUseStart) ? fieldCamera.Model.Distance : distanceData.StartDistance);
				_toDistance = distanceData.EndDistance;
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
				float prevDistance = _prevDistance;
				float toDistance = _toDistance;
				float num6;
				if (!(num < 0f))
				{
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					num6 = 0f;
				}
				model.Distance = prevDistance + num6 * (toDistance - prevDistance);
				fieldCamera.UpdatePosition();
				global::UnityEngine.Transform transform = fieldCamera.ViewCamera.transform;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				float z = model.LookAt.z;
				float z2 = model.Offset.z;
				float x = model.LookAt.x;
				float y = model.LookAt.y;
				float x2 = model.Offset.x;
				float y2 = model.Offset.y;
				transform.LookAt(new global::UnityEngine.Vector3
				{
					x = x + x2,
					y = y + y2,
					z = z + z2
				});
			}
		}
	}
}
