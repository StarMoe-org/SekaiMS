using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public interface ITalkCharacter
	{
		NPCActionStateType CurrentStateType { get; }

		int CharacterUnitId { get; }

		global::UnityEngine.AI.NavMeshAgent NavMeshAgent { get; }

		global::Sekai.MysekaiSiteType CurrentSiteType { get; }

		string Name { get; }

		global::UnityEngine.Vector3 Position { get; }

		global::UnityEngine.Vector3 Back { get; }

		float ElapsedTimeSinceInitialized { get; }

		NPCRandomMoveRange GetRandomMoveDistance();
	}
}
