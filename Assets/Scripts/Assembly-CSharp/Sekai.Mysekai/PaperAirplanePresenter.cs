using System;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PaperAirplanePresenter : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private PaperAirplaneView _paperAirplaneView;

		private float _elapsedTime;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		public PaperAirplaneView PaperAirplaneView => _paperAirplaneView;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(MysekaiUniqueID uniqueID, global::Sekai.ApiData.UserMysekaiTreasureBox userMysekaiTreasureBox, global::UnityEngine.Transform siteTransform, int siteId)
		{
			_paperAirplaneView.Setup(uniqueID);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			global::Sekai.ApiData.UserMysekaiTreasureBox userMysekaiTreasureBox2 = userMysekaiTreasureBox;
			if (await WaitUpdatePaperComeTime(cancellationToken: _cancellationTokenSource.Token, siteId: siteId, transportSeconds: userMysekaiTreasureBox2.transportSeconds).SuppressCancellationThrow())
			{
				throw new global::System.OperationCanceledException("時間経過中にキャンセルされました");
			}
			if (await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(IsPlayerOnHarvestSite, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, _cancellationTokenSource.Token).SuppressCancellationThrow())
			{
				throw new global::System.OperationCanceledException("プレイヤーが採取サイトの上にいないため、処理を終了します");
			}
			global::UnityEngine.Vector3 position = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
			global::UnityEngine.Vector3 position2 = siteTransform.position;
			global::UnityEngine.Vector3 playerSitePosition = new global::UnityEngine.Vector3
			{
				x = position.x - position2.x,
				y = position.y - position2.y,
				z = position.z - position2.z
			};
			GameStateType cacheGameStatus = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType;
			HarvestUserDataManager instance = HarvestUserDataManager.Instance;
			global::Sekai.ApiData.UserMysekaiTreasureBox userMysekaiTreasureBox3 = userMysekaiTreasureBox;
			if (!(await instance.SyncTresureBoxSpawned(siteId, z: playerSitePosition.z, x: playerSitePosition.x, mysekaiSiteHarvestRefreshType: userMysekaiTreasureBox3.MysekaiSiteHarvestRefreshType, seq: userMysekaiTreasureBox3.seq)))
			{
				return;
			}
			global::Sekai.ApiData.UserMysekaiHarvestMap targetAreaFixture = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiHarvestMaps.FirstOrDefault((global::Sekai.ApiData.UserMysekaiHarvestMap x) => x.mysekaiSiteId == siteId);
			if (targetAreaFixture == null)
			{
				return;
			}
			global::Sekai.ApiData.UserMysekaiTreasureBox targetTreasureBox = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTreasureBoxes.Where((global::Sekai.ApiData.UserMysekaiTreasureBox x) => x.UserMysekaiTreasureBoxStatus == global::Sekai.UserMysekaiTreasureBoxStatus.spawned).FirstOrDefault((global::Sekai.ApiData.UserMysekaiTreasureBox x) =>
			{
				if (x.mysekaiSiteId == siteId)
				{
					global::Sekai.ApiData.UserMysekaiTreasureBox userMysekaiTreasureBox7 = userMysekaiTreasureBox;
					return x.seq == userMysekaiTreasureBox7.seq;
				}
				return false;
			});
			if (targetTreasureBox == null)
			{
				return;
			}
			global::UnityEngine.Vector3 position3 = siteTransform.position;
			global::Sekai.ApiData.UserMysekaiTreasureBox userMysekaiTreasureBox4 = targetTreasureBox;
			global::UnityEngine.Transform transform = siteTransform;
			int positionX = userMysekaiTreasureBox4.positionX;
			global::UnityEngine.Vector3 position4 = transform.position;
			global::UnityEngine.Vector3 position5 = siteTransform.position;
			int positionZ = targetTreasureBox.positionZ;
			if (global::UnityEngine.Physics.Raycast(direction: global::UnityEngine.Vector3.down, origin: new global::UnityEngine.Vector3
			{
				x = position3.x + (float)positionX,
				y = position4.y + 50f,
				z = position5.z + (float)positionZ
			}, hitInfo: out var hitInfo))
			{
				global::UnityEngine.Vector3 point = ((global::UnityEngine.RaycastHit)hitInfo).point;
				global::Sekai.ApiData.UserMysekaiTreasureBox userMysekaiTreasureBox5 = targetTreasureBox;
				global::UnityEngine.Transform transform2 = siteTransform;
				int positionX2 = userMysekaiTreasureBox5.positionX;
				global::UnityEngine.Vector3 position6 = transform2.position;
				global::Sekai.ApiData.UserMysekaiTreasureBox userMysekaiTreasureBox6 = targetTreasureBox;
				global::UnityEngine.Transform transform3 = siteTransform;
				int positionZ2 = userMysekaiTreasureBox6.positionZ;
				global::UnityEngine.Vector3 position7 = transform3.position;
				global::UnityEngine.Vector3 position8 = new global::UnityEngine.Vector3
				{
					x = position6.x + (float)positionX2,
					y = point.y,
					z = position7.z + (float)positionZ2
				};
				await _paperAirplaneView.AppearAirplane(onTransformation: () =>
				{
					this.CreateTreasureBox(targetTreasureBox, position8, targetAreaFixture, siteTransform, siteId);
				}, endPosition: new global::UnityEngine.Vector3
				{
					x = position6.x + (float)positionX2,
					y = point.y,
					z = position7.z + (float)positionZ2
				});
			}
			else
			{
				global::CP.LogUtility.LogError($"レイキャストが地面にヒットしませんでした。宝箱の配置に失敗しました。GameState:{cacheGameStatus},position:[x:" + (position3.x + (float)positionX) + ", y:" + (position4.y + 50f) + ", z:" + (position5.z + (float)positionZ) + $"],playerPosition:[x:{playerSitePosition.x},z:{playerSitePosition.z}],targetTreasureBox:[x:{targetTreasureBox.positionX},z:{targetTreasureBox.positionZ}]");
			}
		}

		private bool IsPlayerOnHarvestSite()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == GameStateType.SiteMove)
			{
				return false;
			}
			return global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel.SiteCategory == global::Sekai.MysekaiSiteCategory.harvest;
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitUpdatePaperComeTime(int siteId, float transportSeconds, global::System.Threading.CancellationToken cancellationToken)
		{
			while (_elapsedTime < transportSeconds && IsPlayerOnHarvestSite())
			{
				if (global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel.SiteId == siteId)
				{
					_elapsedTime += global::UnityEngine.Time.deltaTime;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				if (!cancellationToken.IsCancellationRequested)
				{
					continue;
				}
				break;
			}
		}

		private void CreateTreasureBox(global::Sekai.ApiData.UserMysekaiTreasureBox userMysekaiTreasureBox, global::UnityEngine.Vector3 endPosition, global::Sekai.ApiData.UserMysekaiHarvestMap targetAreaFixture, global::UnityEngine.Transform siteTransform, int siteId)
		{
			global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture = targetAreaFixture.userMysekaiSiteHarvestFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHarvestFixture x) =>
			{
				global::Sekai.ApiData.UserMysekaiTreasureBox userMysekaiTreasureBox2 = userMysekaiTreasureBox;
				return x.positionX == userMysekaiTreasureBox2.positionX && x.positionZ == userMysekaiTreasureBox2.positionZ;
			});
			HarvestObjectPresenter harvestObjectPresenter = new HarvestObjectPresenter();
			HarvestObjectDataManager.Instance.AddHarvestObjectPresenter(harvestObjectPresenter);
			harvestObjectPresenter.Setup(userMysekaiSiteHarvestFixture, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteHarvestFixtures().ToList().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture x) =>
			{
				global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture2 = userMysekaiSiteHarvestFixture;
				return x.id == userMysekaiSiteHarvestFixture2.mysekaiSiteHarvestFixtureId;
			}), siteId, siteTransform);
			harvestObjectPresenter.SetPosition(endPosition);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_spawn_tresure_transform");
		}

		private void OnDestroy()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
		}
	}
}
