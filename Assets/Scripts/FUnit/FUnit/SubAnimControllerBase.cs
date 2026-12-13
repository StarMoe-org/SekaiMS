using System.Collections.Generic;
using UnityEngine;

namespace FUnit
{
	public abstract class SubAnimControllerBase : global::UnityEngine.MonoBehaviour
	{
		protected abstract class QueuedAnimation
		{
			public readonly AnimationBase animation;

			public global::UnityEngine.WrapMode wrapMode;

			public string Name
			{
				get
				{
					if (null != animation)
					{
						return animation.name;
					}
					return "";
				}
			}

			protected QueuedAnimation(AnimationBase inAnim, global::UnityEngine.WrapMode inWrapMode)
			{
				animation = inAnim;
				wrapMode = inWrapMode;
			}
		}

		public global::UnityEngine.TextAsset[] animationAssets;

		public global::UnityEngine.TextAsset initialAnimation;

		public global::UnityEngine.WrapMode initialAnimationWrapMode = global::UnityEngine.WrapMode.Loop;

		public string initialSkinAnimationToSyncWith;

		protected global::System.Collections.Generic.Queue<global::FUnit.SubAnimControllerBase.QueuedAnimation> animationQueue;

		protected float animationTime;

		protected float animationSpeed;

		public float AnimationTime
		{
			get
			{
				return animationTime;
			}
			set
			{
				animationTime = value;
			}
		}

		public float NormalizedTime
		{
			get
			{
				global::System.Collections.Generic.Queue<global::FUnit.SubAnimControllerBase.QueuedAnimation> queue = animationQueue;
				if (queue.Count >= 1)
				{
					return animationTime / queue.Peek().animation.length;
				}
				return 0f;
			}
			set
			{
				global::System.Collections.Generic.Queue<global::FUnit.SubAnimControllerBase.QueuedAnimation> queue = animationQueue;
				animationTime = 0f;
				if (queue.Count != 0)
				{
					animationTime = queue.Peek().animation.length * value;
				}
			}
		}

		public float Speed
		{
			get
			{
				return animationSpeed;
			}
			set
			{
				animationSpeed = value;
			}
		}

		public bool IsPlaying => animationQueue.Count > 0;

		public bool Play(string inAnimationName)
		{
			return InternalPlay(inAnimationName, global::UnityEngine.WrapMode.Default, "");
		}

		public bool Play(string inAnimationName, string inSkinAnimToSyncWith)
		{
			return InternalPlay(inAnimationName, global::UnityEngine.WrapMode.Default, inSkinAnimToSyncWith);
		}

		public bool Play(string inAnimationName, global::UnityEngine.WrapMode inWrapMode)
		{
			return InternalPlay(inAnimationName, inWrapMode, "");
		}

		public bool PlayQueued(string inAnimationName)
		{
			return InternalPlayQueued(inAnimationName, global::UnityEngine.WrapMode.Default, "");
		}

		public bool PlayQueued(string inAnimationName, string inSkinAnimToSyncWith)
		{
			return InternalPlayQueued(inAnimationName, global::UnityEngine.WrapMode.Default, inSkinAnimToSyncWith);
		}

		public bool PlayQueued(string inAnimationName, global::UnityEngine.WrapMode inWrapMode)
		{
			return InternalPlayQueued(inAnimationName, inWrapMode, "");
		}

		public void Stop()
		{
			animationQueue.Clear();
		}

		public void SetCurrentAnimationWrapMode(global::UnityEngine.WrapMode inWrapMode)
		{
			global::System.Collections.Generic.Queue<global::FUnit.SubAnimControllerBase.QueuedAnimation> queue = animationQueue;
			if (queue.Count != 0)
			{
				QueuedAnimation queuedAnimation = queue.Peek();
				AnimationBase animation = queuedAnimation.animation;
				queuedAnimation.wrapMode = inWrapMode;
				animation.wrapMode = inWrapMode;
			}
		}

		protected virtual void Awake()
		{
			animationQueue = new global::System.Collections.Generic.Queue<global::FUnit.SubAnimControllerBase.QueuedAnimation>();
			if (null != initialAnimation)
			{
				InternalPlay(initialAnimation.name, initialAnimationWrapMode, initialSkinAnimationToSyncWith);
			}
		}

		protected abstract bool InternalPlay(string inAnimationName, global::UnityEngine.WrapMode inWrapMode, string inSkinAnimToSyncWith);

		protected abstract bool InternalPlayQueued(string inAnimationName, global::UnityEngine.WrapMode inWrapMode, string inSkinAnimToSyncWith);

		protected void AdvanceAnimationQueue()
		{
			QueuedAnimation queuedAnimation = animationQueue.Peek();
			if (queuedAnimation.wrapMode == global::UnityEngine.WrapMode.Loop)
			{
				return;
			}
			AnimationBase animation = queuedAnimation.animation;
			if (animationTime >= animation.length)
			{
				global::System.Collections.Generic.Queue<global::FUnit.SubAnimControllerBase.QueuedAnimation> queue = animationQueue;
				animationTime = 0f;
				QueuedAnimation queuedAnimation2 = queue.Dequeue();
				global::System.Collections.Generic.Queue<global::FUnit.SubAnimControllerBase.QueuedAnimation> queue2 = animationQueue;
				if (queue2.Count >= 1)
				{
					QueuedAnimation queuedAnimation3 = queue2.Peek();
					queuedAnimation3.animation.wrapMode = queuedAnimation3.wrapMode;
				}
			}
		}
	}
}
