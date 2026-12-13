using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public static class NPCAvatarMoveExecutor
	{
		public const float FIXTURE_ACTION_START_POINT_DISTANCE = 0.25f;

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.AvatarMoveStatus> NoUseNavmeshMoveAsync(NPCAvatarPresenter npc, global::UnityEngine.Vector3 targetPosition, global::UnityEngine.Quaternion targetRotation, float speed, global::System.Threading.CancellationToken ct, bool alignRotationInstantly = false)
		{
			npc.Model.UpdateCurrentMoveSpeedType(NPCAvatarMoveSpeedType.Walk);
			global::UnityEngine.AI.NavMeshAgent navMeshAgent = npc.NavMeshAgent;
			bool flag = navMeshAgent != null && navMeshAgent.enabled;
			bool wasNavMeshEnabled = flag;
			npc.SetNavMesh(state: false);
			try
			{
				npc.ChangeAnimation(npc.Model.GetCurrentMoveTypeMotionName(), hasExitTime: true, 0.5f, 1f, playEndAnimation: false).Forget();
				await MoveUtility.NoUseNavmeshMoveLerpAsync(npc.GetViewTransform(), targetPosition, speed, ct);
				ct.ThrowIfCancellationRequested();
				bool flag2 = alignRotationInstantly;
				NPCAvatarPresenter nPCAvatarPresenter;
				if (flag2)
				{
					((NPCAvatarView)npc.CollisionObject).SetLocalRotation(targetRotation);
					nPCAvatarPresenter = npc;
				}
				else
				{
					global::UnityEngine.Vector3 vector = targetRotation.eulerAngles;
					await npc.DOLocalRotateAsync(vector, ct, global::DG.Tweening.RotateMode.Fast, MysekaiUtility.GetRotateTime(npc, targetPosition));
					nPCAvatarPresenter = npc;
				}
				nPCAvatarPresenter.ChangeAnimation(nPCAvatarPresenter._masterMysekaiCharacterTalkMotion.idleMotion, hasExitTime: true).Forget();
				return AvatarMoveStatus.Success;
			}
			finally
			{
				npc.SetNavMesh(wasNavMeshEnabled);
			}
		}
	}
}
