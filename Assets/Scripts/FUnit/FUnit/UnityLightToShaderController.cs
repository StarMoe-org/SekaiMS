using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using ReSekai.Decompiler;
using UnityEngine;

namespace FUnit
{
	[global::UnityEngine.ExecuteInEditMode]
	public class UnityLightToShaderController : global::UnityEngine.MonoBehaviour
	{
		public interface ILightArbiter
		{
			bool ShouldGlobalControllerUseLight(global::UnityEngine.Light light);
		}

		[global::UnityEngine.HideInInspector]
		public int cullingMask = -1;

		public float charaShaderMaxBrightness = 10f;

		public global::UnityEngine.Color shadowColor;

		private const int MaxActiveLightCount = 4;

		private const int MaxActiveSpotLightCount = 5;

		private global::UnityEngine.Light[] directionalLights;

		private global::UnityEngine.Light[] pointLights;

		private global::UnityEngine.Light[] spotLights;

		private global::UnityEngine.Light[] activeDirectionalLights;

		private global::UnityEngine.Light[] activePointLights;

		private global::UnityEngine.Light[] activeSpotLights;

		private int maxBrightnessID;

		private int shadowColorID;

		private int[] directionalLightDirectionIDs;

		private int[] directionalLightColorIDs;

		private int[] pointLightPositionIDs;

		private int[] pointLightColorIDs;

		private int[] spotLightPositionIDs;

		private int[] spotLightDirectionIDs;

		private int[] spotLightColorIDs;

		private global::System.Collections.Generic.List<global::FUnit.UnityLightToShaderController.ILightArbiter> lightArbiters;

		[global::UnityEngine.ContextMenu("Find scene lights")]
		public void FindSceneLights()
		{
			global::System.Collections.Generic.IList<global::UnityEngine.Light> allLights = global::FUnit.GameObjectExtensions.GameObjectUtil.FindComponentsOfType<global::UnityEngine.Light>();
			directionalLights = FindLightsOfType(allLights, global::UnityEngine.LightType.Directional);
			pointLights = FindLightsOfType(allLights, global::UnityEngine.LightType.Point);
			spotLights = FindLightsOfType(allLights, global::UnityEngine.LightType.Spot);
			static global::UnityEngine.Light[] FindLightsOfType(global::System.Collections.Generic.IList<global::UnityEngine.Light> list, global::UnityEngine.LightType lightType)
			{
				int num = GetMatchingLightCount(list, lightType);
				global::UnityEngine.Light[] array = new global::UnityEngine.Light[num];
				using (global::System.Collections.Generic.IEnumerator<global::UnityEngine.Light> enumerator = list.GetEnumerator())
				{
					int num2 = 0;
					long num3 = 0L;
					while (enumerator.MoveNext())
					{
						global::UnityEngine.Light current = enumerator.Current;
						if (num2 == num)
						{
							break;
						}
						if (current.type == lightType)
						{
							array[(nint)num3] = current;
							num3 = (uint)(num2 + 1);
							num2++;
						}
					}
				}
				return array;
			}
			static int GetMatchingLightCount(global::System.Collections.Generic.IList<global::UnityEngine.Light> list, global::UnityEngine.LightType lightType)
			{
				using global::System.Collections.Generic.IEnumerator<global::UnityEngine.Light> enumerator = list.GetEnumerator();
				int num = 0;
				if (enumerator == null)
				{
					throw new global::System.NullReferenceException();
				}
				num = 0;
				while (enumerator.MoveNext())
				{
					num = ((enumerator.Current.type == lightType) ? (num + 1) : num);
				}
				return num;
			}
		}

		public void RegisterLightArbiter(ILightArbiter newArbiter)
		{
			global::System.Collections.Generic.List<global::FUnit.UnityLightToShaderController.ILightArbiter> list = lightArbiters;
			if (list == null)
			{
				lightArbiters = new global::System.Collections.Generic.List<global::FUnit.UnityLightToShaderController.ILightArbiter>();
				list = lightArbiters;
			}
			if (!list.Contains(newArbiter))
			{
				lightArbiters.Add(newArbiter);
			}
		}

