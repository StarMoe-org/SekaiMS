using UnityEngine;

namespace FUnit.Legacy
{
	public class FUnitAnimationTrack
	{
		public bool isLooping;

		public float currentTime;

		private bool isSyncing;

		private global::FUnit.IAnimationSyncSource synchedAnimation;

		public void Restart()
		{
			currentTime = 0f;
		}

		public void StopSyncing()
		{
			synchedAnimation = null;
			isSyncing = false;
		}

		public void SyncToAnimation(global::FUnit.IAnimationSyncSource inSource)
		{
			synchedAnimation = inSource;
			isSyncing = inSource != null;
		}

		public void Update(global::FUnit.AnimationBase inAnimationData)
		{
			if (inAnimationData == null)
			{
				return;
			}
			global::FUnit.IAnimationSyncSource animationSyncSource = synchedAnimation;
			if (animationSyncSource != null && isSyncing)
			{
				float time = animationSyncSource.Time;
				global::FUnit.IAnimationSyncSource animationSyncSource2 = synchedAnimation;
				currentTime = time;
				float length = animationSyncSource2.Length;
				if (!isLooping)
				{
					return;
				}
				float num = currentTime;
				if (num > length)
				{
					while (num - length > length)
					{
						num -= length;
					}
					currentTime = num - length;
				}
				return;
			}
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num2 = currentTime;
			float length2 = inAnimationData.length;
			bool flag = isLooping;
			currentTime = deltaTime + num2;
			if (flag)
			{
				if (deltaTime + num2 > length2)
				{
					float num3 = deltaTime + num2;
					while (num3 - length2 > length2)
					{
						num3 -= length2;
					}
					currentTime = num3 - length2;
				}
			}
			else
			{
				currentTime = ((!(deltaTime + num2 < length2)) ? length2 : (deltaTime + num2));
			}
		}
	}
}
