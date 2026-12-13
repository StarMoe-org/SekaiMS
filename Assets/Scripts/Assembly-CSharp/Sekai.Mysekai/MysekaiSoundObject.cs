using System;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiSoundObject : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private string soundName;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.MinAttribute(0f)]
		private float maxDistance = 10f;

		public string SoundName => soundName;

		private void Awake()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiSoundObjectManager>.Instance.RegisterTargetObject(this);
		}

		public float CalculateSoundVolume(global::UnityEngine.Vector3 playerPosition)
		{
			global::UnityEngine.Vector3 position = transform.position;
			float num = maxDistance;
			float result;
			if (!(1f - (float)global::System.Math.Sqrt((playerPosition.z - position.z) * (playerPosition.z - position.z) + ((playerPosition.x - position.x) * (playerPosition.x - position.x) + (playerPosition.y - position.y) * (playerPosition.y - position.y))) / num < 0f))
			{
				float num2 = 1f - (float)global::System.Math.Sqrt((playerPosition.z - position.z) * (playerPosition.z - position.z) + ((playerPosition.x - position.x) * (playerPosition.x - position.x) + (playerPosition.y - position.y) * (playerPosition.y - position.y))) / num;
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				result = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		private void OnDestroy()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiSoundObjectManager>.Instance.RemoveTargetObject(this);
		}
	}
}
