using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FollowEffect : ManagedEffect
	{
		public override void Emit(EffectModel model)
		{
			Model = model;
			if (Model?.Transform != null)
			{
				global::UnityEngine.Transform transform = base.transform;
				global::UnityEngine.Vector3 position = Model.Transform.position;
				EffectModel model2 = Model;
				float y = model2.Offset.y;
				float z = model2.Offset.z;
				float x = model2.Offset.x;
				transform.position = new global::UnityEngine.Vector3
				{
					x = position.x + x,
					y = position.y + y,
					z = position.z + z
				};
				EffectModel model3 = Model;
				global::UnityEngine.Vector3 vector = ((!model3.InheritRotate) ? base.transform : model3.Transform).rotation.eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				EffectModel model4 = Model;
				global::UnityEngine.Vector3 vector3 = ((!model4.InheritRotate) ? base.transform : model4.Transform).rotation.eulerAngles;
				global::UnityEngine.Vector3 vector4 = vector3;
				EffectModel model5 = Model;
				global::UnityEngine.Vector3 vector5 = ((!model5.InheritRotate) ? base.transform : model5.Transform).rotation.eulerAngles;
				global::UnityEngine.Vector3 vector6 = vector5;
				base.transform.rotation = global::UnityEngine.Quaternion.Euler(vector2.x, vector4.y, vector6.z);
			}
			Play(model);
		}

		public void LateUpdate()
		{
			if (Model?.Transform != null)
			{
				global::UnityEngine.Transform transform = base.transform;
				global::UnityEngine.Vector3 position = Model.Transform.position;
				EffectModel model = Model;
				float y = model.Offset.y;
				float z = model.Offset.z;
				float x = model.Offset.x;
				transform.position = new global::UnityEngine.Vector3
				{
					x = position.x + x,
					y = position.y + y,
					z = position.z + z
				};
				EffectModel model2 = Model;
				global::UnityEngine.Vector3 vector = ((!model2.RotateFreezeX) ? model2.Transform : base.transform).rotation.eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				EffectModel model3 = Model;
				global::UnityEngine.Vector3 vector3 = ((!model3.RotateFreezeY) ? model3.Transform : base.transform).rotation.eulerAngles;
				global::UnityEngine.Vector3 vector4 = vector3;
				EffectModel model4 = Model;
				global::UnityEngine.Vector3 vector5 = ((!model4.RotateFreezeZ) ? model4.Transform : base.transform).rotation.eulerAngles;
				global::UnityEngine.Vector3 vector6 = vector5;
				base.transform.rotation = global::UnityEngine.Quaternion.Euler(vector2.x, vector4.y, vector6.z);
			}
		}
	}
}
