using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace FUnit.Legacy
{
	public class MecanimPlayablesSkinAnimator : ISkinAnimator
	{
		internal class MecanimAnimationSyncSource : global::FUnit.IAnimationSyncSource
		{
			public string Name
			{
				get
				{
					global::UnityEngine.AnimationClip animationClip = ClipPlayable.GetAnimationClip();
					if (animationClip != null)
					{
						return animationClip.name;
					}
					return "";
				}
			}

			public bool Enabled => ClipPlayable.GetAnimationClip() != null;

			public float Time
			{
				get
				{
					return (float)ClipPlayable.GetTime();
				}
				set
				{
					ClipPlayable.SetTime(value);
				}
			}

			public float NormalizedTime
			{
				get
				{
					float length = Length;
					if (!(length >= 0.0001f))
					{
						return 0f;
					}
					return Time / length;
				}
				set
				{
					ClipPlayable.SetTime(Length * value);
				}
			}

			public float Length
			{
				get
				{
					global::UnityEngine.AnimationClip animationClip = ClipPlayable.GetAnimationClip();
					if (!(animationClip != null))
					{
						return 0f;
					}
					return animationClip.length;
				}
			}

			public float Speed
			{
				get
				{
					return (float)ClipPlayable.GetSpeed();
				}
				set
				{
					ClipPlayable.SetSpeed(value);
				}
			}

			public global::UnityEngine.WrapMode WrapMode { get; set; }

			public global::FUnit.IAnimationSyncSource SyncSource { get; set; }

			public global::UnityEngine.Animations.AnimationClipPlayable ClipPlayable { get; }

			public MecanimAnimationSyncSource()
			{
				WrapMode = global::UnityEngine.WrapMode.Once;
			}

			public MecanimAnimationSyncSource(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.AnimationClip clip)
			{
				ClipPlayable = global::UnityEngine.Animations.AnimationClipPlayable.Create(graph, clip);
				WrapMode = global::UnityEngine.WrapMode.Once;
			}

			public global::UnityEngine.AnimationClip GetAnimationClip()
			{
				return ClipPlayable.GetAnimationClip();
			}

			public void Update(float deltaTime)
			{
				if (WrapMode != global::UnityEngine.WrapMode.Loop)
				{
					return;
				}
				float length = Length;
				float time = Time;
				if (time >= length)
				{
					float num = time;
					while (num - length >= length)
					{
						num -= length;
					}
					if (time >= length)
					{
						Time = num - length;
					}
				}
			}

			public void Destroy()
			{
				ClipPlayable.Destroy();
			}
		}

		private readonly global::UnityEngine.Playables.PlayableOutput playableOutput;

		private readonly global::System.Collections.Generic.List<global::FUnit.Legacy.MecanimPlayablesSkinAnimator.MecanimAnimationSyncSource> animationClips;

		private global::UnityEngine.Playables.PlayableGraph graph;

		private global::FUnit.IAnimationSyncSource syncSource;

		private global::System.Collections.Generic.List<string> animationNames;

		public int LayerCount => 1;

		public global::FUnit.IAnimationSyncSource GetSyncSource(int layer)
		{
			if (layer != 0)
			{
				return null;
			}
			return syncSource;
		}

		public static MecanimPlayablesSkinAnimator Create(global::UnityEngine.GameObject sourceObject)
		{
			if (!(sourceObject == null))
			{
				global::UnityEngine.Animator component = sourceObject.GetComponent<global::UnityEngine.Animator>();
				if (component == null)
				{
					return null;
				}
				return new MecanimPlayablesSkinAnimator(component);
			}
			return null;
		}

		public global::System.Collections.Generic.IList<string> GetAnimationNames()
		{
			return animationNames;
		}

		public bool Play(int layer, string animationName, global::UnityEngine.WrapMode wrapMode, float crossFadeTime)
		{
			if (layer == 0)
			{
				if (!(syncSource.Name == animationName))
				{
					int num = FindPlayableIndexByName(animationName);
					if ((uint)num >> 31 << 31 != 0)
					{
						return false;
					}
					global::UnityEngine.Playables.PlayableOutputExtensions.SetSourcePlayable(output: playableOutput, value: animationClips[num].ClipPlayable);
					graph.Play();
					syncSource = animationClips[num];
					syncSource.WrapMode = wrapMode;
					return true;
				}
				return true;
			}
			return false;
		}

		public void Stop(int layer)
		{
			graph.Stop();
		}

		public void Update(float deltaTime)
		{
			syncSource.Update(deltaTime);
		}

		public void AddAnimationSet(CharaAnimationSet set)
		{
			foreach (global::UnityEngine.AnimationClip item in from animation in set.animations
				select animation.skinAnimation into animation
				where animation != null
				select animation)
			{
				AddClip(item);
			}
		}

		public void RemoveAnimationSet(CharaAnimationSet set)
		{
			foreach (global::UnityEngine.AnimationClip item in from animation in set.animations
				select animation.skinAnimation into animation
				where animation != null
				select animation)
			{
				RemoveClipAtIndex(FindPlayableIndexByClip(item));
			}
		}

		public void RemoveAllAnimations()
		{
			foreach (global::UnityEngine.AnimationClip animationClip in GetAnimationClips())
			{
				RemoveClipAtIndex(FindPlayableIndexByClip(animationClip));
			}
		}

		public void Destroy()
		{
			graph.Destroy();
			global::System.Collections.Generic.List<string> list = animationNames;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<global::FUnit.Legacy.MecanimPlayablesSkinAnimator.MecanimAnimationSyncSource> list2 = animationClips;
			int count2 = list2.Count;
			list2.Clear();
		}

		private int FindPlayableIndexByClip(global::UnityEngine.Object clip)
		{
			global::System.Collections.Generic.List<global::FUnit.Legacy.MecanimPlayablesSkinAnimator.MecanimAnimationSyncSource> list = animationClips;
			int count = list.Count;
			int num;
			if (count >= 1)
			{
				num = 0;
				while (!(list[num].ClipPlayable.GetAnimationClip() == clip))
				{
					if (count + -1 == num)
					{
						num = -1;
						break;
					}
					list = animationClips;
					num++;
				}
			}
			else
			{
				num = -1;
			}
			return num;
		}

		private int FindPlayableIndexByName(string clipName)
		{
			global::System.Collections.Generic.List<global::FUnit.Legacy.MecanimPlayablesSkinAnimator.MecanimAnimationSyncSource> list = animationClips;
			int count = list.Count;
			int num;
			if (count >= 1)
			{
				num = 0;
				while (!(list[num].Name == clipName))
				{
					if (count + -1 == num)
					{
						num = -1;
						break;
					}
					list = animationClips;
					num++;
				}
			}
			else
			{
				num = -1;
			}
			return num;
		}

		private global::System.Collections.Generic.IList<global::UnityEngine.AnimationClip> GetAnimationClips()
		{
			int count = animationClips.Count;
			global::UnityEngine.AnimationClip[] array = new global::UnityEngine.AnimationClip[count];
			if (count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = animationClips[num].ClipPlayable.GetAnimationClip();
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

		private void RemoveClipAtIndex(int clipIndex)
		{
			if ((uint)clipIndex >> 31 << 31 != 0)
			{
				return;
			}
			global::System.Collections.Generic.List<global::FUnit.Legacy.MecanimPlayablesSkinAnimator.MecanimAnimationSyncSource> list = animationClips;
			if (list.Count > clipIndex)
			{
				if (list[clipIndex] == syncSource)
				{
					syncSource = new NullSkinAnimator.NullAnimationSyncSource();
				}
				animationClips[clipIndex].Destroy();
				animationClips.RemoveAt(clipIndex);
				CacheAnimationNames();
			}
		}

		private MecanimPlayablesSkinAnimator(global::UnityEngine.Animator sourceAnimator)
		{
			graph = global::UnityEngine.Playables.PlayableGraph.Create();
			graph.SetTimeUpdateMode(global::UnityEngine.Playables.DirectorUpdateMode.GameTime);
			playableOutput = global::UnityEngine.Animations.AnimationPlayableOutput.Create(graph, "Animation", sourceAnimator);
			animationClips = new global::System.Collections.Generic.List<global::FUnit.Legacy.MecanimPlayablesSkinAnimator.MecanimAnimationSyncSource>();
			syncSource = new NullSkinAnimator.NullAnimationSyncSource();
			CacheAnimationNames();
		}

		private void CacheAnimationNames()
		{
			animationNames = animationClips.Select((MecanimAnimationSyncSource clip) => clip.Name).ToList();
		}

		private void AddClip(global::UnityEngine.AnimationClip clip)
		{
			if (FindPlayableIndexByClip(clip) == -1)
			{
				animationClips.Add(new MecanimAnimationSyncSource(graph, clip));
				CacheAnimationNames();
			}
		}

		private void RemoveClip(global::UnityEngine.AnimationClip clip)
		{
			RemoveClipAtIndex(FindPlayableIndexByClip(clip));
		}
	}
}
