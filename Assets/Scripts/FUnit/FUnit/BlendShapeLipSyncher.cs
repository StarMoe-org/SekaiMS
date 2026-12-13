using System;
using FUnit.GameObjectExtensions;
using FUnit.Legacy;
using UnityEngine;

namespace FUnit
{
	public class BlendShapeLipSyncher : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.AudioSource synchedAudioSource;

		public BlendShapeLipSyncData lipSyncData;

		private CharaAnimationPlayer charaAnimationPlayer;

		private global::FUnit.Legacy.MultiBlendShapeAnimator blendShapeAnimator;

		private AudioClipMagnitudeToIndex audioClipAnalyzer;

		private int lastLoudnessIndex;

		private float timeToNextAnalyze;

		public string CurrentFacialExpression { get; set; }

		public void ClearCurrentFacialExpression()
		{
			CurrentFacialExpression = null;
		}

		public void AnalyzeAudioAndUpdate()
		{
			float num = timeToNextAnalyze;
			if (num <= 0f)
			{
				timeToNextAnalyze = num + lipSyncData.analyzeInterval;
				AnalyzeAudioAndUpdateAnimation();
			}
			UpdateLipSyncAnimationTime();
		}

		private void Start()
		{
			AcquireComponents();
			InitializeMouthObjectWeights();
			lastLoudnessIndex = 0;
			timeToNextAnalyze = 0f;
			void AcquireComponents()
			{
				bool flag = gameObject.AcquireComponentInChildren(ref charaAnimationPlayer);
				bool flag2 = gameObject.AcquireComponentInChildren(ref blendShapeAnimator);
				bool flag3 = gameObject.AcquireComponentInChildren(ref audioClipAnalyzer, createIfNotFound: true);
				gameObject.AcquireComponentInChildren(ref synchedAudioSource, createIfNotFound: true);
			}
			void InitializeMouthObjectWeights()
			{
				BlendShapeLipSyncData blendShapeLipSyncData = lipSyncData;
				blendShapeAnimator.SetAllLayerObjectWeights(blendShapeLipSyncData.blendShapeMouthLayer, 0f);
				BlendShapeLipSyncData blendShapeLipSyncData2 = lipSyncData;
				blendShapeAnimator.SetLayerObjectWeightsByRegularExpression(blendShapeLipSyncData2.blendShapeMouthLayer, 1f, blendShapeLipSyncData2.mouthPartPattern);
			}
		}

		private string GetBaseAnimationName()
		{
			string text = CurrentFacialExpression;
			if (text == null)
			{
				text = ((charaAnimationPlayer != null) ? charaAnimationPlayer.ActiveAnimationSource.Name : "");
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
				if (!(blendShapeAnimator != null))
				{
					return text;
				}
				int blendShapeMouthLayer = lipSyncData.blendShapeMouthLayer;
				bool flag = (uint)(blendShapeMouthLayer + -1) >> 31 != 0;
				int num = blendShapeMouthLayer + -1;
				bool flag2 = flag;
				global::FUnit.Legacy.MorphAnimation activeAnimation;
				while (true)
				{
					if (flag2)
					{
						return text;
					}
					activeAnimation = blendShapeAnimator.GetActiveAnimation(num);
					if (activeAnimation != null)
					{
						break;
					}
					bool flag3 = (uint)(num + -1) >> 31 != 0;
					num += -1;
					flag2 = flag3;
				}
				return activeAnimation.name;
			}
			return text;
		}

