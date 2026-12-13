using System;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiScreenShotCreator
	{
		private readonly global::UnityEngine.Camera _screenShotCamera;

		private const float ASPECT_THRESHOLD = 0.01f;

		public MysekaiScreenShotCreator(global::UnityEngine.Camera camera)
		{
			if (camera == null)
			{
				global::CP.LogUtility.LogError("cameraが存在しません。");
			}
			else
			{
				_screenShotCamera = camera;
			}
		}

		public global::UnityEngine.Texture2D CaptureScreenShot()
		{
			if (_screenShotCamera == null)
			{
				global::CP.LogUtility.LogError("_screenShotCameraが存在しません。");
				return null;
			}
			return CaptureScreenShot(_screenShotCamera.pixelWidth, _screenShotCamera.pixelHeight);
		}

		public global::UnityEngine.Texture2D CaptureScreenShot(int width, int height)
		{
			global::UnityEngine.Texture2D texture2D;
			if (_screenShotCamera == null)
			{
				texture2D = null;
			}
			else
			{
				try
				{
					global::UnityEngine.RenderTexture active = global::UnityEngine.RenderTexture.active;
					// SekaiMS: the panel's screenshot scale (n×): render at n× the window, crop n× the frame.
					int n = global::Sekai.MSPlayer.MSQuality.ShotScale(_screenShotCamera.pixelWidth, _screenShotCamera.pixelHeight);
					global::UnityEngine.RenderTexture renderTexture = new global::UnityEngine.RenderTexture(_screenShotCamera.pixelWidth * n, _screenShotCamera.pixelHeight * n, 24);
					global::UnityEngine.Rect rect = GetRect(width, height, renderTexture);
					rect = new global::UnityEngine.Rect(rect.x * n, rect.y * n, rect.width * n, rect.height * n);
					global::UnityEngine.RenderTexture targetTexture = _screenShotCamera.targetTexture;
					if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.ExistsInstance)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.Render();
					}
					if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.ExistsInstance)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.Render();
					}
					_screenShotCamera.targetTexture = renderTexture;
					float savedScale = global::Sekai.MSPlayer.MSShot.BeginScale(n);
					try
					{
						_screenShotCamera.Render();
					}
					finally
					{
						global::Sekai.MSPlayer.MSShot.EndScale(savedScale, n);
					}
					_screenShotCamera.targetTexture = targetTexture;
					global::UnityEngine.RenderTexture.active = renderTexture;
					texture2D = new global::UnityEngine.Texture2D((int)rect.width, (int)rect.height, global::UnityEngine.TextureFormat.RGB24, mipChain: false);
					texture2D.ReadPixels(rect, 0, 0);
					texture2D.Apply();
					global::UnityEngine.RenderTexture.active = active;
					UnityEngine.Object.Destroy(renderTexture);
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					texture2D = null;
				}
			}
			return texture2D;
		}

		private global::UnityEngine.Rect GetRect(int width, int height, global::UnityEngine.RenderTexture rt)
		{
			int pixelWidth = _screenShotCamera.pixelWidth;
			int pixelHeight = _screenShotCamera.pixelHeight;
			int width2 = rt.width;
			float width3;
			if (!(((pixelWidth - width >= -1) ? ((float)((int)((uint)((pixelWidth - width < 0) ? (pixelWidth - width + 1) : (pixelWidth - width)) >> 1 << 1) >> 1)) : 0f) + ((pixelWidth - width >= -1) ? ((float)width) : ((float)width - global::System.Math.Abs((float)((int)((uint)((pixelWidth - width < 0) ? (pixelWidth - width + 1) : (pixelWidth - width)) >> 1 << 1) >> 1)))) >= (float)width2))
			{
				width3 = ((pixelWidth - width >= -1) ? ((float)width) : ((float)width - global::System.Math.Abs((float)((int)((uint)((pixelWidth - width < 0) ? (pixelWidth - width + 1) : (pixelWidth - width)) >> 1 << 1) >> 1))));
			}
			else
			{
				int width4 = rt.width;
				width3 = ((pixelWidth - width >= -1) ? ((float)width) : ((float)width - global::System.Math.Abs((float)((int)((uint)((pixelWidth - width < 0) ? (pixelWidth - width + 1) : (pixelWidth - width)) >> 1 << 1) >> 1)))) - (((pixelWidth - width >= -1) ? ((float)((int)((uint)((pixelWidth - width < 0) ? (pixelWidth - width + 1) : (pixelWidth - width)) >> 1 << 1) >> 1)) : 0f) + ((pixelWidth - width >= -1) ? ((float)width) : ((float)width - global::System.Math.Abs((float)((int)((uint)((pixelWidth - width < 0) ? (pixelWidth - width + 1) : (pixelWidth - width)) >> 1 << 1) >> 1)))) - (float)width4);
			}
			int height2 = rt.height;
			float height3;
			if (!(((pixelHeight - height >= -1) ? ((float)((int)((uint)((pixelHeight - height < 0) ? (pixelHeight - height + 1) : (pixelHeight - height)) >> 1 << 1) >> 1)) : 0f) + ((pixelHeight - height >= -1) ? ((float)height) : ((float)height - global::System.Math.Abs((float)((int)((uint)((pixelHeight - height < 0) ? (pixelHeight - height + 1) : (pixelHeight - height)) >> 1 << 1) >> 1)))) >= (float)height2))
			{
				height3 = ((pixelHeight - height >= -1) ? ((float)height) : ((float)height - global::System.Math.Abs((float)((int)((uint)((pixelHeight - height < 0) ? (pixelHeight - height + 1) : (pixelHeight - height)) >> 1 << 1) >> 1))));
			}
			else
			{
				int height4 = rt.height;
				height3 = ((pixelHeight - height >= -1) ? ((float)height) : ((float)height - global::System.Math.Abs((float)((int)((uint)((pixelHeight - height < 0) ? (pixelHeight - height + 1) : (pixelHeight - height)) >> 1 << 1) >> 1)))) - (((pixelHeight - height >= -1) ? ((float)height) : ((float)height - global::System.Math.Abs((float)((int)((uint)((pixelHeight - height < 0) ? (pixelHeight - height + 1) : (pixelHeight - height)) >> 1 << 1) >> 1)))) - (float)height4);
			}
			return new global::UnityEngine.Rect((pixelWidth - width >= -1) ? ((float)((int)((uint)((pixelWidth - width < 0) ? (pixelWidth - width + 1) : (pixelWidth - width)) >> 1 << 1) >> 1)) : 0f, (pixelHeight - height >= -1) ? ((float)((int)((uint)((pixelHeight - height < 0) ? (pixelHeight - height + 1) : (pixelHeight - height)) >> 1 << 1) >> 1)) : 0f, width3, height3);
		}

		public string EncodePresetTexture(global::UnityEngine.Texture2D texture)
		{
			return global::CP.Base64Utility.Encode(texture.EncodeToJPG());
		}

		public global::UnityEngine.Texture2D CropTexture(global::UnityEngine.Texture2D screenShot)
		{
			int width = screenShot.width;
			int height = screenShot.height;
			if (global::System.Math.Abs((float)width / (float)height + -1.7777778f) > 0.01f)
			{
				int height3;
				int width3;
				int offsetY;
				int offsetX;
				if ((float)width / (float)height > 1.7777778f)
				{
					int height2 = screenShot.height;
					height3 = screenShot.height;
					int width2 = screenShot.width;
					int num = width2;
					int num2;
					if ((float)height2 * 1.7777778f == float.PositiveInfinity)
					{
						num2 = int.MinValue;
					}
					else
					{
						float num3 = (float)height2 * 1.7777778f;
						num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
					}
					int num7;
					if (num - num2 >= 0)
					{
						int num4 = width2;
						int num5;
						if ((float)height2 * 1.7777778f == float.PositiveInfinity)
						{
							num5 = int.MinValue;
						}
						else
						{
							float num6 = (float)height2 * 1.7777778f;
							num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
						}
						num7 = num4 - num5;
					}
					else
					{
						int num8 = width2;
						int num9;
						if ((float)height2 * 1.7777778f == float.PositiveInfinity)
						{
							num9 = int.MinValue;
						}
						else
						{
							float num10 = (float)height2 * 1.7777778f;
							num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
						}
						num7 = num8 - num9 + 1;
					}
					int num11 = (int)((uint)num7 >> 1 << 1) >> 1;
					int num12;
					if ((float)height2 * 1.7777778f == float.PositiveInfinity)
					{
						num12 = int.MinValue;
					}
					else
					{
						float num13 = (float)height2 * 1.7777778f;
						num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
					}
					width3 = num12;
					offsetY = 0;
					offsetX = num11;
				}
				else
				{
					width3 = screenShot.width;
					int width4 = screenShot.width;
					int height4 = screenShot.height;
					int num14 = height4;
					int num15;
					if ((float)width4 / 1.7777778f == float.PositiveInfinity)
					{
						num15 = int.MinValue;
					}
					else
					{
						float num16 = (float)width4 / 1.7777778f;
						num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
					}
					int num20;
					if (num14 - num15 >= 0)
					{
						int num17 = height4;
						int num18;
						if ((float)width4 / 1.7777778f == float.PositiveInfinity)
						{
							num18 = int.MinValue;
						}
						else
						{
							float num19 = (float)width4 / 1.7777778f;
							num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
						}
						num20 = num17 - num18;
					}
					else
					{
						int num21 = height4;
						int num22;
						if ((float)width4 / 1.7777778f == float.PositiveInfinity)
						{
							num22 = int.MinValue;
						}
						else
						{
							float num23 = (float)width4 / 1.7777778f;
							num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
						}
						num20 = num21 - num22 + 1;
					}
					int num24 = (int)((uint)num20 >> 1 << 1) >> 1;
					int num25;
					if ((float)width4 / 1.7777778f == float.PositiveInfinity)
					{
						num25 = int.MinValue;
					}
					else
					{
						float num26 = (float)width4 / 1.7777778f;
						num25 = ((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0);
					}
					height3 = num25;
					offsetY = num24;
					offsetX = 0;
				}
				return global::Sekai.ScreenShotUtility.CropTexture(screenShot, offsetX, offsetY, width3, height3);
			}
			return screenShot;
		}
	}
}
