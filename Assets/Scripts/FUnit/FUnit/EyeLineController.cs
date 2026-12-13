using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class EyeLineController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("右目のラインを非表示にする")]
		public bool disableRightEyeLine;

		[global::UnityEngine.TooltipAttribute("左目のラインを非表示にする")]
		public bool disableLeftEyeLine;

		[global::UnityEngine.TooltipAttribute("アクティブ化を結びつけたRenderer。たとえば他のRendererがオフになった時に目のラインを再び有効にしたい場合はここに当ててください。")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Renderer linkedRenderer;

		private static readonly int DisableRightSideId = global::UnityEngine.Shader.PropertyToID("_CharaLineDisableRightSide");

		private static readonly int DisableLeftSideId = global::UnityEngine.Shader.PropertyToID("_CharaLineDisableLeftSide");

		private global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> characterLineRenderers;

		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		public void FindLineRenderers(global::UnityEngine.GameObject rootObject)
		{
			global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> list = characterLineRenderers;
			if (list == null)
			{
				characterLineRenderers = new global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex>();
				list = characterLineRenderers;
			}
			int count = list.Count;
			list.Clear();
			global::UnityEngine.Renderer[] componentsInChildren = rootObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
				global::UnityEngine.Material[] array = ((!global::UnityEngine.Application.isPlaying) ? renderer.sharedMaterials : renderer.materials);
				int num3 = array.Length;
				if (num3 >= 1)
				{
					if (num3 == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num4 = 0L;
					int num5 = 0;
					while (true)
					{
						global::UnityEngine.Material material = array[(nint)num4];
						if (material.HasProperty(DisableRightSideId) || material.HasProperty(DisableLeftSideId))
						{
							characterLineRenderers.Add(new RendererWithMaterialIndex(renderer, num5));
						}
						if (num3 + -1 == num5)
						{
							break;
						}
						if ((uint)(num5 + 1) >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num4 = (uint)(num5 + 1);
						num5++;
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

		public static void InitializeControllers(global::UnityEngine.GameObject rootObject)
		{
			EyeLineController[] componentsInChildren = rootObject.GetComponentsInChildren<EyeLineController>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				componentsInChildren[(nint)num].FindLineRenderers(rootObject);
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void FindLineRenderers()
		{
			FindLineRenderers(FindRootObject(this));
			static global::UnityEngine.GameObject FindRootObject(global::UnityEngine.Component component)
			{
				CharaAnimator componentInParent = component.gameObject.GetComponentInParent<CharaAnimator>(includeInactive: true);
				global::UnityEngine.Component component2;
				if (!(componentInParent != null))
				{
					global::UnityEngine.Animator componentInParent2 = component.gameObject.GetComponentInParent<global::UnityEngine.Animator>(includeInactive: true);
					component2 = ((!(componentInParent2 != null)) ? ((global::UnityEngine.Component)component.transform.root) : ((global::UnityEngine.Component)componentInParent2));
				}
				else
				{
					component2 = componentInParent;
				}
				return component2.gameObject;
			}
		}

		private void Apply(bool disableRightSide, bool disableLeftSide)
		{
			global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> list = characterLineRenderers;
			if (list == null || list.Count == 0)
			{
				return;
			}
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
				list = characterLineRenderers;
			}
			foreach (RendererWithMaterialIndex item in list)
			{
				item.renderer.GetPropertyBlock(propertyBlock, item.materialIndex);
				propertyBlock.SetInt(DisableRightSideId, disableRightSide ? 1 : 0);
				propertyBlock.SetInt(DisableLeftSideId, disableLeftSide ? 1 : 0);
				item.renderer.SetPropertyBlock(propertyBlock, item.materialIndex);
			}
		}

		private void OnDisable()
		{
			Apply(disableRightSide: false, disableLeftSide: false);
		}

		private void Start()
		{
			global::System.Collections.Generic.List<global::FUnit.RendererWithMaterialIndex> list = characterLineRenderers;
			if (list != null)
			{
				if (list.Count == 0)
				{
					FindLineRenderers();
				}
			}
			else
			{
				FindLineRenderers();
			}
		}

		private void LateUpdate()
		{
			bool disableRightSide;
			bool disableLeftSide;
			if (linkedRenderer != null)
			{
				if (linkedRenderer.enabled)
				{
					if (!linkedRenderer.gameObject.activeInHierarchy)
					{
						disableRightSide = false;
						disableLeftSide = false;
					}
					else
					{
						disableRightSide = disableRightEyeLine;
						disableLeftSide = disableLeftEyeLine;
					}
				}
				else
				{
					disableRightSide = false;
					disableLeftSide = false;
				}
			}
			else
			{
				disableRightSide = disableRightEyeLine;
				disableLeftSide = disableLeftEyeLine;
			}
			Apply(disableRightSide, disableLeftSide);
		}
	}
}
