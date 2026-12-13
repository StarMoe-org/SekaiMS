using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FUnit.Legacy
{
	public class CharaCameraAnimation : global::FUnit.AnimationBase
	{
		[global::System.SerializableAttribute]
		public class SerializedCameraAnimation
		{
			[global::System.SerializableAttribute]
			public class NamedValues
			{
				public string name;

				public CameraFrameData values;
			}

			[global::System.SerializableAttribute]
			public class CameraFrameData
			{
				public int[] positionFrames;

				public float[] position;

				public int[] rotationFrames;

				public float[] rotation;

				public int[] rollFrames;

				public float[] roll;

				public int[] fieldOfViewFrames;

				public float[] fieldOfView;
			}

			public string name;

			public string id;

			public int version;

			public int length;

			public float frameRate;

			public NamedValues[] values;
		}

		private class VectorPair
		{
			private readonly global::UnityEngine.Vector3 lookDir;

			private readonly global::UnityEngine.Vector3 upDir;

			public VectorPair(global::UnityEngine.Vector3 inLook, global::UnityEngine.Vector3 inUp)
			{
				float z;
				float y;
				float x;
				if ((float)global::System.Math.Sqrt(inLook.z * inLook.z + (inLook.x * inLook.x + inLook.y * inLook.y)) > 1E-05f)
				{
					float num = inLook.x / (float)global::System.Math.Sqrt(inLook.z * inLook.z + (inLook.x * inLook.x + inLook.y * inLook.y));
					float num2 = inLook.y / (float)global::System.Math.Sqrt(inLook.z * inLook.z + (inLook.x * inLook.x + inLook.y * inLook.y));
					z = inLook.z / (float)global::System.Math.Sqrt(inLook.z * inLook.z + (inLook.x * inLook.x + inLook.y * inLook.y));
					y = num2;
					x = num;
				}
				else
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
				lookDir = new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
				float z2;
				float y2;
				float x2;
				if ((float)global::System.Math.Sqrt(inUp.z * inUp.z + (inUp.x * inUp.x + inUp.y * inUp.y)) > 1E-05f)
				{
					float num3 = inUp.x / (float)global::System.Math.Sqrt(inUp.z * inUp.z + (inUp.x * inUp.x + inUp.y * inUp.y));
					float num4 = inUp.y / (float)global::System.Math.Sqrt(inUp.z * inUp.z + (inUp.x * inUp.x + inUp.y * inUp.y));
					z2 = inUp.z / (float)global::System.Math.Sqrt(inUp.z * inUp.z + (inUp.x * inUp.x + inUp.y * inUp.y));
					y2 = num4;
					x2 = num3;
				}
				else
				{
					x2 = global::UnityEngine.Vector3.zero.x;
					y2 = global::UnityEngine.Vector3.zero.y;
					z2 = global::UnityEngine.Vector3.zero.z;
				}
				upDir = new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z2
				};
			}

			public void MakeLookAtTransform(global::UnityEngine.Transform inTransform)
			{
				global::UnityEngine.Vector3 position = inTransform.position;
				float x = lookDir.x;
				float y = lookDir.y;
				float z = lookDir.z;
				inTransform.LookAt(worldUp: upDir, worldPosition: new global::UnityEngine.Vector3
				{
					x = position.x + x,
					y = position.y + y,
					z = position.z + z
				});
			}
		}

		[global::UnityEngine.SerializeField]
		private global::FUnit.AnimationChannelVector3 positionChannel;

		[global::UnityEngine.SerializeField]
		private global::FUnit.AnimationChannelQuaternion rotationChannel;

		[global::UnityEngine.SerializeField]
		private global::FUnit.AnimationChannelFloat rollChannel;

		[global::UnityEngine.SerializeField]
		private global::FUnit.AnimationChannelFloat fieldOfViewChannel;

		public bool IsValid => fieldOfViewChannel.KeyFrameCount > 0;

		public global::UnityEngine.Vector3 GetPositionAtTime(float inTime)
		{
			return positionChannel.GetInterpedValueAtTime(inTime, frameCount, frameRate, global::UnityEngine.Vector3.zero);
		}

		public global::UnityEngine.Quaternion GetRotationAtTime(float inTime)
		{
			return rotationChannel.GetInterpedValueAtTime(inTime, frameCount, frameRate, global::UnityEngine.Quaternion.identity);
		}

		public float GetFieldOfViewAtTime(float inTime)
		{
			return fieldOfViewChannel.GetInterpedValueAtTime(inTime, frameCount, frameRate, 27f);
		}

		public float GetRollAtTime(float time)
		{
			return rollChannel.GetInterpedValueAtTime(time, frameCount, frameRate, 0f);
		}

		public static CharaCameraAnimation CreateFromString(string inStringData)
		{
			CharaCameraAnimation charaCameraAnimation = global::UnityEngine.ScriptableObject.CreateInstance<CharaCameraAnimation>();
			return (!charaCameraAnimation.LoadFromString(inStringData)) ? null : charaCameraAnimation;
		}

		public static CharaCameraAnimation CreateFromTextAsset(string assetName, string assetText)
		{
			CharaCameraAnimation charaCameraAnimation = global::UnityEngine.ScriptableObject.CreateInstance<CharaCameraAnimation>();
			return (!charaCameraAnimation.LoadFromTextAsset(assetName, assetText)) ? null : charaCameraAnimation;
		}

		private static string GetFixedName(string inOriginalName)
		{
			return inOriginalName;
		}

		private bool LoadFromString(string inStringData)
		{
			SerializedAnimationData serializedAnimationData = SerializedAnimationData.FromJson(inStringData);
			if (serializedAnimationData != null)
			{
				if (!LoadFromSerializedAnimation(serializedAnimationData))
				{
					return LoadFromLegacyString(inStringData);
				}
				return true;
			}
			return LoadFromLegacyString(inStringData);
		}

		private bool LoadFromTextAsset(string assetName, string assetText)
		{
			if (assetText != null)
			{
				if (!LoadFromString(assetText))
				{
					return false;
				}
				name = assetName;
				return true;
			}
			return false;
		}

		private static global::System.Collections.Generic.List<global::FUnit.KeyFrame<T>> ReadKeyFrames<T>(int[] keyFrameIndices, T[] keyFrameValues)
		{
			int num = keyFrameIndices.Length;
			global::System.Collections.Generic.List<global::FUnit.KeyFrame<T>> list = new global::System.Collections.Generic.List<global::FUnit.KeyFrame<T>>(num);
			if (num == keyFrameValues.Length)
			{
				if (num < 1)
				{
					return list;
				}
				long num2 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)keyFrameIndices.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num2 >= (uint)keyFrameValues.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					list.Add(new global::FUnit.KeyFrame<T>(keyFrameIndices[(nint)num2], keyFrameValues[(nint)num2]));
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
				return list;
			}
			return list;
		}

		private static global::System.Collections.Generic.List<global::UnityEngine.Vector3> FloatToVector3List(global::System.Collections.Generic.IList<float> floatValues)
		{
			int count = floatValues.Count;
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>((int)((ulong)(count * 1431655766L) >> 32) + (int)((ulong)(count * 1431655766L) >> 63));
			if (count >= 3)
			{
				int num = 0;
				int num2 = 0;
				while (true)
				{
					int num3 = (int)((ulong)(count * 1431655766L) >> 32) + (int)((ulong)(count * 1431655766L) >> 63);
					float x = floatValues[num];
					float y = floatValues[num + 1];
					float z = floatValues[num + 2];
					list.Add(new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					});
					if (num2 + 1 == num3)
					{
						break;
					}
					num += 3;
					num2++;
				}
				return list;
			}
			return list;
		}

		private static global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Vector3>> ReadPositionKeyFrames(int[] keyFrameIndices, float[] keyFrameValues)
		{
			int num = keyFrameIndices.Length;
			global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Vector3>> list = new global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Vector3>>(num);
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = FloatToVector3List(keyFrameValues);
			if (list2.Count == num)
			{
				if (num < 1)
				{
					return list;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					list.Add(new global::FUnit.KeyFrame<global::UnityEngine.Vector3>(keyFrameIndices[(nint)num2], list2[num3]));
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
				return list;
			}
			return list;
		}

		private static global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Quaternion>> ReadRotationKeyFrames(int[] keyFrameIndices, float[] keyFrameValues)
		{
			int num = keyFrameIndices.Length;
			global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Quaternion>> list = new global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Quaternion>>();
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = FloatToVector3List(keyFrameValues);
			if (list2.Count == (num & 0x7FFFFFFF) << 1)
			{
				if (num < 1)
				{
					return list;
				}
				int num2 = 1;
				long num3 = 0L;
				while (true)
				{
					global::UnityEngine.Vector3 vector = list2[num2 + -1];
					float z;
					float y;
					float x;
					if ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) > 1E-05f)
					{
						float num4 = vector.x / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
						float num5 = vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
						z = vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
						y = num5;
						x = num4;
					}
					else
					{
						x = global::UnityEngine.Vector3.zero.x;
						y = global::UnityEngine.Vector3.zero.y;
						z = global::UnityEngine.Vector3.zero.z;
					}
					global::UnityEngine.Vector3 vector2 = list2[num2];
					float z2;
					float y2;
					float x2;
					if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) > 1E-05f)
					{
						float num6 = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
						float num7 = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
						z2 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
						y2 = num7;
						x2 = num6;
					}
					else
					{
						x2 = global::UnityEngine.Vector3.zero.x;
						y2 = global::UnityEngine.Vector3.zero.y;
						z2 = global::UnityEngine.Vector3.zero.z;
					}
					list.Add(new global::FUnit.KeyFrame<global::UnityEngine.Quaternion>(inValue: global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					}, new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z2
					}), inFrame: keyFrameIndices[(nint)num3]));
					if ((uint)num == num3 + 1L)
					{
						break;
					}
					num2 += 2;
					num3++;
				}
				return list;
			}
			return list;
		}

		private bool LoadFromSerializedAnimation(SerializedAnimationData sourceData)
		{
			SerializedCameraAnimation cameraAnimation = sourceData.cameraAnimation;
			global::System.Collections.Generic.IEnumerator<global::FUnit.Legacy.CharaCameraAnimation.SerializedCameraAnimation.CameraFrameData> enumerator;
			global::System.Exception ex2;
			if (!(cameraAnimation.id != "FU_CameraAnim"))
			{
				if ((uint)(cameraAnimation.version + -1) > 1u)
				{
					return false;
				}
				name = cameraAnimation.name;
				SetFrameCountAndRate(cameraAnimation.length, cameraAnimation.frameRate);
				enumerator = (from item in cameraAnimation.values.Take(1)
					select item.values).GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						SerializedCameraAnimation.CameraFrameData current = enumerator.Current;
						global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Vector3>> list = ReadPositionKeyFrames(current.positionFrames, current.position);
						global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Quaternion>> list2 = ReadRotationKeyFrames(current.rotationFrames, current.rotation);
						global::System.Collections.Generic.List<global::FUnit.KeyFrame<float>> list3 = ReadKeyFrames(current.rollFrames, current.roll);
						global::System.Collections.Generic.List<global::FUnit.KeyFrame<float>> list4 = ReadKeyFrames(current.fieldOfViewFrames, current.fieldOfView);
						positionChannel = new global::FUnit.AnimationChannelVector3(list.ToArray());
						rotationChannel = new global::FUnit.AnimationChannelQuaternion(list2.ToArray());
						rollChannel = new global::FUnit.AnimationChannelFloat(list3.ToArray());
						fieldOfViewChannel = new global::FUnit.AnimationChannelFloat(list4.ToArray());
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_02e4;
				}
				ex2 = null;
			}
			else
			{
				return false;
			}
			IL_02e4:
			enumerator?.Dispose();
			if (ex2 == null)
			{
				return true;
			}
			throw ex2;
		}

		private void SetFixedName(string inOriginalName)
		{
			name = inOriginalName;
		}

		private bool LoadFromLegacyString(string inStringData)
		{
			AnimData animData = new AnimData();
			string[] inEntries = (animData.SplitAnimData(inStringData) ? animData.CameraString : inStringData).Split(" \t\n".ToCharArray());
			if (ParseHeader(inEntries, out var _))
			{
				return ParseKeyFrames(inEntries);
			}
			return false;
		}

		private bool ParseHeader(string[] inEntries, out int outVersionNum)
		{
			return LegacyAnimationLoading.ParseHeader(inEntries, "RTU_CameraAnim", 1, 1, out outVersionNum, ref frameCount, ref length, ref frameRate);
		}

		private static global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::FUnit.Legacy.CharaCameraAnimation.VectorPair>> ReadVectorPairKeyFrames(string[] inEntries, ref int ioEntryIndex)
		{
			global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::FUnit.Legacy.CharaCameraAnimation.VectorPair>> list = new global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::FUnit.Legacy.CharaCameraAnimation.VectorPair>>();
			int num = ioEntryIndex;
			if (num < inEntries.Length)
			{
				if (!int.TryParse(inEntries[num], out var result))
				{
					list = null;
				}
				else
				{
					int num2 = ioEntryIndex;
					ioEntryIndex = num2 + 1;
					if (result >= 1 && num2 + 1 < inEntries.Length + -6)
					{
						long num3 = (uint)(num2 + 1);
						int num4 = 0;
						while (true)
						{
							if (int.TryParse(inEntries[(nint)num3], out var result2) && float.TryParse(inEntries[ioEntryIndex + 1], out var result3) && float.TryParse(inEntries[ioEntryIndex + 2], out var result4) && float.TryParse(inEntries[ioEntryIndex + 3], out var result5) && float.TryParse(inEntries[ioEntryIndex + 4], out var result6) && float.TryParse(inEntries[ioEntryIndex + 5], out var result7) && float.TryParse(inEntries[ioEntryIndex + 6], out var result8))
							{
								list.Add(new global::FUnit.KeyFrame<global::FUnit.Legacy.CharaCameraAnimation.VectorPair>(inValue: new VectorPair(new global::UnityEngine.Vector3
								{
									x = result3,
									y = result4,
									z = result5
								}, new global::UnityEngine.Vector3
								{
									x = result6,
									y = result7,
									z = result8
								}), inFrame: result2));
							}
							int num5 = ioEntryIndex;
							ioEntryIndex = num5 + 7;
							if (num4 + 1 >= result || num5 + 7 >= inEntries.Length + -6)
							{
								break;
							}
							num3 = (uint)(num5 + 7);
							num4++;
						}
					}
					if (list.Count != result)
					{
						list = null;
					}
				}
			}
			else
			{
				list = null;
			}
			return list;
		}

		private bool ParseKeyFrames(string[] inEntries)
		{
			int ioEntryIndex = 4;
			global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Vector3>> list = LegacyAnimationLoading.ReadVectorKeyFrames(inEntries, ref ioEntryIndex);
			global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::FUnit.Legacy.CharaCameraAnimation.VectorPair>> list2 = ReadVectorPairKeyFrames(inEntries, ref ioEntryIndex);
			global::System.Collections.Generic.List<global::FUnit.KeyFrame<float>> list3 = LegacyAnimationLoading.ReadFloatKeyFrames(inEntries, ref ioEntryIndex);
			if (list != null && list2 != null && list3 != null)
			{
				global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Quaternion>> list4 = new global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Quaternion>>();
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
				foreach (global::FUnit.KeyFrame<global::FUnit.Legacy.CharaCameraAnimation.VectorPair> item in list2)
				{
					item.value.MakeLookAtTransform(gameObject.transform);
					list4.Add(new global::FUnit.KeyFrame<global::UnityEngine.Quaternion>(item.frame, gameObject.transform.rotation));
				}
				UnityEngine.Object.DestroyImmediate(gameObject);
				positionChannel = new global::FUnit.AnimationChannelVector3(list.ToArray());
				rotationChannel = new global::FUnit.AnimationChannelQuaternion(list4.ToArray());
				fieldOfViewChannel = new global::FUnit.AnimationChannelFloat(list3.ToArray());
			}
			return (byte)(sbyte)((byte)(sbyte)((byte)(sbyte)((byte)(((list == null) ? 1 : 0) & 1) | (byte)(((list2 == null) ? 1 : 0) & 1)) | (byte)(((list3 == null) ? 1 : 0) & 1)) ^ (byte)1) != 0;
		}
	}
}
