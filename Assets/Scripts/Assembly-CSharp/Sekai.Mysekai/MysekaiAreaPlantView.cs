using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public class MysekaiAreaPlantView : HarvestBaseView, ISingleActionObject
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _objectParticle;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_plantBeforePrefab")]
		private global::UnityEngine.GameObject _plantBeforeObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem rareParticleSystem;

		private global::UnityEngine.Material _plantMaterial;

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

		public global::UnityEngine.GameObject PlantBeforeObject
		{
			get
			{
				return _plantBeforeObject;
			}
			set
			{
				_plantBeforeObject = value;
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

		public override void Setup(MysekaiUniqueID uid, bool isRareFixture, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionEnterFunction = null, global::System.Action<global::Sekai.Mysekai.ICollisionObject> onPlayerCollisionExitFunction = null)
		{
			base.Setup(uid, isRareFixture, onPlayerCollisionEnterFunction, onPlayerCollisionExitFunction);
			global::UnityEngine.MeshRenderer component = _plantBeforeObject.GetComponent<global::UnityEngine.MeshRenderer>();
			if (component == null)
			{
				return;
			}
			_plantMaterial = component.material;
			if (isRareFixture)
			{
				_plantMaterial.SetRareType(TreeRarityType.Flower);
				if (rareParticleSystem != null)
				{
					rareParticleSystem.Play();
				}
			}
			if (_objectParticle != null)
			{
				_objectParticle.Play();
			}
		}

		public void PlayDamageEffect()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.HitGrass, transform.position);
		}

		public void PlaySE()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(IsRareFixture ? "se_pick_plant_rare" : "se_pick_plant");
		}

		public void BoostOrEnhanceStaminaDamageEffect()
		{
		}

		public void OnCollisionEnter()
		{
		}

		public void OnCollisionExit()
		{
		}

		public global::Cysharp.Threading.Tasks.UniTask PostStartAction()
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public override global::Cysharp.Threading.Tasks.UniTask OnPlayerActionStart(float animationSpeed)
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask ChangeAfterObject()
		{
			_plantBeforeObject.SetActive(value: false);
			if (rareParticleSystem != null)
			{
				rareParticleSystem.Stop();
			}
			if (_objectParticle != null)
			{
				_objectParticle.Stop();
			}
		}

		public override void ForceChangeAfterObject()
		{
			_plantBeforeObject.SetActive(value: false);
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
