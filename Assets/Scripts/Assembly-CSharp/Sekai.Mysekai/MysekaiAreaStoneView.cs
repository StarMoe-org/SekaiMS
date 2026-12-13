using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiAreaStoneView : HarvestBaseView, IMultiActionObject
	{
		public enum StoneViewType
		{
			Default,
			Rare
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _objectParticle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem rareParticleSystem;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject stoneObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material defaultStoneMaterial;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material rareMaterial;

		private global::UnityEngine.MeshRenderer _stoneRenderer;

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

		public global::UnityEngine.GameObject StoneObject
		{
			get
			{
				return stoneObject;
			}
			set
			{
				stoneObject = value;
			}
		}

		public global::UnityEngine.Material DefaultStoneMaterial
		{
			get
			{
				return defaultStoneMaterial;
			}
			set
			{
				defaultStoneMaterial = value;
			}
		}

		public global::UnityEngine.Material RareMaterial
		{
			get
			{
				return rareMaterial;
			}
			set
			{
				rareMaterial = value;
			}
		}

		public override void Setup(MysekaiUniqueID uid, bool isRareFixture, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionEnterFunction = null, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionExitFunction = null)
		{
			base.Setup(uid, isRareFixture, onPlayerCollisionEnterFunction, onPlayerCollisionExitFunction);
			SetupScaleRandom();
			bool flag = defaultStoneMaterial != null;
			bool flag2 = rareMaterial != null;
			if (_objectParticle != null)
			{
				_objectParticle.Play();
			}
			try
			{
				RefreshStoneMaterial(isRareFixture ? StoneViewType.Rare : StoneViewType.Default);
				RefreshParticle(isRareFixture ? StoneViewType.Rare : StoneViewType.Default);
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError(ex.Message);
			}
		}

		public void TrySetView(StoneViewType type)
		{
			RefreshStoneMaterial(type);
			RefreshParticle(type);
		}

		private void RefreshParticle(StoneViewType type)
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				switch (type)
				{
				case StoneViewType.Default:
					rareParticleSystem.gameObject.SetActive(value: false);
					rareParticleSystem.Stop();
					break;
				default:
					throw new global::System.ArgumentOutOfRangeException("type", type, null);
				case StoneViewType.Rare:
					rareParticleSystem.gameObject.SetActive(value: true);
					rareParticleSystem.Play();
					break;
				}
			}
		}

		private void RefreshStoneMaterial(StoneViewType type)
		{
			if (_stoneRenderer == null)
			{
				_stoneRenderer = stoneObject.GetComponentInChildren<global::UnityEngine.MeshRenderer>();
				if (defaultStoneMaterial is null)
				{
					defaultStoneMaterial = ((_stoneRenderer != null) ? _stoneRenderer.sharedMaterial : null);
				}
				bool flag = _stoneRenderer == null;
			}
			if (_stoneRenderer == null)
			{
				return;
			}
			string message;
			switch (type)
			{
			case StoneViewType.Default:
				if (defaultStoneMaterial == null)
				{
					message = "StoneObjectのレンダラーにマテリアルがアタッチされていません";
					break;
				}
				_stoneRenderer.sharedMaterial = defaultStoneMaterial;
				return;
			default:
				throw new global::System.ArgumentOutOfRangeException("type", type, null);
			case StoneViewType.Rare:
				if (!(rareMaterial == null))
				{
					_stoneRenderer.sharedMaterial = rareMaterial;
					return;
				}
				message = "Inspector上にRareマテリアルが設定されていません";
				break;
			}
			throw new global::System.Exception(message);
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
					effectType = EffectType.HitRock4;
					break;
				case 2:
				case 3:
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance;
					position = base.transform.position;
					effectType = EffectType.HitRock3;
					break;
				case 1:
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance;
					position = base.transform.position;
					effectType = EffectType.HitRock2;
					break;
				default:
					instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance;
					position = base.transform.position;
					effectType = EffectType.HitRock1;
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
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.HitRockLast, transform.position);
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
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_pickaxe1");
		}

		public void PlayLastAttackSE()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_break_rock");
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
			stoneObject.SetActive(value: false);
			ManagedEffect managedEffect = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.DeleteRock, transform.position);
			if (rareParticleSystem != null)
			{
				rareParticleSystem.Stop();
			}
			if (_objectParticle != null)
			{
				_objectParticle.Stop();
			}
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public override void ForceChangeAfterObject()
		{
			stoneObject.SetActive(value: false);
			if (rareParticleSystem != null)
			{
				rareParticleSystem.Stop();
			}
			if (_objectParticle != null)
			{
				_objectParticle.Stop();
			}
		}
	}
}
