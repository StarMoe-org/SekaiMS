using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class HarvestObjectPresenter : global::System.IDisposable
	{
		private HarvestBaseView _harvestBaseView;

		public HarvestObjectModel HarvestObjectModel { get; private set; }

		public bool IsViewDestroyed => _harvestBaseView == null;

		public global::UnityEngine.Vector3 Position => _harvestBaseView.Position;

		public global::UnityEngine.Quaternion Rotation => _harvestBaseView.Rotation;

		public global::Sekai.MysekaiSiteHarvestFixtureType MysekaiSiteHarvestFixtureType => HarvestObjectModel.MysekaiSiteHarvestFixtureType;

		public void Setup(global::Sekai.ApiData.UserMysekaiSiteHarvestFixture mysekaiSiteHarvestFixture, global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture masterMysekaiSiteHarvestFixture, int siteId, global::UnityEngine.Transform parent)
		{
			int positionX = mysekaiSiteHarvestFixture.positionX;
			int positionZ = mysekaiSiteHarvestFixture.positionZ;
			_harvestBaseView = CreateItem(mysekaiSiteHarvestFixture, GetCreateHarvestObjectPosition(sitePosition: parent.position, siteId: siteId, fixturePosition: new global::UnityEngine.Vector3
			{
				x = positionX,
				z = positionZ
			}), parent);
			if (_harvestBaseView == null)
			{
				return;
			}
			bool flag = IsRareHarvestFixture(mysekaiSiteHarvestFixture);
			MysekaiUniqueID uid = new MysekaiUniqueID();
			HarvestObjectModel = new HarvestObjectModel(mysekaiSiteHarvestFixtureType: _harvestBaseView.MysekaiSiteHarvestFixtureType, positionZ: mysekaiSiteHarvestFixture.positionZ, hp: mysekaiSiteHarvestFixture.hp, harvestFixtureStatus: mysekaiSiteHarvestFixture.SiteHarvestFixtureStatus, mysekaiSiteAreaFixtureId: mysekaiSiteHarvestFixture.mysekaiSiteHarvestFixtureId, positionX: mysekaiSiteHarvestFixture.positionX, siteId: siteId, uid: uid, lastAttackStamina: masterMysekaiSiteHarvestFixture.lastAttackStamina, isRareHarvestFixture: flag, assetBundleName: masterMysekaiSiteHarvestFixture.assetbundleName);
			global::Sekai.UserMysekaiSiteHarvestFixtureStatus harvestFixtureStatus = HarvestObjectModel.HarvestFixtureStatus;
			if ((uint)harvestFixtureStatus >= 2u)
			{
				if (harvestFixtureStatus == global::Sekai.UserMysekaiSiteHarvestFixtureStatus.harvested)
				{
					_harvestBaseView.ForceChangeAfterObject();
					_harvestBaseView.RemoveCollisionObject();
				}
			}
			else
			{
				_harvestBaseView.Setup(uid, flag);
			}
		}

		public void SetPosition(global::UnityEngine.Vector3 position)
		{
			_harvestBaseView.SetPosition(position);
		}

		public void SetRotation(global::UnityEngine.Quaternion rotation)
		{
			_harvestBaseView.SetRotation(rotation);
		}

		public void PostStartAction()
		{
			if (_harvestBaseView is IMultiActionObject multiActionObject)
			{
				multiActionObject.PostStartAction();
			}
			else if (_harvestBaseView is ISingleActionObject singleActionObject)
			{
				singleActionObject.PostStartAction().Forget();
			}
		}

		public void SynchronizedTargetBeforeDropItems()
		{
			HarvestObjectModel.SynchronizedTargetBeforeDropItems();
		}

		public int OnDamage(int damage, int toolLevel, bool isUseBoostStaminaOrEnhanceStamina)
		{
			int result = HarvestObjectModel.UpdateHp(damage);
			HarvestBaseView harvestBaseView = _harvestBaseView;
			try
			{
				if (harvestBaseView is IMultiActionObject multiActionObject)
				{
					if (HarvestObjectModel.IsLastAttack)
					{
						PlayMultiActionDamageEffect(toolLevel, isUseBoostStaminaOrEnhanceStamina, isLastAttack: true);
						if (HarvestObjectModel.IsRareObject)
						{
							multiActionObject.PlayRareObjectBreakSE();
						}
						HandleResourceDrop();
						global::Cysharp.Threading.Tasks.UniTask uniTask = _harvestBaseView.ChangeAfterObject();
						_harvestBaseView.RemoveCollisionObject();
					}
					else
					{
						PlayMultiActionDamageEffect(toolLevel, isUseBoostStaminaOrEnhanceStamina);
						HandleResourceDrop();
					}
				}
				else if (_harvestBaseView is ISingleActionObject)
				{
					PlaySingleActionDamageEffect(isUseBoostStaminaOrEnhanceStamina);
					global::DG.Tweening.Tweener tweener = _harvestBaseView.transform.DOPunchPosition(new global::UnityEngine.Vector3
					{
						x = 0.01f
					}, 0.7f, 6);
					HandleResourceDrop();
					global::Cysharp.Threading.Tasks.UniTask uniTask2 = _harvestBaseView.ChangeAfterObject();
					_harvestBaseView.RemoveCollisionObject();
				}
				else
				{
					global::UnityEngine.Debug.LogError("HarvestObjectPresenter is not IMultiActionObject or ISingleActionObject");
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			return result;
		}

		public void PlayDamageEffectForIndefinite(int effectId, bool isUseBoostStaminaOrEnhanceStamina, bool isLastAttack = false)
		{
			if (_harvestBaseView is ISingleActionObject)
			{
				PlaySingleActionDamageEffect(isUseBoostStaminaOrEnhanceStamina);
			}
			else if (_harvestBaseView is IMultiActionObject)
			{
				PlayMultiActionDamageEffect(effectId, isUseBoostStaminaOrEnhanceStamina, isLastAttack);
			}
		}

		private void PlaySingleActionDamageEffect(bool isUseBoostStaminaOrEnhanceStamina)
		{
			if (_harvestBaseView is ISingleActionObject singleActionObject)
			{
				singleActionObject.PlayDamageEffect();
				if (isUseBoostStaminaOrEnhanceStamina)
				{
					singleActionObject.BoostOrEnhanceStaminaDamageEffect();
				}
				singleActionObject.PlaySE();
			}
		}

		public void PlayMultiActionDamageEffect(int effectId, bool isUseBoostStaminaOrEnhanceStamina, bool isLastAttack = false)
		{
			if (_harvestBaseView is IMultiActionObject multiActionObject)
			{
				multiActionObject.PlayDamageNormalEffect(effectId);
				if (isUseBoostStaminaOrEnhanceStamina)
				{
					multiActionObject.BoostOrEnhanceStaminaDamageEffect(effectId);
				}
				multiActionObject.PlayHitSE();
				global::DG.Tweening.Tweener tweener = _harvestBaseView.transform.DOPunchPosition(new global::UnityEngine.Vector3
				{
					x = 0.01f
				}, 0.7f, 6);
				if (isLastAttack)
				{
					multiActionObject.PlayLastAttackSE();
				}
			}
		}

		private void HandleResourceDrop()
		{
			HarvestObjectModel harvestObjectModel = HarvestObjectModel;
			global::Sekai.MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType = harvestObjectModel.MysekaiSiteHarvestFixtureType;
			if ((uint)mysekaiSiteHarvestFixtureType <= 9u)
			{
				CreateDropItem(harvestObjectModel.GetDroppingTargetItems()).Forget();
				return;
			}
			throw new global::System.ArgumentOutOfRangeException("mysekaiMaterialType", mysekaiSiteHarvestFixtureType, null);
		}

		private async global::Cysharp.Threading.Tasks.UniTask CreateDropItem([global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute] global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> dropItemList)
		{
			if (dropItemList == null || dropItemList.Count == 0)
			{
				return;
			}
			HarvestObjectModel harvestObjectModel = HarvestObjectModel;
			int positionX = harvestObjectModel.PositionX;
			int positionZ = harvestObjectModel.PositionZ;
			global::UnityEngine.Vector3 position = new global::UnityEngine.Vector3
			{
				x = positionX,
				z = positionZ
			};
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(HarvestObjectModel.SiteId);
			HarvestSiteController siteController;
			if (site != null)
			{
				siteController = site as HarvestSiteController;
				if (site is HarvestSiteController)
				{
				}
			}
			else
			{
				siteController = null;
			}
			if (siteController == null)
			{
				global::CP.LogUtility.LogError($"siteId:{HarvestObjectModel.SiteId}のHarvestSiteControllerが存在しません。");
				return;
			}
			int count = dropItemList.Count;
			int harvestDropDelayItemCount = global::Sekai.ClientConfig.Mysekai.HarvestDropDelayItemCount;
			bool isNeedDropDelay = count >= harvestDropDelayItemCount;
			PlayDropItemSE(dropItemList);
			foreach (global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop dropItem in dropItemList)
			{
				HarvestUtility.CreateDropItem(dropItem, HarvestObjectModel.SiteId, position, siteController.transform).Forget();
				HarvestObjectModel.RemoveTargetBeforeDropItem(dropItem);
				if (isNeedDropDelay)
				{
					await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
				}
			}
		}

		private HarvestBaseView CreateItem(global::Sekai.ApiData.UserMysekaiSiteHarvestFixture fixtureInfo, global::UnityEngine.Vector3 position, global::UnityEngine.Transform parentTransform)
		{
			string assetbundleName = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteHarvestFixtures().First((global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture x) =>
			{
				global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture = fixtureInfo;
				return x.id == userMysekaiSiteHarvestFixture.mysekaiSiteHarvestFixtureId;
			}).assetbundleName;
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/site/field/object/" + assetbundleName, assetbundleName + ".prefab");
			if (gameObject == null)
			{
				global::CP.LogUtility.LogError("アセットバンドル名:" + assetbundleName + "のアセットが存在しません。");
				return null;
			}
			return global::CP.GameObjectUtility.Instantiate<HarvestBaseView>(gameObject, position, parentTransform);
		}

		private bool IsRareHarvestFixture(global::Sekai.ApiData.UserMysekaiSiteHarvestFixture fixtureInfo)
		{
			global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture masterMysekaiSiteHarvestFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteHarvestFixtures().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiSiteHarvestFixture x) =>
			{
				global::Sekai.ApiData.UserMysekaiSiteHarvestFixture userMysekaiSiteHarvestFixture = fixtureInfo;
				return x.id == userMysekaiSiteHarvestFixture.mysekaiSiteHarvestFixtureId;
			});
			if (masterMysekaiSiteHarvestFixture != null)
			{
				return masterMysekaiSiteHarvestFixture.MysekaiMaterialRarityType > global::Sekai.MysekaiMaterialRarityType.rarity_1;
			}
			global::CP.LogUtility.LogError($"{fixtureInfo.mysekaiSiteHarvestFixtureId}[x:{fixtureInfo.positionX}, z:{fixtureInfo.positionZ}]のマスターデータが存在しません。");
			return false;
		}

		private global::UnityEngine.Vector3 GetCreateHarvestObjectPosition(int siteId, global::UnityEngine.Vector3 fixturePosition, global::UnityEngine.Vector3 sitePosition)
		{
			float z;
			float y2;
			float x2;
			if ((global::System.BitConverter.SingleToInt32Bits(fixturePosition.x + sitePosition.x) & 0x7FFFFFFF) != 2139095040 && (global::System.BitConverter.SingleToInt32Bits(fixturePosition.y + sitePosition.y) & 0x7FFFFFFF) != 2139095040 && (global::System.BitConverter.SingleToInt32Bits(fixturePosition.z + sitePosition.z) & 0x7FFFFFFF) != 2139095040)
			{
				global::UnityEngine.Vector3 navMeshPosition = HarvestUtility.GetNavMeshPosition(siteId, new global::UnityEngine.Vector3
				{
					x = fixturePosition.x + sitePosition.x,
					y = fixturePosition.y + sitePosition.y,
					z = fixturePosition.z + sitePosition.z
				});
				if ((float)global::System.Math.Sqrt((navMeshPosition.z - (fixturePosition.z + sitePosition.z)) * (navMeshPosition.z - (fixturePosition.z + sitePosition.z)) + ((navMeshPosition.x - (fixturePosition.x + sitePosition.x)) * (navMeshPosition.x - (fixturePosition.x + sitePosition.x)) + (navMeshPosition.y - (fixturePosition.y + sitePosition.y)) * (navMeshPosition.y - (fixturePosition.y + sitePosition.y)))) > 5f)
				{
					object[] array = new object[4] { siteId, fixturePosition, sitePosition, null };
					object obj = navMeshPosition;
					string formatMessage;
					if (obj != null)
					{
						array[3] = obj;
						formatMessage = string.Format("指定座標に生成出来なかったためズラして生成します。siteId:{0}, fixturePosition:{1}, sitePosition:{2}, result:{3}", array);
						float x = navMeshPosition.x;
						float y = navMeshPosition.y;
						z = navMeshPosition.z;
						y2 = y;
						x2 = x;
					}
					else
					{
						array[3] = obj;
						formatMessage = string.Format("指定座標に生成出来なかったためズラして生成します。siteId:{0}, fixturePosition:{1}, sitePosition:{2}, result:{3}", array);
						float x3 = navMeshPosition.x;
						float y3 = navMeshPosition.y;
						z = navMeshPosition.z;
						y2 = y3;
						x2 = x3;
					}
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
				}
				else
				{
					float x4 = navMeshPosition.x;
					float y4 = navMeshPosition.y;
					z = navMeshPosition.z;
					y2 = y4;
					x2 = x4;
				}
			}
			else
			{
				string formatMessage = string.Format("無効な座標が指定されました。{0}", new global::UnityEngine.Vector3
				{
					x = fixturePosition.x + sitePosition.x,
					y = fixturePosition.y + sitePosition.y,
					z = fixturePosition.z + sitePosition.z
				});
				float num = fixturePosition.x + sitePosition.x;
				float num2 = fixturePosition.y + sitePosition.y;
				z = fixturePosition.z + sitePosition.z;
				y2 = num2;
				x2 = num;
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, formatMessage);
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}

		private void PlayDropItemSE([global::System.Diagnostics.CodeAnalysis.NotNullAttribute] global::System.Collections.Generic.IReadOnlyList<global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop> dropItemList)
		{
			global::Sekai.SoundManager instance;
			string cueName;
			if (HarvestObjectModel.MysekaiSiteHarvestFixtureType == global::Sekai.MysekaiSiteHarvestFixtureType.birthday_plant)
			{
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				cueName = "se_drop_birthday_material";
			}
			else
			{
				global::Sekai.MysekaiMaterialRarityType mysekaiMaterialRarityType = dropItemList.Select((global::Sekai.ApiData.UserMysekaiSiteHarvestResourceDrop dropItem) => HarvestUtility.GetDropRarityType(dropItem.ResourceTypeEnum, dropItem.resourceId)).Max();
				if ((uint)(mysekaiMaterialRarityType + -1) >= 2u)
				{
					if (mysekaiMaterialRarityType == global::Sekai.MysekaiMaterialRarityType.rarity_1 || mysekaiMaterialRarityType == global::Sekai.MysekaiMaterialRarityType.rarity_4)
					{
						return;
					}
					throw new global::System.ArgumentOutOfRangeException("maxRarity", mysekaiMaterialRarityType, null);
				}
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				cueName = "se_drop_rare_material";
			}
			instance.PlaySEOneShot(cueName);
		}

		public void Dispose()
		{
			if (!(_harvestBaseView == null))
			{
				UnityEngine.Object.Destroy(_harvestBaseView.gameObject);
			}
		}

		public void OnPlayerActionStart(float animationSpeed = 1f)
		{
			_harvestBaseView.OnPlayerActionStart(animationSpeed);
		}

		public void Hide()
		{
			_harvestBaseView.SetRendererActive(active: false);
		}

		public void Show()
		{
			_harvestBaseView.SetRendererActive(active: true);
		}
	}
}
