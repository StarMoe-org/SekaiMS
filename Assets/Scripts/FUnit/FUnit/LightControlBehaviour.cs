using UnityEngine;
using UnityEngine.Playables;

namespace FUnit
{
	public class LightControlBehaviour : global::UnityEngine.Playables.PlayableBehaviour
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
			global::UnityEngine.Light light = ((playerData != null) ? (playerData as global::UnityEngine.Light) : null);
			if (light != null)
			{
				light.color = color;
				light.intensity = intensity;
			}
		}
	}
}
