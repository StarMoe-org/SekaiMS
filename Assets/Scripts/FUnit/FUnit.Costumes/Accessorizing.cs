using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Costumes
{
	public static class Accessorizing
	{
		public static void ApplyAccessory(global::UnityEngine.GameObject bodyRoot, global::UnityEngine.GameObject accessoryRoot)
		{
			if (!(bodyRoot == null) && !(accessoryRoot == null))
			{
				global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = accessoryRoot.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>(includeInactive: true);
				global::FUnit.SpringBone[] componentsInChildren2 = accessoryRoot.GetComponentsInChildren<global::FUnit.SpringBone>(includeInactive: true);
				GameObjectMerging.MergeUnityConstraints(accessoryRoot, bodyRoot);
				GameObjectMerging.MergeHierarchy(accessoryRoot.transform, bodyRoot.transform);
				GameObjectMerging.FixUpBones(componentsInChildren, accessoryRoot.transform, bodyRoot.transform);
				GameObjectMerging.FixUpSpringBones(bodyRoot, componentsInChildren2);
				FixRendererRootBones(bodyRoot, componentsInChildren);
				GameObjectMerging.MergeControllerConstraints(accessoryRoot, bodyRoot);
				Costuming.DestroyGameObject(accessoryRoot);
			}
		}

		public static void FixRendererRootBones(global::UnityEngine.GameObject rootObject, global::System.Collections.Generic.IList<global::UnityEngine.SkinnedMeshRenderer> renderers)
		{
			global::UnityEngine.Transform transform = Costuming.FindHeadBone(rootObject);
			if (transform == null)
			{
				return;
			}
			foreach (global::UnityEngine.SkinnedMeshRenderer renderer in renderers)
			{
				renderer.rootBone = transform;
				renderer.updateWhenOffscreen = true;
			}
		}
	}
}
