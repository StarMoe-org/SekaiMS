using UnityEngine;

namespace FUnit
{
	public class IKHeadLook : global::UnityEngine.MonoBehaviour
	{
		public bool ikActive;

		public global::UnityEngine.Vector3 lookTargetPosition;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float lookAtWeight;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float bodyWeight;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float headWeight;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float clampWeight;

		public global::UnityEngine.Transform leftHandBone;

		public global::UnityEngine.Transform rightHandBone;

		private global::UnityEngine.Animator animator;

		private void Start()
		{
			animator = GetComponent<global::UnityEngine.Animator>();
		}

		private void OnAnimatorIK(int layerIndex)
		{
			if (this.animator == null)
			{
				return;
			}
			bool flag = ikActive;
			global::UnityEngine.Animator animator = this.animator;
			if (flag)
			{
				animator.SetLookAtWeight(lookAtWeight, bodyWeight, headWeight, 0f, clampWeight);
				this.animator.SetLookAtPosition(lookTargetPosition);
				if (rightHandBone != null)
				{
					this.animator.SetIKPositionWeight(global::UnityEngine.AvatarIKGoal.RightHand, 1f);
					global::UnityEngine.Transform transform = rightHandBone;
					this.animator.SetIKPosition(global::UnityEngine.AvatarIKGoal.RightHand, transform.position);
				}
				if (leftHandBone != null)
				{
					this.animator.SetIKPositionWeight(global::UnityEngine.AvatarIKGoal.LeftHand, 1f);
					global::UnityEngine.Transform transform2 = leftHandBone;
					this.animator.SetIKPosition(global::UnityEngine.AvatarIKGoal.LeftHand, transform2.position);
				}
			}
			else
			{
				animator.SetLookAtWeight(0f);
				this.animator.SetIKPositionWeight(global::UnityEngine.AvatarIKGoal.RightHand, 0f);
				this.animator.SetIKPositionWeight(global::UnityEngine.AvatarIKGoal.LeftHand, 0f);
			}
		}

		public IKHeadLook()
		{
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			lookAtWeight = 0.4f;
			bodyWeight = 0.2f;
			headWeight = 0.8f;
			clampWeight = 0.8f;
			lookTargetPosition = zero;
		}
	}
}
