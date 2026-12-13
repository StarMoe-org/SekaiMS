using System;
using System.Collections.Generic;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit
{
	public class EyeLookAnimation : EyeLookNew.IEyeLookProvider
	{
		private class HelperPaths
		{
			public readonly PathNamePair[] eyeIds;

			public readonly PathNamePair bothEyes;

			public readonly PathNamePair[] highlightIds;

			public readonly PathNamePair bothHighlights;

			public readonly PathNamePair lookTargetSwitch;

			public readonly PathNamePair lookLocatorSwitch;

			public bool IsValid
			{
				get
				{
					PathNamePair[] array = eyeIds;
					if (array != null)
					{
						return array.Length == 2;
					}
					return false;
				}
			}

			public HelperPaths()
			{
				eyeIds = new PathNamePair[2]
				{
					new PathNamePair
					{
						path = "H_3_LookGrp/C_3_L_FaceLook_rot/C_3_L_FaceLook",
						name = "C_3_L_FaceLook"
					},
					new PathNamePair
					{
						path = "H_3_LookGrp/C_3_R_FaceLook_rot/C_3_R_FaceLook",
						name = "C_3_R_FaceLook"
					}
				};
				bothEyes = new PathNamePair
				{
					path = "H_3_LookGrp/C_3_C_FaceLook_rot/C_3_C_FaceLook",
					name = "C_3_C_FaceLook"
				};
				highlightIds = new PathNamePair[2]
				{
					new PathNamePair
					{
						path = "H_3_LookGrp/C_3_L_EyeHighlight_rot/C_3_L_EyeHighlight",
						name = "C_3_L_EyeHighlight"
					},
					new PathNamePair
					{
						path = "H_3_LookGrp/C_3_R_EyeHighlight_rot/C_3_R_EyeHighlight",
						name = "C_3_R_EyeHighlight"
					}
				};
				bothHighlights = new PathNamePair
				{
					path = "H_3_LookGrp/C_3_C_EyeHighlight_rot/C_3_C_EyeHighlight",
					name = "C_3_C_EyeHighlight"
				};
				lookTargetSwitch = new PathNamePair
				{
					path = "H_3_LookGrp/C_3_C_FaceLookTargetSwitch_rot/C_3_C_FaceLookTargetSwitch",
					name = "C_3_C_FaceLookTargetSwitch"
				};
				lookLocatorSwitch = new PathNamePair
				{
					path = "H_3_LookGrp/C_3_C_FaceLookLocatorSwitch_rot/C_3_C_FaceLookLocatorSwitch",
					name = "C_3_C_FaceLookLocatorSwitch"
				};
			}
		}

		private struct PathNamePair
		{
			public string path;

			public string name;

			public PathNamePair(string path, string name)
			{
				this.path = path;
				this.name = name;
			}

			public override string ToString()
			{
				return path;
			}
		}

		private readonly struct ChildFinder
		{
			internal readonly global::UnityEngine.Transform root;

			public ChildFinder(global::UnityEngine.Transform root)
			{
				this.root = root;
			}

			public bool TryFindChild(PathNamePair id, ref global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> childMap, out global::UnityEngine.Transform child)
			{
				return root.LazyTryFindChild(id.path, id.name, ref childMap, out child);
			}

			public void FindChildren(PathNamePair[] ids, ref global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> childMap, out global::UnityEngine.Transform[] children, out bool[] doChildrenExist)
			{
				int num = ids.Length;
				children = new global::UnityEngine.Transform[num];
				doChildrenExist = new bool[num];
				if (num < 1)
				{
					return;
				}
				long num2 = 0L;
				int num3 = -32;
				while (true)
				{
					string path = ids[(nint)num2].path;
					string name = ids[(nint)num2].name;
					global::UnityEngine.Transform transform = root;
					bool[] array = doChildrenExist;
					bool flag = transform.LazyTryFindChild(path, name, ref childMap, out var child);
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)(num3 + 32L)] = flag;
					global::UnityEngine.Transform[] array2 = children;
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (child is not null)
					{
						object obj = child;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array2[(nint)num2] = child;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
		}

		private global::UnityEngine.Transform[] eyeHelpers;

		private bool[] hasEyeHelpers;

		private global::UnityEngine.Transform centerEyeHelper;

		private bool hasCenterEyeHelper;

		private global::UnityEngine.Transform[] eyeHighlightOffsetHelpers;

		private bool[] hasEyeHighlightOffsetHelpers;

		private global::UnityEngine.Transform centerEyeHighlightOffsetHelper;

		private bool hasCenterEyeHighlightOffsetHelper;

		private global::UnityEngine.Transform lookAtCameraToggle;

		private global::UnityEngine.Transform lookAtLocatorToggle;

		private readonly EyeLookAtTarget eyeLookAtTarget;

		private global::UnityEngine.Vector4[] blendEyeOffsets;

		private global::UnityEngine.Vector4[] blendEyeHighlightRotations;

		private global::UnityEngine.Vector4[] blendEyeHighlightOffsets;

		private float lookAtBlend;

		private global::UnityEngine.Vector2 lookAtBlendXY;

		private static HelperPaths helperPaths;

		public global::UnityEngine.Vector2 AnimationEyeRatio { get; set; }

		public global::System.Func<float> AutoLookAtBlendFunction { get; set; }

		public global::System.Func<global::UnityEngine.Vector2> AutoLookAtBlendFunctionXY { get; set; }

		public float AnimationLookAtBlend => lookAtBlend;

		public EyeLookAnimation(global::UnityEngine.Component eyeLook, EyeLookAtTarget newEyeLookAtTarget)
		{
			eyeLookAtTarget = newEyeLookAtTarget;
			FindEyeHelpers(eyeLook.gameObject);
			AnimationEyeRatio = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
		}

		public void ComputeUVs(EyeLookData eyeLookData, global::UnityEngine.Vector4[] eyeOffsets, global::UnityEngine.Vector4[] eyeHighlightRotations, global::UnityEngine.Vector4[] eyeHighlightOffsets)
		{
			float num = AutoLookAtBlendFunction();
			global::System.Func<global::UnityEngine.Vector2> func = AutoLookAtBlendFunctionXY;
			lookAtBlend = num;
			global::UnityEngine.Vector2 vector = func();
			float num2 = lookAtBlend;
			lookAtBlendXY = vector;
			if (!(num2 <= 0.0001f))
			{
				if (vector.y >= 0.9999f && vector.x >= 0.9999f && num2 >= 0.9999f)
				{
					eyeLookAtTarget.ComputeUVs(eyeLookData, eyeOffsets, eyeHighlightRotations, eyeHighlightOffsets);
					return;
				}
				int num3 = eyeOffsets.Length;
				global::UnityEngine.Vector4[] array = blendEyeOffsets;
				if (array == null || array.Length != num3)
				{
					blendEyeOffsets = new global::UnityEngine.Vector4[num3];
					blendEyeHighlightRotations = new global::UnityEngine.Vector4[num3];
					blendEyeHighlightOffsets = new global::UnityEngine.Vector4[num3];
					if (num3 >= 1)
					{
						long num4 = 2L;
						while (true)
						{
							if ((uint)(num4 + -2L) >= (uint)eyeOffsets.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.Vector4[] array2 = blendEyeOffsets;
							if ((uint)(num4 + -2L) >= (uint)array2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array2[(nint)(num4 + -2L)] = eyeOffsets[(nint)(num4 + -2L)];
							if ((uint)(num4 + -2L) >= (uint)eyeHighlightRotations.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.Vector4[] array3 = blendEyeHighlightRotations;
							if ((uint)(num4 + -2L) >= (uint)array3.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array3[(nint)(num4 + -2L)] = eyeHighlightRotations[(nint)(num4 + -2L)];
							if ((uint)(num4 + -2L) >= (uint)eyeHighlightOffsets.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.Vector4[] array4 = blendEyeHighlightOffsets;
							if ((uint)(num4 + -2L) >= (uint)array4.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array4[(nint)(num4 + -2L)] = eyeHighlightOffsets[(nint)(num4 + -2L)];
							if (0L - (long)(uint)num3 + (num4 + 1L) == 2L)
							{
								break;
							}
							num4++;
						}
					}
				}
				ComputeAnimationEyeUVs(eyeLookData, eyeOffsets, eyeHighlightRotations, eyeHighlightOffsets);
				eyeLookAtTarget.ComputeUVs(eyeLookData, blendEyeOffsets, blendEyeHighlightRotations, blendEyeHighlightOffsets);
				if (num3 < 1)
				{
					return;
				}
				long num5 = 0L;
				while (true)
				{
					if ((uint)num5 >= (uint)eyeOffsets.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector4[] array5 = blendEyeOffsets;
					if ((uint)num5 >= (uint)array5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					eyeOffsets[(nint)num5] = BlendOffsets(blend: lookAtBlend, blendXY: lookAtBlendXY, animationOffsets: eyeOffsets[(nint)num5], blendOffsets: array5[(nint)num5]);
					if ((uint)num5 >= (uint)eyeHighlightRotations.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector4[] array6 = blendEyeHighlightRotations;
					if ((uint)num5 >= (uint)array6.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					eyeHighlightRotations[(nint)num5] = BlendOffsets(blend: lookAtBlend, blendXY: lookAtBlendXY, animationOffsets: eyeHighlightRotations[(nint)num5], blendOffsets: array6[(nint)num5]);
					if ((uint)num5 >= (uint)eyeHighlightOffsets.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Vector4[] array7 = blendEyeHighlightOffsets;
					if ((uint)num5 >= (uint)array7.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					eyeHighlightOffsets[(nint)num5] = BlendOffsets(blend: lookAtBlend, blendXY: lookAtBlendXY, animationOffsets: eyeHighlightOffsets[(nint)num5], blendOffsets: array7[(nint)num5]);
					if ((ulong)(uint)num3 << 4 == (ulong)(num5 * 16L + 16L))
					{
						break;
					}
					num5++;
				}
			}
			else
			{
				ComputeAnimationEyeUVs(eyeLookData, eyeOffsets, eyeHighlightRotations, eyeHighlightOffsets);
				eyeLookAtTarget.OverrideLookUVs(eyeOffsets);
			}
			static global::UnityEngine.Vector4 BlendOffsets(global::UnityEngine.Vector4 animationOffsets, global::UnityEngine.Vector4 blendOffsets, float blend, global::UnityEngine.Vector2 blendXY)
			{
				global::UnityEngine.Vector4 result = default;
				float x = animationOffsets.x;
				float num6 = blendOffsets.x - animationOffsets.x;
				float num12;
				if (!(blendXY.x * blend < 0f))
				{
					float num7 = blendXY.x * blend;
					float num8 = 1f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				result.x = x + num6 * num12;
				float y = animationOffsets.y;
				float num13 = blendOffsets.y - animationOffsets.y;
				float num19;
				if (!(blendXY.y * blend < 0f))
				{
					float num14 = blendXY.y * blend;
					float num15 = 1f;
					float num16 = num14;
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
				}
				else
				{
					num19 = 0f;
				}
				result.y = y + num13 * num19;
				float z = animationOffsets.z;
				float num20 = blendOffsets.z - animationOffsets.z;
				float num24;
				if (!(blend < 0f))
				{
					float num21 = 1f;
					uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(blend);
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					num24 = ((blend == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(blend < num21)) ? num21 : blend))))));
				}
				else
				{
					num24 = 0f;
				}
				result.z = z + num20 * num24;
				float w = animationOffsets.w;
				float num25 = blendOffsets.w - animationOffsets.w;
				float num29;
				if (!(blend < 0f))
				{
					float num26 = 1f;
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(blend);
					uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
					num29 = ((blend == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(blend < num26)) ? num26 : blend))))));
				}
				else
				{
					num29 = 0f;
				}
				result.w = w + num25 * num29;
				return result;
			}
		}

		public void ResetHelperTransforms()
		{
			global::UnityEngine.Transform[] array = eyeHelpers;
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					ResetIfNotNull(array[(nint)num]);
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			ResetIfNotNull(centerEyeHelper);
			global::UnityEngine.Transform[] array2 = eyeHighlightOffsetHelpers;
			if (array2.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					ResetIfNotNull(array2[(nint)num2]);
					if (num2 + 1L >= array2.Length)
					{
						break;
					}
					num2++;
				}
			}
			ResetIfNotNull(centerEyeHighlightOffsetHelper);
			ResetIfNotNull(lookAtCameraToggle);
			ResetIfNotNull(lookAtLocatorToggle);
			static void ResetIfNotNull(global::UnityEngine.Transform t)
			{
				if (!(t == null))
				{
					t.SetLocalPositionAndRotation(global::UnityEngine.Vector3.zero, global::UnityEngine.Quaternion.identity);
					t.localScale = global::UnityEngine.Vector3.one;
				}
			}
		}

		private void FindEyeHelpers(global::UnityEngine.GameObject rootObject)
		{
			HelperPaths helperPaths = EyeLookAnimation.helperPaths;
			if (helperPaths != null)
			{
				PathNamePair[] eyeIds = helperPaths.eyeIds;
				if (eyeIds == null)
				{
					EyeLookAnimation.helperPaths = new HelperPaths();
				}
				else if (eyeIds.Length != 2)
				{
					EyeLookAnimation.helperPaths = new HelperPaths();
				}
			}
			else
			{
				EyeLookAnimation.helperPaths = new HelperPaths();
			}
			global::UnityEngine.Transform transform = rootObject.transform;
			PathNamePair[] eyeIds2 = EyeLookAnimation.helperPaths.eyeIds;
			ChildFinder childFinder = new ChildFinder(transform);
			global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> childMap = null;
			childFinder.FindChildren(eyeIds2, ref childMap, out eyeHelpers, out hasEyeHelpers);
			HelperPaths helperPaths2 = EyeLookAnimation.helperPaths;
			hasCenterEyeHelper = global::FUnit.GameObjectExtensions.GameObjectUtil.LazyTryFindChild(childFinder.root, helperPaths2.bothEyes.path, helperPaths2.bothEyes.name, ref childMap, out centerEyeHelper);
			childFinder.FindChildren(EyeLookAnimation.helperPaths.highlightIds, ref childMap, out eyeHighlightOffsetHelpers, out hasEyeHighlightOffsetHelpers);
			HelperPaths helperPaths3 = EyeLookAnimation.helperPaths;
			hasCenterEyeHighlightOffsetHelper = global::FUnit.GameObjectExtensions.GameObjectUtil.LazyTryFindChild(childFinder.root, helperPaths3.bothHighlights.path, helperPaths3.bothHighlights.name, ref childMap, out centerEyeHighlightOffsetHelper);
			HelperPaths helperPaths4 = EyeLookAnimation.helperPaths;
			bool flag = global::FUnit.GameObjectExtensions.GameObjectUtil.LazyTryFindChild(childFinder.root, helperPaths4.lookTargetSwitch.path, helperPaths4.lookTargetSwitch.name, ref childMap, out lookAtCameraToggle);
			HelperPaths helperPaths5 = EyeLookAnimation.helperPaths;
			string path = helperPaths5.lookLocatorSwitch.path;
			string name = helperPaths5.lookLocatorSwitch.name;
			bool flag2 = childFinder.TryFindChild(helperPaths5.lookLocatorSwitch, ref childMap, out lookAtLocatorToggle);
			AutoLookAtBlendFunction = ChooseAutoLookAtBlendFunction();
			AutoLookAtBlendFunctionXY = () => global::UnityEngine.Vector2.one;
			global::System.Func<float> ChooseAutoLookAtBlendFunction()
			{
				if (lookAtCameraToggle == null)
				{
					return GetNullLookAtBlend;
				}
				if (lookAtLocatorToggle == null)
				{
					return GetLookAtCameraBlend;
				}
				return GetDualLookAtBlend;
			}
			float GetDualLookAtBlend()
			{
				global::UnityEngine.Vector3 localPosition = lookAtCameraToggle.localPosition;
				global::UnityEngine.Vector3 localPosition2 = lookAtLocatorToggle.localPosition;
				float num = ((!(global::System.Math.Abs(localPosition.x) > global::System.Math.Abs(localPosition2.x))) ? global::System.Math.Abs(localPosition2.x) : global::System.Math.Abs(localPosition.x)) * 100f;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3)))));
			}
			float GetLookAtCameraBlend()
			{
				float num = global::System.Math.Abs(lookAtCameraToggle.localPosition.x) * 100f;
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3)))));
			}
			static float GetNullLookAtBlend()
			{
				return 0f;
			}
		}

		private void ComputeAnimationEyeUVs(EyeLookData eyeLookData, global::UnityEngine.Vector4[] eyeOffsets, global::UnityEngine.Vector4[] eyeHighlightRotations, global::UnityEngine.Vector4[] eyeHighlightOffsets)
		{
			bool[] array = hasEyeHelpers;
			if (array.Length == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			bool flag = hasCenterEyeHelper;
			bool flag2 = array[0];
			if ((((array[1] ? 1 : 0) ^ 1) & (((flag2 | flag) ? 1 : 0) ^ 0xFF)) != 0)
			{
				return;
			}
			float helperPositionScale = eyeLookData.helperPositionScale;
			global::UnityEngine.Vector2 vector = AnimationEyeRatio;
			global::UnityEngine.Vector2 animationEyeRatio = eyeLookData.animationEyeRatio;
			float num;
			float num2;
			float num3;
			float num4;
			if (flag)
			{
				global::UnityEngine.Vector3 localPosition = centerEyeHelper.localPosition;
				global::UnityEngine.Vector3 localScale = centerEyeHelper.localScale;
				float x = localPosition.x;
				float y = localPosition.y;
				float x2 = localScale.x;
				num = localScale.z;
				num2 = x2;
				num3 = y;
				num4 = x;
			}
			else
			{
				num4 = 0f;
				num3 = 0f;
				num2 = 1f;
				num = 1f;
			}
			float num5;
			float num6;
			if (!hasCenterEyeHighlightOffsetHelper)
			{
				num5 = 0f;
				num6 = 0f;
			}
			else
			{
				global::UnityEngine.Vector3 localPosition2 = centerEyeHighlightOffsetHelper.localPosition;
				float x3 = localPosition2.x;
				num6 = localPosition2.y;
				num5 = x3;
			}
			int num7 = eyeOffsets.Length;
			if (num7 < 1)
			{
				return;
			}
			long num8 = 0L;
			int num9 = -32;
			bool flag3 = false;
			int num10 = 0;
			while (true)
			{
				bool[] array2 = hasEyeHelpers;
				if ((uint)num8 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float num15;
				float num16;
				float num17;
				float num18;
				float x4;
				if (array2[(nint)(num9 + 32L)])
				{
					global::UnityEngine.Transform transform = eyeHelpers[(nint)num8];
					transform.GetLocalPositionAndRotation(out var localPosition3, out var localRotation);
					global::UnityEngine.Vector3 localScale2 = transform.localScale;
					if (eyeHighlightRotations == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Vector3 vector2 = localRotation.eulerAngles;
					float num11 = -vector2.z;
					float num12 = num4 + localPosition3.x;
					float num13 = num3 + localPosition3.y;
					float num14 = num2 * localScale2.x;
					num15 = num * localScale2.z;
					num16 = num14;
					num17 = num13;
					num18 = num12;
					x4 = num11;
				}
				else
				{
					x4 = 0f;
					num18 = num4;
					num17 = num3;
					num16 = num2;
					num15 = num;
				}
				eyeHighlightRotations[(nint)num8].x = x4;
				if ((uint)num8 >= (uint)eyeOffsets.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				eyeOffsets[(nint)num8] = new global::UnityEngine.Vector4
				{
					x = vector.x * (animationEyeRatio.x * helperPositionScale) * num18,
					y = vector.y * (animationEyeRatio.y * helperPositionScale) * -num17,
					z = 1f / num16,
					w = 1f / num15
				};
				bool[] array3 = hasEyeHighlightOffsetHelpers;
				if ((uint)num8 >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float num19;
				float num20;
				if (!array3[(nint)(num9 + 32L)])
				{
					num19 = num5;
					num20 = num6;
				}
				else
				{
					global::UnityEngine.Vector3 localPosition4 = eyeHighlightOffsetHelpers[(nint)num8].localPosition;
					float num21 = num5 + localPosition4.x;
					num20 = num6 + localPosition4.y;
					num19 = num21;
				}
				if ((uint)num8 >= (uint)eyeHighlightOffsets.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				eyeHighlightOffsets[(nint)num8].x = vector.x * (animationEyeRatio.x * helperPositionScale) * num19;
				eyeHighlightOffsets[(nint)num8].y = vector.y * (animationEyeRatio.y * helperPositionScale) * -num20;
				float num22;
				float num23;
				float x5;
				float y2;
				float vMin;
				float vMax;
				float num25;
				float num27;
				if (eyeLookData.applyLimitsToAnimation)
				{
					if (!flag3)
					{
						num22 = eyeLookData.uMin;
						num23 = eyeLookData.uMax;
					}
					else
					{
						float uMin = eyeLookData.uMin;
						float num24 = -eyeLookData.uMax;
						num23 = -uMin;
						num22 = num24;
					}
					x5 = eyeOffsets[(nint)num8].x;
					y2 = eyeOffsets[(nint)num8].y;
					vMin = eyeLookData.vMin;
					vMax = eyeLookData.vMax;
					eyeOffsets[(nint)num8].x = ((!(((!(x5 > num22)) ? num22 : x5) < num23)) ? num23 : ((!(x5 > num22)) ? num22 : x5));
					eyeOffsets[(nint)num8].y = ((!(((!(y2 > vMin)) ? vMin : y2) < vMax)) ? vMax : ((!(y2 > vMin)) ? vMin : y2));
					if (!flag3)
					{
						num25 = eyeLookData.leftHighlightUMin;
					}
					else
					{
						float rightHighlightUMax = eyeLookData.rightHighlightUMax;
						if (flag3 || num10 != 0)
						{
							float rightHighlightUMin = eyeLookData.rightHighlightUMin;
							float num26 = -rightHighlightUMax;
							num27 = -rightHighlightUMin;
							num25 = num26;
							goto IL_0884;
						}
						num25 = -rightHighlightUMax;
					}
					num27 = eyeLookData.leftHighlightUMax;
					goto IL_0884;
				}
				IL_0d04:
				if ((uint)num7 == num8 + 1L)
				{
					break;
				}
				long num28 = num8 + 1L;
				int num29 = num9 + 1;
				flag3 = !flag3;
				num9 = num29;
				num8 = num28;
				continue;
				IL_0884:
				float x6 = eyeHighlightOffsets[(nint)num8].x;
				float y3 = eyeHighlightOffsets[(nint)num8].y;
				float highlightVMin = eyeLookData.highlightVMin;
				float highlightVMax = eyeLookData.highlightVMax;
				eyeHighlightOffsets[(nint)num8].x = ((!(((!(((!(((!(x5 > num22)) ? num22 : x5) < num23)) ? num23 : ((!(x5 > num22)) ? num22 : x5)) + x6 > num25)) ? num25 : (((!(((!(x5 > num22)) ? num22 : x5) < num23)) ? num23 : ((!(x5 > num22)) ? num22 : x5)) + x6)) < num27)) ? num27 : ((!(((!(((!(x5 > num22)) ? num22 : x5) < num23)) ? num23 : ((!(x5 > num22)) ? num22 : x5)) + x6 > num25)) ? num25 : (((!(((!(x5 > num22)) ? num22 : x5) < num23)) ? num23 : ((!(x5 > num22)) ? num22 : x5)) + x6))) - ((!(((!(x5 > num22)) ? num22 : x5) < num23)) ? num23 : ((!(x5 > num22)) ? num22 : x5));
				eyeHighlightOffsets[(nint)num8].y = ((!(((!(((!(((!(y2 > vMin)) ? vMin : y2) < vMax)) ? vMax : ((!(y2 > vMin)) ? vMin : y2)) + y3 > highlightVMin)) ? highlightVMin : (((!(((!(y2 > vMin)) ? vMin : y2) < vMax)) ? vMax : ((!(y2 > vMin)) ? vMin : y2)) + y3)) < highlightVMax)) ? highlightVMax : ((!(((!(((!(y2 > vMin)) ? vMin : y2) < vMax)) ? vMax : ((!(y2 > vMin)) ? vMin : y2)) + y3 > highlightVMin)) ? highlightVMin : (((!(((!(y2 > vMin)) ? vMin : y2) < vMax)) ? vMax : ((!(y2 > vMin)) ? vMin : y2)) + y3))) - ((!(((!(y2 > vMin)) ? vMin : y2) < vMax)) ? vMax : ((!(y2 > vMin)) ? vMin : y2));
				num10 = (flag3 ? 1 : num10);
				goto IL_0d04;
			}
		}
	}
}
