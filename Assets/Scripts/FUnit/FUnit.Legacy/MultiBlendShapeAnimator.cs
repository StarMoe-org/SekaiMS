using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace FUnit.Legacy
{
	public class MultiBlendShapeAnimator : global::UnityEngine.MonoBehaviour
	{
		private struct TargetWeights
		{
			public float[] weights;
		}

		[global::UnityEngine.HeaderAttribute("Initialization")]
		public int initialLayerCount = 3;

		[global::UnityEngine.HeaderAttribute("Activation")]
		public bool updateAutomatically = true;

		public bool enableAnimation = true;

		private const float UnityBlendShapeWeightMax = 100f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private BlendShapeSet blendShapeSet = new BlendShapeSet();

		private MorphAnimationLayer[] animationLayers;

		private TargetWeights[] workingTargetWeights;

		public BlendShapeSet BlendShapes => blendShapeSet;

		public MorphAnimation GetActiveAnimation(int inLayer)
		{
			if ((uint)inLayer >> 31 << 31 == 0)
			{
				MorphAnimationLayer[] array = animationLayers;
				if (array.Length <= inLayer)
				{
					return null;
				}
				return array[inLayer].GetActiveAnimation();
			}
			return null;
		}

		public void SetLayerCount(int inCount)
		{
			MorphAnimationLayer[] array = animationLayers;
			if (array != null && array.Length == inCount)
			{
				return;
			}
			animationLayers = new MorphAnimationLayer[inCount];
			if (inCount < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				BlendShapeSet blendShapeSet = this.blendShapeSet;
				MorphAnimationLayer[] array2 = animationLayers;
				MorphAnimationLayer morphAnimationLayer = new MorphAnimationLayer(blendShapeSet.BaseObjectCount);
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (morphAnimationLayer != null)
				{
					object obj = morphAnimationLayer;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array2[(nint)num] = morphAnimationLayer;
				if ((uint)inCount == num + 1L)
				{
					break;
				}
				num++;
			}
		}

		public void SetAllLayerObjectWeights(int _, float inWeight)
		{
			MorphAnimationLayer[] array = animationLayers;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if (num2 == num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float[] objectWeights = array[(nint)num3].objectWeights;
				int num4 = objectWeights.Length;
				if ((long)((ulong)(uint)num4 << 32) >= 1L)
				{
					long num5 = 0L;
					while (true)
					{
						objectWeights[(nint)num5] = inWeight;
						if (num5 + 1L >= num4)
						{
							break;
						}
						num5++;
					}
				}
				if (num2 + 1 == num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetLayerObjectWeightsByRegularExpression(int inLayer, float inWeight, string inObjNamePattern, global::System.Text.RegularExpressions.RegexOptions inOptions = global::System.Text.RegularExpressions.RegexOptions.IgnoreCase)
		{
			if ((uint)inLayer >> 31 << 31 != 0 || animationLayers.Length <= inLayer)
			{
				return;
			}
			global::System.Text.RegularExpressions.Regex regex = new global::System.Text.RegularExpressions.Regex(inObjNamePattern, inOptions);
			MorphAnimationLayer[] array = animationLayers;
			int num = array.Length;
			BlendShapeSet blendShapeSet = this.blendShapeSet;
			MorphAnimationLayer morphAnimationLayer = array[inLayer];
			long num2 = 0L;
			int num3 = 0;
			while (num2 < blendShapeSet.BaseObjectCount)
			{
				if (regex.IsMatch(this.blendShapeSet.GetRenderer(num3).name))
				{
					morphAnimationLayer.objectWeights[(nint)num2] = inWeight;
				}
				blendShapeSet = this.blendShapeSet;
				num2++;
				num3++;
			}
		}

		public void OverrideAnimationTime(int inLayer, float inAnimationTime)
		{
			if ((uint)inLayer >> 31 << 31 == 0)
			{
				MorphAnimationLayer[] array = animationLayers;
				if (array.Length > inLayer)
				{
					MorphAnimationLayer morphAnimationLayer = array[inLayer];
					morphAnimationLayer.isOverridingAnimationTime = true;
					morphAnimationLayer.overriddenAnimationTime = inAnimationTime;
				}
			}
		}

		public void PerformUpdate()
		{
			if (enableAnimation)
			{
				UpdateTime();
				ApplyAnimation();
			}
		}

		public void StopOverridingAnimationTime(int inLayer)
		{
			if ((uint)inLayer >> 31 << 31 == 0)
			{
				MorphAnimationLayer[] array = animationLayers;
				if (array.Length > inLayer)
				{
					array[inLayer].isOverridingAnimationTime = false;
				}
			}
		}

		public bool PlayAnimation(int inLayer, MorphAnimation inAnimation, float inCrossFadeTime = 0f, bool inLooping = true, global::FUnit.IAnimationSyncSource inSyncSource = null)
		{
			if ((uint)inLayer >> 31 << 31 == 0)
			{
				MorphAnimationLayer[] array = animationLayers;
				if (array.Length <= inLayer)
				{
					return false;
				}
				array[inLayer].CrossFadeAnimation(inAnimation, inCrossFadeTime, inLooping, inSyncSource);
				enableAnimation = true;
				return true;
			}
			return false;
		}

		public void StopAnimation(int inLayer, float inFadeOutTime = 0f)
		{
			if ((uint)inLayer >> 31 << 31 != 0)
			{
				return;
			}
			MorphAnimationLayer[] array = animationLayers;
			if (array.Length > inLayer)
			{
				MorphAnimationLayer morphAnimationLayer = array[inLayer];
				if (inFadeOutTime > 0f)
				{
					morphAnimationLayer.FadeOutAnimation(inFadeOutTime);
				}
				else
				{
					morphAnimationLayer.StopAnimation();
				}
			}
		}

		public bool IsAnimationPaused(int inLayer)
		{
			if ((uint)inLayer >> 31 << 31 == 0)
			{
				MorphAnimationLayer[] array = animationLayers;
				if (array.Length <= inLayer)
				{
					return false;
				}
				return array[inLayer].isPaused;
			}
			return false;
		}

		public void SetAnimationPaused(int inLayer, bool inPause)
		{
			if ((uint)inLayer >> 31 << 31 == 0)
			{
				MorphAnimationLayer[] array = animationLayers;
				if (array.Length > inLayer)
				{
					array[inLayer].isPaused = inPause;
				}
			}
		}

		public void SetAnimationPaused(bool inPause)
		{
			MorphAnimationLayer[] array = animationLayers;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				array[(nint)num2].isPaused = inPause;
				if (num == num3 + 1)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		public float GetAnimationTime(int inLayer)
		{
			if ((uint)inLayer >> 31 << 31 == 0)
			{
				MorphAnimationLayer[] array = animationLayers;
				if (array.Length <= inLayer)
				{
					return 0f;
				}
				return array[inLayer].GetAnimationTime();
			}
			return 0f;
		}

		public void SetAnimationTime(int inLayer, float newTime)
		{
			if ((uint)inLayer >> 31 << 31 == 0)
			{
				MorphAnimationLayer[] array = animationLayers;
				if (array.Length > inLayer)
				{
					array[inLayer].SetAnimationTime(newTime);
				}
			}
		}

		public void StopAllAnimation()
		{
			MorphAnimationLayer[] array = animationLayers;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].StopAnimation();
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetWorkingWeightsFromRenderers()
		{
			int num = workingTargetWeights.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				global::UnityEngine.SkinnedMeshRenderer renderer = blendShapeSet.GetRenderer(num2);
				TargetWeights targetWeights = workingTargetWeights[(nint)num3];
				int num4 = targetWeights.weights.Length;
				if (num4 >= 1)
				{
					int num5 = 0;
					long num6 = 0L;
					while (true)
					{
						float blendShapeWeight = renderer.GetBlendShapeWeight(num5);
						targetWeights.weights[(nint)num6] = blendShapeWeight / 100f;
						if ((uint)num4 == num6 + 1L)
						{
							break;
						}
						num5++;
						num6++;
					}
				}
				if (num2 + 1 == num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		private void ApplyAnimation()
		{
			MorphAnimationLayer[] array = animationLayers;
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					BlendLayer(array[(nint)num]);
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
				ApplyWorkingWeights();
				ResetWorkingWeights();
			}
			else
			{
				ApplyWorkingWeights();
				ResetWorkingWeights();
			}
		}

		private void ApplyWorkingWeights()
		{
			int num = workingTargetWeights.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				global::UnityEngine.SkinnedMeshRenderer renderer = blendShapeSet.GetRenderer(num2);
				TargetWeights targetWeights = workingTargetWeights[(nint)num3];
				int num4 = targetWeights.weights.Length;
				if (num4 >= 1)
				{
					if ((long)(uint)num4 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num5 = 0L;
					int num6 = 0;
					while (true)
					{
						if (renderer is null)
						{
							throw new global::System.NullReferenceException();
						}
						renderer.SetBlendShapeWeight(num6, targetWeights.weights[(nint)num5] * 100f);
						if ((uint)num4 + -1L == num5)
						{
							break;
						}
						if ((uint)(num5 + 1L) >= (uint)targetWeights.weights.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num5++;
						num6++;
					}
				}
				if (num2 + 1 == num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		private void BlendLayer(MorphAnimationLayer inLayer)
		{
			int trackCount = inLayer.TrackCount;
			if (trackCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				MorphAnimation animation = inLayer.GetAnimation(num);
				if (!(animation == null))
				{
					float currentTime = inLayer.GetAnimationTrack(num).currentTime;
					float weight = inLayer.weight;
					float animationWeight = inLayer.GetAnimationWeight(num);
					if (!(weight * animationWeight <= 0.001f))
					{
						MorphAnimation.MorphObjectWeightAnimation[] morphObjectAnimations = animation.morphObjectAnimations;
						int num2 = morphObjectAnimations.Length;
						if (num2 >= 1)
						{
							long num3 = 0L;
							int num4 = 0;
							while (true)
							{
								MorphAnimation.MorphObjectWeightAnimation morphObjectWeightAnimation = morphObjectAnimations[(nint)num3];
								int baseObjectIndex = blendShapeSet.GetBaseObjectIndex(morphObjectWeightAnimation.baseObjectName);
								if (baseObjectIndex == -1)
								{
									return;
								}
								float[] objectWeights = inLayer.objectWeights;
								float num5 = ((objectWeights != null) ? (weight * animationWeight * objectWeights[baseObjectIndex]) : (weight * animationWeight));
								if (!(num5 <= 0.001f))
								{
									TargetWeights[] array = workingTargetWeights;
									if ((uint)baseObjectIndex >= (uint)array.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									MorphAnimation.MorphTargetWeightAnimation[] morphTargetAnimations = morphObjectWeightAnimation.morphTargetAnimations;
									int num6 = morphTargetAnimations.Length;
									if (num6 >= 1)
									{
										if (num6 == 0)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										TargetWeights targetWeights = array[baseObjectIndex];
										long num7 = 0L;
										int num8 = 0;
										while (true)
										{
											MorphAnimation.MorphTargetWeightAnimation morphTargetWeightAnimation = morphTargetAnimations[(nint)num7];
											int targetIndex = blendShapeSet.GetTargetIndex(morphTargetWeightAnimation.targetName);
											if (targetIndex == -1)
											{
												return;
											}
											float valueAt = morphTargetWeightAnimation.GetValueAt(currentTime);
											float num9 = targetWeights.weights[targetIndex];
											targetWeights.weights[targetIndex] = num5 * valueAt + (1f - num5) * num9;
											if (num6 + -1 == num8)
											{
												break;
											}
											if ((uint)(num8 + 1) >= (uint)morphTargetAnimations.Length)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											num7 = (uint)(num8 + 1);
											num8++;
										}
									}
								}
								if (num4 + 1 == num2)
								{
									break;
								}
								morphObjectAnimations = animation.morphObjectAnimations;
								num3 = (uint)(num4 + 1);
								num4++;
							}
						}
					}
				}
				if (num + 1 == trackCount)
				{
					break;
				}
				num++;
			}
		}

		private void InitWorkingTargetWeights()
		{
			int baseObjectCount = blendShapeSet.BaseObjectCount;
			workingTargetWeights = new TargetWeights[baseObjectCount];
			if (baseObjectCount < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int targetCount = blendShapeSet.GetTargetCount(num);
				TargetWeights[] array = workingTargetWeights;
				float[] weights = new float[targetCount];
				array[(nint)num2].weights = weights;
				if ((uint)baseObjectCount == num2 + 1L)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void ResetWorkingWeights()
		{
			TargetWeights[] array = workingTargetWeights;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				TargetWeights targetWeights = array[(nint)num2];
				int num4 = targetWeights.weights.Length;
				if (num4 >= 1)
				{
					long num5 = 0L;
					int num6 = 1;
					long num7 = 1L;
					long num8 = (long)((((ulong)((long)(uint)num4 + 1L) >> 1) & 0xFFFFFFFFL) << 1);
					while (true)
					{
						if ((ulong)((uint)num4 + -1L) >= (ulong)num5)
						{
							targetWeights.weights[(nint)(num6 + -1L)] = 0f;
						}
						if ((ulong)((uint)num4 + -1L) >= (ulong)num7)
						{
							targetWeights.weights[num6] = 0f;
						}
						if (num8 == 2L)
						{
							break;
						}
						num5 += 2L;
						num6 += 2;
						num7 += 2L;
						num8 += -2L;
					}
				}
				if (num3 + 1 == num)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		private void UpdateTime()
		{
			MorphAnimationLayer[] array = animationLayers;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				array[(nint)num2].Update();
				if (num == num3 + 1)
				{
					break;
				}
				array = animationLayers;
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		private void Awake()
		{
			blendShapeSet.RebuildDictionaries();
			InitWorkingTargetWeights();
			SetLayerCount(initialLayerCount);
		}

		private void Update()
		{
			if (updateAutomatically)
			{
				PerformUpdate();
			}
		}
	}
}
