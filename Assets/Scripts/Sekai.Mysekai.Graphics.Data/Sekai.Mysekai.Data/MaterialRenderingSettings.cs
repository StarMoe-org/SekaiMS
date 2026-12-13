using System;
using Sekai.Rendering.Mysekai;
using UnityEngine;

namespace Sekai.Mysekai.Data
{
	[global::System.SerializableAttribute]
	public class MaterialRenderingSettings
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Rendering.Mysekai.ShaderAttribute shaderAttribute;

		[global::UnityEngine.SerializeField]
		private MaterialRenderQueueSettings renderQueueSettings = new MaterialRenderQueueSettings();

		[global::UnityEngine.SerializeField]
		private PassRenderingSettings[] passRenderSettingsArray;

		public global::Sekai.Rendering.Mysekai.ShaderAttribute ShaderAttribute
		{
			get
			{
				return shaderAttribute;
			}
			set
			{
				shaderAttribute = value;
			}
		}

		public MaterialRenderQueueSettings RenderQueueSettings => renderQueueSettings;

		public PassRenderingSettings[] PassRenderSettingArray => passRenderSettingsArray;

		public MaterialRenderingSettings()
		{
			PassRenderingSettings[] array = new PassRenderingSettings[1];
			PassRenderingSettings passRenderingSettings = new PassRenderingSettings();
			if (passRenderingSettings != null)
			{
				array[0] = passRenderingSettings;
				passRenderSettingsArray = array;
			}
			else
			{
				array[0] = passRenderingSettings;
				passRenderSettingsArray = array;
			}
		}
	}
}
