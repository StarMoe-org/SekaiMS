using System;
using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class MaterialFloatPropertyBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float value;

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			MaterialFloatPropertyController materialFloatPropertyController = ((playerData != null) ? (playerData as MaterialFloatPropertyController) : null);
			if (!(materialFloatPropertyController == null))
			{
				materialFloatPropertyController.propertyValue = value;
			}
		}
	}
}