		public void UnregisterLightArbiter(ILightArbiter arbiterToRemove)
		{
			global::System.Collections.Generic.List<global::FUnit.UnityLightToShaderController.ILightArbiter> list = lightArbiters;
			if (list != null && list.Contains(arbiterToRemove))
			{
				lightArbiters.Remove(arbiterToRemove);
			}
		}

		private void Start()
		{
			InitializeIDs();
			FindSceneLights();
			activeDirectionalLights = new global::UnityEngine.Light[4];
			activePointLights = new global::UnityEngine.Light[4];
			activeSpotLights = new global::UnityEngine.Light[5];
			if (lightArbiters == null)
			{
				lightArbiters = new global::System.Collections.Generic.List<global::FUnit.UnityLightToShaderController.ILightArbiter>();
			}
			global::UnityEngine.Shader.SetGlobalColor(CharaLighting.ShaderProperties.AdditiveColor, new global::UnityEngine.Color
			{
				a = 1f
			});
			global::UnityEngine.Shader.SetGlobalVector(CharaLighting.ShaderProperties.AdditiveColorData, global::UnityEngine.Vector4.zero);
			static int[] EnumeratePropertyIDs(int startIndex, int count, string prefix)
			{
				int[] array = new int[count];
				if (count >= 1)
				{
					int num = 0;
					long num2 = 0L;
					while (true)
					{
						array[(nint)num2] = global::UnityEngine.Shader.PropertyToID($"{prefix}{startIndex + num}");
						if ((uint)count == num2 + 1L)
						{
							break;
						}
						num++;
						num2++;
					}
					return array;
				}
				return array;
			}
			void InitializeIDs()
			{
				maxBrightnessID = global::UnityEngine.Shader.PropertyToID("_CharaShaderMaxBrightness");
				shadowColorID = global::UnityEngine.Shader.PropertyToID("_CharaShadowColor");
				directionalLightDirectionIDs = EnumeratePropertyIDs(1, 4, "_DirectionalLightDir");
				directionalLightColorIDs = EnumeratePropertyIDs(1, 4, "_DirectionalLightColor");
				pointLightPositionIDs = EnumeratePropertyIDs(1, 4, "_PointLightPos");
				pointLightColorIDs = EnumeratePropertyIDs(1, 4, "_PointLightColor");
				spotLightPositionIDs = EnumeratePropertyIDs(1, 5, "_SpotLightPos");
				spotLightDirectionIDs = EnumeratePropertyIDs(1, 5, "_SpotLightDir");
				spotLightColorIDs = EnumeratePropertyIDs(1, 5, "_SpotLightColor");
			}
		}

