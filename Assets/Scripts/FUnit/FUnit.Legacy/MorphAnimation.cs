using System;

namespace FUnit.Legacy
{
	[global::System.SerializableAttribute]
	public class MorphAnimation : global::FUnit.AnimationBase
	{
		[global::System.SerializableAttribute]
		public class MorphTargetWeightAnimation : global::FUnit.AnimationFrameSet
		{
			public string targetName;

			public MorphTargetWeightAnimation(string newTargetName, global::FUnit.AnimationFrameSet.FrameValuePair[] inFrameWeights)
				: base(inFrameWeights)
			{
				targetName = newTargetName;
			}
		}

		[global::System.SerializableAttribute]
		public class MorphObjectWeightAnimation
		{
			public string baseObjectName;

			public MorphTargetWeightAnimation[] morphTargetAnimations;

			public MorphObjectWeightAnimation(string objectName)
			{
				baseObjectName = objectName;
			}

			public MorphObjectWeightAnimation(string objectName, MorphTargetWeightAnimation[] inTargetAnimations)
			{
				baseObjectName = objectName;
				morphTargetAnimations = inTargetAnimations;
			}
		}

		public MorphObjectWeightAnimation[] morphObjectAnimations;
	}
}
