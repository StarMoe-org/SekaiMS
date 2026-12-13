using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using JetBrains.Annotations;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiAreaTreeView : HarvestBaseView, IMultiActionObject
	{
		private static class PropertyId
		{
			public static readonly int TreeRareCenter = global::UnityEngine.Shader.PropertyToID("_TreeRareCenter");
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _objectParticle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem rareParticleSystem;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject woodBeforeObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshRenderer woodAfterMeshRenderer;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::UnityEngine.Transform _underTreeObject;

		private global::Sekai.Mysekai.Site.SiteObjectView _siteObjectView;

		private readonly global::System.Threading.CancellationTokenSource _treeFallDownAnimationCancellationTokenSource = new global::System.Threading.CancellationTokenSource();

		private const float TREE_FALL_DOWN_DITHER_TIME = 0.5f;

		private const float TREE_FALL_DOWN_TIME = 2f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _woodDeleteEffectPosition;

		private global::UnityEngine.Material _afterWoodMaterial;

		private global::UnityEngine.Material _beforeWoodMaterial;

		public global::UnityEngine.ParticleSystem ObjectParticle
		{
			get
			{
				return _objectParticle;
			}
			set
			{
				_objectParticle = value;
			}
		}

		public global::UnityEngine.ParticleSystem RareParticleSystem
		{
			get
			{
				return rareParticleSystem;
			}
			set
			{
				rareParticleSystem = value;
			}
		}

		public global::UnityEngine.GameObject WoodBeforeObject
		{
			get
			{
				return woodBeforeObject;
			}
			set
			{
				woodBeforeObject = value;
			}
		}

		public global::UnityEngine.MeshRenderer WoodAfterMeshRenderer
		{
			get
			{
				return woodAfterMeshRenderer;
			}
			set
			{
				woodAfterMeshRenderer = value;
			}
		}

		public global::UnityEngine.Transform WoodDeleteEffectPosition
		{
			get
			{
				return _woodDeleteEffectPosition;
			}
			set
			{
				_woodDeleteEffectPosition = value;
			}
		}

		public override void Setup(MysekaiUniqueID uid, bool isRareFixture, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionEnterFunction = null, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionExitFunction = null)
		{
			base.Setup(uid, isRareFixture, onPlayerCollisionEnterFunction, onPlayerCollisionExitFunction);
			SetupScaleRandom();
			_afterWoodMaterial = woodAfterMeshRenderer?.material;
			_beforeWoodMaterial = woodBeforeObject.GetComponent<global::UnityEngine.MeshRenderer>()?.material;
			woodAfterMeshRenderer?.gameObject.SetActive(value: false);
			_underTreeObject = FindUnderTree();
			if (_underTreeObject != null)
			{
				_underTreeObject.gameObject.SetActive(value: false);
			}
			if (isRareFixture)
			{
				rareParticleSystem.Play();
				_beforeWoodMaterial?.SetRareType(TreeRarityType.Tree);
				_afterWoodMaterial?.SetRareType(TreeRarityType.Tree);
			}
			if (_objectParticle != null)
			{
				_objectParticle.Play();
			}
			_siteObjectView = woodBeforeObject.gameObject.GetComponentOrAdd<global::Sekai.Mysekai.Site.SiteObjectView>();
		}

		private void Update()
		{
			if (woodBeforeObject != null && _beforeWoodMaterial != null)
			{
				global::UnityEngine.Material beforeWoodMaterial = _beforeWoodMaterial;
				global::UnityEngine.GameObject gameObject = woodBeforeObject;
				int treeRareCenter = PropertyId.TreeRareCenter;
				global::UnityEngine.Vector3 position = gameObject.transform.position;
				beforeWoodMaterial.SetVector(treeRareCenter, new global::UnityEngine.Vector4
				{
					x = position.x,
					y = position.y,
					z = position.z
				});
			}
			if (_afterWoodMaterial != null && woodAfterMeshRenderer != null)
			{
				global::UnityEngine.Material afterWoodMaterial = _afterWoodMaterial;
				global::UnityEngine.MeshRenderer meshRenderer = woodAfterMeshRenderer;
				int treeRareCenter2 = PropertyId.TreeRareCenter;
				global::UnityEngine.Vector3 position2 = meshRenderer.transform.position;
				afterWoodMaterial.SetVector(treeRareCenter2, new global::UnityEngine.Vector4
				{
					x = position2.x,
					y = position2.y,
					z = position2.z
				});
			}
		}

		private global::UnityEngine.Transform FindUnderTree()
		{
			global::UnityEngine.Transform[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.Transform>();
			global::UnityEngine.Transform transform;
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					transform = componentsInChildren[(nint)num];
					if (transform.gameObject.name.Contains("under", global::System.StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
					if (num2 + 1 < componentsInChildren.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					transform = null;
					break;
				}
			}
			else
			{
				transform = null;
			}
			return transform;
		}

		public void PlayDamageNormalEffect(int effectID)
		{
			ManagedEffect managedEffect;
			if ((uint)(effectID + -1) <= 4u)
			{
				EffectManager instance;
				global::UnityEngine.Vector3 position;
				EffectType effectType;
				switch (effectID + -1)
				{
				case 4:
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance;
					position = base.transform.position;
					effectType = EffectType.HitWood4;
					break;
				case 2:
				case 3:
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance;
					position = base.transform.position;
					effectType = EffectType.HitWood3;
					break;
				case 1:
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance;
					position = base.transform.position;
					effectType = EffectType.HitWood2;
					break;
				default:
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance;
					position = base.transform.position;
					effectType = EffectType.HitWood1;
					break;
				}
				managedEffect = instance.Emit(effectType, position);
			}
			else
			{
				managedEffect = null;
			}
			if (managedEffect != null)
			{
				global::UnityEngine.Vector3 position2 = base.transform.position;
				global::UnityEngine.Vector3 position3 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform().position;
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y))) > 1E-05f)
				{
					float num = (position2.x - position3.x) / (float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y)));
					float num2 = (position2.z - position3.z) / (float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y)));
					num3 = (position2.y - position3.y) / (float)global::System.Math.Sqrt((position2.z - position3.z) * (position2.z - position3.z) + ((position2.x - position3.x) * (position2.x - position3.x) + (position2.y - position3.y) * (position2.y - position3.y)));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num5 = global::UnityEngine.Vector3.zero.x;
					num3 = global::UnityEngine.Vector3.zero.y;
					num4 = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Transform transform = managedEffect.transform;
				global::UnityEngine.Vector3 position4 = managedEffect.transform.position;
				global::UnityEngine.Vector3 position5 = managedEffect.transform.position;
				global::UnityEngine.Vector3 position6 = managedEffect.transform.position;
				transform.position = new global::UnityEngine.Vector3
				{
					x = num5 * -0.2f + position4.x,
					y = position5.y + 0.35f,
					z = num4 * -0.2f + position6.z
				};
				managedEffect.transform.rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = num5 * -0.2f,
					y = num3 * -0.2f,
					z = num4 * -0.2f
				});
			}
		}

		public void PlayDamageLastAttackEffect()
		{
			global::UnityEngine.Vector3 position = transform.position;
			global::UnityEngine.Vector3 position2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform().position;
			global::UnityEngine.Vector3 forward = global::UnityEngine.Quaternion.Euler(0f, 90f, 0f) * new global::UnityEngine.Vector3
			{
				x = position.x - position2.x,
				y = position.y - position2.y,
				z = position.z - position2.z
			};
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.HitWoodLast, transform.position, global::UnityEngine.Quaternion.LookRotation(forward));
		}

		public void BoostOrEnhanceStaminaDamageEffect(int effectId)
		{
			bool flag = HarvestUtility.IsSustainableToolLevel(effectId);
			ManagedEffect managedEffect = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(position: base.transform.position, effectType: (!flag) ? EffectType.UseBoostOrEnhanceStaminaObjectHitEffect_1 : EffectType.UseBoostOrEnhanceStaminaObjectHitEffect_2);
			if (managedEffect != null)
			{
				global::UnityEngine.Vector3 position = base.transform.position;
				global::UnityEngine.Vector3 position2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.GetViewTransform().position;
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 1E-05f)
				{
					float num = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					float num2 = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					num3 = (position.y - position2.y) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num5 = global::UnityEngine.Vector3.zero.x;
					num3 = global::UnityEngine.Vector3.zero.y;
					num4 = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Transform transform = managedEffect.transform;
				global::UnityEngine.Vector3 position3 = managedEffect.transform.position;
				global::UnityEngine.Vector3 position4 = managedEffect.transform.position;
				global::UnityEngine.Vector3 position5 = managedEffect.transform.position;
				transform.position = new global::UnityEngine.Vector3
				{
					x = num5 * -0.2f + position3.x,
					y = position4.y + 0.35f,
					z = num4 * -0.2f + position5.z
				};
				managedEffect.transform.rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = num5 * -0.2f,
					y = num3 * -0.2f,
					z = num4 * -0.2f
				});
			}
		}

		public void PlayHitSE()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_axe1");
		}

		public void PlayLastAttackSE()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_fallen_tree");
		}

		public void PlayRareObjectBreakSE()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_break_rare");
		}

		public void OnHarvestAreaEnter()
		{
		}

		public void OnHarvestAreaExit()
		{
		}

		public void PostStartAction()
		{
		}

		public override global::Cysharp.Threading.Tasks.UniTask OnPlayerActionStart(float animationSpeed)
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public override global::Cysharp.Threading.Tasks.UniTask ChangeAfterObject()
		{
			FallDownAnimation().Forget();
			if (rareParticleSystem != null)
			{
				rareParticleSystem.Stop();
			}
			if (_objectParticle != null)
			{
				_objectParticle.Stop();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Site.SiteObjectManager>.Instance.Unregister(_siteObjectView);
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public override void SetRendererActive(bool active)
		{
			base.SetRendererActive(active);
			woodAfterMeshRenderer.enabled = active;
		}

		public override void ForceChangeAfterObject()
		{
			SwitchAfterFallDown();
			if (rareParticleSystem != null)
			{
				rareParticleSystem.Stop();
			}
			if (_objectParticle != null)
			{
				_objectParticle.Stop();
			}
		}

		private void SwitchAfterFallDown()
		{
			woodBeforeObject.SetActive(value: false);
			woodAfterMeshRenderer.gameObject.SetActive(value: false);
			if (_underTreeObject != null)
			{
				_underTreeObject.gameObject.SetActive(value: false);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask FallDownAnimation()
		{
			woodBeforeObject.SetActive(value: false);
			woodAfterMeshRenderer.gameObject.SetActive(value: true);
			if (_underTreeObject != null)
			{
				_underTreeObject.gameObject.SetActive(value: true);
			}
			PlayFadeAsync(woodAfterMeshRenderer.material, 0.5f, _treeFallDownAnimationCancellationTokenSource.Token).Forget();
			await woodAfterMeshRenderer.gameObject.transform.DOLocalRotate(new global::UnityEngine.Vector3
			{
				x = 90f
			}, 2f).SetEase(global::DG.Tweening.Ease.InQuart).ToAwaiter();
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayFadeAsync(global::UnityEngine.Material material, float duration, global::System.Threading.CancellationToken ct)
		{
			try
			{
				await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(2.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.DeleteWood, _woodDeleteEffectPosition.position, _woodDeleteEffectPosition.rotation);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					material.SetDitherAlpha(0f);
					woodAfterMeshRenderer.gameObject.SetActive(value: false);
					return;
				}
				throw ex;
			}
			await PlayFadeAnimation(material, duration, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayFadeAnimation(global::UnityEngine.Material material, float duration, global::System.Threading.CancellationToken ct)
		{
			float time = 0f;
			while (time < duration && !ct.IsCancellationRequested)
			{
				material.SetDitherAlpha(1f - time / duration);
				time += global::UnityEngine.Time.deltaTime;
				await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			}
			material.SetDitherAlpha(0f);
			woodAfterMeshRenderer.gameObject.SetActive(value: false);
		}

		public override void Dispose()
		{
			global::System.Threading.CancellationTokenSource treeFallDownAnimationCancellationTokenSource = _treeFallDownAnimationCancellationTokenSource;
			if (treeFallDownAnimationCancellationTokenSource != null)
			{
				treeFallDownAnimationCancellationTokenSource.Cancel();
				_treeFallDownAnimationCancellationTokenSource?.Dispose();
			}
		}
	}
}
