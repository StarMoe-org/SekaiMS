using UnityEngine;

namespace FUnit.Legacy
{
	public class CharaAnimationAction : global::FUnit.GameAction
	{
		public delegate global::FUnit.IAnimationSyncSource PlayAnimationFunction(int layer, string animationName, global::UnityEngine.WrapMode inWrapMode, bool inCrossFade, int inSyncToLayer);

		private readonly global::FUnit.CharaAnimationPlayer animator;

		private readonly PlayAnimationFunction playFunction;

		private readonly int layer;

		private readonly string animationName;

		private readonly global::UnityEngine.WrapMode wrapMode;

		private readonly bool crossFade;

		private readonly int syncToLayer;

		private readonly bool restart;

		public CharaAnimationAction(global::FUnit.CharaAnimationPlayer inAnimator, PlayAnimationFunction inPlayFunction, int inLayer, string inAnimationName, global::UnityEngine.WrapMode inWrapMode, bool inCrossFade, int inSyncToLayer = -1, bool inRestart = false)
		{
			animator = inAnimator;
			playFunction = inPlayFunction;
			animationName = inAnimationName;
			layer = inLayer;
			wrapMode = inWrapMode;
			crossFade = inCrossFade;
			syncToLayer = inSyncToLayer;
			restart = inRestart;
		}

		public override void Activate()
		{
			global::FUnit.IAnimationSyncSource animationSyncSource = playFunction(layer, animationName, wrapMode, crossFade, syncToLayer);
			if (restart)
			{
				animator.SetAnimationTime(0f);
			}
		}

		public override bool Update()
		{
			if (wrapMode == global::UnityEngine.WrapMode.Loop)
			{
				return false;
			}
			return animator.IsAnimationPlaying(animationName);
		}
	}
}
