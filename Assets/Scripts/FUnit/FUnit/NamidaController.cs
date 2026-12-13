using System;
using System.Collections.Generic;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class NamidaController : global::UnityEngine.MonoBehaviour
	{
		internal struct RendererPair
		{
			private global::UnityEngine.SkinnedMeshRenderer sourceRenderer;

			private global::UnityEngine.SkinnedMeshRenderer targetRenderer;

			public RendererPair(global::UnityEngine.SkinnedMeshRenderer sourceRenderer, global::UnityEngine.SkinnedMeshRenderer targetRenderer)
			{
				this.sourceRenderer = sourceRenderer;
				this.targetRenderer = targetRenderer;
			}

			public void CopyBlendShapeWeights()
			{
				global::UnityEngine.Mesh mesh = ((sourceRenderer != null) ? sourceRenderer.sharedMesh : null);
				global::UnityEngine.Mesh mesh2 = ((targetRenderer != null) ? targetRenderer.sharedMesh : null);
				if (!(mesh != null) || !(mesh2 != null))
				{
					return;
				}
				int blendShapeCount = mesh.blendShapeCount;
				int blendShapeCount2 = mesh2.blendShapeCount;
				if (((blendShapeCount >= blendShapeCount2) ? blendShapeCount2 : blendShapeCount) < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = sourceRenderer;
					targetRenderer.SetBlendShapeWeight(num, skinnedMeshRenderer.GetBlendShapeWeight(num));
					if (((blendShapeCount >= blendShapeCount2) ? blendShapeCount2 : blendShapeCount) == num + 1)
					{
						break;
					}
					num++;
				}
			}
		}

		[global::UnityEngine.TooltipAttribute("涙マテリアル")]
		public global::UnityEngine.Material namidaMaterial;

		[global::UnityEngine.HeaderAttribute("レンダラー")]
		[global::UnityEngine.TooltipAttribute("Awakeにてレンダラーを自動検出")]
		public bool shouldFindRenderersOnAwake;

		[global::UnityEngine.TooltipAttribute("涙レンダラーが有効になってるかどうか")]
		public bool areNamidaRenderersActive = true;

		[global::UnityEngine.SerializeField]
		private RendererWithMaterialIndex[] namidaRenderers;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private global::UnityEngine.GameObject[] selfBuiltFaceGameObjects;

		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		private global::System.Collections.Generic.List<global::FUnit.NamidaController.RendererPair> rendererPairs;

		[global::UnityEngine.HeaderAttribute("マテリアルプロパティ")]
		public float _Drop_Size_X = 0.1f;

		public float _Drop_Size_Y = 0.0939f;

		public float _Drop_Offset_X = -2.13f;

		public float _Drop_Offset_Y = 0.23f;

		public float _Puddle_Rotate = -0.06f;

		public float _Drop_Rotate = -0.06f;

		public float _Mirror_X;

		public float _Drop_Noise_X;

		public float _Drop_Noise_Y;

		public float _Drop_Noise_Power = 0.942f;

		public float _Drop_Noise_Scale = 5.5f;

		public float _Drop_Slide = 1.015f;

		public float _Drop_Opacity = 0.999f;

		public float _Normal_Strange = 1f;

		public float _Puddle_Size_X = 0.0588f;

		public float _Puddle_Size_Y = 0.168f;

		public float _Puddle_Offset_X = -1.21f;

		public float _Puddle_Offset_Y = 0.45f;

		public float _Puddle_Noise_X = 0.31f;

		public float _Puddle_Noise_Y;

		public float _Puddle_Noise_X_Speed;

		public float _Puddle_Noise_Y_Speed;

		public float _Puddle_Noise_Power = 0.966f;

		public float _Puddle_Noise_Scale = 13.3f;

		public float _Puddle_Opacity = 0.697f;

		public float _Matcap_Bias;

		public void ApplyPropertiesFromSourceMaterial()
		{
			ApplyPropertiesFromSourceMaterial(namidaMaterial);
		}

		public static NamidaController BuildNamidaControllerAndFaceGameObjects(global::UnityEngine.GameObject rootObject, global::UnityEngine.Material namidaMaterial)
		{
			NamidaController namidaController = rootObject.AddComponent<NamidaController>();
			namidaController.namidaMaterial = namidaMaterial;
			namidaController.ApplyPropertiesFromSourceMaterial(namidaController.namidaMaterial);
			global::System.Collections.Generic.IList<global::UnityEngine.GameObject> list = namidaController.BuildNamidaFaceGameObjects();
			return namidaController;
		}

		public global::System.Collections.Generic.IList<global::UnityEngine.GameObject> BuildNamidaFaceGameObjects()
		{
			DestroySelfBuiltFaceGameObjects();
			global::System.Collections.Generic.IList<global::UnityEngine.GameObject> sourceObjects = FindFaceGameObjects(gameObject);
			selfBuiltFaceGameObjects = DuplicateGameObjects(sourceObjects, "Namida");
			rendererPairs = BuildRendererPairs(sourceObjects, selfBuiltFaceGameObjects);
			ApplyMaterialsToGameObjects(selfBuiltFaceGameObjects, namidaMaterial);
			namidaRenderers = GetRenderersWithMaterialIndices(selfBuiltFaceGameObjects);
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			return selfBuiltFaceGameObjects;
			static void ApplyMaterial(global::UnityEngine.GameObject targetObject, global::UnityEngine.Material material)
			{
				if (targetObject.TryGetComponent<global::UnityEngine.Renderer>(out var component))
				{
					global::UnityEngine.Material[] materials = BuildMaterialArray(material, component.materials.Length);
					component.materials = materials;
				}
			}
			static void ApplyMaterialsToGameObjects(global::System.Collections.Generic.IList<global::UnityEngine.GameObject> targetObjects, global::UnityEngine.Material material)
			{
				foreach (global::UnityEngine.GameObject targetObject in targetObjects)
				{
					ApplyMaterial(targetObject, material);
				}
			}
			static global::UnityEngine.Material[] BuildMaterialArray(global::UnityEngine.Material material, int count)
			{
				global::UnityEngine.Material[] array = new global::UnityEngine.Material[count];
				if (count >= 1)
				{
					long num = 0L;
					while (true)
					{
						if (material is not null && !(material is global::UnityEngine.Material))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num] = material;
						if ((uint)count == num + 1L)
						{
							break;
						}
						num++;
					}
					return array;
				}
				return array;
			}
			static global::System.Collections.Generic.List<global::FUnit.NamidaController.RendererPair> BuildRendererPairs(global::System.Collections.Generic.IList<global::UnityEngine.GameObject> list, global::System.Collections.Generic.IList<global::UnityEngine.GameObject> destinationObjects)
			{
				int count = list.Count;
				int count2 = destinationObjects.Count;
				global::System.Collections.Generic.List<global::FUnit.NamidaController.RendererPair> list2 = new global::System.Collections.Generic.List<global::FUnit.NamidaController.RendererPair>((count >= count2) ? count2 : count);
				if (((count >= count2) ? count2 : count) >= 1)
				{
					int numLocal2 = 0;
					while (true)
					{
						if (list[numLocal2].TryGetComponent<global::UnityEngine.SkinnedMeshRenderer>(out var componentLocal2) && destinationObjects[numLocal2].TryGetComponent<global::UnityEngine.SkinnedMeshRenderer>(out var component2))
						{
							list2.Add(new RendererPair(componentLocal2, component2));
						}
						if (numLocal2 + 1 == ((count >= count2) ? count2 : count))
						{
							break;
						}
						numLocal2++;
					}
					return list2;
				}
				return list2;
			}
			static global::UnityEngine.GameObject DuplicateGameObject(global::UnityEngine.GameObject sourceObject, string nameSuffix)
			{
				global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(sourceObject, sourceObject.transform.parent);
				gameObject.name = sourceObject.name + nameSuffix;
				return gameObject;
			}
			static global::UnityEngine.GameObject[] DuplicateGameObjects(global::System.Collections.Generic.IList<global::UnityEngine.GameObject> list, string nameSuffix)
			{
				int count = list.Count;
				global::UnityEngine.GameObject[] arrayLocal2 = new global::UnityEngine.GameObject[count];
				if (count >= 1)
				{
					int numLocal3 = 0;
					long num2 = 0L;
					while (true)
					{
						arrayLocal2[(nint)num2] = DuplicateGameObject(list[numLocal3], nameSuffix);
						if (num2 + 1L == (uint)count)
						{
							break;
						}
						numLocal3++;
						num2++;
					}
					return arrayLocal2;
				}
				return arrayLocal2;
			}
			static global::System.Collections.Generic.IList<global::UnityEngine.GameObject> FindFaceGameObjects(global::UnityEngine.GameObject rootObject)
			{
				string[] arrayLocal3 = new string[2] { "M_Eye_B_Def", "M_Mth_B_Def" };
				global::UnityEngine.Renderer[] componentsInChildren = rootObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
				global::System.Collections.Generic.List<global::UnityEngine.GameObject> listLocal2 = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
				int numLocal4 = componentsInChildren.Length;
				if (numLocal4 >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)numLocal4;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num4 = arrayLocal3.Length;
						if (num4 >= 1)
						{
							global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num2];
							int num5 = 0;
							long num6 = 0L;
							while (true)
							{
								if ((uint)num5 >= (uint)num4)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (renderer is null)
								{
									throw new global::System.NullReferenceException();
								}
								if (arrayLocal3[(nint)num6].Equals(renderer.name, global::System.StringComparison.OrdinalIgnoreCase))
								{
									listLocal2.Add(renderer.gameObject);
									break;
								}
								num4 = arrayLocal3.Length;
								if (num5 + 1 >= num4)
								{
									break;
								}
								num5++;
								num6++;
							}
						}
						int num7 = componentsInChildren.Length;
						if (num2 + 1L >= num7)
						{
							break;
						}
						num2++;
						num3 = (uint)num7;
					}
					return listLocal2;
				}
				return listLocal2;
			}
			static RendererWithMaterialIndex[] GetRenderersWithMaterialIndices(global::System.Collections.Generic.IList<global::UnityEngine.GameObject> gameObjects)
			{
				global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> listLocal3 = new global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>();
				foreach (global::UnityEngine.GameObject gameObject2 in gameObjects)
				{
					listLocal3.AddRange(RendererWithMaterialIndex.BuildFromAllMaterials(gameObject2.GetComponent<global::UnityEngine.Renderer>()));
				}
				return listLocal3.CopyToArray();
			}
		}

		public void DestroySelfBuiltFaceGameObjects()
		{
			if (selfBuiltFaceGameObjects != null)
			{
				bool isPlaying = global::UnityEngine.Application.isPlaying;
				global::UnityEngine.GameObject[] array = selfBuiltFaceGameObjects;
				if (!isPlaying)
				{
					if (array.Length < 1)
					{
						selfBuiltFaceGameObjects = global::System.Array.Empty<global::UnityEngine.GameObject>();
						return;
					}
					long num = 0L;
					while (true)
					{
						UnityEngine.Object.DestroyImmediate(array[(nint)num]);
						if (num + 1L >= array.Length)
						{
							break;
						}
						num++;
					}
					selfBuiltFaceGameObjects = global::System.Array.Empty<global::UnityEngine.GameObject>();
					return;
				}
				if (array.Length < 1)
				{
					selfBuiltFaceGameObjects = global::System.Array.Empty<global::UnityEngine.GameObject>();
					return;
				}
				long num2 = 0L;
				while (true)
				{
					UnityEngine.Object.Destroy(array[(nint)num2]);
					if (num2 + 1L >= array.Length)
					{
						break;
					}
					num2++;
				}
			}
			selfBuiltFaceGameObjects = global::System.Array.Empty<global::UnityEngine.GameObject>();
		}

		public void ApplyToRenderers()
		{
			RendererWithMaterialIndex[] array = namidaRenderers;
			global::System.Collections.Generic.List<global::FUnit.NamidaController.RendererPair>.Enumerator enumerator;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					RendererWithMaterialIndex rendererWithMaterialIndex = array[(nint)num];
					global::UnityEngine.Renderer renderer = rendererWithMaterialIndex.renderer;
					renderer.enabled = areNamidaRenderersActive;
					int materialIndex = rendererWithMaterialIndex.materialIndex;
					renderer.GetPropertyBlock(propertyBlock, materialIndex);
					ApplyFloatProperties();
					renderer.SetPropertyBlock(propertyBlock, materialIndex);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				enumerator = rendererPairs.GetEnumerator();
			}
			else
			{
				enumerator = rendererPairs.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.CopyBlendShapeWeights();
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public global::System.Collections.Generic.IList<global::UnityEngine.GameObject> GetNamidaGameObjects()
		{
			RendererWithMaterialIndex[] array = namidaRenderers;
			if (array != null)
			{
				if (array.Length == 0)
				{
					return global::System.Array.Empty<global::UnityEngine.GameObject>();
				}
				global::System.Collections.Generic.List<global::UnityEngine.GameObject> list = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>(array.Length);
				RendererWithMaterialIndex[] array2 = namidaRenderers;
				if (array2.Length < 1)
				{
					return list;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					RendererWithMaterialIndex rendererWithMaterialIndex = array2[(nint)num];
					if (!(rendererWithMaterialIndex.renderer == null))
					{
						global::UnityEngine.GameObject item = rendererWithMaterialIndex.renderer.gameObject;
						if (!list.Contains(item))
						{
							list.Add(item);
						}
					}
					if (num2 + 1 >= array2.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return global::System.Array.Empty<global::UnityEngine.GameObject>();
		}

		[global::UnityEngine.ContextMenu("既存の涙GameObjectを検出")]
		private void FindNamidaRenderers()
		{
			namidaRenderers = RendererWithMaterialIndex.FindWhere(gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(), (global::UnityEngine.Material material) => material != null).CopyToArray();
		}

		private void Awake()
		{
			if (shouldFindRenderersOnAwake)
			{
				FindNamidaRenderers();
			}
			else
			{
				if (namidaRenderers == null)
				{
					namidaRenderers = global::System.Array.Empty<RendererWithMaterialIndex>();
				}
				if (rendererPairs == null)
				{
					rendererPairs = new global::System.Collections.Generic.List<global::FUnit.NamidaController.RendererPair>();
				}
			}
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			ApplyPropertiesFromSourceMaterial(namidaMaterial);
		}

		private void LateUpdate()
		{
			ApplyToRenderers();
		}

		private void OnDestroy()
		{
			DestroySelfBuiltFaceGameObjects();
		}

		private void ApplyFloatProperties()
		{
			propertyBlock.SetFloat("_Drop_Size_X", _Drop_Size_X);
			propertyBlock.SetFloat("_Drop_Size_Y", _Drop_Size_Y);
			propertyBlock.SetFloat("_Drop_Offset_X", _Drop_Offset_X);
			propertyBlock.SetFloat("_Drop_Offset_Y", _Drop_Offset_Y);
			propertyBlock.SetFloat("_Puddle_Rotate", _Puddle_Rotate);
			propertyBlock.SetFloat("_Drop_Rotate", _Drop_Rotate);
			propertyBlock.SetFloat("_Mirror_X", _Mirror_X);
			propertyBlock.SetFloat("_Drop_Noise_X", _Drop_Noise_X);
			propertyBlock.SetFloat("_Drop_Noise_Y", _Drop_Noise_Y);
			propertyBlock.SetFloat("_Drop_Noise_Power", _Drop_Noise_Power);
			propertyBlock.SetFloat("_Drop_Noise_Scale", _Drop_Noise_Scale);
			propertyBlock.SetFloat("_Drop_Slide", _Drop_Slide);
			propertyBlock.SetFloat("_Drop_Opacity", _Drop_Opacity);
			propertyBlock.SetFloat("_Normal_Strange", _Normal_Strange);
			propertyBlock.SetFloat("_Puddle_Size_X", _Puddle_Size_X);
			propertyBlock.SetFloat("_Puddle_Size_Y", _Puddle_Size_Y);
			propertyBlock.SetFloat("_Puddle_Offset_X", _Puddle_Offset_X);
			propertyBlock.SetFloat("_Puddle_Offset_Y", _Puddle_Offset_Y);
			propertyBlock.SetFloat("_Puddle_Noise_X", _Puddle_Noise_X);
			propertyBlock.SetFloat("_Puddle_Noise_Y", _Puddle_Noise_Y);
			propertyBlock.SetFloat("_Puddle_Noise_X_Speed", _Puddle_Noise_X_Speed);
			propertyBlock.SetFloat("_Puddle_Noise_Y_Speed", _Puddle_Noise_Y_Speed);
			propertyBlock.SetFloat("_Puddle_Noise_Power", _Puddle_Noise_Power);
			propertyBlock.SetFloat("_Puddle_Noise_Scale", _Puddle_Noise_Scale);
			propertyBlock.SetFloat("_Puddle_Opacity", _Puddle_Opacity);
			propertyBlock.SetFloat("_Matcap_Bias", _Matcap_Bias);
		}

		public void ApplyPropertiesFromSourceMaterial(global::UnityEngine.Material sourceMaterial)
		{
			if (!(sourceMaterial == null))
			{
				_Drop_Size_X = sourceMaterial.GetFloat("_Drop_Size_X");
				_Drop_Size_Y = sourceMaterial.GetFloat("_Drop_Size_Y");
				_Drop_Offset_X = sourceMaterial.GetFloat("_Drop_Offset_X");
				_Drop_Offset_Y = sourceMaterial.GetFloat("_Drop_Offset_Y");
				_Puddle_Rotate = sourceMaterial.GetFloat("_Puddle_Rotate");
				_Drop_Rotate = sourceMaterial.GetFloat("_Drop_Rotate");
				_Mirror_X = sourceMaterial.GetFloat("_Mirror_X");
				_Drop_Noise_X = sourceMaterial.GetFloat("_Drop_Noise_X");
				_Drop_Noise_Y = sourceMaterial.GetFloat("_Drop_Noise_Y");
				_Drop_Noise_Power = sourceMaterial.GetFloat("_Drop_Noise_Power");
				_Drop_Noise_Scale = sourceMaterial.GetFloat("_Drop_Noise_Scale");
				_Drop_Slide = sourceMaterial.GetFloat("_Drop_Slide");
				_Drop_Opacity = sourceMaterial.GetFloat("_Drop_Opacity");
				_Normal_Strange = sourceMaterial.GetFloat("_Normal_Strange");
				_Puddle_Size_X = sourceMaterial.GetFloat("_Puddle_Size_X");
				_Puddle_Size_Y = sourceMaterial.GetFloat("_Puddle_Size_Y");
				_Puddle_Offset_X = sourceMaterial.GetFloat("_Puddle_Offset_X");
				_Puddle_Offset_Y = sourceMaterial.GetFloat("_Puddle_Offset_Y");
				_Puddle_Noise_X = sourceMaterial.GetFloat("_Puddle_Noise_X");
				_Puddle_Noise_Y = sourceMaterial.GetFloat("_Puddle_Noise_Y");
				_Puddle_Noise_X_Speed = sourceMaterial.GetFloat("_Puddle_Noise_X_Speed");
				_Puddle_Noise_Y_Speed = sourceMaterial.GetFloat("_Puddle_Noise_Y_Speed");
				_Puddle_Noise_Power = sourceMaterial.GetFloat("_Puddle_Noise_Power");
				_Puddle_Noise_Scale = sourceMaterial.GetFloat("_Puddle_Noise_Scale");
				_Puddle_Opacity = sourceMaterial.GetFloat("_Puddle_Opacity");
				_Matcap_Bias = sourceMaterial.GetFloat("_Matcap_Bias");
			}
		}
	}
}
