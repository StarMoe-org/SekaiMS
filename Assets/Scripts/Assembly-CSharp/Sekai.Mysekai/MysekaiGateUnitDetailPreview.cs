using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateUnitDetailPreview : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private const string FX_GATE_LEVEL_UP_BACK = "fx_mysekai_gate_levelup_back";

		private const string FX_GATE_LEVEL_UP_FRONT = "fx_mysekai_gate_levelup_front";

		[global::UnityEngine.SerializeField]
		private Object3DPreview _object3DPreview;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _defaultPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _levelMaxPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _levelUpBackEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _levelUpFrontEffect;

		[global::UnityEngine.SerializeField]
		private float _previewScale = 0.7f;

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(MysekaiGateModel mysekaiGateModel)
		{
			SetupPosition(mysekaiGateModel.IsMaxLevel);
			FixtureController fixtureController = await CreateFixtureGateAsync(mysekaiGateModel, this.GetCancellationTokenOnDestroy());
			_object3DPreview.Setup(fixtureController.ViewObject, isNeedRotator: true, _previewScale, 1.679583f, fixtureController, new global::UnityEngine.Vector3
			{
				y = -42.60211f
			});
		}

		private void SetupPosition(bool isMaxLevel)
		{
			global::UnityEngine.Transform transform = base.transform;
			if (transform is not null && transform is global::UnityEngine.RectTransform)
			{
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.Vector2 levelMaxPosition = _levelMaxPosition;
				global::UnityEngine.Vector2 defaultPosition = _defaultPosition;
				rectTransform.anchoredPosition = ((!isMaxLevel) ? defaultPosition : levelMaxPosition);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixtureGateAsync(MysekaiGateModel mysekaiGateModel, global::System.Threading.CancellationToken ct)
		{
			FixtureController fixtureController;
			if (!ct.IsCancellationRequested)
			{
				fixtureController = await FixtureFactory.CreateFixtureGateAsync(mysekaiGateModel, ct);
				if (!global::CP.GameObjectUtility.IsNull(fixtureController))
				{
					fixtureController.SetupDummy(MysekaiFixtureUtility.GetMysekaiGateFixtureId(), 1);
					return fixtureController;
				}
			}
			fixtureController = null;
			return fixtureController;
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayLevelUpEffectAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			global::Sekai.AssetBundleLoader loader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui/mysekai_gate");
			global::UnityEngine.GameObject gameObject = loader.LoadResource<global::UnityEngine.GameObject>("fx_mysekai_gate_levelup_back");
			bool flag = gameObject == null;
			global::Sekai.AssetBundleLoader assetBundleLoader = loader;
			if (!flag)
			{
				global::UnityEngine.GameObject gameObject2 = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("fx_mysekai_gate_levelup_front");
				bool flag2 = gameObject2 == null;
				if (!flag2)
				{
					MysekaiGateLevelUpEffect component = UnityEngine.Object.Instantiate((!flag2) ? gameObject : null, _levelUpBackEffect).GetComponent<MysekaiGateLevelUpEffect>();
					if (!(component == null))
					{
						if (component is null)
						{
							throw new global::System.NullReferenceException();
						}
						MysekaiGateLevelUpEffect component2 = UnityEngine.Object.Instantiate(gameObject2, _levelUpFrontEffect).GetComponent<MysekaiGateLevelUpEffect>();
						if (!(component2 == null))
						{
							if (component2 is null)
							{
								throw new global::System.NullReferenceException();
							}
							global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_gate_level_up");
							await global::Cysharp.Threading.Tasks.UniTask.WhenAll(component.PlayAsync(cancellationToken), component2.PlayAsync(cancellationToken));
							_levelUpBackEffect.DestroyAllChildren();
							_levelUpFrontEffect.DestroyAllChildren();
							global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(loader.BundleName, unloadLoadedAssets: true);
							return;
						}
						throw new global::System.ArgumentNullException(string.Format("GameObject:{0}から{1}を取得できませんでした.", "fx_mysekai_gate_levelup_front", typeof(MysekaiGateLevelUpEffect)));
					}
					throw new global::System.ArgumentNullException(string.Format("GameObject:{0}から{1}を取得できませんでした.", "fx_mysekai_gate_levelup_back", typeof(MysekaiGateLevelUpEffect)));
				}
				throw new global::System.ArgumentNullException("AssetBundle:" + loader.BundleName + "からfx_mysekai_gate_levelup_frontを取得できませんでした.");
			}
			throw new global::System.ArgumentNullException("AssetBundle:" + assetBundleLoader.BundleName + "からfx_mysekai_gate_levelup_backを取得できませんでした.");
		}

		public void Dispose()
		{
			_object3DPreview.Release();
			_levelUpBackEffect.DestroyAllChildren();
			_levelUpFrontEffect.DestroyAllChildren();
		}
	}
}
