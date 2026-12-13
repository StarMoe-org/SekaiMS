using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Legacy
{
	public interface ISkinAnimator
	{
		int LayerCount { get; }

		global::FUnit.IAnimationSyncSource GetSyncSource(int layer);

		global::System.Collections.Generic.IList<string> GetAnimationNames();

		bool Play(int layer, string animationName, global::UnityEngine.WrapMode wrapMode, float crossFadeTime);

		void Stop(int layer);

		void Update(float deltaTime);

		void AddAnimationSet(CharaAnimationSet set);

		void RemoveAnimationSet(CharaAnimationSet set);

		void RemoveAllAnimations();

		void Destroy();
	}
}
