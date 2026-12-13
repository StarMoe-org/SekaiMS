using CP;
using UnityEngine;
using UnityEngine.AI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoShotTripodModeModel
	{
		private const float DISTANCE_TO_START = 0.3f;

		private const float DISTANCE_TO_FOCUS = 2f;

		private const float RATE_OF_DISTANCE_FROM_START = 0.2f;

		private const float RATE_OF_DISTANCE_TO_TARGET = 0.5f;

		public static bool IsValidToChangeMode()
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player != null)
			{
				FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
				if (fieldCamera == null)
				{
					return false;
				}
				global::UnityEngine.AI.NavMeshHit hit;
				return !global::UnityEngine.AI.NavMesh.Raycast(targetPosition: GetStartPlayerPos(fieldCamera), sourcePosition: player.Position, hit: out hit, areaMask: -1);
			}
			return false;
		}

		public static global::UnityEngine.Vector3 GetStartPlayerPos(FieldCamera fieldCamera)
		{
			global::UnityEngine.Vector3 right = fieldCamera.Right;
			global::UnityEngine.Vector3 position = fieldCamera.Position;
			global::UnityEngine.Vector3 playerPos = MysekaiUtility.GetPlayerPos();
			global::UnityEngine.Vector3 position2 = fieldCamera.Position;
			global::UnityEngine.Vector3 targetPlayerPos = GetTargetPlayerPos(fieldCamera, new global::UnityEngine.Vector3
			{
				x = position.x - right.x * 0.3f,
				y = playerPos.y - right.y * 0.3f,
				z = position2.z - right.z * 0.3f
			});
			global::UnityEngine.Vector3 playerPos2 = MysekaiUtility.GetPlayerPos();
			return new global::UnityEngine.Vector3
			{
				x = position.x - right.x * 0.3f + (targetPlayerPos.x - (position.x - right.x * 0.3f)) * 0.2f,
				y = playerPos2.y,
				z = position2.z - right.z * 0.3f + (targetPlayerPos.z - (position2.z - right.z * 0.3f)) * 0.2f
			};
		}

		public static global::UnityEngine.Vector3 GetTargetPlayerPos(FieldCamera fieldCamera, global::UnityEngine.Vector3 startPos)
		{
			global::UnityEngine.Vector3 position = fieldCamera.Position;
			global::UnityEngine.Vector3 playerPos = MysekaiUtility.GetPlayerPos();
			global::UnityEngine.Vector3 position2 = fieldCamera.Position;
			global::UnityEngine.Vector3 forward = fieldCamera.Forward;
			global::UnityEngine.Vector3 playerPos2 = MysekaiUtility.GetPlayerPos();
			return new global::UnityEngine.Vector3
			{
				x = startPos.x + (position.x + (forward.x + forward.x) - startPos.x) * 0.5f,
				y = playerPos2.y,
				z = startPos.z + (position2.z + (forward.z + forward.z) - startPos.z) * 0.5f
			};
		}

		private static bool IsValidNavMeshPath(global::UnityEngine.Vector3 startPosition, global::UnityEngine.Vector3 targetPosition)
		{
			global::UnityEngine.AI.NavMeshHit hit;
			return !global::UnityEngine.AI.NavMesh.Raycast(startPosition, targetPosition, out hit, -1);
		}
	}
}
