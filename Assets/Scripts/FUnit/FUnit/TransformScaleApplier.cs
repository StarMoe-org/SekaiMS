using System;
using UnityEngine;

namespace FUnit
{
	public class TransformScaleApplier : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("毎フレームLateUpdateにて自動的に適用するか否か")]
		public bool applyAutomatically = true;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("スケール元のキャラのボーン名等を指定します。\n空の場合はキャラのルートとします。\nルートからの相対パス（例：Reference/Hips/Spine）も単体の名前（例：Head）も可。")]
		private string sourceChildName = "Reference/Hips/Spine/Spine1/Spine2/Spine3/Neck/Head";

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("スケール値の元Transform。普段はキャラから検出するのでプレハブではNoneにします。")]
		private global::UnityEngine.Transform sourceTransform;

		[global::UnityEngine.TooltipAttribute("スケール値の反映先のTransform")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform targetTransform;

		public string SourceChildName
		{
			get
			{
				return sourceChildName;
			}
			set
			{
				sourceChildName = value;
			}
		}

		public global::UnityEngine.Transform SourceTransform
		{
			get
			{
				return sourceTransform;
			}
			set
			{
				sourceTransform = value;
			}
		}

		public global::UnityEngine.Transform TargetTransform
		{
			get
			{
				return targetTransform;
			}
			set
			{
				targetTransform = value;
			}
		}

		public static global::UnityEngine.Transform FindChild(global::UnityEngine.Transform root, string childPathOrName)
		{
			if (root == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(childPathOrName))
			{
				return root;
			}
			global::UnityEngine.Transform transform = root.Find(childPathOrName);
			if (transform != null)
			{
				return transform;
			}
			global::UnityEngine.Transform[] componentsInChildren = root.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true);
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					transform = componentsInChildren[(nint)num];
					if (childPathOrName.Equals(transform.name, global::System.StringComparison.OrdinalIgnoreCase))
					{
						return transform;
					}
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return null;
			}
			return null;
		}

		public void AssignSourceTransform(global::UnityEngine.Transform sourceRoot)
		{
			sourceTransform = FindChild(sourceRoot, sourceChildName);
		}

		[global::UnityEngine.ContextMenu("Apply now")]
		public void Apply()
		{
			if (sourceTransform != null && targetTransform != null)
			{
				global::UnityEngine.Transform transform = sourceTransform;
				targetTransform.localScale = transform.localScale;
			}
		}

		private void LateUpdate()
		{
			if (applyAutomatically)
			{
				Apply();
			}
		}
	}
}
