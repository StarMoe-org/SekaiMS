using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public class ColorSource
	{
		private class NullColorSource : IColorSource
		{
			public global::UnityEngine.Color GetColor()
			{
				return new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
			}

			public float GetIntensity()
			{
				return 1f;
			}

			public void SetColor(global::UnityEngine.Color newColor)
			{
			}

			public void SetIntensity(float newIntensity)
			{
			}
		}

		private class UnityLightColorSource : IColorSource
		{
			private readonly global::UnityEngine.Light light;

			public UnityLightColorSource(global::UnityEngine.Light sourceLight)
			{
				light = sourceLight;
			}

			public global::UnityEngine.Color GetColor()
			{
				return light.color;
			}

			public float GetIntensity()
			{
				return light.intensity;
			}

			public void SetColor(global::UnityEngine.Color newColor)
			{
				light.color = newColor;
			}

			public void SetIntensity(float newIntensity)
			{
				light.intensity = newIntensity;
			}
		}

		private readonly IColorSource[] colorSources;

		public ColorSource(global::UnityEngine.GameObject rootObject)
		{
			colorSources = FindColorSources(rootObject);
			static IColorSource[] FindColorSources(global::UnityEngine.GameObject gameObject)
			{
				global::UnityEngine.Behaviour[] components = gameObject.GetComponents<global::UnityEngine.Behaviour>();
				if (components == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Collections.Generic.List<global::FUnit.IColorSource> list = new global::System.Collections.Generic.List<global::FUnit.IColorSource>(components.Length);
				if (components.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						global::UnityEngine.Behaviour behaviour = components[(nint)num];
						if (behaviour is IColorSource item)
						{
							list.Add(item);
						}
						else if (behaviour is not null && behaviour is global::UnityEngine.Light)
						{
							list.Add(new UnityLightColorSource(behaviour as global::UnityEngine.Light));
						}
						if (num + 1L >= components.Length)
						{
							break;
						}
						num++;
					}
				}
				if (list.Count != 0)
				{
					return list.ToArray();
				}
				IColorSource[] array = new IColorSource[1];
				NullColorSource nullColorSource = new NullColorSource();
				if (nullColorSource != null)
				{
					if (nullColorSource is IColorSource)
					{
						array[0] = nullColorSource;
						return array;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = nullColorSource;
				return array;
			}
		}

		public global::UnityEngine.Color GetColor()
		{
			return colorSources[0].GetColor();
		}

		public float GetIntensity()
		{
			return colorSources[0].GetIntensity();
		}

		public void SetColor(global::UnityEngine.Color newColor)
		{
			IColorSource[] array = colorSources;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].SetColor(newColor);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetIntensity(float newIntensity)
		{
			IColorSource[] array = colorSources;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].SetIntensity(newIntensity);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public static global::UnityEngine.Color GetColor(global::UnityEngine.GameObject rootObject)
		{
			return new ColorSource(rootObject).GetColor();
		}

		public static float GetIntensity(global::UnityEngine.GameObject rootObject)
		{
			return new ColorSource(rootObject).GetIntensity();
		}

		public static void SetColor(global::UnityEngine.GameObject rootObject, global::UnityEngine.Color newColor)
		{
			new ColorSource(rootObject).SetColor(newColor);
		}

		public static void SetIntensity(global::UnityEngine.GameObject rootObject, float newIntensity)
		{
			new ColorSource(rootObject).SetIntensity(newIntensity);
		}
	}
}
