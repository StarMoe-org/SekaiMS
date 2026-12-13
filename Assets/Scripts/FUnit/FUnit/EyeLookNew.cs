using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteAlways]
	public class EyeLookNew : global::UnityEngine.MonoBehaviour
	{
		public interface IEyeLookListener
		{
			void OnPostComputeUVs(global::UnityEngine.Vector4[] eyeOffsets, global::UnityEngine.Vector4[] eyeHighlightOffsets);
		}

		public interface IEyeLookProvider
		{
			void ComputeUVs(EyeLookData eyeLookData, global::UnityEngine.Vector4[] eyeOffsets, global::UnityEngine.Vector4[] eyeHighlightRotations, global::UnityEngine.Vector4[] eyeHighlightOffsets);
		}

		public enum EyeSide
		{
			Left,
			Right
		}

		public enum EyeLookMode
		{
			Animation,
			LookAtTarget,
			Override
		}

		[global::System.SerializableAttribute]
		public class EyeMaterial
		{
			public readonly global::UnityEngine.Renderer renderer;

			public readonly int subMeshIndex;

			public readonly EyeSide side;

			public EyeMaterial(global::UnityEngine.Renderer renderer, int subMeshIndex, EyeSide side)
			{
				this.renderer = renderer;
				this.subMeshIndex = subMeshIndex;
				this.side = side;
			}

			public global::UnityEngine.Material GetMaterial()
			{
				return renderer.materials[subMeshIndex];
			}
		}

		[global::System.SerializableAttribute]
		public class EyeRenderer
		{
			public global::UnityEngine.Renderer renderer;

			public EyeSide side;

			public EyeRenderer(global::UnityEngine.Renderer renderer, EyeSide side)
			{
				this.renderer = renderer;
				this.side = side;
			}
		}

		[global::UnityEngine.HeaderAttribute("Data")]
		public EyeLookData eyeLookData;

		public global::UnityEngine.Transform selfEyePivot;

		[global::UnityEngine.HeaderAttribute("Mode")]
		public bool updateAutomatically = true;

		public EyeLookMode mode;

		[global::UnityEngine.HeaderAttribute("Target")]
		public global::UnityEngine.Vector3 lookAtTargetPosition;

		public float lookAtTargetRange = 40f;

		public float lookAtTargetAngleDot;

		[global::UnityEngine.HeaderAttribute("Override UVs")]
		public global::UnityEngine.Vector2 overrideLeftEyeUVs = default;

		public global::UnityEngine.Vector2 overrideRightEyeUVs = default;

		private static int offsetScaleProperty;

		private static int rotationProperty;

		private static int mirrorHighlightProperty;

		private static int highlightOffsetProperty;

		private static global::UnityEngine.MaterialPropertyBlock staticPropertyBlock;

		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		private EyeMaterial[] eyeMaterials;

		private EyeRenderer[] eyeRenderers;

		private EyeLookAnimation eyeLookAnimation;

		private EyeLookAtTarget eyeLookAtTarget;

		private EyeLookOverride eyeLookOverride;

		private global::UnityEngine.Vector4[] eyeOffsets;

		private global::UnityEngine.Vector4[] eyeHighlightRotations;

		private global::UnityEngine.Vector4[] eyeHighlightOffsets;

		private bool mirrorHighlights;

		private global::System.Collections.Generic.List<global::FUnit.EyeLookNew.IEyeLookListener> listeners;

		public EyeLookAnimation AnimationEyeLookProvider => eyeLookAnimation;

		public global::System.Collections.Generic.IList<global::FUnit.EyeLookNew.EyeMaterial> EyeMaterials => eyeMaterials;

		public global::System.Collections.Generic.IList<global::FUnit.EyeLookNew.EyeRenderer> EyeRenderers => eyeRenderers;

		public bool MirrorHighlights => mirrorHighlights;

		public global::UnityEngine.Vector2 AnimationEyeRatio
		{
			get
			{
				return eyeLookAnimation.AnimationEyeRatio;
			}
			set
			{
				eyeLookAnimation.AnimationEyeRatio = value;
			}
		}

		public float AnimationLookAtBlend => eyeLookAnimation?.AnimationLookAtBlend ?? 0f;

		public void Initialize()
		{
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			InitializeEyeLookProviders();
			FindEyeMaterials();
			InitializeVectors();
			InitializeProperties();
		}

		public static void BuildLookAtTargetUVs(global::UnityEngine.Vector2[] eyeUVs, global::UnityEngine.Vector4[] workEyeOffsets, global::UnityEngine.Vector4[] workEyeHighlightRotations, global::UnityEngine.Vector4[] workEyeHighlightOffsets)
		{
			int num = eyeUVs.Length;
			int num2 = workEyeOffsets.Length;
			if (((num >= num2) ? num2 : num) < 1)
			{
				return;
			}
			long num3 = 0L;
			while (true)
			{
				if ((ulong)(uint)num << 4 == (ulong)(num3 * 16L))
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((ulong)(uint)num2 << 4 == (ulong)(num3 * 16L))
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Vector2 vector = eyeUVs[(nint)num3];
				workEyeOffsets[(nint)num3] = new global::UnityEngine.Vector4
				{
					x = vector.x,
					y = vector.y,
					z = 1f,
					w = 1f
				};
				workEyeHighlightRotations[(nint)num3].x = 0f;
				if ((uint)num3 >= (uint)workEyeHighlightOffsets.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				workEyeHighlightOffsets[(nint)num3].x = 0f;
				workEyeHighlightOffsets[(nint)num3].y = 0f;
				if ((ulong)((num >= num2) ? ((uint)num2) : ((uint)num)) << 4 == (ulong)(num3 * 16L + 16L))
				{
					break;
				}
				num3++;
			}
		}

		public void SetMirrorHighlights(bool shouldMirror)
		{
			if (!global::UnityEngine.Application.isPlaying || mirrorHighlights == shouldMirror)
			{
				return;
			}
			EyeLookData eyeLookData = this.eyeLookData;
			mirrorHighlights = shouldMirror;
			string mirrorHighlightShaderKeyword = eyeLookData.mirrorHighlightShaderKeyword;
			EyeMaterial[] array = eyeMaterials;
			if (shouldMirror)
			{
				if (array.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Material material = array[(nint)num].GetMaterial();
					material.SetInt(mirrorHighlightProperty, shouldMirror ? 1 : 0);
					material.EnableKeyword(mirrorHighlightShaderKeyword);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				if (array.Length < 1)
				{
					return;
				}
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					global::UnityEngine.Material material2 = array[(nint)num3].GetMaterial();
					material2.SetInt(mirrorHighlightProperty, shouldMirror ? 1 : 0);
					material2.DisableKeyword(mirrorHighlightShaderKeyword);
					if (num4 + 1 >= array.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
		}

		public void AddPostUpdateListener(IEyeLookListener listener)
		{
			if (listener != null)
			{
				global::System.Collections.Generic.List<global::FUnit.EyeLookNew.IEyeLookListener> list = listeners;
				if (list == null)
				{
					listeners = new global::System.Collections.Generic.List<global::FUnit.EyeLookNew.IEyeLookListener>();
					list = listeners;
				}
				global::System.Collections.Generic.List<global::FUnit.EyeLookNew.IEyeLookListener> list2 = RemoveNulls(list);
				listeners = list;
				if (!listeners.Contains(listener))
				{
					listeners.Add(listener);
				}
			}
		}

		public void RemovePostUpdateListener(IEyeLookListener listener)
		{
			global::System.Collections.Generic.List<global::FUnit.EyeLookNew.IEyeLookListener> list = listeners;
			if (list != null)
			{
				bool flag = list.Remove(listener);
				global::System.Collections.Generic.List<global::FUnit.EyeLookNew.IEyeLookListener> list2 = listeners;
				global::System.Collections.Generic.List<global::FUnit.EyeLookNew.IEyeLookListener> list3 = RemoveNulls(list2);
				listeners = list2;
			}
		}

		public void ResetEyeLookAnimation()
		{
			eyeLookAnimation.ResetHelperTransforms();
		}

		public static void ApplyMany(global::System.Collections.Generic.List<global::FUnit.EyeLookNew> eyeLooks)
		{
			if (eyeLooks == null)
			{
				return;
			}
			int count = eyeLooks.Count;
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					EyeLookNew eyeLookNew = eyeLooks[num];
					((IEyeLookProvider)(eyeLookNew.mode switch
					{
						EyeLookMode.Animation => (object)eyeLookNew.eyeLookAnimation, 
						EyeLookMode.LookAtTarget => eyeLookNew.eyeLookAtTarget, 
						_ => eyeLookNew.eyeLookOverride, 
					}))?.ComputeUVs(eyeLookNew.eyeLookData, eyeLookNew.eyeOffsets, eyeLookNew.eyeHighlightRotations, eyeLookNew.eyeHighlightOffsets);
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
				if (count >= 1)
				{
					int num2 = 0;
					while (true)
					{
						EyeLookNew eyeLookNew2 = eyeLooks[num2];
						global::System.Collections.Generic.List<global::FUnit.EyeLookNew.IEyeLookListener> list = eyeLookNew2.listeners;
						if (list != null)
						{
							int count2 = list.Count;
							if (count2 >= 1)
							{
								global::UnityEngine.Vector4[] array = eyeLookNew2.eyeOffsets;
								global::UnityEngine.Vector4[] array2 = eyeLookNew2.eyeHighlightOffsets;
								int num3 = 0;
								while (true)
								{
									list[num3]?.OnPostComputeUVs(array, array2);
									if (num3 + 1 == count2)
									{
										break;
									}
									num3++;
								}
							}
						}
						if (num2 + 1 == count)
						{
							break;
						}
						num2++;
					}
				}
			}
			if (staticPropertyBlock == null)
			{
				staticPropertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			if (count < 1)
			{
				return;
			}
			int num4 = 0;
			while (true)
			{
				EyeLookNew eyeLookNew3 = eyeLooks[num4];
				EyeMaterial[] array3 = eyeLookNew3.eyeMaterials;
				int num5 = array3.Length;
				if (num5 >= 1)
				{
					if (num5 == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector4[] array4 = eyeLookNew3.eyeOffsets;
					global::UnityEngine.Vector4[] array5 = eyeLookNew3.eyeHighlightRotations;
					global::UnityEngine.Vector4[] array6 = eyeLookNew3.eyeHighlightOffsets;
					long num6 = 0L;
					int num7 = 1;
					while (true)
					{
						EyeMaterial eyeMaterial = array3[(nint)num6];
						global::UnityEngine.Renderer renderer = eyeMaterial.renderer;
						int subMeshIndex = eyeMaterial.subMeshIndex;
						renderer.GetPropertyBlock(staticPropertyBlock, subMeshIndex);
						if ((uint)(num7 + -1) >= (uint)array4.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = staticPropertyBlock;
						if (materialPropertyBlock == null)
						{
							throw new global::System.NullReferenceException();
						}
						materialPropertyBlock.SetVector(offsetScaleProperty, array4[(nint)num6]);
						if ((uint)(num7 + -1) >= (uint)array5.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.MaterialPropertyBlock materialPropertyBlock2 = staticPropertyBlock;
						if (materialPropertyBlock2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						materialPropertyBlock2.SetVector(rotationProperty, array5[(nint)num6]);
						if ((uint)(num7 + -1) >= (uint)array6.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.MaterialPropertyBlock materialPropertyBlock3 = staticPropertyBlock;
						if (materialPropertyBlock3 == null)
						{
							throw new global::System.NullReferenceException();
						}
						materialPropertyBlock3.SetVector(highlightOffsetProperty, array6[(nint)num6]);
						renderer.SetPropertyBlock(staticPropertyBlock, subMeshIndex);
						if (num5 == num7)
						{
							break;
						}
						if ((uint)num7 >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num6 = num7;
						num7++;
					}
				}
				if (num4 + 1 == count)
				{
					break;
				}
				num4++;
			}
		}

		public void Apply()
		{
			if (eyeMaterials == null)
			{
				return;
			}
			object obj = mode switch
			{
				EyeLookMode.Animation => (object)eyeLookAnimation, 
				EyeLookMode.LookAtTarget => eyeLookAtTarget, 
				_ => eyeLookOverride, 
			};
			if (obj == null)
			{
				return;
			}
			((IEyeLookProvider)obj).ComputeUVs(eyeLookData, eyeOffsets, eyeHighlightRotations, eyeHighlightOffsets);
			global::System.Collections.Generic.List<global::FUnit.EyeLookNew.IEyeLookListener> list = listeners;
			if (list != null)
			{
				int count = list.Count;
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						list[num]?.OnPostComputeUVs(eyeOffsets, eyeHighlightOffsets);
						if (num + 1 == count)
						{
							break;
						}
						list = listeners;
						num++;
					}
				}
			}
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
			EyeMaterial[] array = eyeMaterials;
			int num2 = array.Length;
			if (num2 < 1)
			{
				return;
			}
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				EyeMaterial eyeMaterial = array[(nint)num3];
				global::UnityEngine.Renderer renderer = eyeMaterial.renderer;
				int subMeshIndex = eyeMaterial.subMeshIndex;
				renderer.GetPropertyBlock(propertyBlock, subMeshIndex);
				global::UnityEngine.Vector4[] array2 = eyeOffsets;
				if ((uint)num4 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = propertyBlock;
				if (materialPropertyBlock == null)
				{
					throw new global::System.NullReferenceException();
				}
				materialPropertyBlock.SetVector(value: array2[(nint)num3], nameID: offsetScaleProperty);
				global::UnityEngine.Vector4[] array3 = eyeHighlightRotations;
				if ((uint)num4 >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock2 = propertyBlock;
				if (materialPropertyBlock2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				materialPropertyBlock2.SetVector(value: array3[(nint)num3], nameID: rotationProperty);
				global::UnityEngine.Vector4[] array4 = eyeHighlightOffsets;
				if ((uint)num4 >= (uint)array4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock3 = propertyBlock;
				if (materialPropertyBlock3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				materialPropertyBlock3.SetVector(value: array4[(nint)num3], nameID: highlightOffsetProperty);
				renderer.SetPropertyBlock(propertyBlock, subMeshIndex);
				if (num2 == num4 + 1)
				{
					break;
				}
				array = eyeMaterials;
				num3 = (uint)(num4 + 1);
				num4++;
			}
		}

		private static global::System.Collections.Generic.List<global::FUnit.EyeLookNew.IEyeLookListener> RemoveNulls(global::System.Collections.Generic.List<global::FUnit.EyeLookNew.IEyeLookListener> list)
		{
			if (list != null)
			{
				int count = list.Count;
				if (count + -1 < 0)
				{
					return list;
				}
				int num = count + -1;
				while (true)
				{
					if (list[num] == null)
					{
						list.RemoveAt(num);
					}
					if (num + -1 < 0)
					{
						break;
					}
					num += -1;
				}
				return list;
			}
			return list;
		}

		private void InitializeVectors()
		{
			int num = eyeMaterials?.Length ?? 0;
			eyeOffsets = new global::UnityEngine.Vector4[num];
			eyeHighlightRotations = new global::UnityEngine.Vector4[num];
			eyeHighlightOffsets = new global::UnityEngine.Vector4[num];
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				eyeOffsets[(nint)num2] = new global::UnityEngine.Vector4
				{
					z = 1f,
					w = 1f
				};
				global::UnityEngine.Vector4[] array = eyeHighlightRotations;
				if ((uint)num2 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2] = default;
				global::UnityEngine.Vector4[] array2 = eyeHighlightOffsets;
				if ((uint)num2 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)num2] = default;
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
			}
		}

		private void InitializeEyeLookProviders()
		{
			eyeLookAtTarget = new EyeLookAtTarget(this);
			eyeLookOverride = new EyeLookOverride(this);
			eyeLookAnimation = new EyeLookAnimation(this, eyeLookAtTarget);
		}

		private void InitializeProperties()
		{
			if (!(eyeLookData == null))
			{
				offsetScaleProperty = global::UnityEngine.Shader.PropertyToID(eyeLookData.offsetScalePropName);
				rotationProperty = global::UnityEngine.Shader.PropertyToID(eyeLookData.rotationPropName);
				mirrorHighlightProperty = global::UnityEngine.Shader.PropertyToID(eyeLookData.mirrorHighlightPropName);
				highlightOffsetProperty = global::UnityEngine.Shader.PropertyToID(eyeLookData.highlightOffsetPropName);
			}
		}

		private void FindEyeMaterials()
		{
			if (!(eyeLookData == null))
			{
				(EyeMaterial[], EyeRenderer[]) tuple = FindEyeMaterialsInHierarchy(gameObject, eyeLookData);
				eyeMaterials = tuple.Item1;
				eyeRenderers = tuple.Item2;
				EyeMaterial[] array = eyeMaterials;
				if (array.Length != 0)
				{
					mirrorHighlights = array[0].GetMaterial().IsKeywordEnabled(eyeLookData.mirrorHighlightShaderKeyword);
				}
			}
			static bool AddEyeIfMatching(global::UnityEngine.Renderer childRenderer, global::UnityEngine.Material[] materials, EyeSide side, string token, global::System.Collections.Generic.List<global::FUnit.EyeLookNew.EyeMaterial> eyeMaterials, global::System.Collections.Generic.List<global::FUnit.EyeLookNew.EyeRenderer> eyeRenderers)
			{
				int num = FindFirstEyeMaterialIndex(materials, token);
				if (num != -1)
				{
					eyeMaterials.Add(new EyeMaterial(childRenderer, num, side));
					eyeRenderers.Add(new EyeRenderer(childRenderer, side));
					return true;
				}
				return false;
			}
			static (EyeMaterial[], EyeRenderer[]) FindEyeMaterialsInHierarchy(global::UnityEngine.GameObject gameObject, EyeLookData eyeLookData)
			{
				global::System.Collections.Generic.List<global::FUnit.EyeLookNew.EyeMaterial> list = new global::System.Collections.Generic.List<global::FUnit.EyeLookNew.EyeMaterial>(2);
				global::System.Collections.Generic.List<global::FUnit.EyeLookNew.EyeRenderer> list2 = new global::System.Collections.Generic.List<global::FUnit.EyeLookNew.EyeRenderer>(2);
				(bool, bool) tuple2 = TryFindFast(gameObject, eyeLookData, list, list2);
				if (((uint)(((!tuple2.Item1) ? 1 : 0) & 1) | ((ulong)(uint)(((!tuple2.Item2) ? 1 : 0) & 1) << 8)) != 0L)
				{
					FindSlow(gameObject, eyeLookData, tuple2.Item1, tuple2.Item2, list, list2);
				}
				EyeMaterial[] item = list.ToArray();
				EyeRenderer[] item2 = list2.ToArray();
				(EyeMaterial[], EyeRenderer[]) tuple3 = default;
				return (item, item2);
			}
			static int FindFirstEyeMaterialIndex(global::UnityEngine.Material[] materials, string token)
			{
				int numLocal2 = materials.Length;
				int num3;
				if (numLocal2 >= 1)
				{
					if ((long)(uint)numLocal2 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num2 = 0L;
					num3 = 0;
					while (true)
					{
						global::UnityEngine.Material material = materials[(nint)num2];
						if (material != null && material.name.Contains(token, global::System.StringComparison.OrdinalIgnoreCase))
						{
							break;
						}
						if ((uint)numLocal2 + -1L == num2)
						{
							num3 = -1;
							break;
						}
						if ((uint)(num2 + 1L) >= (uint)materials.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num2++;
						num3++;
					}
				}
				else
				{
					num3 = -1;
				}
				return num3;
			}
			static void FindSlow(global::UnityEngine.GameObject gameObject, EyeLookData eyeLookData, bool foundLeftEye, bool foundRightEye, global::System.Collections.Generic.List<global::FUnit.EyeLookNew.EyeMaterial> eyeMaterials, global::System.Collections.Generic.List<global::FUnit.EyeLookNew.EyeRenderer> eyeRenderers)
			{
				global::UnityEngine.Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>();
				if (componentsInChildren.Length >= 1)
				{
					long numLocal3 = 0L;
					bool flag = foundLeftEye;
					bool flag2 = foundRightEye;
					while (true)
					{
						global::UnityEngine.Renderer renderer = componentsInChildren[(nint)numLocal3];
						global::UnityEngine.Material[] materials = GetRendererMaterials(renderer);
						int num2Local2;
						int num3;
						if (flag)
						{
							if (flag2)
							{
								num2Local2 = 1;
								flag = true;
								num3 = 1;
								goto IL_017e;
							}
							num2Local2 = 1;
							flag = true;
						}
						else
						{
							flag = AddEyeIfMatching(renderer, materials, EyeSide.Left, eyeLookData.leftEyeMaterialToken, eyeMaterials, eyeRenderers);
							if (flag2)
							{
								num2Local2 = (flag ? 1 : 0);
								num3 = 1;
								goto IL_017e;
							}
							num2Local2 = (flag ? 1 : 0);
						}
						num3 = (AddEyeIfMatching(renderer, materials, EyeSide.Right, eyeLookData.rightEyeMaterialToken, eyeMaterials, eyeRenderers) ? 1 : 0);
						IL_017e:
						if ((num3 & num2Local2) != 0 || numLocal3 + 1L >= componentsInChildren.Length)
						{
							break;
						}
						long num4 = numLocal3 + 1L;
						flag2 = num3 != 0;
						numLocal3 = num4;
						continue;
					}
				}
			}
			static global::UnityEngine.Material[] GetRendererMaterials(global::UnityEngine.Renderer renderer)
			{
				if (global::UnityEngine.Application.isPlaying)
				{
					return renderer.materials;
				}
				return renderer.sharedMaterials;
			}
			static (bool, bool) TryFindFast(global::UnityEngine.GameObject gameObject, EyeLookData eyeLookData, global::System.Collections.Generic.List<global::FUnit.EyeLookNew.EyeMaterial> eyeMaterials, global::System.Collections.Generic.List<global::FUnit.EyeLookNew.EyeRenderer> eyeRenderers)
			{
				global::UnityEngine.Transform transform = gameObject.transform;
				global::UnityEngine.Transform transform2 = transform.Find("MODEL/M_PupALL_L_A_Def");
				global::UnityEngine.Transform transform3 = transform.Find("MODEL/M_PupALL_R_A_Def");
				bool itemLocal2;
				bool item2Local2;
				if (!(transform2 == null))
				{
					global::UnityEngine.Renderer component;
					global::UnityEngine.Renderer component2;
					if (transform3 == null)
					{
						itemLocal2 = false;
						item2Local2 = false;
					}
					else if (!transform2.TryGetComponent<global::UnityEngine.Renderer>(out component))
					{
						itemLocal2 = false;
						item2Local2 = false;
					}
					else if (!transform3.TryGetComponent<global::UnityEngine.Renderer>(out component2))
					{
						itemLocal2 = false;
						item2Local2 = false;
					}
					else
					{
						itemLocal2 = AddEyeIfMatching(materials: GetRendererMaterials(component), token: eyeLookData.leftEyeMaterialToken, childRenderer: component, side: EyeSide.Left, eyeMaterials: eyeMaterials, eyeRenderers: eyeRenderers);
						item2Local2 = AddEyeIfMatching(materials: GetRendererMaterials(component2), token: eyeLookData.rightEyeMaterialToken, childRenderer: component2, side: EyeSide.Right, eyeMaterials: eyeMaterials, eyeRenderers: eyeRenderers);
					}
				}
				else
				{
					itemLocal2 = false;
					item2Local2 = false;
				}
				(bool, bool) tuple2 = default;
				return (itemLocal2, item2Local2);
			}
		}

		private void Awake()
		{
			if (selfEyePivot == null)
			{
				selfEyePivot = transform;
			}
			InitializeEyeLookProviders();
		}

		private void Start()
		{
			FindEyeMaterials();
			InitializeVectors();
			InitializeProperties();
		}

		private void LateUpdate()
		{
			if (updateAutomatically)
			{
				Apply();
			}
		}
	}
}
