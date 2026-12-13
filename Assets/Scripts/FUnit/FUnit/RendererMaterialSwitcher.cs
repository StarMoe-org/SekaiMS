using System;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class RendererMaterialSwitcher
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Renderer renderer;

		[global::UnityEngine.SerializeField]
		private int[] materialIndices;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material[] originalMaterials;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material[] newMaterials;

		private global::UnityEngine.Material[] lastAppliedMaterials;

		public global::UnityEngine.Renderer Renderer => renderer;

		public int[] MaterialIndices => materialIndices;

		public global::UnityEngine.Material[] OriginalMaterials => originalMaterials;

		public global::UnityEngine.Material[] NewMaterials => newMaterials;

		public RendererMaterialSwitcher(global::UnityEngine.Renderer renderer, int[] materialIndices, global::UnityEngine.Material[] originalMaterials, global::UnityEngine.Material[] newMaterials)
		{
			this.renderer = renderer;
			this.materialIndices = materialIndices;
			this.originalMaterials = originalMaterials;
			this.newMaterials = newMaterials;
		}

		public void ApplyOriginalMaterials()
		{
			global::UnityEngine.Material[] array = lastAppliedMaterials;
			global::UnityEngine.Material[] array2 = originalMaterials;
			if (array != array2)
			{
				ApplyMaterials(array2);
			}
		}

		public void ApplyNewMaterials()
		{
			global::UnityEngine.Material[] array = newMaterials;
			if (lastAppliedMaterials != array)
			{
				ApplyMaterials(array);
			}
		}

		public void ForceApplyOriginalMaterials(bool allowWhenNotPlaying = false)
		{
			ApplyMaterials(originalMaterials, allowWhenNotPlaying);
		}

		public void ForceApplyNewMaterials(bool allowWhenNotPlaying = false)
		{
			ApplyMaterials(newMaterials, allowWhenNotPlaying);
		}

		internal void ApplyMaterials(global::UnityEngine.Material[] applyingMaterials, bool allowWhenNotPlaying = false)
		{
			if ((!allowWhenNotPlaying && !global::UnityEngine.Application.isPlaying) || this.renderer == null)
			{
				return;
			}
			bool isPlaying = global::UnityEngine.Application.isPlaying;
			global::UnityEngine.Renderer renderer = this.renderer;
			global::UnityEngine.Material[] array = ((!isPlaying) ? renderer.sharedMaterials : renderer.materials);
			int[] array2 = materialIndices;
			int num = array2.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num2 >= (uint)applyingMaterials.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Material material = applyingMaterials[(nint)num3];
					int num4 = array2[(nint)num3];
					if (material is not null)
					{
						object obj = material;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[num4] = material;
					if (num == num2 + 1)
					{
						break;
					}
					array2 = materialIndices;
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			bool isPlaying2 = global::UnityEngine.Application.isPlaying;
			global::UnityEngine.Renderer renderer2 = this.renderer;
			if (isPlaying2)
			{
				renderer2.materials = array;
			}
			else
			{
				renderer2.sharedMaterials = array;
			}
			lastAppliedMaterials = applyingMaterials;
		}
	}
}
