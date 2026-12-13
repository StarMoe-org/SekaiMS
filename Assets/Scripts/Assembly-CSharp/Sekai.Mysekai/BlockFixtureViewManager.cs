using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::UnityEngine.ExecuteAlways]
	public class BlockFixtureViewManager : global::UnityEngine.MonoBehaviour
	{
		private static class PropertyId
		{
			public static readonly int TransparentBlockFixtureFaceOpacity = global::UnityEngine.Shader.PropertyToID("_TransparentBlockFixtureFaceOpacity");
		}

		[global::UnityEngine.HeaderAttribute("透明ブロック家具の不透明度")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _transparentBlockFixtureOpacity = 1f;

		private bool _isLayoutMode;

		public float AnimationOpacity
		{
			get
			{
				float transparentBlockFixtureOpacity = _transparentBlockFixtureOpacity;
				float result;
				if (!(transparentBlockFixtureOpacity < 0f))
				{
					float num = 1f;
					float num2 = transparentBlockFixtureOpacity;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					result = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
				}
				else
				{
					result = 0f;
				}
				return result;
			}
		}

		public void SetLayoutMode(bool isLayoutMode)
		{
			_isLayoutMode = isLayoutMode;
		}

		private void Update()
		{
			float transparentBlockFixtureOpacity = _transparentBlockFixtureOpacity;
			float transparentBlockFixtureOpacity2;
			if (!(transparentBlockFixtureOpacity < 0f))
			{
				float num = 1f;
				float num2 = transparentBlockFixtureOpacity;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				transparentBlockFixtureOpacity2 = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
			}
			else
			{
				transparentBlockFixtureOpacity2 = 0f;
			}
			_transparentBlockFixtureOpacity = transparentBlockFixtureOpacity2;
			global::UnityEngine.Shader.SetGlobalFloat(PropertyId.TransparentBlockFixtureFaceOpacity, _isLayoutMode ? _transparentBlockFixtureOpacity : 0f);
		}
	}
}
