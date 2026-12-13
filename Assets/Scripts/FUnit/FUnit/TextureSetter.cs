using System;
using System.Collections.Generic;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class TextureSetter : global::UnityEngine.MonoBehaviour
	{
		internal readonly struct MaterialGroup
		{
			public readonly string materialName;

			public readonly global::System.Collections.Generic.List<global::FUnit.TextureSet.MaterialEntry> materialEntries;

			public MaterialGroup(string materialName, global::System.Collections.Generic.List<global::FUnit.TextureSet.MaterialEntry> materialEntries)
			{
				this.materialName = materialName;
				this.materialEntries = ((materialEntries == null) ? new global::System.Collections.Generic.List<global::FUnit.TextureSet.MaterialEntry>() : materialEntries);
			}

			public override string ToString()
			{
				return string.Format("{0} : materialEntries: {1}", materialName, materialEntries.Count);
			}
		}

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::FUnit.TextureSet> textureSets;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private RendererTextureSetter[] textureSetters;

		private MeshSetter meshSetter;

		private bool appliedToMaterials;

		public global::System.Collections.Generic.IList<global::FUnit.TextureSet> Sets
		{
			get
			{
				global::System.Collections.Generic.List<global::FUnit.TextureSet> list = textureSets;
				if (list != null)
				{
					return list;
				}
				return global::System.Array.Empty<TextureSet>();
			}
		}

		public int SetCount => textureSets?.Count ?? 0;

		public void AddSet(TextureSet set)
		{
			string message;
			if (set == null)
			{
				message = "<b>" + name + "</b>にnullセット追加を拒否";
			}
			else
			{
				global::System.Collections.Generic.List<global::FUnit.TextureSet> list = textureSets;
				if (list == null)
				{
					textureSets = new global::System.Collections.Generic.List<global::FUnit.TextureSet>();
					list = textureSets;
				}
				int count = list.Count;
				if (count >= 1)
				{
					if (set == list[count + -1])
					{
						message = $"<b>{name}</b>にセット<b>{set}</b>は既に最後についてる";
						goto IL_0127;
					}
					list = textureSets;
				}
				list.Add(set);
				RecomposeTextures();
				MeshSetter meshSetter = this.meshSetter;
				if (meshSetter == null)
				{
					this.meshSetter = new MeshSetter();
					meshSetter = this.meshSetter;
				}
				meshSetter.AddSet(gameObject, set.MeshSet);
				return;
			}
			IL_0127:
			global::UnityEngine.Debug.LogWarning(message, gameObject);
		}

		public void AddSets(global::System.Collections.Generic.IList<global::FUnit.TextureSet> newSets)
		{
			global::System.Collections.Generic.List<global::FUnit.TextureSet> list = textureSets;
			if (list == null)
			{
				textureSets = new global::System.Collections.Generic.List<global::FUnit.TextureSet>();
				list = textureSets;
			}
			list.AddRange(newSets);
			RecomposeTextures();
			if (meshSetter == null)
			{
				meshSetter = new MeshSetter();
			}
			foreach (TextureSet newSet in newSets)
			{
				meshSetter.AddSet(gameObject, newSet.MeshSet);
			}
		}

		public void RemoveSet(TextureSet set)
		{
			global::System.Collections.Generic.List<global::FUnit.TextureSet> list = textureSets;
			if (list != null)
			{
				InternalRemoveSetInstances(list, set);
				RecomposeTextures();
				meshSetter?.RemoveSet(set.MeshSet);
			}
		}

		public void RemoveSets(global::System.Collections.Generic.IList<global::FUnit.TextureSet> setsToRemove)
		{
			global::System.Collections.Generic.List<global::FUnit.TextureSet> list = textureSets;
			if (list == null || setsToRemove == null || list.Count == 0 || setsToRemove.Count == 0)
			{
				return;
			}
			using (global::System.Collections.Generic.IEnumerator<global::FUnit.TextureSet> enumerator = setsToRemove.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					InternalRemoveSetInstances(set: enumerator.Current, textureSets: textureSets);
				}
			}
			RecomposeTextures();
			if (meshSetter == null)
			{
				return;
			}
			foreach (TextureSet item in setsToRemove)
			{
				meshSetter.RemoveSet(item.MeshSet);
			}
		}

		public void ClearSets()
		{
			global::System.Collections.Generic.List<global::FUnit.TextureSet> list = textureSets;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
				RecomposeTextures();
				meshSetter?.ClearSets();
			}
		}

		public void Apply()
		{
			RendererTextureSetter[] array = textureSetters;
			if (array == null || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].Apply();
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void ApplyToMaterials()
		{
			RecomposeTextures();
			RendererTextureSetter[] array = textureSetters;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].ApplyToMaterials();
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				textureSetters = global::System.Array.Empty<RendererTextureSetter>();
				appliedToMaterials = true;
			}
			else
			{
				textureSetters = global::System.Array.Empty<RendererTextureSetter>();
				appliedToMaterials = true;
			}
		}

		private static void InternalRemoveSetInstances(global::System.Collections.Generic.List<global::FUnit.TextureSet> textureSets, TextureSet set)
		{
			while (textureSets.Remove(set))
			{
			}
		}

		private void RecomposeTextures()
		{
			global::UnityEngine.Renderer[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			global::System.Collections.Generic.List<global::FUnit.TextureSet> list = textureSets;
			MaterialGroup[] materialGroups = BuildMaterialGroups(GetUniqueMaterialNames(list), list);
			ClearMaterialPropertyBlocks(textureSetters);
			textureSetters = RebuildSetters(textureSets, materialGroups, componentsInChildren, gameObject);
			appliedToMaterials = false;
			static MaterialGroup[] BuildMaterialGroups(global::System.Collections.Generic.List<string> materialNames, global::System.Collections.Generic.List<global::FUnit.TextureSet> textureSets)
			{
				int count = materialNames.Count;
				MaterialGroup[] arrayLocal2 = new MaterialGroup[count];
				if (count >= 1)
				{
					int num = 0;
					long num2 = 0L;
					while (true)
					{
						string text = materialNames[num];
						global::System.Collections.Generic.List<global::FUnit.TextureSet.MaterialEntry> list2 = new global::System.Collections.Generic.List<global::FUnit.TextureSet.MaterialEntry>();
						foreach (TextureSet textureSet2 in textureSets)
						{
							TextureSet.MaterialEntry[] materialEntries = textureSet2.MaterialEntries;
							if (materialEntries.Length >= 1)
							{
								long num3 = 0L;
								int num4 = 0;
								while (true)
								{
									TextureSet.MaterialEntry materialEntry = materialEntries[(nint)num3];
									if (materialEntry.MaterialName == text)
									{
										list2.Add(materialEntry);
									}
									if (num4 + 1 >= materialEntries.Length)
									{
										break;
									}
									num3 = (uint)(num4 + 1);
									num4++;
								}
							}
						}
						MaterialGroup materialGroup = default;
						arrayLocal2[(nint)num2] = new MaterialGroup(text, list2);
						if (num2 + 1L == (uint)count)
						{
							break;
						}
						num++;
						num2++;
					}
				}
				return arrayLocal2;
			}
			static global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Texture> BuildPropertyMap(global::System.Collections.Generic.IList<global::FUnit.TextureSet.MaterialEntry> group)
			{
				global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture> dictionary = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture>();
				foreach (TextureSet.MaterialEntry item in group)
				{
					TextureSet.TextureEntry[] textureEntries = item.TextureEntries;
					if (textureEntries.Length >= 1)
					{
						long numLocal2 = 0L;
						int num2Local2 = 0;
						while (true)
						{
							TextureSet.TextureEntry textureEntry = textureEntries[(nint)numLocal2];
							if (!(textureEntry.Texture == null))
							{
								dictionary[textureEntry.PropertyName] = textureEntry.Texture;
							}
							if (num2Local2 + 1 >= textureEntries.Length)
							{
								break;
							}
							numLocal2 = (uint)(num2Local2 + 1);
							num2Local2++;
						}
					}
				}
				return dictionary;
			}
			static void ClearMaterialPropertyBlocks(RendererTextureSetter[] textureSetters)
			{
				if (textureSetters != null)
				{
					global::UnityEngine.MaterialPropertyBlock properties = new global::UnityEngine.MaterialPropertyBlock();
					if (textureSetters.Length >= 1)
					{
						long numLocal3 = 0L;
						int num2Local3 = 0;
						while (true)
						{
							RendererWithMaterialIndex[] rendererEntries = textureSetters[(nint)numLocal3].RendererEntries;
							if (rendererEntries.Length >= 1)
							{
								long num3Local2 = 0L;
								int num4 = 0;
								while (true)
								{
									RendererWithMaterialIndex rendererWithMaterialIndex = rendererEntries[(nint)num3Local2];
									rendererWithMaterialIndex.renderer.SetPropertyBlock(properties, rendererWithMaterialIndex.materialIndex);
									if (num4 + 1 >= rendererEntries.Length)
									{
										break;
									}
									num3Local2 = (uint)(num4 + 1);
									num4++;
								}
							}
							if (num2Local3 + 1 >= textureSetters.Length)
							{
								break;
							}
							numLocal3 = (uint)(num2Local3 + 1);
							num2Local3++;
						}
					}
				}
			}
			static RendererTextureSetter.TextureProperty[] CompileTextureProperties(global::System.Collections.Generic.IList<global::FUnit.TextureSet.MaterialEntry> group)
			{
				global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Texture> dictionaryLocal2 = BuildPropertyMap(group);
				RendererTextureSetter.TextureProperty[] arrayLocal3 = new RendererTextureSetter.TextureProperty[dictionaryLocal2.Count];
				using global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<string, global::UnityEngine.Texture>> enumerator = dictionaryLocal2.GetEnumerator();
				long numLocal4 = 0L;
				int num2Local4 = 0;
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<string, global::UnityEngine.Texture> current = enumerator.Current;
					int id = global::UnityEngine.Shader.PropertyToID(current.Key);
					arrayLocal3[(nint)numLocal4] = new RendererTextureSetter.TextureProperty
					{
						id = id,
						texture = current.Value
					};
					numLocal4 = (uint)(num2Local4 + 1);
					num2Local4++;
				}
				return arrayLocal3;
			}
			static TextureSet FindTextureSetByMaterialName(global::System.Collections.Generic.IList<global::FUnit.TextureSet> textureSets, string materialName)
			{
				global::System.Collections.Generic.IEnumerator<global::FUnit.TextureSet> enumeratorLocal2 = textureSets.GetEnumerator();
				TextureSet textureSet;
				global::System.Exception ex2;
				try
				{
					while (enumeratorLocal2.MoveNext())
					{
						textureSet = enumeratorLocal2.Current;
						TextureSet.MaterialEntry[] materialEntriesLocal2 = textureSet.MaterialEntries;
						if (materialEntriesLocal2.Length < 1)
						{
							continue;
						}
						long numLocal5 = 0L;
						int num2Local5 = 0;
						while (!(materialEntriesLocal2[(nint)numLocal5].MaterialName == materialName))
						{
							if (num2Local5 + 1 >= materialEntriesLocal2.Length)
							{
								goto IL_0019;
							}
							numLocal5 = (uint)(num2Local5 + 1);
							num2Local5++;
						}
						goto IL_0141;
						IL_0019:;
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_016e;
				}
				ex2 = null;
				IL_016e:
				if (enumeratorLocal2 != null)
				{
					textureSet = null;
					goto IL_0199;
				}
				textureSet = null;
				goto IL_01a8;
				IL_0141:
				if (enumeratorLocal2 != null)
				{
					ex2 = null;
					goto IL_0199;
				}
				ex2 = null;
				IL_01a8:
				if (ex2 == null)
				{
					return textureSet;
				}
				throw ex2;
				IL_0199:
				enumeratorLocal2.Dispose();
				goto IL_01a8;
			}
			static global::System.Collections.Generic.List<string> GetUniqueMaterialNames(global::System.Collections.Generic.List<global::FUnit.TextureSet> textureSets)
			{
				global::System.Collections.Generic.List<string> list2Local2 = new global::System.Collections.Generic.List<string>();
				foreach (TextureSet textureSet3 in textureSets)
				{
					TextureSet.MaterialEntry[] materialEntriesLocal3 = textureSet3.MaterialEntries;
					if (materialEntriesLocal3.Length >= 1)
					{
						long numLocal6 = 0L;
						int num2Local6 = 0;
						while (true)
						{
							string materialName = materialEntriesLocal3[(nint)numLocal6].MaterialName;
							if (!list2Local2.Contains(materialName))
							{
								list2Local2.Add(materialName);
							}
							if (num2Local6 + 1 >= materialEntriesLocal3.Length)
							{
								break;
							}
							numLocal6 = (uint)(num2Local6 + 1);
							num2Local6++;
						}
					}
				}
				return list2Local2;
			}
			static RendererTextureSetter[] RebuildSetters(global::System.Collections.Generic.List<global::FUnit.TextureSet> textureSets, MaterialGroup[] array, global::UnityEngine.Renderer[] renderers, global::UnityEngine.GameObject logContext)
			{
				global::System.Collections.Generic.List<global::FUnit.RendererTextureSetter> list2Local3 = new global::System.Collections.Generic.List<global::FUnit.RendererTextureSetter>();
				if (array.Length >= 1)
				{
					long numLocal7 = 0L;
					while (true)
					{
						string materialName = array[(nint)numLocal7].materialName;
						global::System.Collections.Generic.List<global::FUnit.TextureSet.MaterialEntry> materialEntriesLocal4 = array[(nint)numLocal7].materialEntries;
						RendererWithMaterialIndex[] array2 = RendererWithMaterialIndex.FindByMaterialName(renderers, materialName).CopyToArray();
						RendererTextureSetter.TextureProperty[] array3 = CompileTextureProperties(materialEntriesLocal4);
						int num2Local7 = array2.Length;
						int num3Local3 = array3.Length;
						if (num2Local7 >= 1 && num3Local3 >= 1)
						{
							list2Local3.Add(new RendererTextureSetter(array2, array3));
						}
						else if (num2Local7 != 0)
						{
							if (num3Local3 == 0)
							{
								global::UnityEngine.Debug.LogWarning("TextureSetter <b>" + logContext.name + "</b>: Material <b>" + materialName + "</b>: テクスチャーが見つかりません", logContext);
							}
						}
						else
						{
							TextureSet textureSet = FindTextureSetByMaterialName(textureSets, materialName);
							string text = ((!(textureSet != null)) ? "" : textureSet.name);
							global::UnityEngine.Debug.LogWarning("TextureSet <b>" + text + "</b> に登録されたマテリアル <b>" + materialName + "</b> はキャラクター <b>" + logContext.name + "</b> に見つかりませんでした。", (!(textureSet != null)) ? ((UnityEngine.Object)logContext) : ((UnityEngine.Object)textureSet));
							if (num3Local3 == 0)
							{
								global::UnityEngine.Debug.LogWarning("TextureSetter <b>" + logContext.name + "</b>: Material <b>" + materialName + "</b>: テクスチャーが見つかりません", logContext);
							}
						}
						if (numLocal7 + 1L >= array.Length)
						{
							break;
						}
						numLocal7++;
					}
					return list2Local3.ToArray();
				}
				return list2Local3.ToArray();
			}
		}

		private void Awake()
		{
			if (textureSets == null)
			{
				textureSets = new global::System.Collections.Generic.List<global::FUnit.TextureSet>();
			}
		}

		private void Start()
		{
			if (!appliedToMaterials)
			{
				RecomposeTextures();
			}
		}

		private void LateUpdate()
		{
			Apply();
		}
	}
}
