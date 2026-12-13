using UnityEngine;

namespace FUnit
{
	public static class FacialUtilities
	{
		public static void ResetFacial(global::UnityEngine.GameObject charaRoot)
		{
			global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = charaRoot.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>(includeInactive: true);
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = componentsInChildren[(nint)num];
					int blendShapeCount = skinnedMeshRenderer.sharedMesh.blendShapeCount;
					if (blendShapeCount >= 1)
					{
						int num3 = 0;
						while (true)
						{
							skinnedMeshRenderer.SetBlendShapeWeight(num3, 0f);
							if (blendShapeCount == num3 + 1)
							{
								break;
							}
							num3++;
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
			if (charaRoot.TryGetComponent<EyeLookNew>(out var component))
			{
				component.ResetEyeLookAnimation();
			}
		}
	}
}
