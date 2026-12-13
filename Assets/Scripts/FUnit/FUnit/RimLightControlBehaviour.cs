using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	public class RimLightControlBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public float intensity = 1f;

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			ColorMultiplyParameter colorMultiplyParameter = ((playerData != null) ? (playerData as ColorMultiplyParameter) : null);
			if (colorMultiplyParameter != null)
			{
				colorMultiplyParameter.color = color;
				colorMultiplyParameter.intensity = intensity;
			}
		}
	}
}
