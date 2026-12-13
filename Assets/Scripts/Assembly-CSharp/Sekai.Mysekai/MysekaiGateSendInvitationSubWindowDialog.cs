using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateSendInvitationSubWindowDialog : global::Sekai.SubWindowDialog
	{
		private const string WAITING_STATE_NAME = "Waiting";

		private const string SEND_STATE_NAME = "Send";

		private const string POST_OBJ_NAME = "Post";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _animationRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.EventSystemGestureListener _gestureListener;

		private global::UnityEngine.Animator _animator;

		private int _gameCharacterUnitId;

		private MysekaiGateViewType _viewType;

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			PlayWaiting();
		}

		public void Setup(int gameCharacterUnitId, global::UnityEngine.GameObject animationPrefab, MysekaiGateViewType viewType)
		{
			_gameCharacterUnitId = gameCharacterUnitId;
			_viewType = viewType;
			SetupAnimation(animationPrefab);
			SetupGestureListener();
		}

		private void SetupAnimation(global::UnityEngine.GameObject animationPrefab)
		{
			global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate(animationPrefab, _animationRoot);
			_animator = gameObject.GetComponent<global::UnityEngine.Animator>();
			global::Sekai.UI.CustomRawImage customRawImage = gameObject.transform.FindDeep("Post", includeInactive: true)?.GetComponent<global::Sekai.UI.CustomRawImage>();
			if (!(customRawImage == null))
			{
				customRawImage.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>("mysekai/ui/mysekai_gate", MysekaiGateUtility.GetPostImageName(global::Sekai.CharacterUtility.GetCharacterUnitType(_gameCharacterUnitId), _viewType), disposeAssetBundle: true);
			}
		}

		private string GetPostImageName()
		{
			return MysekaiGateUtility.GetPostImageName(global::Sekai.CharacterUtility.GetCharacterUnitType(_gameCharacterUnitId), _viewType);
		}

		private void SetupGestureListener()
		{
			if (!global::CP.GameObjectUtility.IsNull(_gestureListener))
			{
				_gestureListener.OnFlick.RemoveAllListeners();
				_gestureListener.OnFlick.AddListener(OnFlick);
			}
		}

		private void OnFlick(global::Sekai.PointerGestureData gestureData)
		{
			if (gestureData.IsFlickTop)
			{
				PlaySendAsync().Forget();
			}
		}

		private void PlayWaiting()
		{
			_animator.Play("Waiting");
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlaySendAsync()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE("se_invitation_posting");
			global::System.Threading.CancellationToken cancellationToken = this.GetCancellationTokenOnDestroy();
			await _animator.PlayAsync("Send", cancellationToken).SuppressCancellationThrow();
			await global::Cysharp.Threading.Tasks.UniTask.Delay(200, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken).SuppressCancellationThrow();
			await MysekaiGateUtility.ShowSendInvitationCompletedDialog(_gameCharacterUnitId);
			Close();
		}
	}
}
