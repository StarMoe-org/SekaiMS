using System;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class PassRenderingSettings
	{
		[global::UnityEngine.SerializeField]
		private string name = "BasePass";

		[global::UnityEngine.SerializeField]
		private int colorMask = 15;

		[global::UnityEngine.SerializeField]
		private PassBlendSettings blendSettings = new PassBlendSettings();

		[global::UnityEngine.SerializeField]
		private PassStencilSettings stencilSettings = new PassStencilSettings();

		[global::UnityEngine.SerializeField]
		private PassDepthSettings depthSettings = new PassDepthSettings();

		public string Name => name;

		public int ColorMask
		{
			get
			{
				return colorMask;
			}
			set
			{
				colorMask = value;
			}
		}

		public PassBlendSettings BlendSettings
		{
			get
			{
				return blendSettings;
			}
			set
			{
				blendSettings = value;
			}
		}

		public PassStencilSettings StencilSettings
		{
			get
			{
				return stencilSettings;
			}
			set
			{
				stencilSettings = value;
			}
		}

		public PassDepthSettings DepthSettings
		{
			get
			{
				return depthSettings;
			}
			set
			{
				depthSettings = value;
			}
		}
	}
}
