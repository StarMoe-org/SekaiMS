using System;
using System.Collections.Generic;
using FUnit.ListUtilExtensions;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class LightingPreset
	{
		[global::System.SerializableAttribute]
		public class LightInfo
		{
			public string name = "";

			public global::UnityEngine.Vector3 eulerAngles;

			public global::UnityEngine.Color color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};

			public float intensity = 1f;

			public LightInfo()
			{
			}

			public LightInfo(string initialName, global::UnityEngine.Vector3 newEulerAngles, global::UnityEngine.Color newColor, float newIntensity)
			{
				name = initialName;
				eulerAngles = newEulerAngles;
				color = newColor;
				intensity = newIntensity;
			}

			public bool AreValuesEqual(LightInfo rhs)
			{
				if (rhs != null)
				{
					if (!(name == rhs.name))
					{
						return false;
					}
					float x = eulerAngles.x;
					float y = eulerAngles.y;
					float z = eulerAngles.z;
					float x2 = rhs.eulerAngles.x;
					float y2 = rhs.eulerAngles.y;
					float z2 = rhs.eulerAngles.z;
					if (!((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)) < 9.9999994E-11f))
					{
						return false;
					}
					float r = color.r;
					float g = color.g;
					float r2 = rhs.color.r;
					float g2 = rhs.color.g;
					float b = color.b;
					float a = color.a;
					float b2 = rhs.color.b;
					float a2 = rhs.color.a;
					if (!((a - a2) * (a - a2) + ((b - b2) * (b - b2) + ((r - r2) * (r - r2) + (g - g2) * (g - g2))) < 9.9999994E-11f))
					{
						return false;
					}
					return global::System.Math.Abs(intensity - rhs.intensity) < 0.0001f;
				}
				return false;
			}

			public override string ToString()
			{
				return name;
			}
		}

		public string name;

		public LightInfo[] lights;

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public LightingPreset()
		{
			name = "";
			lights = global::System.Array.Empty<LightInfo>();
		}

		public LightingPreset(string newName, global::System.Collections.Generic.IList<global::FUnit.LightingPreset.LightInfo> lightInfos)
		{
			name = newName;
			lights = lightInfos.CopyToArray();
		}

		public LightingPreset(string newName, global::System.Collections.Generic.IList<global::UnityEngine.GameObject> lightObjects)
		{
			name = newName;
			if (lightObjects != null)
			{
				global::System.Collections.Generic.List<global::FUnit.LightingPreset.LightInfo> list = new global::System.Collections.Generic.List<global::FUnit.LightingPreset.LightInfo>();
				foreach (global::UnityEngine.GameObject lightObject in lightObjects)
				{
					ColorSource colorSource = new ColorSource(lightObject);
					list.Add(new LightInfo(lightObject.name, lightObject.transform.localEulerAngles, colorSource.GetColor(), colorSource.GetIntensity()));
				}
				lights = list.ToArray();
			}
			else
			{
				lights = global::System.Array.Empty<LightInfo>();
			}
		}

		public static void ApplyToLights(global::System.Collections.Generic.IList<global::FUnit.LightingPreset.LightInfo> lightPresets, global::System.Collections.Generic.IList<global::UnityEngine.GameObject> lightObjects)
		{
			if (lightPresets == null || lightObjects == null)
			{
				return;
			}
			global::System.Collections.Generic.IDictionary<string, global::FUnit.LightingPreset.LightInfo> dictionary = BuildPresetMap(lightPresets);
			foreach (global::UnityEngine.GameObject lightObject in lightObjects)
			{
				if (dictionary.TryGetValue(lightObject.name, out var value))
				{
					lightObject.transform.localEulerAngles = value.eulerAngles;
					ColorSource colorSource = new ColorSource(lightObject);
					colorSource.SetColor(value.color);
					colorSource.SetIntensity(value.intensity);
				}
			}
			static global::System.Collections.Generic.IDictionary<string, global::FUnit.LightingPreset.LightInfo> BuildPresetMap(global::System.Collections.Generic.IList<global::FUnit.LightingPreset.LightInfo> list)
			{
				global::System.Collections.Generic.Dictionary<string, global::FUnit.LightingPreset.LightInfo> dictionary2 = new global::System.Collections.Generic.Dictionary<string, global::FUnit.LightingPreset.LightInfo>(global::System.StringComparer.OrdinalIgnoreCase);
				foreach (LightInfo item in list)
				{
					dictionary2[item.name] = item;
				}
				return dictionary2;
			}
		}

		public void ApplyToLights(global::System.Collections.Generic.IList<global::UnityEngine.GameObject> lightObjects)
		{
			ApplyToLights(lights, lightObjects);
		}

		public bool AreSettingsEqual(LightingPreset otherPreset)
		{
			LightInfo[] array = lights;
			bool flag;
			if (array != null)
			{
				LightInfo[] array2 = otherPreset.lights;
				if (array2 == null)
				{
					flag = false;
				}
				else
				{
					int num = array.Length;
					if (num != array2.Length)
					{
						flag = false;
					}
					else if (num >= 1)
					{
						int num2 = 0;
						long num3 = 0L;
						while (true)
						{
							if ((uint)num2 >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							LightInfo[] array3 = otherPreset.lights;
							if ((uint)num2 >= (uint)array3.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							LightInfo lightInfo = array[(nint)num3];
							if (lightInfo == null)
							{
								throw new global::System.NullReferenceException();
							}
							flag = lightInfo.AreValuesEqual(array3[(nint)num3]);
							if (num + -1 == num2)
							{
								break;
							}
							if (!flag)
							{
								return flag;
							}
							array = lights;
							num3 = (uint)(num2 + 1);
							num2++;
						}
					}
					else
					{
						flag = true;
					}
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		public void CopySettings(LightingPreset otherPreset)
		{
			lights = new global::System.Collections.Generic.List<global::FUnit.LightingPreset.LightInfo>(otherPreset.lights).ToArray();
		}

		public static LightInfo[] GetDefaultLightSettings()
		{
			LightInfo[] array = new LightInfo[4]
			{
				new LightInfo("Key Light", new global::UnityEngine.Vector3
				{
					x = 16.8f,
					y = 15.5f
				}, new global::UnityEngine.Color
				{
					r = 0.66667f,
					g = 0.66667f,
					b = 0.66667f
				}, 0.25f),
				new LightInfo("Specular Light", default, new global::UnityEngine.Color
				{
					r = 0.66667f,
					g = 0.66667f,
					b = 0.66667f
				}, 0.25f),
				new LightInfo("Rim Light", new global::UnityEngine.Vector3
				{
					x = 33.7f,
					y = 136.4f
				}, new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				}, 1f),
				null
			};
			LightInfo lightInfo = new LightInfo("Shadow Light", new global::UnityEngine.Vector3
			{
				x = 32f,
				y = 8f
			}, new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			}, 1f);
			if (lightInfo != null)
			{
				array[3] = lightInfo;
				return array;
			}
			array[3] = lightInfo;
			return array;
		}

		public override string ToString()
		{
			return name;
		}
	}
}
