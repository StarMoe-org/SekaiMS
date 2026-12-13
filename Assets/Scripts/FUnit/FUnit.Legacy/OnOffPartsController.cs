using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Legacy
{
	public class OnOffPartsController : global::UnityEngine.MonoBehaviour
	{
		private class AnimationLayer
		{
			private readonly FUnitAnimationTrack track;

			private OnOffPartsAnimation animation;

			private int[] onOffChannelIndices;

			private global::UnityEngine.Renderer[] onOffObjects;

			public AnimationLayer()
			{
				track = new FUnitAnimationTrack();
				onOffObjects = global::System.Array.Empty<global::UnityEngine.Renderer>();
				onOffChannelIndices = global::System.Array.Empty<int>();
			}

			public float GetCurrentFrameRate()
			{
				if (!(animation != null))
				{
					return 30f;
				}
				return animation.frameRate;
			}

			public void PlayAnimation(global::FUnit.ActiveRenderers activeRenderers, OnOffPartsAnimation newAnimation, bool isLooping)
			{
				if (newAnimation != animation)
				{
					animation = newAnimation;
					RegisterChannelNames(activeRenderers);
					FUnitAnimationTrack fUnitAnimationTrack = track;
					fUnitAnimationTrack.isLooping = isLooping;
					fUnitAnimationTrack.currentTime = 0f;
				}
			}

			public void StopAnimation()
			{
				animation = null;
			}

			public void SyncToAnimation(global::FUnit.IAnimationSyncSource syncSource)
			{
				track.SyncToAnimation(syncSource);
			}

			public void Update()
			{
				if (!(animation == null))
				{
					track.Update(animation);
					ApplyOnOffVisibility();
				}
			}

			private void RegisterChannelNames(global::FUnit.ActiveRenderers activeRenderers)
			{
				if (animation == null)
				{
					onOffObjects = global::System.Array.Empty<global::UnityEngine.Renderer>();
					onOffChannelIndices = global::System.Array.Empty<int>();
					return;
				}
				global::System.Collections.Generic.List<global::UnityEngine.Renderer> list = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
				global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
				string[] array = (string[])animation.ChannelNames;
				int count = ((global::System.Collections.Generic.ICollection<string>)array).Count;
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						global::UnityEngine.Renderer renderer = activeRenderers.FindRendererByName(((global::System.Collections.Generic.IList<string>)array)[num]);
						if (renderer != null)
						{
							list.Add(renderer);
							list2.Add(num);
						}
						if (num + 1 == count)
						{
							break;
						}
						num++;
					}
				}
				onOffObjects = list.ToArray();
				onOffChannelIndices = list2.ToArray();
			}

			private void ApplyOnOffVisibility()
			{
				global::UnityEngine.Renderer[] array = onOffObjects;
				int num = array.Length;
				if (num < 1)
				{
					return;
				}
				long num2 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int[] array2 = onOffChannelIndices;
					if ((uint)num2 >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					FUnitAnimationTrack fUnitAnimationTrack = track;
					OnOffPartsAnimation onOffPartsAnimation = animation;
					if (onOffPartsAnimation is null)
					{
						throw new global::System.NullReferenceException();
					}
					float currentTime = fUnitAnimationTrack.currentTime;
					global::UnityEngine.Renderer renderer = array[(nint)num2];
					int valueAtFrame = onOffPartsAnimation.GetValueAtFrame(array2[(nint)num2], onOffPartsAnimation.RoundTimeToFrame(currentTime));
					if (valueAtFrame != -1 && valueAtFrame != 0 != renderer.enabled)
					{
						renderer.enabled = valueAtFrame != 0;
					}
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					array = onOffObjects;
					num2++;
				}
			}
		}

		public bool enableAnimation = true;

		public int initialLayerCount = 2;

		private AnimationLayer[] animationLayers;

		private global::FUnit.ActiveRenderers activeRenderers;

		public int LayerCount => animationLayers.Length;

		public float GetCurrentAnimationFrameRate(int layer)
		{
			if ((uint)layer >> 31 << 31 == 0)
			{
				AnimationLayer[] array = animationLayers;
				if (array.Length <= layer)
				{
					return 30f;
				}
				return array[layer].GetCurrentFrameRate();
			}
			return 30f;
		}

		public bool PlayAnimation(int layer, OnOffPartsAnimation onOffPartsAnimation, bool isLooping)
		{
			if ((uint)layer >> 31 << 31 == 0)
			{
				if (animationLayers.Length <= layer)
				{
					return false;
				}
				if (onOffPartsAnimation == null)
				{
					return false;
				}
				AnimationLayer[] array = animationLayers;
				enableAnimation = true;
				array[layer].PlayAnimation(activeRenderers, onOffPartsAnimation, isLooping);
				return true;
			}
			return false;
		}

		public bool PlaySynchedAnimation(int layer, OnOffPartsAnimation onOffPartsAnimation, bool isLooping, global::FUnit.IAnimationSyncSource inSyncSource)
		{
			bool flag = PlayAnimation(layer, onOffPartsAnimation, isLooping);
			if (flag)
			{
				animationLayers[layer].SyncToAnimation(inSyncSource);
			}
			return flag;
		}

		public void StopAnimation(int layer)
		{
			if ((uint)layer >> 31 << 31 == 0)
			{
				AnimationLayer[] array = animationLayers;
				if (array.Length > layer)
				{
					array[layer].StopAnimation();
				}
			}
		}

		private void Awake()
		{
			activeRenderers = GetComponent<global::FUnit.ActiveRenderers>();
			animationLayers = new AnimationLayer[initialLayerCount];
			AnimationLayer[] array = animationLayers;
			long num = 0L;
			while (true)
			{
				if (num >= array.Length)
				{
					return;
				}
				AnimationLayer animationLayer = new AnimationLayer();
				if (animationLayer != null)
				{
					object obj = animationLayer;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						break;
					}
				}
				array[(nint)num] = animationLayer;
				array = animationLayers;
				num++;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		private void Update()
		{
			if (!enableAnimation)
			{
				return;
			}
			AnimationLayer[] array = animationLayers;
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
	}
}
