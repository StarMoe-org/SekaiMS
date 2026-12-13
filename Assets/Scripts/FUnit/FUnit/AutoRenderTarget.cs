using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class AutoRenderTarget
	{
		private struct Dimensions
		{
			public int width;

			public int height;

			public Dimensions(int width, int height)
			{
				this.width = width;
				this.height = height;
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass14_0
		{
			public AutoRenderTarget _003C_003E4__this;

			public global::UnityEngine.Camera mainCamera;
		}

		[global::UnityEngine.SerializeField]
		private bool useScreenDimensions = true;

		[global::UnityEngine.SerializeField]
		private int textureWidth = 2048;

		[global::UnityEngine.SerializeField]
		private int textureHeight = 2048;

		[global::UnityEngine.SerializeField]
		private int depthBufferDepth = 24;

		[global::UnityEngine.TooltipAttribute("作成できるまで順番にフォーマットを試します")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RenderTextureFormat[] textureFormats = new global::UnityEngine.RenderTextureFormat[1];

		private bool hasLastCreatedTextureFormat;

		private global::UnityEngine.RenderTextureFormat lastCreatedTextureFormat = global::UnityEngine.RenderTextureFormat.Default;

		private bool allFormatsFailed;

		public global::UnityEngine.RenderTexture RenderTarget { get; private set; }

		public UnityEngine.Object LogContext { get; set; }

		public AutoRenderTarget()
		{
		}

		public AutoRenderTarget(global::UnityEngine.RenderTextureFormat[] textureFormats, int depthBufferDepth = 24)
		{
			this.textureFormats = textureFormats;
			this.depthBufferDepth = depthBufferDepth;
		}

		public AutoRenderTarget(int textureWidth, int textureHeight, int depthBufferDepth = 24)
		{
			useScreenDimensions = false;
			this.textureWidth = textureWidth;
			this.textureHeight = textureHeight;
			this.depthBufferDepth = depthBufferDepth;
		}

		public AutoRenderTarget(int textureWidth, int textureHeight, global::UnityEngine.RenderTextureFormat[] textureFormats, int depthBufferDepth = 24)
		{
			useScreenDimensions = false;
			this.textureWidth = textureWidth;
			this.textureHeight = textureHeight;
			this.textureFormats = textureFormats;
			this.depthBufferDepth = depthBufferDepth;
		}

		public global::UnityEngine.RenderTexture Resize(global::UnityEngine.Camera camera, int newWidth, int newHeight)
		{
			useScreenDimensions = false;
			textureWidth = newWidth;
			textureHeight = newHeight;
			return AcquireRenderTexture(camera);
		}

		public global::UnityEngine.RenderTexture AcquireRenderTexture(global::UnityEngine.Camera mainCamera)
		{
			if (allFormatsFailed)
			{
				return null;
			}
			_003C_003Ec__DisplayClass14_0 obj = new _003C_003Ec__DisplayClass14_0
			{
				_003C_003E4__this = this,
				mainCamera = mainCamera
			};
			Dimensions dimensions = _003CAcquireRenderTexture_003Eg__GetTargetDimensions_007C14_0(ref obj);
			bool flag3;
			int num;
			if (!(RenderTarget == null) && RenderTarget.width == dimensions.width && RenderTarget.height == dimensions.height)
			{
				hasLastCreatedTextureFormat = false;
			}
			else
			{
				_003C_003Ec__DisplayClass14_0 obj2 = default;
				RenderTarget = _003CAcquireRenderTexture_003Eg__ReconstructTarget_007C14_1(dimensions, ref obj2);
				bool flag = RenderTarget == null;
				hasLastCreatedTextureFormat = false;
				if (flag)
				{
					bool flag2 = allFormatsFailed;
					flag3 = true;
					num = (flag2 ? 1 : 0);
					goto IL_0294;
				}
			}
			if (!RenderTarget.IsCreated())
			{
				bool flag4 = RenderTarget.Create();
			}
			if (RenderTarget.IsCreated())
			{
				hasLastCreatedTextureFormat = true;
				lastCreatedTextureFormat = RenderTarget.format;
			}
			global::UnityEngine.RenderTexture renderTexture = RenderTarget;
			bool flag5 = allFormatsFailed;
			bool flag6 = !renderTexture.IsCreated();
			num = (flag5 ? 1 : 0);
			flag3 = flag6;
			IL_0294:
			allFormatsFailed = flag3;
			if (num == 0 && flag3)
			{
				LogError("All RenderTarget formats failed!");
			}
			return RenderTarget;
		}

		[global::System.Diagnostics.ConditionalAttribute("ENABLE_AUTO_RENDER_TARGET_LOG")]
		private void Log(string message)
		{
			if (LogContext == null)
			{
				global::UnityEngine.Debug.Log(message);
			}
			else
			{
				global::UnityEngine.Debug.Log($"{message}\n{LogContext}\n", LogContext);
			}
		}

		private void LogWarning(string message)
		{
			if (LogContext == null)
			{
				global::UnityEngine.Debug.LogWarning(message);
			}
			else
			{
				global::UnityEngine.Debug.LogWarning($"{message}\n{LogContext}\n", LogContext);
			}
		}

		private void LogError(string message)
		{
			if (LogContext == null)
			{
				global::UnityEngine.Debug.LogError(message);
			}
			else
			{
				global::UnityEngine.Debug.LogError($"{message}\n{LogContext}\n", LogContext);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private Dimensions _003CAcquireRenderTexture_003Eg__GetTargetDimensions_007C14_0(ref _003C_003Ec__DisplayClass14_0 P_0)
		{
			int width;
			int height;
			if (useScreenDimensions)
			{
				if (P_0.mainCamera != null)
				{
					global::UnityEngine.RenderTexture targetTexture = P_0.mainCamera.targetTexture;
					if (!(targetTexture != null))
					{
						width = global::UnityEngine.Screen.width;
						height = global::UnityEngine.Screen.height;
					}
					else
					{
						width = targetTexture.width;
						height = targetTexture.height;
					}
				}
				else
				{
					width = global::UnityEngine.Screen.width;
					height = global::UnityEngine.Screen.height;
				}
			}
			else
			{
				width = textureWidth;
				height = textureHeight;
			}
			return new Dimensions
			{
				width = width,
				height = height
			};
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private global::UnityEngine.RenderTexture _003CAcquireRenderTexture_003Eg__ReconstructTarget_007C14_1(Dimensions dimensions, ref _003C_003Ec__DisplayClass14_0 P_1)
		{
			global::UnityEngine.RenderTexture renderTexture;
			if (hasLastCreatedTextureFormat)
			{
				renderTexture = _003CAcquireRenderTexture_003Eg__AllocateRenderTexture_007C14_2(dimensions.width, dimensions.height, depthBufferDepth, lastCreatedTextureFormat);
				if (renderTexture.Create())
				{
					return renderTexture;
				}
			}
			global::UnityEngine.RenderTextureFormat[] array = textureFormats;
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					int num4 = array.Length;
					global::UnityEngine.RenderTextureFormat renderTextureFormat = array[(nint)num2];
					if (num2 != 0L)
					{
						if ((uint)(num3 + -1) >= (uint)num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						LogWarning($"RenderTexture format failed: {array[(nint)(num2 + -1L)]}; trying {renderTextureFormat}");
					}
					if (global::UnityEngine.SystemInfo.SupportsRenderTextureFormat(renderTextureFormat))
					{
						renderTexture = _003CAcquireRenderTexture_003Eg__AllocateRenderTexture_007C14_2(dimensions.width, dimensions.height, depthBufferDepth, renderTextureFormat);
						if (renderTexture.Create())
						{
							break;
						}
					}
					else
					{
						LogWarning($"Texture format not supported by system: {renderTextureFormat}");
					}
					if ((uint)num + -1L == num2)
					{
						renderTexture = null;
						break;
					}
					array = textureFormats;
					num2++;
					num3++;
				}
			}
			else
			{
				renderTexture = null;
			}
			return renderTexture;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal static global::UnityEngine.RenderTexture _003CAcquireRenderTexture_003Eg__AllocateRenderTexture_007C14_2(int width, int height, int depthBufferDepth, global::UnityEngine.RenderTextureFormat format)
		{
			return new global::UnityEngine.RenderTexture(width, height, depthBufferDepth, format)
			{
				antiAliasing = 1,
				autoGenerateMips = false
			};
		}
	}
}
