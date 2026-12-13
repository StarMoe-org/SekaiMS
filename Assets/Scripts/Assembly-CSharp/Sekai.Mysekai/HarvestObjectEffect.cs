using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HarvestObjectEffect : ManagedEffect
	{
		public override void Emit(EffectModel model)
		{
			base.transform.position = model.Position;
			global::UnityEngine.Transform transform = base.transform;
			float x = model.Rotate.x;
			float y = model.Rotate.y;
			float z = model.Rotate.z;
			transform.rotation = global::UnityEngine.Quaternion.Euler(x, y, z);
			Play(model);
		}
	}
}
