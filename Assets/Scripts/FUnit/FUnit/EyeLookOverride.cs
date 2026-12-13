using UnityEngine;

namespace FUnit
{
	public class EyeLookOverride : EyeLookNew.IEyeLookProvider
	{
		private readonly EyeLookNew owner;

		private readonly global::UnityEngine.Vector2[] eyeUVs;

		public EyeLookOverride(EyeLookNew eyeLook)
		{
			owner = eyeLook;
			eyeUVs = new global::UnityEngine.Vector2[2];
		}

		public void ComputeUVs(EyeLookData eyeLookData, global::UnityEngine.Vector4[] eyeOffsets, global::UnityEngine.Vector4[] eyeHighlightRotations, global::UnityEngine.Vector4[] eyeHighlightOffsets)
		{
			EyeLookNew eyeLookNew = owner;
			eyeUVs[0] = eyeLookNew.overrideLeftEyeUVs;
			EyeLookNew eyeLookNew2 = owner;
			eyeUVs[1] = eyeLookNew2.overrideRightEyeUVs;
			EyeLookNew.BuildLookAtTargetUVs(eyeUVs, eyeOffsets, eyeHighlightRotations, eyeHighlightOffsets);
		}
	}
}
