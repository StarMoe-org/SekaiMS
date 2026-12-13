using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	[global::UnityEngine.ExecuteAlways]
	public class NPCAvatarHeadLocator : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_headMaterials")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material[] _materials = new global::UnityEngine.Material[0];

		public void Setup(global::UnityEngine.Transform parent, global::UnityEngine.Material[] materials)
		{
			base.transform.SetParent(parent);
			base.transform.localPosition = new global::UnityEngine.Vector3
			{
				y = 0.6193f
			};
			_materials = materials;
			global::UnityEngine.Transform transform = parent.FindDeep("EX_IK_joint");
			if (transform != null)
			{
				base.transform.SetParent(transform);
			}
		}

		private void Update()
		{
			global::UnityEngine.Material[] materials = _materials;
			if (materials.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Material material = materials[(nint)num];
				if (!(material == null))
				{
					int headPosition = ShaderPropertyId.Character.HeadPosition;
					global::UnityEngine.Vector3 position = transform.position;
					material.SetVector(headPosition, new global::UnityEngine.Vector4
					{
						x = position.x,
						y = position.y,
						z = position.z
					});
				}
				if (num + 1L >= materials.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}
