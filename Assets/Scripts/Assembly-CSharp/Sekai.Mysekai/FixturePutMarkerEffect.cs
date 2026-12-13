using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixturePutMarkerEffect : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.GameObject _effect;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		public static FixturePutMarkerEffect Create()
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("FixturePutMarkerEffect");
			gameObject.transform.SetParent(global::Sekai.Mysekai.Site.SiteManager.Instance.transform);
			return gameObject.AddComponent<FixturePutMarkerEffect>();
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowEffect(global::UnityEngine.Vector3Int gridSize, global::UnityEngine.Vector3 position, string effectName)
		{
			await SetupEffect(effectName);
			SetEffect(gridSize, position, global::UnityEngine.Quaternion.identity);
		}

		public void ShowEffect()
		{
			if (!global::CP.GameObjectUtility.IsNull(_effect))
			{
				_effect.SetActive(value: true);
			}
		}

		public void HideEffect()
		{
			if (!global::CP.GameObjectUtility.IsNull(_effect))
			{
				_effect.SetActive(value: false);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupEffect(string effectName)
		{
			if (!(_effect != null))
			{
				global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
				if (cancellationTokenSource != null && !cancellationTokenSource.Token.IsCancellationRequested)
				{
					_cancellationTokenSource.Cancel();
				}
				_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
				global::Sekai.AssetBundleLoader assetBundleLoader = await global::Sekai.AssetBundleUtility.LoadOrDownload_Old(global::Sekai.AssetBundleNames.GetMysekaiPutMarkerFixtureEffect(effectName), _cancellationTokenSource.Token);
				if (assetBundleLoader != null)
				{
					_effect = global::UnityEngine.Object.Instantiate(assetBundleLoader.LoadResource<global::UnityEngine.GameObject>(effectName), global::UnityEngine.Vector3.zero, global::UnityEngine.Quaternion.identity, transform);
					_cancellationTokenSource.Dispose();
					_cancellationTokenSource = null;
				}
			}
		}

		private void SetEffect(global::UnityEngine.Vector3Int gridSize, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation)
		{
			_effect.SetActive(value: false);
			_effect.transform.position = position;
			global::UnityEngine.Transform transform = _effect.transform;
			float tILE_SCALE = MysekaiConstants.TILE_SCALE;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = tILE_SCALE * (float)gridSize.x,
				y = gridSize.y,
				z = tILE_SCALE * (float)gridSize.z
			};
			_effect.transform.rotation = rotation;
			_effect.SetActive(value: true);
		}

		private void OnDestroy()
		{
			if (_effect != null)
			{
				global::UnityEngine.Object.Destroy(_effect);
			}
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				if (!cancellationTokenSource.Token.IsCancellationRequested)
				{
					_cancellationTokenSource.Cancel();
				}
				_cancellationTokenSource.Dispose();
				_cancellationTokenSource = null;
			}
		}
	}
}
