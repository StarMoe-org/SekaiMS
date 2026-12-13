using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class CutSceneCameraState : FieldCameraStateBase, global::Sekai.FSM.IState
	{
		public CutSceneCameraState(FieldCamera camera)
			: base(camera)
		{
		}

		public void OnEnter()
		{
		}

		public void OnExit()
		{
		}

		public void OnUpdate()
		{
		}

		public override void ResetCameraSetting()
		{
		}

		public override void OnDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnDuoDrag(global::UnityEngine.Vector2 pos, global::UnityEngine.Vector2 delta)
		{
		}

		public override void OnPinch(float distance)
		{
		}
	}
}