		private void ApplyDirectionalLights()
		{
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Light light = activeDirectionalLights[(nint)num];
				bool flag = light != null;
				int nameID = directionalLightDirectionIDs[(nint)num];
				int nameID2;
				float x;
				float y;
				float z;
				float w;
				if (flag)
				{
					global::UnityEngine.Vector3 forward = light.transform.forward;
					global::UnityEngine.Shader.SetGlobalVector(nameID, new global::UnityEngine.Vector4
					{
						x = -forward.x,
						y = -forward.y,
						z = -forward.z
					});
					nameID2 = directionalLightColorIDs[(nint)num];
					global::UnityEngine.Color color = light.color;
					float intensity = light.intensity;
					x = global::UnityEngine.Mathf.GammaToLinearSpace(color.r * intensity);
					y = global::UnityEngine.Mathf.GammaToLinearSpace(color.g * intensity);
					z = global::UnityEngine.Mathf.GammaToLinearSpace(color.b * intensity);
					w = color.a * intensity;
				}
				else
				{
					global::UnityEngine.Shader.SetGlobalVector(nameID, new global::UnityEngine.Vector4
					{
						x = 1f
					});
					nameID2 = directionalLightColorIDs[(nint)num];
					x = 0f;
					y = 0f;
					z = 0f;
					w = 0f;
				}
				global::UnityEngine.Shader.SetGlobalVector(nameID2, new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z,
					w = w
				});
				if (num + 1L == 4L)
				{
					break;
				}
				num++;
			}
		}

		private void ApplyPointLights()
		{
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Light light = activePointLights[(nint)num];
				float x;
				float y;
				float z;
				int nameID2;
				float w;
				if (light != null)
				{
					global::UnityEngine.Vector3 position = light.transform.position;
					float range = light.range;
					global::UnityEngine.Color color = light.color;
					float intensity = light.intensity;
					x = global::UnityEngine.Mathf.GammaToLinearSpace(color.r * intensity);
					y = global::UnityEngine.Mathf.GammaToLinearSpace(color.g * intensity);
					z = global::UnityEngine.Mathf.GammaToLinearSpace(color.b * intensity);
					int nameID = pointLightPositionIDs[(nint)num];
					global::UnityEngine.Vector4 value = new global::UnityEngine.Vector4
					{
						x = position.x,
						y = position.y,
						z = position.z
					};
					float num2 = 0.001f;
					float num3 = range;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					float num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3))))));
					float num7 = 0.001f;
					float num8 = range;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					value.w = 1f / (num6 * ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : ((!(num8 > num7)) ? num7 : num8)))))));
					global::UnityEngine.Shader.SetGlobalVector(nameID, value);
					nameID2 = pointLightColorIDs[(nint)num];
					w = 1f;
				}
				else
				{
					global::UnityEngine.Shader.SetGlobalVector(pointLightPositionIDs[(nint)num], default);
					nameID2 = pointLightColorIDs[(nint)num];
					x = 0f;
					y = 0f;
					z = 0f;
					w = 0f;
				}
				global::UnityEngine.Shader.SetGlobalVector(nameID2, new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z,
					w = w
				});
				if (num + 1L == 4L)
				{
					break;
				}
				num++;
			}
		}

		private void ApplySpotLights()
		{
			global::UnityEngine.Light[] array = activeSpotLights;
			for (long num = 0L; num < array.Length; num++)
			{
				GetSpotlightVectors(array[(nint)num], out var positionAndRange, out var directionAndCone, out var colorAndDiffuseFactor);
				global::UnityEngine.Shader.SetGlobalVector(spotLightPositionIDs[(nint)num], positionAndRange);
				global::UnityEngine.Shader.SetGlobalVector(spotLightDirectionIDs[(nint)num], directionAndCone);
				global::UnityEngine.Shader.SetGlobalVector(spotLightColorIDs[(nint)num], colorAndDiffuseFactor);
				array = activeSpotLights;
			}
			static void GetSpotlightVectors(global::UnityEngine.Light spotlight, out global::UnityEngine.Vector4 reference, out global::UnityEngine.Vector4 reference3, out global::UnityEngine.Vector4 reference2)
			{
				if (spotlight != null)
				{
					global::UnityEngine.Transform transform = spotlight.transform;
					global::UnityEngine.Vector3 position = transform.position;
					reference = new global::UnityEngine.Vector4
					{
						x = position.x,
						y = position.y,
						z = position.z
					};
					float range = spotlight.range;
					float num2 = 0.001f;
					float num3 = range;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					float num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3))))));
					float num7 = 0.001f;
					float num8 = range;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					reference.w = 1f / (num6 * ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : ((!(num8 > num7)) ? num7 : num8)))))));
					global::UnityEngine.Color color = spotlight.color;
					float intensity = spotlight.intensity;
					float x = global::UnityEngine.Mathf.GammaToLinearSpace(color.r * intensity);
					float y = global::UnityEngine.Mathf.GammaToLinearSpace(color.g * intensity);
					float z = global::UnityEngine.Mathf.GammaToLinearSpace(color.b * intensity);
					reference2 = new global::UnityEngine.Vector4
					{
						x = x,
						y = y,
						z = z,
						w = 1f
					};
					global::UnityEngine.Vector3 forward = transform.forward;
					reference3 = new global::UnityEngine.Vector4
					{
						x = -forward.x,
						y = -forward.y,
						z = -forward.z
					};
					reference3.w = global::ReSekai.Decompiler.NativeImports.cosf(spotlight.spotAngle * ((float)3.141592653589793 / 360f));
				}
				else
				{
					reference = default;
					reference2 = new global::UnityEngine.Vector4
					{
						x = 1f,
						w = 1f
					};
					reference3 = default;
				}
			}
		}

		private void LateUpdate()
		{
			global::UnityEngine.Shader.SetGlobalFloat(maxBrightnessID, charaShaderMaxBrightness);
			global::UnityEngine.Shader.SetGlobalColor(shadowColorID, shadowColor);
			FindActiveLights(directionalLights, activeDirectionalLights);
			FindActiveLights(pointLights, activePointLights);
			FindActiveLights(spotLights, activeSpotLights);
			ApplyDirectionalLights();
			ApplyPointLights();
			ApplySpotLights();
			static bool CanUseLight(global::UnityEngine.Light sourceLight, int cullingMask)
			{
				if (sourceLight != null)
				{
					if (!sourceLight.enabled)
					{
						return false;
					}
					if ((sourceLight.cullingMask & cullingMask) == 0)
					{
						return false;
					}
					return sourceLight.gameObject.activeInHierarchy;
				}
				return false;
			}
			void FindActiveLights(global::UnityEngine.Light[] sourceLights, global::UnityEngine.Light[] activeLights)
			{
				if (sourceLights == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Collections.Generic.List<global::FUnit.UnityLightToShaderController.ILightArbiter> list = lightArbiters;
				int num = activeLights.Length;
				int num3;
				if (list != null)
				{
					int num2 = sourceLights.Length;
					if (num2 < 1)
					{
						num3 = 0;
					}
					else if (num < 1)
					{
						num3 = 0;
					}
					else
					{
						if ((long)(uint)num2 == 0L)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						long num4 = 0L;
						long num5 = 0L;
						num3 = 0;
						while (true)
						{
							global::UnityEngine.Light light = sourceLights[(nint)num4];
							if (CanUseLight(light, cullingMask) && ShouldUseLight(light))
							{
								activeLights[(nint)num5] = light;
								num5 = (uint)(num3 + 1);
								num3++;
							}
							if (num4 + 1L >= num2 || num3 >= num)
							{
								break;
							}
							if ((uint)(num4 + 1L) >= (uint)sourceLights.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							num4++;
						}
					}
				}
				else
				{
					num3 = 0;
				}
				if (num3 < num)
				{
					int num6 = num3;
					long num7 = 0L;
					long num8 = (long)num - (long)num3;
					while (true)
					{
						if ((uint)num6 >= (uint)activeLights.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						activeLights[(nint)((num3 & 0x1FFFFFFFFFFFFFFFL) + num7)] = null;
						if (num8 == 1L)
						{
							break;
						}
						num6++;
						num7++;
						num8 += -1L;
					}
				}
			}
			bool ShouldUseLight(global::UnityEngine.Light sourceLight)
			{
				int num;
				using (global::System.Collections.Generic.List<global::FUnit.UnityLightToShaderController.ILightArbiter>.Enumerator enumerator = lightArbiters.GetEnumerator())
				{
					while (true)
					{
						if (!enumerator.MoveNext())
						{
							num = 5;
							break;
						}
						if (!enumerator.Current.ShouldGlobalControllerUseLight(sourceLight))
						{
							num = 4;
							break;
						}
					}
				}
				return num != 4;
			}
		}

		public UnityLightToShaderController()
		{
			shadowColor.r = 1f;
			shadowColor.g = 1f;
			shadowColor.b = 1f;
			shadowColor.a = 1f;
		}
	}
}
