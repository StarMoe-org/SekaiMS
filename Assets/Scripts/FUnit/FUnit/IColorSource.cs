using UnityEngine;

namespace FUnit
{
	public interface IColorSource
	{
		global::UnityEngine.Color GetColor();

		float GetIntensity();

		void SetColor(global::UnityEngine.Color newColor);

		void SetIntensity(float newIntensity);
	}
}
