using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit
{
	public class CharacterStencilCollection
	{
		public struct CharacterStencilEntry
		{
			public global::UnityEngine.Transform hipBone;

			public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>> renderers;

			public CharacterStencilEntry(global::UnityEngine.Transform hipBone, global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>> renderers)
			{
				this.hipBone = hipBone;
				this.renderers = renderers;
			}
		}

		private const string StencilProperty = "_StencilValue";

		private static int stencilPropertyId;

		private readonly global::System.Collections.Generic.List<global::FUnit.CharacterStencilCollection.CharacterStencilEntry> entries = new global::System.Collections.Generic.List<global::FUnit.CharacterStencilCollection.CharacterStencilEntry>();

		public int EntryCount => entries.Count;

		public CharacterStencilCollection()
		{
			stencilPropertyId = global::UnityEngine.Shader.PropertyToID("_StencilValue");
		}

		public global::UnityEngine.Transform GetHipBone(int entryIndex)
		{
			return entries[entryIndex].hipBone;
		}

		public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>> GetRendererLists(int entryIndex)
		{
			return entries[entryIndex].renderers;
		}

		public void ClearAllStencilCharacters()
		{
			global::System.Collections.Generic.List<global::FUnit.CharacterStencilCollection.CharacterStencilEntry> list = entries;
			int count = list.Count;
			list.Clear();
		}

		public bool PruneDeadItems()
		{
			using (global::System.Collections.Generic.List<global::FUnit.CharacterStencilCollection.CharacterStencilEntry>.Enumerator enumerator = entries.GetEnumerator())
			{
				do
				{
					if (!enumerator.MoveNext())
					{
						return false;
					}
				}
				while (!(enumerator.Current.hipBone == null));
			}
			global::System.Collections.Generic.List<global::FUnit.CharacterStencilCollection.CharacterStencilEntry> list = entries;
			int count = list.Count;
			list.Clear();
			return true;
		}

		public void FindAllStencilCharacters()
		{
			FindEntries(entries);
			static void FindEntries(global::System.Collections.Generic.List<global::FUnit.CharacterStencilCollection.CharacterStencilEntry> entries)
			{
				int count = entries.Count;
				entries.Clear();
				global::UnityEngine.Animator[] array = UnityEngine.Object.FindObjectsOfType<global::UnityEngine.Animator>();
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.GameObject gameObject = array[(nint)num].gameObject;
						global::UnityEngine.Transform transform = gameObject.FindChildByName("Hips");
						if (!(transform == null))
						{
							global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>> dictionary = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>>();
							global::UnityEngine.Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
							if (componentsInChildren.Length >= 1)
							{
								long num3 = 0L;
								int num4 = 0;
								while (true)
								{
									global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num3];
									global::UnityEngine.Material[] materials = renderer.materials;
									int num5 = materials.Length;
									if (num5 >= 1)
									{
										if (num5 == 0)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										long num6 = 0L;
										int num7 = 0;
										while (true)
										{
											global::UnityEngine.Material material = materials[(nint)num6];
											if (material.HasProperty(stencilPropertyId))
											{
												int key = material.GetInt(stencilPropertyId);
												global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> list = ((!dictionary.TryGetValue(key, out var value)) ? new global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>() : value);
												list.Add(new RendererWithMaterialIndex(renderer, num7));
												dictionary[key] = list;
											}
											if (num5 + -1 == num7)
											{
												break;
											}
											if ((uint)(num7 + 1) >= (uint)materials.Length)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											num6 = (uint)(num7 + 1);
											num7++;
										}
									}
									if (num4 + 1 >= componentsInChildren.Length)
									{
										break;
									}
									num3 = (uint)(num4 + 1);
									num4++;
								}
							}
							if (dictionary.Count != 0)
							{
								global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>(dictionary.Keys);
								list2.Sort();
								global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>> list3 = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>>(list2.Count);
								foreach (int item in list2)
								{
									list3.Add(dictionary[item]);
								}
								entries.Add(new CharacterStencilEntry
								{
									hipBone = transform,
									renderers = list3
								});
							}
						}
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
	}
}
