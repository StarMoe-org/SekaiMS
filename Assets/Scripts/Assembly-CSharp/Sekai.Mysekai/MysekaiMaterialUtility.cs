using Sekai.Mysekai.Data;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public static class MysekaiMaterialUtility
	{
		private static global::Sekai.Mysekai.Data.MysekaiGraphicsConfig _graphicsConfig;

		public static void ReplaceMaterialShader(global::UnityEngine.Material material, global::UnityEngine.Shader newShader)
		{
			if (!(newShader == null) && !(material.shader == newShader))
			{
				int renderQueue = material.renderQueue;
				material.shader = newShader;
				material.renderQueue = renderQueue;
			}
		}

		public static void SetupSampleCustomFixtureAttach(global::UnityEngine.GameObject attachObject, global::Sekai.MysekaiCustomFixtureType fixtureType)
		{
			if (attachObject == null)
			{
				return;
			}
			if (_graphicsConfig is null)
			{
				_graphicsConfig = MysekaiGraphicsConfigLoader.LoadFromResource();
			}
			if (_graphicsConfig == null)
			{
				return;
			}
			global::UnityEngine.Renderer[] componentsInChildren = attachObject.GetComponentsInChildren<global::UnityEngine.Renderer>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Material[] sharedMaterials = componentsInChildren[(nint)num].sharedMaterials;
				if (sharedMaterials.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						global::UnityEngine.Material material = sharedMaterials[(nint)num3];
						if (!(material == null))
						{
							material.SetDitherAlpha(_graphicsConfig.FixtureSettings.CustomFixtureAttachPreviewDitherAlpha);
						}
						if (num3 + 1L >= sharedMaterials.Length)
						{
							break;
						}
						num3++;
					}
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public static void SetupFor3DPreview(global::UnityEngine.GameObject fixtureObject, bool duplicateMaterial = false, bool editorOverrideShader = false)
		{
			global::UnityEngine.Renderer[] componentsInChildren = fixtureObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
				global::UnityEngine.Material[] array = ((!duplicateMaterial) ? renderer.sharedMaterials : renderer.materials);
				if (array.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						global::UnityEngine.Material material = array[(nint)num3];
						if (!(material == null) && !(material.shader == null))
						{
							if (material.shader.name.Equals("Mysekai/Object") && material.GetInt(ShaderPropertyId.ObjectShader.ObjectShaderUsage) == 2)
							{
								material.SetPhenomenaLighting(on: true);
								material.SetInt(ShaderPropertyId.UseObject3DPreviewLight, 1);
							}
							else
							{
								material.SetPhenomenaLighting(on: false);
							}
							if (material.shader.name.Equals("Mysekai/Effect/UberUnlit"))
							{
								material.SetColorMask(global::UnityEngine.Rendering.ColorWriteMask.All);
							}
						}
						if (num3 + 1L >= array.Length)
						{
							break;
						}
						num3++;
					}
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public static void SetupForFixtureIcon(global::UnityEngine.GameObject fixtureObject, bool duplicateMaterial = false, bool editorOverrideShader = false)
		{
			global::UnityEngine.Renderer[] componentsInChildren = fixtureObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
				global::UnityEngine.Material[] array = ((!duplicateMaterial) ? renderer.sharedMaterials : renderer.materials);
				if (array.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						global::UnityEngine.Material material = array[(nint)num3];
						if (!(material == null) && !(material.shader == null))
						{
							if (material.shader.name.Equals("Mysekai/Object") && material.GetInt(ShaderPropertyId.ObjectShader.ObjectShaderUsage) == 2)
							{
								material.SetPhenomenaLighting(on: true);
								material.SetInt(ShaderPropertyId.UseObject3DPreviewLight, 1);
							}
							else
							{
								material.SetPhenomenaLighting(on: false);
							}
							if (material.shader.name.Equals("Mysekai/Effect/UberUnlit"))
							{
								material.SetColorMask(global::UnityEngine.Rendering.ColorWriteMask.All);
							}
						}
						if (num3 + 1L >= array.Length)
						{
							break;
						}
						num3++;
					}
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public static global::UnityEngine.Material CloneMaterial(global::UnityEngine.Material material)
		{
			global::UnityEngine.Material material2;
			if (material == null)
			{
				material2 = null;
			}
			else
			{
				material2 = new global::UnityEngine.Material(material.shader);
				material2.renderQueue = material.renderQueue;
				material2.hideFlags = global::UnityEngine.HideFlags.DontSave;
				material2.CopyPropertiesFromMaterial(material);
			}
			return material2;
		}
	}
}
