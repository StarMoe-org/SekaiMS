using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class RendererTextureSetter
	{
		[global::System.SerializableAttribute]
		public struct TextureProperty
		{
			public int id;

			public global::UnityEngine.Texture texture;

			public TextureProperty(string propertyName, global::UnityEngine.Texture texture)
			{
				id = global::UnityEngine.Shader.PropertyToID(propertyName);
				this.texture = texture;
			}
		}

		[global::System.NonSerializedAttribute]
		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private RendererWithMaterialIndex[] rendererEntries;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private TextureProperty[] textureProperties;

		public RendererWithMaterialIndex[] RendererEntries => rendererEntries;

		public RendererTextureSetter(RendererWithMaterialIndex[] rendererEntries, TextureProperty[] textureProperties)
		{
			this.rendererEntries = ((rendererEntries == null) ? global::System.Array.Empty<RendererWithMaterialIndex>() : rendererEntries);
			this.textureProperties = ((textureProperties == null) ? global::System.Array.Empty<TextureProperty>() : textureProperties);
			propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
		}

		public void Apply()
		{
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			RendererWithMaterialIndex[] array = rendererEntries;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				RendererWithMaterialIndex rendererWithMaterialIndex = array[(nint)num];
				rendererWithMaterialIndex.renderer.GetPropertyBlock(propertyBlock, rendererWithMaterialIndex.materialIndex);
				TextureProperty[] array2 = textureProperties;
				if (array2.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						int id = array2[(nint)num3].id;
						global::UnityEngine.Texture texture = array2[(nint)num3].texture;
						if (texture != null)
						{
							propertyBlock.SetTexture(id, texture);
						}
						if (num3 + 1L >= array2.Length)
						{
							break;
						}
						num3++;
					}
				}
				rendererWithMaterialIndex.renderer.SetPropertyBlock(propertyBlock, rendererWithMaterialIndex.materialIndex);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void ApplyToMaterials()
		{
			RendererWithMaterialIndex[] array = rendererEntries;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				RendererWithMaterialIndex rendererWithMaterialIndex = array[(nint)num];
				global::UnityEngine.Material[] materials = rendererWithMaterialIndex.renderer.materials;
				int materialIndex = rendererWithMaterialIndex.materialIndex;
				if ((uint)materialIndex >= (uint)materials.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				TextureProperty[] array2 = textureProperties;
				int num3 = array2.Length;
				global::UnityEngine.Material material = materials[materialIndex];
				if (num3 >= 1)
				{
					long num4 = 0L;
					while (true)
					{
						int id = array2[(nint)num4].id;
						global::UnityEngine.Texture texture = array2[(nint)num4].texture;
						if (texture != null)
						{
							material.SetTexture(id, texture);
						}
						if (num4 + 1L >= array2.Length)
						{
							break;
						}
						num4++;
					}
				}
				int materialIndex2 = rendererWithMaterialIndex.materialIndex;
				if (material is not null)
				{
					object obj = material;
					if (((!materials.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				materials[materialIndex2] = material;
				rendererWithMaterialIndex.renderer.materials = materials;
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
