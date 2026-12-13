using System;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiTutorialNavigateArrow : HeadUpDisplayBase, global::System.IDisposable
	{
		private bool setupFinished;

		public global::UnityEngine.Transform TargetTransform { get; private set; }

		private void Awake()
		{
			setupFinished = false;
		}

		public void Setup(global::UnityEngine.Transform targetTransform, float offsetY)
		{
			TargetTransform = targetTransform.transform;
			_offset.y = offsetY;
			Setup();
			setupFinished = true;
		}

		private void Update()
		{
			if (setupFinished && !global::CP.GameObjectUtility.IsNull(TargetTransform))
			{
				UpdatePosition(TargetTransform.position);
			}
		}

		public void Dispose()
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
