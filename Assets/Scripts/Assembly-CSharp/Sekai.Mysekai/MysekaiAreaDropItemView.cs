using System;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using NaughtyAttributes;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiAreaDropItemView : global::UnityEngine.MonoBehaviour, ICollisionObject
	{
		[global::UnityEngine.SerializeField]
		private float radius;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::Sekai.MysekaiMaterialRarityType _rarityType;

		[global::UnityEngine.SerializeField]
		private MysekaiCollisionType collisionType;

		private float _acceleration;

		[global::UnityEngine.SerializeField]
		private bool _isAttractToPlayer = true;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _normalDropEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _rareDropEffect;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ParticleSystem _ultraRareDropEffect;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private global::UnityEngine.ParticleSystem currentDropEffect;

		public float Radius
		{
			get
			{
				return radius;
			}
			set
			{
				radius = value;
			}
		}

		public MysekaiCollisionType CollisionType
		{
			get
			{
				return collisionType;
			}
			set
			{
				collisionType = value;
			}
		}

		public global::UnityEngine.Vector3 Position => transform.position;

		public MysekaiUniqueID UniqueId { get; private set; }

		public bool IsAttractToPlayer
		{
			get
			{
				return _isAttractToPlayer;
			}
			set
			{
				_isAttractToPlayer = value;
			}
		}

		public global::UnityEngine.ParticleSystem NormalDropEffect
		{
			get
			{
				return _normalDropEffect;
			}
			set
			{
				_normalDropEffect = value;
			}
		}

		public global::UnityEngine.ParticleSystem RareDropEffect
		{
			get
			{
				return _rareDropEffect;
			}
			set
			{
				_rareDropEffect = value;
			}
		}

		public global::UnityEngine.ParticleSystem UltraRareDropEffect
		{
			get
			{
				return _ultraRareDropEffect;
			}
			set
			{
				_ultraRareDropEffect = value;
			}
		}

		public void OnPlayerCollisionEnter()
		{
		}

		public void OnPlayerCollisionExit()
		{
		}

		public virtual void Init(MysekaiUniqueID uid)
		{
			UniqueId = uid;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.RegisterTarget(this);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayDropAnimationAsync(global::UnityEngine.Vector3 createPosition, int siteId)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(siteId);
			if (masterMysekaiSite != null)
			{
				switch (masterMysekaiSite.SiteCategory)
				{
				case global::Sekai.MysekaiSiteCategory.harvest:
					await PlayHarvestDropAnimationAsync(createPosition);
					break;
				default:
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"対象のサイトカテゴリはドロップアニメーションを再生できません: {(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteCategory)}");
					break;
				case global::Sekai.MysekaiSiteCategory.delivery:
					await PlayDeliveryDropAnimationAsync(createPosition);
					break;
				}
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"対象のサイトが存在しません: {siteId}");
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayHarvestDropAnimationAsync(global::UnityEngine.Vector3 createPosition)
		{
			float x = createPosition.x;
			float y = createPosition.y;
			float z = createPosition.z;
			float x2 = global::UnityEngine.Vector3.up.x;
			float y2 = global::UnityEngine.Vector3.up.y;
			float z2 = global::UnityEngine.Vector3.up.z;
			if (global::UnityEngine.Physics.Raycast(direction: global::UnityEngine.Vector3.down, origin: new global::UnityEngine.Vector3
			{
				x = x + x2 * 10f,
				y = y + y2 * 10f,
				z = z + z2 * 10f
			}, hitInfo: out var hitInfo))
			{
				createPosition.y = ((global::UnityEngine.RaycastHit)hitInfo).point.y;
			}
			global::UnityEngine.Transform transform = this.transform;
			int num = UnityEngine.Random.Range(0, 360);
			transform.rotation = global::UnityEngine.Quaternion.Euler(0f, (float)num, 0f);
			global::UnityEngine.Vector3 position = this.transform.position;
			float x3 = createPosition.x;
			float y3 = createPosition.y;
			float z3 = createPosition.z;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DG.Tweening.DOTween).TypeHandle);
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence3 = global::DG.Tweening.DOTween.Sequence();
			float num2 = UnityEngine.Random.Range(0.6f, 0.8f);
			global::UnityEngine.Transform target = this.transform;
			float y4 = createPosition.y;
			float num8;
			if (!((float)global::System.Math.Sqrt((position.z - z3) * (position.z - z3) + ((position.x - x3) * (position.x - x3) + (position.y - y3) * (position.y - y3))) < 0.6f))
			{
				float num3 = (float)global::System.Math.Sqrt((position.z - z3) * (position.z - z3) + ((position.x - x3) * (position.x - x3) + (position.y - y3) * (position.y - y3)));
				float num4 = 1f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
			}
			else
			{
				num8 = 0.6f;
			}
			sequence2.Join(target.DOMoveY(num8 * num2 + y4, 0.18f).SetEase(global::DG.Tweening.Ease.OutQuad));
			sequence2.Insert(0.18f, this.transform.DOMoveY(createPosition.y, 0.18f).SetEase(global::DG.Tweening.Ease.InQuad));
			global::UnityEngine.Transform target2 = this.transform;
			float y5 = createPosition.y;
			float num14;
			if (!(1f - (float)global::System.Math.Sqrt((position.z - z3) * (position.z - z3) + ((position.x - x3) * (position.x - x3) + (position.y - y3) * (position.y - y3))) < 0.3f))
			{
				float num9 = 1f - (float)global::System.Math.Sqrt((position.z - z3) * (position.z - z3) + ((position.x - x3) * (position.x - x3) + (position.y - y3) * (position.y - y3)));
				float num10 = 1f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
			}
			else
			{
				num14 = 0.3f;
			}
			float num20;
			if (!((float)global::System.Math.Sqrt((position.z - z3) * (position.z - z3) + ((position.x - x3) * (position.x - x3) + (position.y - y3) * (position.y - y3))) < 0.6f))
			{
				float num15 = (float)global::System.Math.Sqrt((position.z - z3) * (position.z - z3) + ((position.x - x3) * (position.x - x3) + (position.y - y3) * (position.y - y3)));
				float num16 = 1f;
				float num17 = num15;
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
			}
			else
			{
				num20 = 0.6f;
			}
			sequence3.Join(target2.DOMoveY(num14 * (num20 * num2 * 0.43f) + y5, 0.120000005f).SetEase(global::DG.Tweening.Ease.OutQuad));
			sequence3.Insert(0.120000005f, this.transform.DOMoveY(createPosition.y, 0.120000005f).SetEase(global::DG.Tweening.Ease.InQuad));
			sequence.AppendCallback(StopAllDropEffect);
			sequence.Append(this.transform.DOMove(createPosition, 0.6f).SetEase(global::DG.Tweening.Ease.OutCubic));
			sequence.Join(sequence2);
			sequence.Insert(0.36f, sequence3);
			sequence.AppendCallback(ResumeCurrentDropEffect);
			await sequence.ToAwaiter(_cancellationTokenSource.Token);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayDeliveryDropAnimationAsync(global::UnityEngine.Vector3 createPosition)
		{
			this.transform.localScale = global::UnityEngine.Vector3.zero;
			float x = createPosition.x;
			float y = createPosition.y;
			float z = createPosition.z;
			float x2 = global::UnityEngine.Vector3.up.x;
			float y2 = global::UnityEngine.Vector3.up.y;
			float z2 = global::UnityEngine.Vector3.up.z;
			if (global::UnityEngine.Physics.Raycast(direction: global::UnityEngine.Vector3.down, origin: new global::UnityEngine.Vector3
			{
				x = x + x2 * 10f,
				y = y + y2 * 10f,
				z = z + z2 * 10f
			}, hitInfo: out var hitInfo))
			{
				createPosition.y = ((global::UnityEngine.RaycastHit)hitInfo).point.y;
			}
			global::UnityEngine.Transform transform = this.transform;
			int num = UnityEngine.Random.Range(0, 360);
			transform.rotation = global::UnityEngine.Quaternion.Euler(0f, (float)num, 0f);
			global::UnityEngine.Vector3 position = this.transform.position;
			float x3 = createPosition.x;
			float y3 = createPosition.y;
			float z3 = createPosition.z;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DG.Tweening.DOTween).TypeHandle);
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence3 = global::DG.Tweening.DOTween.Sequence();
			float num2 = UnityEngine.Random.Range(0.6f, 0.8f);
			sequence2.Join(this.transform.DOScale(global::UnityEngine.Vector3.one, 0.6f)).SetEase(global::DG.Tweening.Ease.Linear);
			global::UnityEngine.Transform target = this.transform;
			float y4 = createPosition.y;
			float num8;
			if (!((float)global::System.Math.Sqrt((position.z - z3) * (position.z - z3) + ((position.x - x3) * (position.x - x3) + (position.y - y3) * (position.y - y3))) < 0.6f))
			{
				float num3 = (float)global::System.Math.Sqrt((position.z - z3) * (position.z - z3) + ((position.x - x3) * (position.x - x3) + (position.y - y3) * (position.y - y3)));
				float num4 = 1f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
			}
			else
			{
				num8 = 0.6f;
			}
			sequence2.Join(target.DOMoveY(num8 * num2 + y4, 0.18f).SetEase(global::DG.Tweening.Ease.OutQuad));
			sequence2.Insert(0.18f, this.transform.DOMoveY(createPosition.y, 0.18f).SetEase(global::DG.Tweening.Ease.InQuad));
			global::UnityEngine.Transform target2 = this.transform;
			float y5 = createPosition.y;
			float num14;
			if (!(1f - (float)global::System.Math.Sqrt((position.z - z3) * (position.z - z3) + ((position.x - x3) * (position.x - x3) + (position.y - y3) * (position.y - y3))) < 0.3f))
			{
				float num9 = 1f - (float)global::System.Math.Sqrt((position.z - z3) * (position.z - z3) + ((position.x - x3) * (position.x - x3) + (position.y - y3) * (position.y - y3)));
				float num10 = 1f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
			}
			else
			{
				num14 = 0.3f;
			}
			float num20;
			if (!((float)global::System.Math.Sqrt((position.z - z3) * (position.z - z3) + ((position.x - x3) * (position.x - x3) + (position.y - y3) * (position.y - y3))) < 0.6f))
			{
				float num15 = (float)global::System.Math.Sqrt((position.z - z3) * (position.z - z3) + ((position.x - x3) * (position.x - x3) + (position.y - y3) * (position.y - y3)));
				float num16 = 1f;
				float num17 = num15;
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
			}
			else
			{
				num20 = 0.6f;
			}
			sequence3.Join(target2.DOMoveY(num14 * (num20 * num2 * 0.43f) + y5, 0.120000005f).SetEase(global::DG.Tweening.Ease.OutQuad));
			sequence3.Insert(0.120000005f, this.transform.DOMoveY(createPosition.y, 0.120000005f).SetEase(global::DG.Tweening.Ease.InQuad));
			sequence.AppendCallback(StopAllDropEffect);
			sequence.Append(this.transform.DOMove(createPosition, 0.6f).SetEase(global::DG.Tweening.Ease.OutCubic));
			sequence.Join(sequence2);
			sequence.Insert(0.36f, sequence3);
			sequence.AppendCallback(ResumeCurrentDropEffect);
			await sequence.ToAwaiter(_cancellationTokenSource.Token);
		}

		public void ShowRareDropEffect(global::Sekai.MysekaiMaterialRarityType mysekaiMaterialRarityType)
		{
			_rarityType = mysekaiMaterialRarityType;
			if ((uint)mysekaiMaterialRarityType <= 3u)
			{
				global::UnityEngine.ParticleSystem particleSystem;
				switch (mysekaiMaterialRarityType)
				{
				case global::Sekai.MysekaiMaterialRarityType.rarity_4:
					return;
				case global::Sekai.MysekaiMaterialRarityType.rarity_3:
					if (!(_ultraRareDropEffect != null))
					{
						return;
					}
					_ultraRareDropEffect.Play();
					particleSystem = _ultraRareDropEffect;
					break;
				case global::Sekai.MysekaiMaterialRarityType.rarity_2:
					if (!(_rareDropEffect != null))
					{
						return;
					}
					_rareDropEffect.Play();
					particleSystem = _rareDropEffect;
					break;
				default:
					if (!(_normalDropEffect != null))
					{
						return;
					}
					_normalDropEffect.Play();
					particleSystem = _normalDropEffect;
					break;
				}
				currentDropEffect = particleSystem;
				return;
			}
			throw new global::System.ArgumentOutOfRangeException("mysekaiMaterialRarityType", mysekaiMaterialRarityType, null);
		}

		public void StopAllDropEffect()
		{
			if (_normalDropEffect != null)
			{
				_normalDropEffect.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
			}
			if (_rareDropEffect != null)
			{
				_rareDropEffect.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
			}
			if (_ultraRareDropEffect != null)
			{
				_ultraRareDropEffect.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
			}
		}

		public void ResumeCurrentDropEffect()
		{
			if (currentDropEffect != null)
			{
				currentDropEffect.Play(withChildren: true);
			}
		}

		public void MoveItemTowardsPlayer(global::System.Action<global::Sekai.Mysekai.MysekaiAreaDropItemView> itemsToCollect)
		{
			global::UnityEngine.Vector3 position = base.transform.position;
			global::UnityEngine.Vector3 position2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.Transform.position;
			float dropItemApproachDistance = global::Sekai.ClientConfig.Mysekai.DropItemApproachDistance;
			float dropItemApproachDistance2 = global::Sekai.ClientConfig.Mysekai.DropItemApproachDistance;
			if ((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) < dropItemApproachDistance * dropItemApproachDistance2)
			{
				_acceleration = 0f;
				itemsToCollect?.Invoke(this);
			}
			if (_isAttractToPlayer)
			{
				_acceleration += global::UnityEngine.Time.deltaTime;
				global::UnityEngine.Transform transform = base.transform;
				global::UnityEngine.Vector3 position3 = base.transform.position;
				global::UnityEngine.Vector3 position4 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.Transform.position;
				float dropItemApproachSpeed = global::Sekai.ClientConfig.Mysekai.DropItemApproachSpeed;
				float acceleration = _acceleration;
				float z;
				float y2;
				float x2;
				if ((position4.z - position3.z) * (position4.z - position3.z) + ((position4.x - position3.x) * (position4.x - position3.x) + (position4.y - position3.y) * (position4.y - position3.y)) == 0f)
				{
					float x = position4.x;
					float y = position4.y;
					z = position4.z;
					y2 = y;
					x2 = x;
				}
				else if (dropItemApproachSpeed + acceleration >= 0f && (position4.z - position3.z) * (position4.z - position3.z) + ((position4.x - position3.x) * (position4.x - position3.x) + (position4.y - position3.y) * (position4.y - position3.y)) <= (dropItemApproachSpeed + acceleration) * (dropItemApproachSpeed + acceleration))
				{
					float x3 = position4.x;
					float y3 = position4.y;
					z = position4.z;
					y2 = y3;
					x2 = x3;
				}
				else
				{
					float num = position3.x + (dropItemApproachSpeed + acceleration) * ((position4.x - position3.x) / (float)global::System.Math.Sqrt((position4.z - position3.z) * (position4.z - position3.z) + ((position4.x - position3.x) * (position4.x - position3.x) + (position4.y - position3.y) * (position4.y - position3.y))));
					float num2 = position3.y + (dropItemApproachSpeed + acceleration) * ((position4.y - position3.y) / (float)global::System.Math.Sqrt((position4.z - position3.z) * (position4.z - position3.z) + ((position4.x - position3.x) * (position4.x - position3.x) + (position4.y - position3.y) * (position4.y - position3.y))));
					z = position3.z + (dropItemApproachSpeed + acceleration) * ((position4.z - position3.z) / (float)global::System.Math.Sqrt((position4.z - position3.z) * (position4.z - position3.z) + ((position4.x - position3.x) * (position4.x - position3.x) + (position4.y - position3.y) * (position4.y - position3.y))));
					y2 = num2;
					x2 = num;
				}
				transform.position = new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z
				};
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask MoveItemTowardsPlayerAsync(global::System.Action itemsToCollect, global::System.Threading.CancellationToken ct)
		{
			bool isAttractToPlayer = _isAttractToPlayer;
			_acceleration = 0f;
			if (!isAttractToPlayer)
			{
				return;
			}
			while (true)
			{
				if (ct.IsCancellationRequested)
				{
					return;
				}
				global::UnityEngine.Vector3 position = this.transform.position;
				global::UnityEngine.Vector3 position2 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Position;
				float dropItemApproachDistance = global::Sekai.ClientConfig.Mysekai.DropItemApproachDistance;
				float dropItemApproachDistance2 = global::Sekai.ClientConfig.Mysekai.DropItemApproachDistance;
				if ((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)) < dropItemApproachDistance * dropItemApproachDistance2)
				{
					break;
				}
				_acceleration += global::UnityEngine.Time.deltaTime;
				global::UnityEngine.Transform transform = this.transform;
				global::UnityEngine.Vector3 position3 = this.transform.position;
				global::UnityEngine.Vector3 position4 = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.Transform.position;
				float dropItemApproachSpeed = global::Sekai.ClientConfig.Mysekai.DropItemApproachSpeed;
				float acceleration = _acceleration;
				float z;
				float y2;
				float x2;
				if ((position4.z - position3.z) * (position4.z - position3.z) + ((position4.x - position3.x) * (position4.x - position3.x) + (position4.y - position3.y) * (position4.y - position3.y)) == 0f)
				{
					float x = position4.x;
					float y = position4.y;
					z = position4.z;
					y2 = y;
					x2 = x;
				}
				else if (dropItemApproachSpeed + acceleration >= 0f && (position4.z - position3.z) * (position4.z - position3.z) + ((position4.x - position3.x) * (position4.x - position3.x) + (position4.y - position3.y) * (position4.y - position3.y)) <= (dropItemApproachSpeed + acceleration) * (dropItemApproachSpeed + acceleration))
				{
					float x3 = position4.x;
					float y3 = position4.y;
					z = position4.z;
					y2 = y3;
					x2 = x3;
				}
				else
				{
					float num = position3.x + (position4.x - position3.x) / (float)global::System.Math.Sqrt((position4.z - position3.z) * (position4.z - position3.z) + ((position4.x - position3.x) * (position4.x - position3.x) + (position4.y - position3.y) * (position4.y - position3.y))) * (dropItemApproachSpeed + acceleration);
					float num2 = position3.y + (position4.y - position3.y) / (float)global::System.Math.Sqrt((position4.z - position3.z) * (position4.z - position3.z) + ((position4.x - position3.x) * (position4.x - position3.x) + (position4.y - position3.y) * (position4.y - position3.y))) * (dropItemApproachSpeed + acceleration);
					z = position3.z + (position4.z - position3.z) / (float)global::System.Math.Sqrt((position4.z - position3.z) * (position4.z - position3.z) + ((position4.x - position3.x) * (position4.x - position3.x) + (position4.y - position3.y) * (position4.y - position3.y))) * (dropItemApproachSpeed + acceleration);
					y2 = num2;
					x2 = num;
				}
				transform.position = new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z
				};
				await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update);
			}
			_acceleration = 0f;
			itemsToCollect?.Invoke();
		}
	}
}
