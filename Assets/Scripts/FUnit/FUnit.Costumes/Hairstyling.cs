using UnityEngine;

namespace FUnit.Costumes
{
	public static class Hairstyling
	{
		public static void ApplyHairstyle(global::UnityEngine.GameObject bodyRoot, global::UnityEngine.GameObject hairstyleRoot)
		{
			global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = hairstyleRoot.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>(includeInactive: true);
			global::FUnit.SpringBone[] componentsInChildren2 = hairstyleRoot.GetComponentsInChildren<global::FUnit.SpringBone>(includeInactive: true);
			GameObjectMerging.MergeUnityConstraints(hairstyleRoot, bodyRoot);
			GameObjectMerging.MergeHierarchy(hairstyleRoot.transform, bodyRoot.transform);
			GameObjectMerging.FixUpBones(componentsInChildren, hairstyleRoot.transform, bodyRoot.transform);
			GameObjectMerging.FixUpSpringBones(bodyRoot, componentsInChildren2);
			GameObjectMerging.MergeControllerConstraints(hairstyleRoot, bodyRoot);
			GameObjectMerging.MergeDrivenKeys(hairstyleRoot, bodyRoot);
			FixHairRenderers(bodyRoot, componentsInChildren);
			Costuming.DestroyGameObject(hairstyleRoot);
			static void FixHairRenderers(global::UnityEngine.GameObject bodyRoot2, global::UnityEngine.SkinnedMeshRenderer[] hairSkinnedRenderers)
			{
				global::UnityEngine.Transform rootBone = Costuming.FindHeadBone(bodyRoot2);
				if (hairSkinnedRenderers.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = hairSkinnedRenderers[(nint)num];
						skinnedMeshRenderer.rootBone = rootBone;
						skinnedMeshRenderer.updateWhenOffscreen = true;
						if (num2 + 1 >= hairSkinnedRenderers.Length)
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
