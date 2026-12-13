using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai.Site
{
	public class FixturePutEffect : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.GameObject _effect;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private bool _isLoading;

		public static FixturePutEffect Create()
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("FixturePutEffect");
			gameObject.transform.SetParent(SiteManager.Instance.transform);
			return gameObject.AddComponent<FixturePutEffect>();
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowFieldPutEffect(global::UnityEngine.Vector3Int gridSize, global::UnityEngine.Vector3 position, int putSoundId, bool clone = false)
		{
			await SetupPutEffect();
			global::UnityEngine.GameObject gameObject = ((!clone) ? _effect : UnityEngine.Object.Instantiate(_effect, position, global::UnityEngine.Quaternion.identity, transform));
			this.SetEffect(gameObject, gridSize, position, global::UnityEngine.Quaternion.identity);
			this.PlayPutSound(putSoundId);
			if (clone)
			{
				UnityEngine.Object.Destroy(gameObject, 3f);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowWallPutEffect(global::UnityEngine.Vector3Int gridSize, global::UnityEngine.Vector3 position, global::Sekai.Mysekai.Direction direction, int putSoundId)
		{
			await SetupPutEffect();
			global::Sekai.Mysekai.Direction direction2 = direction;
			float w;
			float z2;
			float y2;
			float x2;
			if (direction2 <= global::Sekai.Mysekai.Direction.Right)
			{
				switch (direction2)
				{
				case global::Sekai.Mysekai.Direction.Right:
				{
					global::UnityEngine.Quaternion quaternion4 = global::UnityEngine.Quaternion.Euler(90f, 0f, -90f);
					float x5 = quaternion4.x;
					float y5 = quaternion4.y;
					float z5 = quaternion4.z;
					w = quaternion4.w;
					z2 = z5;
					y2 = y5;
					x2 = x5;
					break;
				}
				case global::Sekai.Mysekai.Direction.Back:
				{
					global::UnityEngine.Quaternion quaternion3 = global::UnityEngine.Quaternion.Euler(90f, 0f, 0f);
					float x4 = quaternion3.x;
					float y4 = quaternion3.y;
					float z4 = quaternion3.z;
					w = quaternion3.w;
					z2 = z4;
					y2 = y4;
					x2 = x4;
					break;
				}
				case global::Sekai.Mysekai.Direction.Left:
				{
					global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Euler(90f, 0f, 90f);
					float x3 = quaternion2.x;
					float y3 = quaternion2.y;
					float z3 = quaternion2.z;
					w = quaternion2.w;
					z2 = z3;
					y2 = y3;
					x2 = x3;
					break;
				}
				default:
				{
					global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(90f, 0f, 180f);
					float x = quaternion.x;
					float y = quaternion.y;
					float z = quaternion.z;
					w = quaternion.w;
					z2 = z;
					y2 = y;
					x2 = x;
					break;
				}
				}
			}
			else
			{
				x2 = global::UnityEngine.Quaternion.identity.x;
				y2 = global::UnityEngine.Quaternion.identity.y;
				z2 = global::UnityEngine.Quaternion.identity.z;
				w = global::UnityEngine.Quaternion.identity.w;
			}
			int y6 = ((global::UnityEngine.Vector3Int)gridSize).y;
			int z6 = ((global::UnityEngine.Vector3Int)gridSize).z;
			float y7 = position.y;
			float y8 = global::Sekai.Mysekai.MysekaiConstants.TILE_SIZE.y;
			position.y = y7 + y8 * (float)y6 * 0.5f;
			global::UnityEngine.GameObject effect = _effect;
			float x6 = position.x;
			float z7 = position.z;
			global::UnityEngine.Vector3Int gridSize2 = gridSize;
			gridSize2.y = z6;
			gridSize2.z = y6;
			SetEffect(effect, gridSize2, new global::UnityEngine.Vector3
			{
				x = x6,
				y = y7 + y8 * (float)y6 * 0.5f,
				z = z7
			}, new global::UnityEngine.Quaternion
			{
				x = x2,
				y = y2,
				z = z2,
				w = w
			});
			PlayPutSound(putSoundId);
		}

		public void PlayPutSound(int putSoundId)
		{
			global::Sekai.ApiData.MasterMysekaiFixturePutSound mysekaiFixturePutSound = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixturePutSound(putSoundId);
			if (mysekaiFixturePutSound != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(mysekaiFixturePutSound.assetbundleName);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupPutEffect()
		{
			if (_effect != null)
			{
				return;
			}
			if (_isLoading)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _effect != null);
				return;
			}
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null && !cancellationTokenSource.Token.IsCancellationRequested)
			{
				_cancellationTokenSource.Cancel();
			}
			_isLoading = true;
			_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			global::Sekai.AssetBundleLoader assetBundleLoader = await global::Sekai.AssetBundleUtility.LoadOrDownload_Old(global::Sekai.AssetBundleNames.GetMysekaiPutFixtureEffect(), _cancellationTokenSource.Token);
			if (assetBundleLoader != null)
			{
				_effect = UnityEngine.Object.Instantiate(assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("fx_fixture_put_01"), global::UnityEngine.Vector3.zero, global::UnityEngine.Quaternion.identity, transform);
				_cancellationTokenSource.Dispose();
				_cancellationTokenSource = null;
				_isLoading = false;
			}
		}

		private void SetEffect(global::UnityEngine.GameObject effect, global::UnityEngine.Vector3Int gridSize, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation)
		{
			effect.SetActive(value: false);
			effect.transform.position = position;
			global::UnityEngine.Transform transform = effect.transform;
			float tILE_SCALE = global::Sekai.Mysekai.MysekaiConstants.TILE_SCALE;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = tILE_SCALE * (float)gridSize.x,
				y = gridSize.y,
				z = tILE_SCALE * (float)gridSize.z
			};
			effect.transform.rotation = rotation;
			effect.SetActive(value: true);
		}

		private void OnDestroy()
		{
			if (_effect != null)
			{
				UnityEngine.Object.Destroy(_effect);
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
