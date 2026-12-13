using System;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixtureIdleAnimationItem : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		public global::UnityEngine.Animator Animator => _animator;

		public void SetUpImportOption(global::UnityEngine.Animator animator)
		{
			_animator = animator;
		}

		public void InitializeItemRoot()
		{
			global::UnityEngine.Transform transform = base.transform.Find("item_root");
			if (!global::CP.GameObjectUtility.IsNull(transform))
			{
				SetScaleToZeroForChildren(transform);
			}
		}

		private void SetScaleToZeroForChildren(global::UnityEngine.Transform parent)
		{
			foreach (object item in parent)
			{
				if (item != null)
				{
					bool flag = item is global::UnityEngine.Transform;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::UnityEngine.Transform transform = item as global::UnityEngine.Transform;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::UnityEngine.Transform transform2 = item as global::UnityEngine.Transform;
				transform2.localScale = global::UnityEngine.Vector3.zero;
				SetScaleToZeroForChildren(transform2);
			}
		}
	}
}
