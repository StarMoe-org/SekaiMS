using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FUnit.Legacy
{
	public class LegacySkinAnimator : ISkinAnimator
	{
		private class LegacySkinAnimationSyncSource : global::FUnit.IAnimationSyncSource
		{
			public global::UnityEngine.AnimationState activeState;

			public string activeStateName;

			public string Name => activeStateName;

			public bool Enabled
			{
				get
				{
					if (activeState != null)
					{
						return activeState.enabled;
					}
					return false;
				}
			}

			public float Time
			{
				get
				{
					if (activeState != null)
					{
						return activeState.time;
					}
					return 0f;
				}
				set
				{
					if (activeState != null)
					{
						activeState.time = value;
					}
				}
			}

			public float NormalizedTime
			{
				get
				{
					if (activeState != null)
					{
						return activeState.normalizedTime;
					}
					return 0f;
				}
				set
				{
					if (activeState != null)
					{
						activeState.normalizedTime = value;
					}
				}
			}

			public float Length
			{
				get
				{
					if (activeState != null)
					{
						return activeState.length;
					}
					return 0f;
				}
			}

			public float Speed
			{
				get
				{
					if (activeState != null)
					{
						return activeState.speed;
					}
					return 0f;
				}
				set
				{
					if (activeState != null)
					{
						activeState.speed = value;
					}
				}
			}

			public global::UnityEngine.WrapMode WrapMode
			{
				get
				{
					if (activeState != null)
					{
						return activeState.wrapMode;
					}
					return global::UnityEngine.WrapMode.Default;
				}
				set
				{
					if (activeState != null)
					{
						activeState.wrapMode = value;
					}
				}
			}

			public global::FUnit.IAnimationSyncSource SyncSource { get; set; }

			public LegacySkinAnimationSyncSource()
			{
				activeState = null;
				activeStateName = "";
			}

			public void Update(float deltaTime)
			{
			}
		}

		private readonly global::UnityEngine.Animation animator;

		private LegacySkinAnimationSyncSource[] syncSourceLayers;

		public int LayerCount => syncSourceLayers.Length;

		public global::FUnit.IAnimationSyncSource GetSyncSource(int layer)
		{
			if ((uint)layer >> 31 << 31 != 0)
			{
				return null;
			}
			LegacySkinAnimationSyncSource[] array = syncSourceLayers;
			if (array == null)
			{
				return null;
			}
			if (array.Length > layer)
			{
				return array[layer];
			}
			return null;
		}

		public static LegacySkinAnimator Create(global::UnityEngine.GameObject sourceObject, int layerCount)
		{
			if (!(sourceObject == null))
			{
				global::UnityEngine.Animation component = sourceObject.GetComponent<global::UnityEngine.Animation>();
				if (component == null)
				{
					return null;
				}
				return new LegacySkinAnimator(component, layerCount);
			}
			return null;
		}

		public global::System.Collections.Generic.IList<string> GetAnimationNames()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (global::UnityEngine.AnimationState item in animator)
			{
				list.Add(item.name);
			}
			return list;
		}

		public bool Play(int layer, string animationName, global::UnityEngine.WrapMode wrapMode, float crossFadeTime)
		{
			if ((uint)layer >> 31 << 31 == 0)
			{
				if (syncSourceLayers.Length <= layer)
				{
					return false;
				}
				global::UnityEngine.AnimationState animationState = animator[animationName];
				if (animationState == null)
				{
					return false;
				}
				animationState.layer = layer;
				syncSourceLayers[layer].activeState = animationState;
				syncSourceLayers[layer].activeStateName = animationName;
				global::UnityEngine.Animation animation = animator;
				if (crossFadeTime > 0f)
				{
					animation.CrossFade(animationName, crossFadeTime);
				}
				else
				{
					bool flag = animation.Play(animationName);
				}
				animator.wrapMode = wrapMode;
				return true;
			}
			return false;
		}

		public void Stop(int layer)
		{
			if ((uint)layer >> 31 << 31 == 0)
			{
				LegacySkinAnimationSyncSource[] array = syncSourceLayers;
				if (array.Length > layer && !(array[layer].activeState == null))
				{
					syncSourceLayers[layer].activeState.enabled = false;
					syncSourceLayers[layer].activeState = null;
					syncSourceLayers[layer].activeStateName = "";
					syncSourceLayers[layer].SyncSource = null;
				}
			}
		}

		public void Update(float deltaTime)
		{
			LegacySkinAnimationSyncSource[] array = syncSourceLayers;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				LegacySkinAnimationSyncSource legacySkinAnimationSyncSource = array[(nint)num2];
				global::FUnit.IAnimationSyncSource syncSource = legacySkinAnimationSyncSource.SyncSource;
				if (syncSource != null)
				{
					legacySkinAnimationSyncSource.Time = syncSource.Time;
				}
				if (num3 + 1 == num)
				{
					break;
				}
				array = syncSourceLayers;
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		public void AddAnimationSet(CharaAnimationSet set)
		{
			global::System.Collections.Generic.IList<global::UnityEngine.AnimationClip> existingClips = GetAnimationClips();
			foreach (global::UnityEngine.AnimationClip item in from animation in set.animations
				select animation.skinAnimation into animation
				where animation != null && !existingClips.Contains(animation)
				select animation)
			{
				animator.AddClip(item, item.name);
			}
		}

		public void RemoveAnimationSet(CharaAnimationSet set)
		{
			foreach (global::UnityEngine.AnimationClip item in from animation in set.animations
				select animation.skinAnimation into animation
				where animation != null
				select animation)
			{
				animator.RemoveClip(item);
			}
		}

		public void RemoveAllAnimations()
		{
			foreach (global::UnityEngine.AnimationClip animationClip in GetAnimationClips())
			{
				animator.RemoveClip(animationClip);
			}
		}

		public void Destroy()
		{
			syncSourceLayers = null;
		}

		private LegacySkinAnimator(global::UnityEngine.Animation sourceAnimator, int newLayerCount)
		{
			animator = sourceAnimator;
			syncSourceLayers = new LegacySkinAnimationSyncSource[newLayerCount];
			if (newLayerCount < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				LegacySkinAnimationSyncSource[] array = syncSourceLayers;
				LegacySkinAnimationSyncSource legacySkinAnimationSyncSource = new LegacySkinAnimationSyncSource();
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (legacySkinAnimationSyncSource != null)
				{
					object obj = legacySkinAnimationSyncSource;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num] = legacySkinAnimationSyncSource;
				if ((uint)newLayerCount == num + 1L)
				{
					break;
				}
				num++;
			}
		}

		private global::System.Collections.Generic.IList<global::UnityEngine.AnimationClip> GetAnimationClips()
		{
			global::System.Collections.Generic.List<global::UnityEngine.AnimationClip> list = new global::System.Collections.Generic.List<global::UnityEngine.AnimationClip>();
			foreach (global::UnityEngine.AnimationState item in animator)
			{
				list.Add(item.clip);
			}
			return list;
		}
	}
}
