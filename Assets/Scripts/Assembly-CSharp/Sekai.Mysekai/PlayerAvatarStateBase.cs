using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public abstract class PlayerAvatarStateBase
	{
		protected PlayerAvatarPresenter playerAvatarPresenter;

		protected PlayerStateActionData ActionData;

		public float ElapsedTime;

		public PlayerActionState nextStatus { get; protected set; }

		public abstract PlayerActionState CurrentActionState { get; }

		public PlayerAvatarStateBase(PlayerAvatarPresenter presenter, PlayerStateActionData data)
		{
			playerAvatarPresenter = presenter;
			ActionData = data;
			ActionData.SetInterceptFlag(flag: true);
		}

		public abstract void Initialize();

		public abstract void UpdateState();

		public virtual void Dispose()
		{
		}

		protected void ClearNextState()
		{
			nextStatus = PlayerActionState.None;
		}

		protected void UpdateElapsedTime()
		{
			float elapsedTime = ElapsedTime;
			if (elapsedTime < float.MaxValue)
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num = elapsedTime + deltaTime;
				float num2 = float.MaxValue;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				ElapsedTime = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
		}
	}
}
