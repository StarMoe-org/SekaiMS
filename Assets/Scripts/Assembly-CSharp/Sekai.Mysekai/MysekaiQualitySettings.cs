using System;
using CP;
using Sekai.Rendering.Mysekai;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class MysekaiQualitySettings
	{
		public static global::Sekai.MysekaiImageQualityType ImageQuality { get; private set; }

		public static global::Sekai.MysekaiFpsQualityType FpsQuality { get; private set; }

		public static void SetQuality(global::Sekai.MysekaiOptionSettingData data, bool forceUpdate = false)
		{
			global::Sekai.MysekaiImageQualityType mysekaiImageQualityType = data.MysekaiImageQualityType;
			global::Sekai.MysekaiFpsQualityType mysekaiFpsQualityType = data.MysekaiFpsQualityType;
			SetImageQuality(mysekaiImageQualityType, forceUpdate);
			SetFpsQuality(mysekaiFpsQualityType, forceUpdate);
		}

		public static void SetImageQuality(global::Sekai.MysekaiImageQualityType imageQuality, bool forceUpdate = false)
		{
			if (forceUpdate || ImageQuality != imageQuality)
			{
				ImageQuality = imageQuality;
				switch (imageQuality)
				{
				case global::Sekai.MysekaiImageQualityType.low:
					SetTargetDpi(180);
					global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.IsFXAAEnable = false;
					break;
				default:
					global::CP.LogUtility.LogError($"想定外のクオリティタイプです : imageQuality={imageQuality}");
					break;
				case global::Sekai.MysekaiImageQualityType.normal:
					SetTargetDpi(200);
					global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.IsFXAAEnable = true;
					break;
				case global::Sekai.MysekaiImageQualityType.high:
					SetTargetDpi(299);
					global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.IsFXAAEnable = true;
					break;
				}
			}
			// SekaiMS: the panel's display settings on top of the game's.
			global::Sekai.MSPlayer.MSQuality.ApplyOverrides();
		}

		public static void SetFpsQuality(global::Sekai.MysekaiFpsQualityType fpsQuality, bool forceUpdate = false)
		{
			if (forceUpdate || FpsQuality != fpsQuality)
			{
				FpsQuality = fpsQuality;
				int targetFrameRate;
				switch (fpsQuality)
				{
				case global::Sekai.MysekaiFpsQualityType.normal:
					targetFrameRate = 30;
					break;
				default:
					global::CP.LogUtility.LogError($"想定外のクオリティタイプです : fpsQuality={fpsQuality}");
					return;
				case global::Sekai.MysekaiFpsQualityType.high:
					targetFrameRate = 60;
					break;
				}
				global::UnityEngine.Application.targetFrameRate = targetFrameRate;
			}
			global::Sekai.MSPlayer.MSQuality.ApplyOverrides();
		}

		private static void SetTargetDpi(int targetDpi)
		{
			float dpi = global::UnityEngine.Screen.dpi;
			float renderScale;
			if (!((float)targetDpi / dpi < 0f))
			{
				float num = (float)targetDpi / dpi;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				renderScale = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				renderScale = 0f;
			}
			global::Sekai.Rendering.Mysekai.MysekaiRenderSettings.RenderScale = renderScale;
		}
	}
}