		private int GetAnimationSetIndex()
		{
			string baseAnimationName = GetBaseAnimationName();
			BlendShapeLipSyncData.LipSyncAnimationSet[] lipSyncAnimationSets = lipSyncData.lipSyncAnimationSets;
			int num = lipSyncAnimationSets.Length;
			int num3;
			if (num >= 1)
			{
				if ((long)(uint)num == 0L)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num2 = 0L;
				num3 = 0;
				while (true)
				{
					if (baseAnimationName == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (baseAnimationName.Equals(lipSyncAnimationSets[(nint)num2].baseAnimation, global::System.StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
					if ((uint)num + -1L != num2)
					{
						if ((uint)(num2 + 1L) >= (uint)lipSyncAnimationSets.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num2++;
						num3++;
						continue;
					}
					num3 = ((num >= 1) ? lipSyncData.defaultSet : (-1));
					break;
				}
			}
			else
			{
				num3 = -1;
			}
			return num3;
		}

		private void SetLipSyncAnimation(int setIndex, int loudnessIndex)
		{
			lastLoudnessIndex = loudnessIndex;
			if (loudnessIndex != 0)
			{
				if ((uint)(loudnessIndex + -1) >> 31 << 31 != 0)
				{
					return;
				}
				BlendShapeLipSyncData blendShapeLipSyncData = lipSyncData;
				if (loudnessIndex + -1 < blendShapeLipSyncData.lipSyncAnimationSets[setIndex].lipSyncAnimations.Length)
				{
					float animationTime = blendShapeAnimator.GetAnimationTime(blendShapeLipSyncData.blendShapeMouthLayer);
					BlendShapeLipSyncData blendShapeLipSyncData2 = lipSyncData;
					global::FUnit.Legacy.MorphAnimation[] lipSyncAnimations = blendShapeLipSyncData2.lipSyncAnimationSets[setIndex].lipSyncAnimations;
					if ((uint)(loudnessIndex + -1) >= (uint)lipSyncAnimations.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::FUnit.Legacy.MultiBlendShapeAnimator multiBlendShapeAnimator = blendShapeAnimator;
					if (multiBlendShapeAnimator is null)
					{
						throw new global::System.NullReferenceException();
					}
					bool flag = multiBlendShapeAnimator.PlayAnimation(blendShapeLipSyncData2.blendShapeMouthLayer, inCrossFadeTime: blendShapeLipSyncData2.startFadeTime, inAnimation: lipSyncAnimations[loudnessIndex + -1]);
					BlendShapeLipSyncData blendShapeLipSyncData3 = lipSyncData;
					blendShapeAnimator.SetAnimationTime(blendShapeLipSyncData3.blendShapeMouthLayer, animationTime);
				}
			}
			else
			{
				BlendShapeLipSyncData blendShapeLipSyncData4 = lipSyncData;
				blendShapeAnimator.StopAnimation(blendShapeLipSyncData4.blendShapeMouthLayer, blendShapeLipSyncData4.endFadeTime);
			}
		}

		private int GetLoudnessIndexFromAudio()
		{
			if (synchedAudioSource.isPlaying)
			{
				int sampleCountToAverage = AudioClipMagnitudeToIndex.TimeToSamples(synchedAudioSource.clip, lipSyncData.analyzeInterval);
				global::UnityEngine.AudioSource audioSource = synchedAudioSource;
				return audioClipAnalyzer.GetTargetIndexFromAudioClip(audioSource.clip, synchedAudioSource.timeSamples, synchedAudioSource.loop, sampleCountToAverage);
			}
			return 0;
		}

		private void AnalyzeAudioAndUpdateAnimation()
		{
			int animationSetIndex = GetAnimationSetIndex();
			if (animationSetIndex != -1)
			{
				int loudnessIndexFromAudio = GetLoudnessIndexFromAudio();
				if (loudnessIndexFromAudio != lastLoudnessIndex)
				{
					SetLipSyncAnimation(animationSetIndex, loudnessIndexFromAudio);
				}
			}
		}

		private void UpdateLipSyncAnimationTime()
		{
			if (synchedAudioSource.isPlaying)
			{
				BlendShapeLipSyncData blendShapeLipSyncData = lipSyncData;
				global::UnityEngine.AudioSource audioSource = synchedAudioSource;
				blendShapeAnimator.OverrideAnimationTime(blendShapeLipSyncData.blendShapeMouthLayer, audioSource.time);
			}
		}

		private void Update()
		{
			if (!(lipSyncData == null))
			{
				timeToNextAnalyze -= global::UnityEngine.Time.deltaTime;
				AnalyzeAudioAndUpdate();
			}
		}
	}
}
