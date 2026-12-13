using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Legacy
{
	public static class MorphAnimationLoader
	{
		[global::System.SerializableAttribute]
		public class SerializedBlendShapeAnimation
		{
			[global::System.SerializableAttribute]
			public class TargetValues
			{
				public string name;

				public float[] values;
			}

			[global::System.SerializableAttribute]
			public class ShapeData
			{
				public string name;

				public TargetValues[] targetValues;
			}

			public string id;

			public int version;

			public int length;

			public float frameRate;

			public ShapeData[] shapes;
		}

		public static MorphAnimation LoadFromTextDefinition(string inName, string inDefinition)
		{
			SerializedAnimationData serializedAnimationData = SerializedAnimationData.FromJson(inDefinition);
			if (serializedAnimationData != null)
			{
				return LoadFromSerializedAnimation(inName, serializedAnimationData);
			}
			return LoadFromLegacyAnimData(inName, inDefinition);
		}

		private static MorphAnimation LoadFromSerializedAnimation(string animationName, SerializedAnimationData sourceData)
		{
			SerializedBlendShapeAnimation blendShapeAnimation = sourceData.blendShapeAnimation;
			MorphAnimation morphAnimation;
			MorphAnimation.MorphObjectWeightAnimation[] array;
			if (!(blendShapeAnimation.id != "FU_BlendShapeAnim"))
			{
				if (blendShapeAnimation.version != 2)
				{
					global::UnityEngine.Debug.LogError(animationName + " : ID or version is unsupported");
					morphAnimation = null;
				}
				else
				{
					int num = blendShapeAnimation.shapes.Length;
					array = new MorphAnimation.MorphObjectWeightAnimation[num];
					if (num < 1)
					{
						goto IL_0224;
					}
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						SerializedBlendShapeAnimation.ShapeData shapeData = blendShapeAnimation.shapes[(nint)num2];
						MorphAnimation.MorphTargetWeightAnimation[] array2 = LoadTargetAnimationsFromSerializedData(blendShapeAnimation.frameRate, shapeData);
						if (array2 == null)
						{
							break;
						}
						MorphAnimation.MorphObjectWeightAnimation morphObjectWeightAnimation = new MorphAnimation.MorphObjectWeightAnimation(shapeData.name, array2);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (morphObjectWeightAnimation != null && !(morphObjectWeightAnimation is MorphAnimation.MorphObjectWeightAnimation))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num2] = morphObjectWeightAnimation;
						if (num == num3 + 1)
						{
							goto IL_0224;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
					morphAnimation = null;
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError(animationName + " : ID or version is unsupported");
				morphAnimation = null;
			}
			return morphAnimation;
			IL_0224:
			morphAnimation = global::UnityEngine.ScriptableObject.CreateInstance<MorphAnimation>();
			morphAnimation.name = animationName;
			morphAnimation.SetFrameCountAndRate(blendShapeAnimation.length, blendShapeAnimation.frameRate);
			morphAnimation.morphObjectAnimations = array;
			return morphAnimation;
		}

		private static MorphAnimation.MorphTargetWeightAnimation[] LoadTargetAnimationsFromSerializedData(float frameRate, SerializedBlendShapeAnimation.ShapeData shape)
		{
			int num = shape.targetValues.Length;
			MorphAnimation.MorphTargetWeightAnimation[] array = new MorphAnimation.MorphTargetWeightAnimation[num];
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					SerializedBlendShapeAnimation.TargetValues targetValues = shape.targetValues[(nint)num2];
					int num4 = targetValues.values.Length;
					global::FUnit.AnimationFrameSet.FrameValuePair[] array2 = new global::FUnit.AnimationFrameSet.FrameValuePair[(int)((uint)((num4 < 0) ? (num4 + 1) : num4) >> 1 << 1) >> 1];
					if (num4 >= 2)
					{
						long num5 = 0L;
						while (true)
						{
							long num6 = ((num5 & 0x3FFFFFFFFFFFFFFFL) * 2L) & 0x3FFFFFFFFFFFFFFFL;
							float[] values = targetValues.values;
							int num7 = values.Length;
							if ((uint)(num5 * 2L) >= (uint)num7)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)(num5 * 2L + 1L) >= (uint)num7)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							float num8 = values[(nint)num6];
							global::FUnit.AnimationFrameSet.FrameValuePair frameValuePair = new global::FUnit.AnimationFrameSet.FrameValuePair(inValue: values[(nint)((num6 << 2 >> 2) + 1L)], inFrameTime: num8 / frameRate);
							if (array2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (frameValuePair == null || frameValuePair is global::FUnit.AnimationFrameSet.FrameValuePair)
							{
								array2[(nint)num5] = frameValuePair;
								if ((ulong)(uint)((int)((uint)((num4 < 0) ? (num4 + 1) : num4) >> 1 << 1) >> 1) << 1 == (ulong)(num5 * 2L + 2L))
								{
									break;
								}
								num5++;
								continue;
							}
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					MorphAnimation.MorphTargetWeightAnimation morphTargetWeightAnimation = new MorphAnimation.MorphTargetWeightAnimation(targetValues.name, array2);
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (!(morphTargetWeightAnimation is MorphAnimation.MorphTargetWeightAnimation))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[(nint)num2] = morphTargetWeightAnimation;
					if (num3 + 1 == num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				return array;
			}
			return array;
		}

		private static MorphAnimation LoadFromLegacyAnimData(string animationName, string sourceDefinition)
		{
			AnimData animData = new AnimData();
			MorphAnimation morphAnimation = InternalLoadMorphAnimData(animationName, new CustomTextParser(animData.SplitAnimData(sourceDefinition) ? animData.MorphString : sourceDefinition));
			if (morphAnimation == null)
			{
				global::UnityEngine.Debug.LogError("モーフアニメーション「" + animationName + "」の読み込みは失敗しました！");
			}
			return morphAnimation;
		}

		private static MorphAnimation.MorphObjectWeightAnimation ParseObjectTargetAnimations(CustomTextParser inParser, string baseObjectName, float inFrameRate)
		{
			if (!inParser.ReadBlockCount("morphTargets", out var outCount))
			{
				return null;
			}
			MorphAnimation.MorphTargetWeightAnimation[] array = new MorphAnimation.MorphTargetWeightAnimation[outCount];
			if (outCount >= 1)
			{
				long num = 0L;
				while (true)
				{
					string nextQuotedWord = inParser.GetNextQuotedWord();
					if (inParser.SkipNextOpenBrace())
					{
						if (!inParser.ReadBlockCount("weightAnimation", out var outCount2))
						{
							return null;
						}
						global::System.Collections.Generic.List<global::FUnit.AnimationFrameSet.FrameValuePair> list = new global::System.Collections.Generic.List<global::FUnit.AnimationFrameSet.FrameValuePair>(outCount2);
						if (outCount2 >= 1)
						{
							int num2 = 0;
							while (true)
							{
								float nextFloat = inParser.GetNextFloat();
								list.Add(new global::FUnit.AnimationFrameSet.FrameValuePair(inValue: inParser.GetNextFloat(), inFrameTime: nextFloat / inFrameRate));
								if (num2 + 1 >= outCount2)
								{
									break;
								}
								num2++;
							}
						}
						bool flag = true;
						while (true)
						{
							if (!inParser.SkipNextCloseBrace())
							{
								return null;
							}
							if (!flag)
							{
								break;
							}
							flag = false;
						}
						MorphAnimation.MorphTargetWeightAnimation morphTargetWeightAnimation = new MorphAnimation.MorphTargetWeightAnimation(nextQuotedWord, list.ToArray());
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (morphTargetWeightAnimation is MorphAnimation.MorphTargetWeightAnimation)
						{
							array[(nint)num] = morphTargetWeightAnimation;
							if (num + 1L >= outCount)
							{
								break;
							}
							num++;
							continue;
						}
						throw new global::System.ArrayTypeMismatchException();
					}
					return null;
				}
			}
			if (!inParser.SkipNextCloseBrace())
			{
				return null;
			}
			return new MorphAnimation.MorphObjectWeightAnimation(baseObjectName, array);
		}

		private static MorphAnimation InternalLoadMorphAnimData(string inName, CustomTextParser inParser)
		{
			MorphAnimation morphAnimation;
			MorphAnimation.MorphObjectWeightAnimation[] array;
			if (!inParser.ReadAnimHeader(inName, out var outFrameCount, out var outFrameRate))
			{
				morphAnimation = null;
			}
			else
			{
				if (!inParser.ReadBlockCount("objs", out var outCount))
				{
					return null;
				}
				array = new MorphAnimation.MorphObjectWeightAnimation[outCount];
				if (outCount < 1)
				{
					goto IL_01ea;
				}
				long num = 0L;
				while (true)
				{
					string nextQuotedWord = inParser.GetNextQuotedWord();
					if (!inParser.SkipNextOpenBrace())
					{
						break;
					}
					MorphAnimation.MorphObjectWeightAnimation morphObjectWeightAnimation = ParseObjectTargetAnimations(inParser, nextQuotedWord, outFrameRate);
					if (morphObjectWeightAnimation == null)
					{
						morphAnimation = null;
						return morphAnimation;
					}
					if (!inParser.SkipNextCloseBrace())
					{
						morphAnimation = null;
						return morphAnimation;
					}
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (morphObjectWeightAnimation is MorphAnimation.MorphObjectWeightAnimation)
					{
						array[(nint)num] = morphObjectWeightAnimation;
						if (num + 1L >= outCount)
						{
							goto IL_01ea;
						}
						num++;
						continue;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
				morphAnimation = null;
			}
			return morphAnimation;
			IL_01ea:
			morphAnimation = global::UnityEngine.ScriptableObject.CreateInstance<MorphAnimation>();
			morphAnimation.name = inName;
			morphAnimation.SetFrameCountAndRate(outFrameCount, outFrameRate);
			morphAnimation.morphObjectAnimations = array;
			return morphAnimation;
		}
	}
}
