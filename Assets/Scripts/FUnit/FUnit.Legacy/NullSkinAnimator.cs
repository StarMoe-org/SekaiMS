using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Legacy
{
	public class NullSkinAnimator : ISkinAnimator
	{
		public class NullAnimationSyncSource : global::FUnit.IAnimationSyncSource
		{
			public string Name => "";

			public bool Enabled => false;

			public float Time
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}

			public float NormalizedTime
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}

			public float Length => 0f;

			public float Speed
			{
				get
				{
					return 0f;
				}
				set
				{
				}
			}

			public global::UnityEngine.WrapMode WrapMode
			{
				get
				{
					return global::UnityEngine.WrapMode.Default;
				}
				set
				{
				}
			}

			public global::FUnit.IAnimationSyncSource SyncSource
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			public void Update(float deltaTime)
			{
			}
		}

		private readonly string[] animationNames = global::System.Array.Empty<string>();

		private readonly NullAnimationSyncSource syncSource = new NullAnimationSyncSource();

		public int LayerCount => 0;

		public global::FUnit.IAnimationSyncSource GetSyncSource(int layer)
		{
			return syncSource;
		}

		public global::System.Collections.Generic.IList<string> GetAnimationNames()
		{
			return animationNames;
		}

		public bool Play(int layer, string animationName, global::UnityEngine.WrapMode wrapMode, float crossFadeTime)
		{
			return false;
		}

		public void Stop(int layer)
		{
		}

		public void Update(float deltaTime)
		{
		}

		public void AddAnimationSet(CharaAnimationSet set)
		{
		}

		public void RemoveAnimationSet(CharaAnimationSet set)
		{
		}

		public void RemoveAllAnimations()
		{
		}

		public void Destroy()
		{
		}
	}
}
