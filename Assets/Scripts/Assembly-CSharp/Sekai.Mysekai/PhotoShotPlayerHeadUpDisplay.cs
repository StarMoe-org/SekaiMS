using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PhotoShotPlayerHeadUpDisplay : HeadUpDisplayBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rectTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rotateIcons;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		public void Setup()
		{
			Setup(null);
		}

		public override void UpdatePosition(global::UnityEngine.Vector3 followTargetPosition)
		{
			global::UnityEngine.Transform root = _rectTransform.root;
			global::UnityEngine.RectTransform rectTransform = ((root is null) ? null : (root as global::UnityEngine.RectTransform));
			if (rectTransform == null)
			{
				return;
			}
			int width = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			global::UnityEngine.Vector3 vector = fieldCamera.WorldToScreenPoint(followTargetPosition);
			float num2;
			float num3;
			if (!(vector.z < 0f))
			{
				float num = vector.x - (float)width * 0.5f;
				num2 = vector.y - (float)height * 0.5f;
				num3 = num;
			}
			else
			{
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				float num4 = -(vector.x - (float)width * 0.5f);
				float num5 = global::System.Math.Abs(vector.y - (float)height * 0.5f + 0f);
				float num6 = global::System.Math.Abs(-(vector.y - (float)height * 0.5f));
				float num7 = 0f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				float num16;
				if (((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : ((!(num8 > num7)) ? num7 : num8)))))) * 1E-06f > epsilon * 8f)
				{
					float num11 = global::System.Math.Abs(-(vector.y - (float)height * 0.5f));
					float num12 = 0f;
					float num13 = num11;
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					num16 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : ((!(num13 > num12)) ? num12 : num13)))))) * 1E-06f;
				}
				else
				{
					num16 = epsilon * 8f;
				}
				num2 = -((!(num5 < num16)) ? (vector.y - (float)height * 0.5f) : ((float)height * 0.5f));
				num3 = num4;
			}
			global::UnityEngine.Vector2 sizeDelta = rectTransform.sizeDelta;
			global::UnityEngine.Vector2 sizeDelta2 = _rectTransform.sizeDelta;
			int width2 = global::UnityEngine.Screen.width;
			int height2 = global::UnityEngine.Screen.height;
			global::UnityEngine.CanvasGroup canvasGroup;
			float alpha;
			if (!(((!(global::System.Math.Abs(num3 / ((float)width * 0.5f - sizeDelta2.x * ((float)width2 / sizeDelta.x))) > global::System.Math.Abs(num2 / ((float)height * 0.5f - sizeDelta2.y * ((float)height2 / sizeDelta.y))))) ? global::System.Math.Abs(num2 / ((float)height * 0.5f - sizeDelta2.y * ((float)height2 / sizeDelta.y))) : global::System.Math.Abs(num3 / ((float)width * 0.5f - sizeDelta2.x * ((float)width2 / sizeDelta.x)))) > 1.4f) && !(vector.z < 0f))
			{
				canvasGroup = _canvasGroup;
				alpha = 0f;
			}
			else
			{
				global::UnityEngine.RectTransform rotateIcons = _rotateIcons;
				if (rotateIcons is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num17 = global::ReSekai.Decompiler.NativeImports.atan2f(num2 / ((!(global::System.Math.Abs(num3 / ((float)width * 0.5f - sizeDelta2.x * ((float)width2 / sizeDelta.x))) > global::System.Math.Abs(num2 / ((float)height * 0.5f - sizeDelta2.y * ((float)height2 / sizeDelta.y))))) ? global::System.Math.Abs(num2 / ((float)height * 0.5f - sizeDelta2.y * ((float)height2 / sizeDelta.y))) : global::System.Math.Abs(num3 / ((float)width * 0.5f - sizeDelta2.x * ((float)width2 / sizeDelta.x)))), num3 / ((!(global::System.Math.Abs(num3 / ((float)width * 0.5f - sizeDelta2.x * ((float)width2 / sizeDelta.x))) > global::System.Math.Abs(num2 / ((float)height * 0.5f - sizeDelta2.y * ((float)height2 / sizeDelta.y))))) ? global::System.Math.Abs(num2 / ((float)height * 0.5f - sizeDelta2.y * ((float)height2 / sizeDelta.y))) : global::System.Math.Abs(num3 / ((float)width * 0.5f - sizeDelta2.x * ((float)width2 / sizeDelta.x)))));
				rotateIcons.eulerAngles = new global::UnityEngine.Vector3
				{
					z = num17 * 57.29578f
				};
				_rectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = num3 / ((!(global::System.Math.Abs(num3 / ((float)width * 0.5f - sizeDelta2.x * ((float)width2 / sizeDelta.x))) > global::System.Math.Abs(num2 / ((float)height * 0.5f - sizeDelta2.y * ((float)height2 / sizeDelta.y))))) ? global::System.Math.Abs(num2 / ((float)height * 0.5f - sizeDelta2.y * ((float)height2 / sizeDelta.y))) : global::System.Math.Abs(num3 / ((float)width * 0.5f - sizeDelta2.x * ((float)width2 / sizeDelta.x)))) / ((float)width2 / sizeDelta.x),
					y = num2 / ((!(global::System.Math.Abs(num3 / ((float)width * 0.5f - sizeDelta2.x * ((float)width2 / sizeDelta.x))) > global::System.Math.Abs(num2 / ((float)height * 0.5f - sizeDelta2.y * ((float)height2 / sizeDelta.y))))) ? global::System.Math.Abs(num2 / ((float)height * 0.5f - sizeDelta2.y * ((float)height2 / sizeDelta.y))) : global::System.Math.Abs(num3 / ((float)width * 0.5f - sizeDelta2.x * ((float)width2 / sizeDelta.x)))) / ((float)height2 / sizeDelta.y)
				};
				canvasGroup = _canvasGroup;
				alpha = 1f;
			}
			canvasGroup.alpha = alpha;
		}
	}
}
