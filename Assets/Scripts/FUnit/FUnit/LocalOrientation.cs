using System.Runtime.CompilerServices;
using UnityEngine;

namespace FUnit
{
	internal readonly struct LocalOrientation
	{
		private readonly global::UnityEngine.Vector3 position;

		private readonly global::UnityEngine.Quaternion rotation;

		private readonly global::UnityEngine.Vector3 scale;

		public LocalOrientation(global::UnityEngine.Transform transform)
		{
			this = default;
			transform.GetLocalPositionAndRotation(out System.Runtime.CompilerServices.Unsafe.As<LocalOrientation, global::UnityEngine.Vector3>(ref this), out rotation);
			scale = transform.localScale;
		}

		public void ApplyToTransform(global::UnityEngine.Transform transform)
		{
			transform.localScale = scale;
			transform.SetLocalPositionAndRotation(position, rotation);
		}
	}
}
