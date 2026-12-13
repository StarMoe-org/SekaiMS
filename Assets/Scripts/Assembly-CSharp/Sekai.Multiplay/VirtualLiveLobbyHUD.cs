using UnityEngine;

namespace Sekai.Multiplay
{
	public class VirtualLiveLobbyHUD : global::UnityEngine.MonoBehaviour
	{
		protected global::UnityEngine.Camera lobbyCamera;

		protected global::UnityEngine.Camera uiCamera;

		protected void Setup(global::UnityEngine.Camera lobbyCamera, global::UnityEngine.Camera uiCamera)
		{
			this.lobbyCamera = lobbyCamera;
			this.uiCamera = uiCamera;
		}

		protected internal global::UnityEngine.Vector3 LobbyToUIPosition(global::UnityEngine.Vector3 worldPosition)
		{
			global::UnityEngine.Vector3 position = lobbyCamera.WorldToScreenPoint(worldPosition);
			return uiCamera.ScreenToWorldPoint(position);
		}

		protected global::UnityEngine.Vector3 UIToLobbyPosition(global::UnityEngine.Vector3 worldPosition)
		{
			global::UnityEngine.Vector3 position = uiCamera.WorldToScreenPoint(worldPosition);
			return lobbyCamera.ScreenToWorldPoint(position);
		}
	}
}
