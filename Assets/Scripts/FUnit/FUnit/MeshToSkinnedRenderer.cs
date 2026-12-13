using System;
using System.Collections.Generic;
using FUnit.ListUtilExtensions;
using UnityEngine;
using UnityEngine.Rendering;

namespace FUnit
{
	public static class MeshToSkinnedRenderer
	{
		private readonly struct RendererProperties
		{
			private readonly global::UnityEngine.Material[] sharedMaterials;

			private readonly global::UnityEngine.Rendering.LightProbeUsage lightProbeUsage;

			private readonly global::UnityEngine.Rendering.ReflectionProbeUsage reflectionProbeUsage;

			private readonly global::UnityEngine.Transform probeAnchor;

			private readonly global::UnityEngine.Rendering.ShadowCastingMode shadowCastingMode;

			private readonly bool receiveShadows;

			private readonly global::UnityEngine.MotionVectorGenerationMode motionVectorGenerationMode;

			private readonly bool allowOcclusionWhenDynamic;

			public RendererProperties(global::UnityEngine.Renderer renderer)
			{
				sharedMaterials = renderer.sharedMaterials;
				lightProbeUsage = renderer.lightProbeUsage;
				reflectionProbeUsage = renderer.reflectionProbeUsage;
				probeAnchor = renderer.probeAnchor;
				shadowCastingMode = renderer.shadowCastingMode;
				receiveShadows = renderer.receiveShadows;
				motionVectorGenerationMode = renderer.motionVectorGenerationMode;
				allowOcclusionWhenDynamic = renderer.allowOcclusionWhenDynamic;
			}

			public void ApplyToRenderer(global::UnityEngine.Renderer renderer)
			{
				renderer.sharedMaterials = sharedMaterials;
				renderer.lightProbeUsage = lightProbeUsage;
				renderer.reflectionProbeUsage = reflectionProbeUsage;
				renderer.probeAnchor = probeAnchor;
				renderer.shadowCastingMode = shadowCastingMode;
				renderer.receiveShadows = receiveShadows;
				renderer.motionVectorGenerationMode = motionVectorGenerationMode;
				renderer.allowOcclusionWhenDynamic = allowOcclusionWhenDynamic;
			}
		}

		public static global::UnityEngine.SkinnedMeshRenderer ConvertToSkinnedMeshRenderer(global::UnityEngine.MeshRenderer meshRenderer, global::UnityEngine.Transform rootBone = null, global::System.Collections.Generic.IList<global::UnityEngine.Transform> bones = null)
		{
			RendererProperties rendererProperties = default;
			rendererProperties = new RendererProperties(meshRenderer);
			global::UnityEngine.GameObject gameObject = meshRenderer.gameObject;
			global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = gameObject.AddComponent<global::UnityEngine.SkinnedMeshRenderer>();
			global::UnityEngine.MeshFilter component = gameObject.GetComponent<global::UnityEngine.MeshFilter>();
			bool flag = component != null;
			if (flag)
			{
				skinnedMeshRenderer.sharedMesh = component.sharedMesh;
			}
			skinnedMeshRenderer.rootBone = rootBone;
			global::UnityEngine.Transform[] array;
			if (bones != null)
			{
				array = bones.CopyToArray();
				if (array == null)
				{
					flag = flag && bones != null;
					array = global::System.Array.Empty<global::UnityEngine.Transform>();
				}
				else
				{
					flag = flag && bones != null;
				}
			}
			else
			{
				array = global::System.Array.Empty<global::UnityEngine.Transform>();
			}
			skinnedMeshRenderer.bones = array;
			rendererProperties.ApplyToRenderer(skinnedMeshRenderer);
			UnityEngine.Object.DestroyImmediate(meshRenderer);
			if (flag)
			{
				UnityEngine.Object.DestroyImmediate(component);
			}
			return skinnedMeshRenderer;
		}
	}
}
