using System;
using System.Threading;
using UnityEngine;

namespace Sekai.Mysekai
{
	public abstract class NPCAvatarStateBase : INPCAvatarState
	{
		protected NPCAvatarPresenter _npcAvatarPresenter;

		protected NPCAvatarModel _npcAvatarModel;

		protected global::System.Threading.CancellationToken _ct;

		protected global::System.Threading.CancellationToken? _objectiveCt;

		protected float ElapsedTime { get; private set; }

		public abstract bool CanIntercept { get; }

		public abstract NPCActionStateType CurrentActionStateType { get; }

		protected NPCAvatarStateBase(NPCAvatarPresenter presenter, NPCAvatarModel model, global::System.Threading.CancellationToken ct)
		{
			_npcAvatarPresenter = presenter;
			_npcAvatarModel = model;
			_ct = ct;
		}

		protected abstract void OnEnter();

		public void Enter()
		{
			ElapsedTime = 0f;
			OnEnter();
		}

		protected abstract void OnUpdateState();

		public void UpdateState()
		{
			float num = ElapsedTime;
			if (num < float.MaxValue)
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num2 = num + deltaTime;
				float num3 = float.MaxValue;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				ElapsedTime = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
			OnUpdateState();
		}

		protected abstract void OnEnd();

		public void End()
		{
			OnEnd();
		}

		private void UpdateElapsedTime()
		{
			float num = ElapsedTime;
			if (num < float.MaxValue)
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num2 = num + deltaTime;
				float num3 = float.MaxValue;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				ElapsedTime = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
		}

		public void SetObjectiveCt(global::System.Threading.CancellationToken ct)
		{
			global::System.Threading.CancellationToken? cancellationToken = null;
			_objectiveCt = ct;
		}
	}
}
