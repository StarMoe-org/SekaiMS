using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit
{
	public class HeadNormalController : global::UnityEngine.MonoBehaviour
	{
		private struct SphereCenterUpdateInfo
		{
			public global::UnityEngine.Vector4 sphereCenter;

			private global::System.Collections.Generic.List<global::UnityEngine.Material> materials;

			public SphereCenterUpdateInfo(global::System.Collections.Generic.List<global::UnityEngine.Material> inputMaterials, global::UnityEngine.Vector3 inputSphereCenter)
			{
				this = default;
				global::System.Collections.Generic.List<global::UnityEngine.Material> list = ((inputMaterials == null) ? new global::System.Collections.Generic.List<global::UnityEngine.Material>() : inputMaterials);
				this.sphereCenter.x = inputSphereCenter.x;
				this.sphereCenter.y = inputSphereCenter.y;
				this.sphereCenter.z = inputSphereCenter.z;
				this.materials = list;
			}

			public void Apply(string propertyName)
			{
				foreach (global::UnityEngine.Material material in materials)
				{
					material.SetVector(propertyName, sphereCenter);
				}
			}
		}

		public float offset;

		public string sphereCenterProperty = "_NormalSphereCenter";

		public string headBoneName = "Character1_Head";

		private const float DefaultOffset = 0f;

		private const string DefaultSphereCenterProperty = "_NormalSphereCenter";

		private const string DefaultHeadBoneName = "Character1_Head";

		private global::System.Collections.Generic.List<global::FUnit.HeadNormalController.SphereCenterUpdateInfo> sphereCenterInfos;

		public void Apply()
		{
			sphereCenterInfos = AcquireSphereCenterUpdateInfos(gameObject, headBoneName, sphereCenterProperty, offset);
			foreach (SphereCenterUpdateInfo sphereCenterInfo in sphereCenterInfos)
			{
				sphereCenterInfo.Apply(sphereCenterProperty);
			}
		}

		public static global::UnityEngine.Vector4 ApplyTo(global::UnityEngine.GameObject rootObject, float workOffset = 0f, string workSphereCenterProperty = "_NormalSphereCenter", string workHeadBoneName = "Character1_Head")
		{
			global::System.Collections.Generic.List<global::FUnit.HeadNormalController.SphereCenterUpdateInfo>.Enumerator enumerator = AcquireSphereCenterUpdateInfos(rootObject, workHeadBoneName, workSphereCenterProperty, workOffset).GetEnumerator();
			float x = 0f;
			float y = 0f;
			float z = 0f;
			float w = 0f;
			try
			{
				while (enumerator.MoveNext())
				{
					SphereCenterUpdateInfo current = enumerator.Current;
					current.Apply(workSphereCenterProperty);
					float x2 = current.sphereCenter.x;
					float y2 = current.sphereCenter.y;
					float z2 = current.sphereCenter.z;
					w = current.sphereCenter.w;
					z = z2;
					y = y2;
					x = x2;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
		}

		private static global::System.Collections.Generic.List<global::FUnit.HeadNormalController.SphereCenterUpdateInfo> AcquireSphereCenterUpdateInfos(global::UnityEngine.GameObject rootObject, string headBoneNameToFind, string materialSphereCenterProperty, float sphereOffset)
		{
			global::System.Collections.Generic.List<global::FUnit.HeadNormalController.SphereCenterUpdateInfo> list = new global::System.Collections.Generic.List<global::FUnit.HeadNormalController.SphereCenterUpdateInfo>();
			global::UnityEngine.Vector3 position = GetSphereCenter(rootObject, headBoneNameToFind, sphereOffset);
			global::UnityEngine.Renderer[] componentsInChildren = rootObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
					global::System.Collections.Generic.List<global::UnityEngine.Material> list2 = GetFaceMaterials(renderer.materials, materialSphereCenterProperty);
					if (list2.Count != 0)
					{
						global::UnityEngine.Vector3 inputSphereCenter = renderer.transform.InverseTransformPoint(position);
						SphereCenterUpdateInfo sphereCenterUpdateInfo = default;
						list.Add(new SphereCenterUpdateInfo(list2, inputSphereCenter));
					}
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return list;
			static global::System.Collections.Generic.List<global::UnityEngine.Material> GetFaceMaterials(global::UnityEngine.Material[] sourceMaterials, string propertyName)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Material> list3;
				if (sourceMaterials != null)
				{
					list3 = new global::System.Collections.Generic.List<global::UnityEngine.Material>(sourceMaterials.Length);
					if (sourceMaterials.Length >= 1)
					{
						long num3 = 0L;
						while (true)
						{
							global::UnityEngine.Material material = sourceMaterials[(nint)num3];
							if (material != null && material.HasProperty(propertyName))
							{
								list3.Add(material);
							}
							if (num3 + 1L >= sourceMaterials.Length)
							{
								break;
							}
							num3++;
						}
					}
				}
				else
				{
					list3 = new global::System.Collections.Generic.List<global::UnityEngine.Material>();
				}
				return list3;
			}
			static global::UnityEngine.Vector3 GetSphereCenter(global::UnityEngine.GameObject root, string headBoneName, float num4)
			{
				global::UnityEngine.Transform transform = root.FindChildByName(headBoneName);
				float x;
				float y;
				float z;
				if (transform == null)
				{
					x = 0f;
					y = 0f;
					z = 0f;
				}
				else
				{
					global::UnityEngine.Vector3 position2 = transform.position;
					float x2 = position2.x;
					float num3Local2 = position2.y + num4;
					z = position2.z;
					y = num3Local2;
					x = x2;
				}
				return new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
			}
		}

		private void Start()
		{
			sphereCenterInfos = AcquireSphereCenterUpdateInfos(gameObject, headBoneName, sphereCenterProperty, offset);
		}

		private void LateUpdate()
		{
			foreach (SphereCenterUpdateInfo sphereCenterInfo in sphereCenterInfos)
			{
				sphereCenterInfo.Apply(sphereCenterProperty);
			}
		}
	}
}
