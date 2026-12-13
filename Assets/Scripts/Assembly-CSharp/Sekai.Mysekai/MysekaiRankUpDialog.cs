using System;
using System.Threading;
using CP;
using Coffee.UIExtensions;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiRankUpDialog : global::Sekai.SubWindowDialog, global::System.IDisposable
	{
		public struct RankUpData
		{
			public int BeforeRank;

			public int AfterRank;

			public RankUpData(int beforeRank, int afterRank)
			{
				this.BeforeRank = beforeRank;
				this.AfterRank = afterRank;
			}
		}

		private static readonly string RankUpTitleTexName = "tex_mysekai_rank_up";

		private static readonly string RankUpEffectName = "fx_mysekai_rank_up_effect";

		private static readonly string RankUpStateName = "RankUp";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _fxRootCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _rankUpAnimator;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _titleAnimator;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _titleRawImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _beforeRankText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _afterRankText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rankUpParticleRoot;

		private global::Coffee.UIExtensions.UIParticle _rankUpParticle;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		public void Setup(RankUpData rankUpData)
		{
			_assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/mysekai_rank_up");
			global::Sekai.AssetBundleLoader assetBundleLoader = _assetBundleLoader;
			if (assetBundleLoader != null)
			{
				global::UnityEngine.Texture2D texture2D = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(RankUpTitleTexName);
				if (!(texture2D == null))
				{
					global::UnityEngine.GameObject gameObject = _assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(RankUpEffectName);
					if (gameObject == null)
					{
						global::CP.LogUtility.LogError("ランクアップエフェクトのロードに失敗しました。");
						Close();
						return;
					}
					_rankUpParticle = UnityEngine.Object.Instantiate(gameObject, _rankUpParticleRoot).GetComponentInChildren<global::Coffee.UIExtensions.UIParticle>();
					if (_rankUpParticle == null)
					{
						global::CP.LogUtility.LogError("ランクアップエフェクトの取得に失敗しました。");
						Close();
						return;
					}
					_titleRawImage.texture = texture2D;
					_rankUpParticle.Stop();
					_beforeRankText.SetText(((int)rankUpData.BeforeRank).ToString());
					_afterRankText.SetText(((int)rankUpData.AfterRank).ToString());
					HideFxRoot();
					DisableCloseButton();
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_sekairank_up");
				}
				else
				{
					global::CP.LogUtility.LogError("ランクアップタイトルテクスチャのロードに失敗しました。");
					Close();
				}
			}
			else
			{
				global::CP.LogUtility.LogError("AssetBundle:mysekai/mysekai_rank_upのロードに失敗しました。");
				Close();
			}
		}

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			PlayAnimationAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayAnimationAsync()
		{
			ShowFxRoot();
			_rankUpParticle.Play();
			_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			using global::System.Threading.CancellationTokenSource linkedTokenSource = global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(token2: this.GetCancellationTokenOnDestroy(), token1: _cancellationTokenSource.Token);
			global::System.Threading.CancellationToken token = linkedTokenSource.Token;
			try
			{
				await global::Cysharp.Threading.Tasks.UniTask.WhenAll(_rankUpAnimator.PlayAsync(RankUpStateName, token), _titleAnimator.PlayAsync(RankUpStateName, token));
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::System.OperationCanceledException))
				{
					throw ex;
				}
			}
			EnableCloseButton();
		}

		private void ShowFxRoot()
		{
			_fxRootCanvasGroup.alpha = 1f;
		}

		private void HideFxRoot()
		{
			_fxRootCanvasGroup.alpha = 0f;
		}

		private void EnableCloseButton()
		{
			closeButton.enabled = true;
		}

		private void DisableCloseButton()
		{
			closeButton.enabled = false;
		}

		public override void Close()
		{
			Dispose();
			base.Close();
		}

		public void Dispose()
		{
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				global::System.Threading.CancellationTokenSource cancellationTokenSource2 = _cancellationTokenSource;
				if (cancellationTokenSource2 == null)
				{
					DisposeAssetBundle();
					return;
				}
				cancellationTokenSource2.Dispose();
			}
			DisposeAssetBundle();
		}

		private void DisposeAssetBundle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose("mysekai/mysekai_rank_up");
		}
	}
}
