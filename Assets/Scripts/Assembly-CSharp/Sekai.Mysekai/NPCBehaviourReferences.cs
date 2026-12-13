using UnityEngine;

namespace Sekai.Mysekai
{
	public class NPCBehaviourReferences
	{
		private global::UnityEngine.Transform _transform;

		public NPCAvatarModel Model { get; private set; }

		public global::UnityEngine.Vector3 Position => _transform.position;

		public NPCAvatarStateMachine StateMachine { get; private set; }

		public NPCBehaviourReferences(NPCAvatarModel model, global::UnityEngine.Transform transform, NPCAvatarStateMachine stateMachine)
		{
			Model = model;
			_transform = transform;
			StateMachine = stateMachine;
		}
	}
}
