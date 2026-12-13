using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.SkinnedMeshRenderer))]
	public class HideTooth : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("付属のSkinnedMeshRendererの歯マテリアルの番号。\nこのマテリアルが当たっているポリゴンが表示・非表示になります。")]
		private int materialIndex;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("歯の表示・非表示を決めるブレンドシェイプ番号")]
		private int blendShapeIndex;

		[global::UnityEngine.RangeAttribute(0f, 100f)]
		[global::UnityEngine.TooltipAttribute("歯の表示・非表示を切り替えるブレンドシェイプウェイトの閾値。\n対象のブレンドシェイプウェイトがこれを超えると歯が非表示になります。\nUnity基準の 0～100 までの幅です。")]
		[global::UnityEngine.SerializeField]
		private float onOffWeight = 50f;

		private static readonly int cutoffPropertyId = global::UnityEngine.Shader.PropertyToID("_Cutoff");

		private global::UnityEngine.SkinnedMeshRenderer blendShapeRenderer;

		private int cachedBlendShapeCount;

		private global::UnityEngine.MaterialPropertyBlock propertyBlock;

		public int MaterialIndex
		{
			get
			{
				return materialIndex;
			}
			set
			{
				materialIndex = value;
			}
		}

		public int BlendShapeIndex
		{
			get
			{
				return blendShapeIndex;
			}
			set
			{
				blendShapeIndex = value;
			}
		}

		public void Apply()
		{
			int num = blendShapeIndex;
			if (((((num >= cachedBlendShapeCount) ? 1 : 0) & 1) | (int)((uint)num >> 31)) == 0 && !(blendShapeRenderer == null) && !(blendShapeRenderer.sharedMesh == null))
			{
				blendShapeRenderer.GetPropertyBlock(propertyBlock, materialIndex);
				float blendShapeWeight = blendShapeRenderer.GetBlendShapeWeight(blendShapeIndex);
				float num2 = onOffWeight;
				propertyBlock.SetFloat(cutoffPropertyId, (!(blendShapeWeight >= num2)) ? 0.5f : 2f);
				blendShapeRenderer.SetPropertyBlock(propertyBlock, materialIndex);
				if (!(blendShapeWeight >= num2))
				{
					blendShapeRenderer.SetBlendShapeWeight(blendShapeIndex, 0f);
				}
			}
		}

		private void Awake()
		{
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
		}

		private void Start()
		{
			cachedBlendShapeCount = 0;
			if (TryGetComponent<global::UnityEngine.SkinnedMeshRenderer>(out blendShapeRenderer) && blendShapeRenderer.sharedMesh != null)
			{
				cachedBlendShapeCount = blendShapeRenderer.sharedMesh.blendShapeCount;
			}
			if (propertyBlock == null)
			{
				propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
			}
		}

		private void LateUpdate()
		{
			Apply();
		}
	}
}
