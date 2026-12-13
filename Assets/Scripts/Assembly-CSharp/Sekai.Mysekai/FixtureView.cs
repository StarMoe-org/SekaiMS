using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using CP;
using CriWare;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using JetBrains.Annotations;
using NaughtyAttributes;
using Sekai.Extensions;
using Sekai.Mysekai.Timeline;
using Sekai.Scripts;
using Sekai.Scripts.Mysekai.Fixture.Constants;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public class FixtureView : global::UnityEngine.MonoBehaviour, ICollisionObject, global::Sekai.Mysekai.Timeline.IFixtureTimelineView
	{
		private static MysekaiMaterialBuilder _materialBuilder;

		private readonly string PreviewObjectName = "preview";

		private readonly string DitherAlphaPropertyName = "_DitherAlpha";

		[global::UnityEngine.SerializeField]
		private bool _isTree;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint> _attachPoints = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint>();

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Collider")]
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.MeshCollider _collider;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_effectParticleSystems")]
		private global::UnityEngine.ParticleSystem[] _fixtureActivateEffect;

		private global::System.Collections.Generic.HashSet<string> _soundBundles = new global::System.Collections.Generic.HashSet<string>();

		private bool _isActivateEffectPlaying;

		private global::DG.Tweening.Tweener _rotateAction;

		private global::UnityEngine.GameObject _customFixtureAttachObject;

		private global::UnityEngine.Transform _customFixtureRotateTransform;

		private global::UnityEngine.BoxCollider touchCollider;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::System.Collections.Generic.List<global::UnityEngine.Material> _rendererMaterials = new global::System.Collections.Generic.List<global::UnityEngine.Material>();

		private global::System.Collections.Generic.List<string> _mainTexBaseNames = new global::System.Collections.Generic.List<string>();

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::System.Collections.Generic.List<global::UnityEngine.Renderer> _renderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::System.Collections.Generic.List<bool> _renderersDefaultActives = new global::System.Collections.Generic.List<bool>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureUsingCharacterData> _fixtureUsingCharacterDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureUsingCharacterData>();

		private global::System.Action _effectAction;

		private global::System.Action _onFinishOneShotGimmick;

		private float _lastEffectActionTime;

		private const float EFFECT_ACTION_INTERVAL = 3f;

		private readonly global::System.Collections.Generic.Dictionary<string, (global::UnityEngine.GameObject, global::UnityEngine.ParticleSystem)> _effectCacheList = new global::System.Collections.Generic.Dictionary<string, (global::UnityEngine.GameObject, global::UnityEngine.ParticleSystem)>();

		private readonly global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject> _gimmickMeshCacheList = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject>();

		private float _adjustTouchBoxSize = MysekaiConstants.HALF_TILE_SIZE.x;

		private bool _isCacheOriginalMaterial;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private TreeFixtureView _treeFixtureView;

		private bool _isWallLayout;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private FenceView _fenceView;

		private bool _isSetupMaterial;

		private FixtureIdleAnimation _fixtureIdleAnimation;

		public MysekaiUniqueID UniqueId { get; private set; }

		public float Radius { get; private set; }

		public MysekaiCollisionBox2D CollisionBox2D { get; private set; }

		public MysekaiCollisionType CollisionType { get; private set; }

		public global::UnityEngine.MeshCollider Collider => _collider;

		public global::UnityEngine.Vector3 Position => transform.position;

		public FixtureView ViewObject => this;

		public global::UnityEngine.Animator Animator => _animator;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint> ActionPoints => _attachPoints;

		public MysekaiPlayerActionType PlayerActionType { get; private set; }

		public bool IsUsingNPC => _fixtureUsingCharacterDataList.Any();

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureUsingCharacterData> FixtureUsingCharacterDataList => _fixtureUsingCharacterDataList;

		public global::UnityEngine.ParticleSystem[] FixtureActivateEffect => _fixtureActivateEffect;

		public void Setup(MysekaiUniqueID uid, global::UnityEngine.Vector3Int gridSize, global::Sekai.MysekaiSettableLayoutType layoutType, global::System.Action onFinishOneShotGimmick)
		{
			UniqueId = uid;
			CollisionType = MysekaiCollisionType.Fixture;
			Radius = MysekaiConstants.TILE_SIZE.x * (float)(gridSize.z + gridSize.x) * 0.5f;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.RegisterTarget(this);
			SetupTouchCollider(gridSize, layoutType);
			SetupCollisionBox2D(gridSize);
			StopFixtureActivateEffect(global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear, isForceStop: true);
			SetupParticleEffect();
			_onFinishOneShotGimmick = onFinishOneShotGimmick;
			TryGetComponent<FenceView>(out _fenceView);
		}

		public void SetupForHomeFixture(MysekaiUniqueID uid, global::UnityEngine.Vector3Int gridSize, global::UnityEngine.Vector3 collisionCenter, global::UnityEngine.Vector2 collisionSize, global::Sekai.MysekaiSettableLayoutType layoutType, global::System.Action onFinishOneShotGimmick)
		{
			UniqueId = uid;
			CollisionType = MysekaiCollisionType.Fixture;
			Radius = MysekaiConstants.TILE_SIZE.x * (float)(gridSize.z + gridSize.x) * 0.5f;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.RegisterTarget(this);
			SetupTouchCollider(gridSize, layoutType);
			SetupCollisionBox2D(new global::UnityEngine.Vector2
			{
				x = collisionCenter.x,
				y = collisionCenter.z
			}, collisionSize);
			StopFixtureActivateEffect(global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear, isForceStop: true);
			SetupParticleEffect();
			_onFinishOneShotGimmick = onFinishOneShotGimmick;
		}

		private void SetupParticleEffect()
		{
			_lastEffectActionTime = global::UnityEngine.Time.time;
			_isActivateEffectPlaying = false;
			if (_fixtureActivateEffect.IsNullOrEmpty())
			{
				return;
			}
			global::UnityEngine.ParticleSystem[] fixtureActivateEffect = _fixtureActivateEffect;
			if (fixtureActivateEffect.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.ParticleSystem particleSystem = fixtureActivateEffect[(nint)num];
				particleSystem.gameObject.SetActive(value: true);
				particleSystem.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
				if (num2 + 1 >= fixtureActivateEffect.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetUniqueID(MysekaiUniqueID uid)
		{
			UniqueId = uid;
		}

		public void SetupFixtureIdleAnimation(int fixtureId)
		{
			_fixtureIdleAnimation = GetComponent<FixtureIdleAnimation>();
			if (!global::CP.GameObjectUtility.IsNull(_fixtureIdleAnimation))
			{
				_fixtureIdleAnimation.Initialize(fixtureId).Forget();
			}
		}

		public void CacheMaterials(bool duplicateMaterial, bool destroyMeshRenderer)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Material> rendererMaterials = _rendererMaterials;
			if (rendererMaterials.Count <= 0)
			{
				_isCacheOriginalMaterial = !duplicateMaterial;
				CollectRenderersAndMaterials(rendererMaterials, destroyMeshRenderer);
			}
		}

		public void SetupRenderer(MysekaiLayoutType layoutType)
		{
			bool isWallLayout = BitUtility.HasAnyFlag(MysekaiLayoutType.wall, layoutType);
			global::System.Collections.Generic.List<global::UnityEngine.Material> rendererMaterials = _rendererMaterials;
			_isWallLayout = isWallLayout;
			foreach (global::UnityEngine.Material item in rendererMaterials)
			{
				if (!(item == null))
				{
					item.SetPhenomenaLighting(on: true);
					if (_isWallLayout)
					{
						item.SetShaderPassEnabled("ShadowCaster", enabled: false);
					}
				}
			}
		}

		public void SetupRendererForPreview()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Material> rendererMaterials = _rendererMaterials;
			_isCacheOriginalMaterial = false;
			CollectRenderersAndMaterials(rendererMaterials);
			foreach (global::UnityEngine.Material rendererMaterial in _rendererMaterials)
			{
				if (rendererMaterial.shader.name.Equals("Mysekai/Object"))
				{
					bool flag = rendererMaterial.TryGetInt(ShaderPropertyId.ObjectShader.ObjectShaderUsage, out var value);
					if (value == 2)
					{
						rendererMaterial.SetPhenomenaLighting(on: true);
						rendererMaterial.SetInt(ShaderPropertyId.UseObject3DPreviewLight, 1);
						continue;
					}
				}
				rendererMaterial.SetPhenomenaLighting(on: false);
			}
		}

		public void SetupCustomFixture(global::UnityEngine.GameObject attachObject, global::UnityEngine.Transform rotateTransform)
		{
			_customFixtureAttachObject = attachObject;
			_customFixtureRotateTransform = rotateTransform;
			CollectRenderersAndMaterials(_rendererMaterials);
		}

		private void CollectRenderersAndMaterials(global::System.Collections.Generic.List<global::UnityEngine.Material> rendererMaterials, bool destroyMeshRenderer = false)
		{
			_isSetupMaterial = true;
			int count = rendererMaterials.Count;
			rendererMaterials.Clear();
			global::System.Collections.Generic.List<string> mainTexBaseNames = _mainTexBaseNames;
			int count2 = mainTexBaseNames.Count;
			mainTexBaseNames.Clear();
			if (_materialBuilder == null)
			{
				_materialBuilder = new MysekaiMaterialBuilder();
			}
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> renderers = _renderers;
			int count3 = renderers.Count;
			renderers.Clear();
			if (count3 > 0)
			{
				renderers = _renderers;
			}
			renderers.AddRange(GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true));
			if (destroyMeshRenderer)
			{
				foreach (global::UnityEngine.Renderer renderer in _renderers)
				{
					UnityEngine.Object.Destroy(renderer);
				}
				global::System.Collections.Generic.List<global::UnityEngine.Renderer> renderers2 = _renderers;
				int count4 = renderers2.Count;
				renderers2.Clear();
			}
			_renderersDefaultActives.Clear();
			foreach (global::UnityEngine.Renderer renderer2 in _renderers)
			{
				_renderersDefaultActives.Add(renderer2.enabled);
			}
			foreach (global::UnityEngine.Renderer renderer3 in _renderers)
			{
				if (_isWallLayout)
				{
					renderer3.shadowCastingMode = global::UnityEngine.Rendering.ShadowCastingMode.Off;
				}
				global::UnityEngine.Material[] array = ((!_isCacheOriginalMaterial) ? renderer3.materials : renderer3.sharedMaterials);
				if (array.Length < 1)
				{
					continue;
				}
				long num = 0L;
				while (true)
				{
					global::UnityEngine.Material material = array[(nint)num];
					if (!(material == null) && !(material.shader == null))
					{
						_materialBuilder.SetRenderQueue(material);
						material.SetColor(ShaderPropertyId.ObjectShader.AdditiveColor, new global::UnityEngine.Color
						{
							a = 1f
						});
						rendererMaterials.Add(material);
						global::UnityEngine.Texture texture = material.GetTexture(ShaderPropertyId.MainTex);
						_mainTexBaseNames.Add((!(texture != null)) ? null : StripColorIdSuffix(texture.name));
					}
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			SetupTreeFixtureView();
		}

		public void SetupTreeFixtureView()
		{
			_treeFixtureView = GetComponent<TreeFixtureView>();
			if (_treeFixtureView == null && _isTree)
			{
				_treeFixtureView = gameObject.AddComponent<TreeFixtureView>();
			}
			if (_treeFixtureView != null)
			{
				_treeFixtureView.Setup(_rendererMaterials);
			}
		}

		public void SetColor(FixtureColorData colorData)
		{
			if (_isSetupMaterial)
			{
				if (colorData.Texture == null)
				{
					return;
				}
				global::System.Collections.Generic.List<global::UnityEngine.Material> rendererMaterials = _rendererMaterials;
				int num = 0;
				while (true)
				{
					if (num >= rendererMaterials.Count)
					{
						return;
					}
					global::UnityEngine.Material material = rendererMaterials[num];
					if (!(material == null))
					{
						if (material.IsKeywordEnabled("_ENABLE_CRYSTAL_FIXTURE"))
						{
							string text = _mainTexBaseNames[num];
							if (text != null && !string.Equals(text, StripColorIdSuffix(colorData.Texture.name), global::System.StringComparison.Ordinal))
							{
								goto IL_04ec;
							}
						}
						material.SetTexture(ShaderPropertyId.MainTex, colorData.Texture);
						if (!colorData.AdditionalTextures.IsNullOrEmpty())
						{
							bool flag = colorData.AdditionalTextures.TryGetValue(global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType.Emission, out var value);
							if (value != null && flag && value[0] != null)
							{
								material.SetTexture(ShaderPropertyId.ObjectShader.EmissionMaskTex, value[0]);
							}
							bool flag2 = colorData.AdditionalTextures.TryGetValue(global::Sekai.Scripts.Mysekai.Fixture.Constants.AdditionalTextureConstants.AdditionalTextureType.MultiUVScroll, out var value2);
							if (value2 != null && flag2 && value2.Count >= 1)
							{
								int[] array = new int[3];
								int num2 = array.Length;
								array[0] = ShaderPropertyId.ObjectShader.LayerTex1;
								if (num2 == 1)
								{
									break;
								}
								array[1] = ShaderPropertyId.ObjectShader.LayerTex2;
								array[2] = ShaderPropertyId.ObjectShader.LayerTex3;
								int num3 = global::System.Math.Min(value2.Count, array.Length);
								if (num3 >= 1)
								{
									int num4 = 0;
									long num5 = 0L;
									while (true)
									{
										if (value2[num4] != null)
										{
											if ((uint)num5 >= (uint)array.Length)
											{
												throw new global::System.IndexOutOfRangeException();
											}
											material.SetTexture(array[(nint)num5], value2[num4]);
										}
										if ((uint)num3 == num5 + 1L)
										{
											break;
										}
										num4++;
										num5++;
									}
								}
							}
						}
					}
					IL_04ec:
					rendererMaterials = _rendererMaterials;
					num++;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			global::CP.LogUtility.LogError("マテリアルのキャッシュがされる前にSetColorが呼ばれました");
		}

		private string StripColorIdSuffix(string textureName)
		{
			int num = textureName.LastIndexOf('_');
			if (num < 1)
			{
				return textureName;
			}
			if (num >= textureName.Length + -1)
			{
				return textureName;
			}
			if (!int.TryParse(textureName.Substring(num + 1), out var _))
			{
				return textureName;
			}
			return textureName.Substring(0, num);
		}

		public void SetupTouchCollider(global::UnityEngine.Vector3Int gridSize, global::Sekai.MysekaiSettableLayoutType layoutType)
		{
			if (touchCollider == null)
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("TouchCollider");
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				gameObject.transform.localPosition = global::UnityEngine.Vector3.zero;
				touchCollider = gameObject.AddComponent<global::UnityEngine.BoxCollider>();
			}
			float x = MysekaiConstants.TILE_SIZE.x;
			float z = MysekaiConstants.TILE_SIZE.z;
			float num;
			float z2;
			float x2;
			if (layoutType != global::Sekai.MysekaiSettableLayoutType.wall)
			{
				float adjustTouchBoxSize = _adjustTouchBoxSize;
				num = MysekaiConstants.FIXTURE_TOUCH_SIZE_Y;
				if (layoutType != global::Sekai.MysekaiSettableLayoutType.rug)
				{
					float num2 = x * (float)gridSize.x + adjustTouchBoxSize;
					z2 = adjustTouchBoxSize + z * (float)gridSize.z;
					x2 = num2;
				}
				else
				{
					float num3 = x * (float)gridSize.x + adjustTouchBoxSize;
					float num4 = num * 0.5f;
					z2 = adjustTouchBoxSize + z * (float)gridSize.z;
					num = num4;
					x2 = num3;
				}
			}
			else
			{
				float x3 = MysekaiConstants.TILE_SIZE.x;
				z2 = MysekaiConstants.TILE_SIZE.z;
				float y = MysekaiConstants.TILE_SIZE.y;
				float num5 = x3 * (float)gridSize.x;
				num = y * (float)gridSize.y;
				x2 = num5;
			}
			touchCollider.size = new global::UnityEngine.Vector3
			{
				x = x2,
				y = num,
				z = z2
			};
			touchCollider.center = new global::UnityEngine.Vector3
			{
				y = num * 0.5f
			};
		}

		public void SetupCollisionBox2D(global::UnityEngine.Vector3Int gridSize)
		{
			MysekaiCollisionBox2D mysekaiCollisionBox2D;
			if (global::CP.GameObjectUtility.IsNull(_collider))
			{
				mysekaiCollisionBox2D = new MysekaiCollisionBox2D();
			}
			else
			{
				float x = MysekaiConstants.TILE_SIZE.x;
				float z = MysekaiConstants.TILE_SIZE.z;
				mysekaiCollisionBox2D = new MysekaiCollisionBox2D(global::UnityEngine.Vector2.zero, new global::UnityEngine.Vector2
				{
					x = x * (float)gridSize.x * 0.5f,
					y = z * (float)gridSize.z * 0.5f
				}, 0f);
			}
			CollisionBox2D = mysekaiCollisionBox2D;
		}

		public void SetupCollisionBox2D(global::UnityEngine.Vector2 center, global::UnityEngine.Vector2 size)
		{
			CollisionBox2D = ((!global::CP.GameObjectUtility.IsNull(_collider)) ? new MysekaiCollisionBox2D(center, new global::UnityEngine.Vector2
			{
				x = size.x * 0.5f,
				y = size.y * 0.5f
			}, 0f) : new MysekaiCollisionBox2D());
		}

		public void PlayScaleAnimation()
		{
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = sequence.Append(transform.DOScaleY(1.5f, 0.25f)).SetEase(global::DG.Tweening.Ease.InElastic).Append(transform.DOScaleY(1f, 0.25f))
				.SetEase(global::DG.Tweening.Ease.OutElastic)
				.OnUpdate(OnUpdateScaleAnimation);
			sequence.Play();
		}

		public void SetRotation(Direction dir, global::System.Action onComplete)
		{
			global::DG.Tweening.Tweener tweener = transform.DORotate(new global::UnityEngine.Vector3
			{
				y = (int)dir * 90
			}, 0.2f, global::DG.Tweening.RotateMode.FastBeyond360).OnUpdate(OnUpdateRotationAnimation).OnComplete(() =>
			{
				onComplete?.Invoke();
			});
			CollisionBox2D.SetRotation((int)dir * 90);
		}

		public void ForceSetRotation(Direction dir)
		{
			transform.eulerAngles = new global::UnityEngine.Vector3
			{
				y = (int)dir * 90
			};
			CollisionBox2D.SetRotation((int)dir * 90);
		}

		public void RotationToRight(Direction dir, global::System.Action onComplete)
		{
			if (!global::CP.GameObjectUtility.IsNull(_rotateAction))
			{
				_rotateAction.Kill();
			}
			int num = ((dir == Direction.Front) ? global::System.Enum.GetValues(typeof(Direction)).Length : ((int)dir));
			global::UnityEngine.Vector3 eulerAngles = transform.eulerAngles;
			_rotateAction = transform.DORotate(new global::UnityEngine.Vector3
			{
				y = ((!(eulerAngles.y > (float)(num * 90))) ? ((float)(num * 90)) : ((float)(num * 90) + 360f))
			}, 0.3f, global::DG.Tweening.RotateMode.FastBeyond360).OnUpdate(OnUpdateRotationAnimation).OnComplete(() =>
			{
				onComplete?.Invoke();
			});
			CollisionBox2D.SetRotation((!(eulerAngles.y > (float)(num * 90))) ? ((float)(num * 90)) : ((float)(num * 90) + 360f));
		}

		private void OnUpdateRotationAnimation()
		{
			if (_fenceView != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.UpdateFenceMatrix();
			}
		}

		private void OnUpdateScaleAnimation()
		{
			if (_fenceView != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.UpdateFenceMatrix();
			}
		}

		public void SetPosition(global::UnityEngine.Vector3 position)
		{
			transform.localPosition = position;
		}

		public void SwitchGimmickFixtureAnimation(GimmickFixtureStateType nextState)
		{
			if (!global::CP.GameObjectUtility.IsNull(_animator))
			{
				string trigger = nextState.ToString();
				_animator.SetTrigger(trigger);
			}
		}

		public void SetAnimationTrigger(string trigger)
		{
			_animator.SetTrigger(trigger);
		}

		public void OnPlayerCollisionEnter()
		{
		}

		public void OnPlayerCollisionExit()
		{
		}

		public void AttachComponents(global::UnityEngine.Animator animator)
		{
			gameObject.SetLayer(global::UnityEngine.LayerMask.NameToLayer("MysekaiNavMeshBuildTarget"));
			AttachActionPoints();
			_animator = animator;
			if (gameObject.name.Contains("fence"))
			{
				return;
			}
			global::UnityEngine.Renderer renderer = GetComponentsInChildren<global::UnityEngine.Renderer>().FirstOrDefault((global::UnityEngine.Renderer v) => v.gameObject.name == name);
			if (renderer == null || renderer.gameObject.GetComponent<global::UnityEngine.MeshCollider>() != null)
			{
				return;
			}
			_collider = renderer.gameObject.AddComponent<global::UnityEngine.MeshCollider>();
			_collider.convex = true;
			if (renderer is global::UnityEngine.SkinnedMeshRenderer)
			{
				_collider.sharedMesh = (renderer as global::UnityEngine.SkinnedMeshRenderer).sharedMesh;
			}
			else if (renderer is global::UnityEngine.MeshRenderer)
			{
				global::UnityEngine.MeshFilter component = (renderer as global::UnityEngine.MeshRenderer).GetComponent<global::UnityEngine.MeshFilter>();
				if (component == null)
				{
					global::CP.LogUtility.LogError(gameObject.name + "のMeshFilterが取得できなかったため、コライダーの設定に失敗しました。");
				}
				else
				{
					_collider.sharedMesh = component.sharedMesh;
				}
			}
			else
			{
				global::CP.LogUtility.LogError(gameObject.name + "のコライダーの設定に失敗しました。");
			}
			renderer.gameObject.AddComponent<global::UnityEngine.AI.NavMeshModifier>();
		}

		public void AttachActionPoints()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureAttachPoint> attachPoints = _attachPoints;
			int count = attachPoints.Count;
			attachPoints.Clear();
			global::UnityEngine.Transform[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.Transform>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Transform transform = componentsInChildren[(nint)num];
				string text = transform.name.ToLower();
				if (text.Contains("loc_start"))
				{
					string endPointName = text.Replace("loc_start", "loc_end");
					global::UnityEngine.GameObject gameObject = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform v) => v.name == endPointName)?.gameObject;
					if (gameObject == null)
					{
						throw new global::System.Exception("アクションポイントの終了位置が見つかりませんでした。アクションポイント始点名=" + transform.name);
					}
					_attachPoints.Add(new FixtureAttachPoint(transform.gameObject, gameObject));
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private bool IsMatch(string input, string pointName, int i)
		{
			return global::System.Text.RegularExpressions.Regex.IsMatch(input, "^" + global::System.Text.RegularExpressions.Regex.Escape(pointName) + "[0]*" + (int)i + "$", global::System.Text.RegularExpressions.RegexOptions.IgnoreCase);
		}

		public void SetFixtureActivateEffect(global::UnityEngine.ParticleSystem[] effect)
		{
			_fixtureActivateEffect = effect;
		}

		public void SetActionSensorType(MysekaiPlayerActionType type)
		{
			PlayerActionType = type;
		}

		private void OnDestroy()
		{
			DisposeMaterials();
			DestroyIdleAnimation();
			RemoveObjectCollisionTarget();
			UnloadSe();
		}

		private void DisposeMaterials()
		{
			if (_rendererMaterials.IsNullOrEmpty())
			{
				return;
			}
			if (!_isCacheOriginalMaterial)
			{
				foreach (global::UnityEngine.Material rendererMaterial in _rendererMaterials)
				{
					if (!(rendererMaterial == null))
					{
						UnityEngine.Object.DestroyImmediate(rendererMaterial, allowDestroyingAssets: true);
					}
				}
			}
			global::System.Collections.Generic.List<global::UnityEngine.Material> rendererMaterials = _rendererMaterials;
			int count = rendererMaterials.Count;
			rendererMaterials.Clear();
		}

		private void DestroyIdleAnimation()
		{
			if (!global::CP.GameObjectUtility.IsNull(_fixtureIdleAnimation))
			{
				_fixtureIdleAnimation.Destroy();
			}
		}

		public void AddObjectCollisionTarget()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.RegisterTarget(this);
		}

		public void RemoveObjectCollisionTarget()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.AddRemoveTarget(this);
		}

		public void SetDither(float alpha)
		{
			if (_treeFixtureView != null)
			{
				_treeFixtureView.SetDitherAlpha(alpha);
			}
			foreach (global::UnityEngine.Material rendererMaterial in _rendererMaterials)
			{
				if (!(rendererMaterial == null))
				{
					if (rendererMaterial.shader.name.Contains("Mysekai/"))
					{
						rendererMaterial.SetDitherAlpha(alpha);
					}
					else
					{
						rendererMaterial.SetFloat("_Alpha", alpha);
					}
				}
			}
		}

		public void SetCullMode(global::UnityEngine.Rendering.CullMode cullMode)
		{
			foreach (global::UnityEngine.Material rendererMaterial in _rendererMaterials)
			{
				if (!(rendererMaterial == null))
				{
					rendererMaterial.TrySetInt(ShaderPropertyId.Cull, (int)cullMode);
				}
			}
		}

		public void SetAdditiveColor(global::UnityEngine.Color color)
		{
			foreach (global::UnityEngine.Material rendererMaterial in _rendererMaterials)
			{
				if (!(rendererMaterial == null))
				{
					rendererMaterial.SetColor(ShaderPropertyId.ObjectShader.AdditiveColor, color);
				}
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> FadeInByDither(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			return await FadeByDither(0f, 1f, ct);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> FadeOutByDither(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			return await FadeByDither(1f, 0f, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> FadeByDither(float from, float to, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			return await global::Sekai.TweenAwaiterExtention.ToUniTask(global::DG.Tweening.DOVirtual.Float(from, to, 0.5f, SetDither).ToAwaiter(), global::System.Threading.CancellationTokenSource.CreateLinkedTokenSource(new global::System.Threading.CancellationToken[2]
			{
				ct,
				this.GetCancellationTokenOnDestroy()
			}).Token).SuppressCancellationThrow();
		}

		public void SetCustomFixtureRotation(global::UnityEngine.Quaternion rotation)
		{
			_customFixtureRotateTransform.localRotation = rotation;
		}

		public global::UnityEngine.Vector2 GetAttachedObjLocalPos()
		{
			float x;
			float y;
			if (_customFixtureAttachObject == null)
			{
				global::CP.LogUtility.LogError("CustomFixtureRotateTransform is null.");
				x = global::UnityEngine.Vector2.zero.x;
				y = global::UnityEngine.Vector2.zero.y;
			}
			else
			{
				global::UnityEngine.Vector3 localPosition = _customFixtureAttachObject.transform.localPosition;
				float x2 = localPosition.x;
				y = localPosition.y;
				x = x2;
			}
			return new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}

		public void StopFixtureActivateEffect(global::UnityEngine.ParticleSystemStopBehavior particleSystemStopBehavior = global::UnityEngine.ParticleSystemStopBehavior.StopEmitting, bool isForceStop = false)
		{
			if (_fixtureActivateEffect.IsNullOrEmpty() || (!_isActivateEffectPlaying && !isForceStop))
			{
				return;
			}
			global::UnityEngine.ParticleSystem[] fixtureActivateEffect = _fixtureActivateEffect;
			_isActivateEffectPlaying = false;
			if (fixtureActivateEffect.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.ParticleSystem particleSystem = fixtureActivateEffect[(nint)num];
				if (particleSystem.gameObject.activeSelf)
				{
					particleSystem.Stop(withChildren: true, particleSystemStopBehavior);
				}
				if (num2 + 1 >= fixtureActivateEffect.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void PlayFixtureActivateEffect()
		{
			if (_fixtureActivateEffect.IsNullOrEmpty() || _isActivateEffectPlaying)
			{
				return;
			}
			global::UnityEngine.ParticleSystem[] fixtureActivateEffect = _fixtureActivateEffect;
			_isActivateEffectPlaying = true;
			int num = 0;
			long num2 = 0L;
			while (num < fixtureActivateEffect.Length)
			{
				global::UnityEngine.ParticleSystem particleSystem = fixtureActivateEffect[(nint)num2];
				if (!particleSystem.gameObject.activeSelf)
				{
					particleSystem.gameObject.SetActive(value: true);
				}
				particleSystem.Play();
				fixtureActivateEffect = _fixtureActivateEffect;
				num++;
				num2++;
			}
		}

		private void Update()
		{
			UpdateEffectAction();
		}

		private void UpdateEffectAction()
		{
			if (_effectAction != null && !(global::UnityEngine.Time.time - _lastEffectActionTime < 3f))
			{
				_effectAction();
				_lastEffectActionTime = global::UnityEngine.Time.time;
			}
		}

		public void SetEffectAction(global::System.Action effectAction)
		{
			_effectAction = effectAction;
		}

		private bool FindOrCacheEffect(string effectName, out (global::UnityEngine.GameObject, global::UnityEngine.ParticleSystem) effectTuple)
		{
			if (!_effectCacheList.TryGetValue(effectName, out effectTuple))
			{
				global::UnityEngine.Transform transform = base.transform.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true).FirstOrDefault((global::UnityEngine.Transform trans) => trans.name == effectName);
				if (transform == null)
				{
					global::CP.LogUtility.LogError("エフェクトが見つかりませんでした. effectName:" + effectName);
					return false;
				}
				global::UnityEngine.ParticleSystem component = transform.GetComponent<global::UnityEngine.ParticleSystem>();
				global::UnityEngine.GameObject item = transform.gameObject;
				(global::UnityEngine.GameObject, global::UnityEngine.ParticleSystem) tuple = default;
				effectTuple = (item, component);
				global::System.Collections.Generic.Dictionary<string, (global::UnityEngine.GameObject, global::UnityEngine.ParticleSystem)> effectCacheList = _effectCacheList;
				(global::UnityEngine.GameObject, global::UnityEngine.ParticleSystem) value = effectTuple;
				effectCacheList[effectName] = value;
				return true;
			}
			return true;
		}

		private bool FindOrCacheGimmickMesh(string objectName, out global::UnityEngine.GameObject mesh)
		{
			if (!_gimmickMeshCacheList.TryGetValue(objectName, out mesh))
			{
				global::UnityEngine.Transform[] componentsInChildren = base.transform.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true);
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					global::UnityEngine.Transform transform;
					while (true)
					{
						transform = componentsInChildren[(nint)num];
						if (!(transform.name != objectName))
						{
							break;
						}
						if (num2 + 1 < componentsInChildren.Length)
						{
							num = (uint)(num2 + 1);
							num2++;
							continue;
						}
						global::CP.LogUtility.LogError("メッシュが見つかりませんでした. objectName:" + objectName);
						return false;
					}
					mesh = transform.gameObject;
					_gimmickMeshCacheList[objectName] = mesh;
					return true;
				}
				global::CP.LogUtility.LogError("メッシュが見つかりませんでした. objectName:" + objectName);
				return false;
			}
			return true;
		}

		public void ShowFixtureEffect(string effectName)
		{
			if (FindOrCacheEffect(effectName, out var effectTuple))
			{
				if (effectTuple.Item2 != null && effectTuple.Item2.isStopped)
				{
					effectTuple.Item1.SetActive(value: true);
					effectTuple.Item2.Play();
				}
				else if (!effectTuple.Item1.activeSelf)
				{
					effectTuple.Item1.SetActive(value: true);
				}
			}
		}

		public void HideFixtureEffect(string effectName)
		{
			if (!FindOrCacheEffect(effectName, out var effectTuple))
			{
				return;
			}
			if (effectTuple.Item2 != null)
			{
				if (effectTuple.Item2.isStopped)
				{
					effectTuple.Item1.SetActive(value: false);
				}
				else
				{
					effectTuple.Item2.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
				}
			}
			else
			{
				effectTuple.Item1.SetActive(value: false);
			}
		}

		public void PlaySe(string assetBundleName)
		{
			if (assetBundleName.IsNullOrEmpty() || !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.ExistsInstance)
			{
				return;
			}
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			if (!(fieldCamera == null))
			{
				string fileName = global::System.IO.Path.GetFileName(assetBundleName);
				if (assetBundleName.Contains("/") && !_soundBundles.Contains(assetBundleName))
				{
					bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundleRefCount(assetBundleName);
					bool flag2 = _soundBundles.Add(assetBundleName);
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Play3DSE(fileName, fieldCamera.Model.Listener, transform.position);
			}
		}

		private void UnloadSe()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.ExistsInstance)
			{
				foreach (string soundBundle in _soundBundles)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundleRefCount(soundBundle);
				}
			}
			_soundBundles.Clear();
		}

		public void ShowFixtureMesh(string objectName)
		{
			if (FindOrCacheGimmickMesh(objectName, out var mesh) && !mesh.activeSelf)
			{
				mesh.SetActive(value: true);
			}
		}

		public void HideFixtureMesh(string objectName)
		{
			if (FindOrCacheGimmickMesh(objectName, out var mesh) && mesh.activeSelf)
			{
				mesh.SetActive(value: false);
			}
		}

		public void SetNoOverrideMysekaiEmission()
		{
			SetMysekaiEmissionOverride(MysekaiPhenomenaEmissionOverrideMode.NoOverride);
		}

		public void SetEnableMysekaiEmission()
		{
			SetMysekaiEmissionOverride(MysekaiPhenomenaEmissionOverrideMode.ForceEnable);
		}

		public void SetDisableMysekaiEmission()
		{
			SetMysekaiEmissionOverride(MysekaiPhenomenaEmissionOverrideMode.ForceDisable);
		}

		public void SetMysekaiEmissionOverride(string mode)
		{
			if (global::System.Enum.TryParse<MysekaiPhenomenaEmissionOverrideMode>(mode, out var result))
			{
				SetMysekaiEmissionOverride(result);
			}
			else
			{
				global::CP.LogUtility.LogError("MysekaiPhenomenaEmissionOverrideModeのパースに失敗しました. mode:" + mode);
			}
		}

		private void SetMysekaiEmissionOverride(MysekaiPhenomenaEmissionOverrideMode mode)
		{
			if (_renderers.IsNullOrEmpty())
			{
				return;
			}
			foreach (global::UnityEngine.Material rendererMaterial in _rendererMaterials)
			{
				if (!(rendererMaterial == null) && !(rendererMaterial.shader == null))
				{
					rendererMaterial.SetMysekaiEmissionOverride(mode);
				}
			}
		}

		public void ChangeAdjustTouchBoxSize(float adjustTouchBoxSize)
		{
			_adjustTouchBoxSize = adjustTouchBoxSize;
		}

		public void VisiblePreviewObject(bool visible)
		{
			global::UnityEngine.Transform transform = base.transform.Find(PreviewObjectName);
			if (!(transform == null))
			{
				transform.gameObject.SetActive(visible);
			}
		}

		public void OnFinishOneShotGimmick()
		{
			_onFinishOneShotGimmick?.Invoke();
		}

		private void OnEnable()
		{
			SetupParticleEffect();
		}

		public void SetIsUsingNPC(bool isUsing, int talkCharacterCharacterUnitId, NPCAvatarAITalkType type)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureUsingCharacterData> fixtureUsingCharacterDataList = _fixtureUsingCharacterDataList;
			if (isUsing)
			{
				FixtureUsingCharacterData fixtureUsingCharacterData = new FixtureUsingCharacterData();
				fixtureUsingCharacterData.IsUsing = true;
				fixtureUsingCharacterData.TalkDataType = type.ToString();
				fixtureUsingCharacterData.UsingCharacterID = talkCharacterCharacterUnitId;
				fixtureUsingCharacterDataList.Add(fixtureUsingCharacterData);
			}
			else
			{
				FixtureUsingCharacterData fixtureUsingCharacterData2 = fixtureUsingCharacterDataList.FirstOrDefault((FixtureUsingCharacterData data) => data.UsingCharacterID == talkCharacterCharacterUnitId);
				if (fixtureUsingCharacterData2 != null)
				{
					_fixtureUsingCharacterDataList.Remove(fixtureUsingCharacterData2);
				}
			}
		}

		public void SetRendererActive(bool visible)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> renderers = _renderers;
			for (int num = 0; num < renderers.Count; num++)
			{
				global::UnityEngine.Renderer renderer = renderers[num];
				if (!(renderer == null) && _renderersDefaultActives[num])
				{
					renderer.enabled = visible;
				}
				renderers = _renderers;
			}
		}

		public void DisableGuideCollider()
		{
			global::UnityEngine.Collider[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.Collider>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				componentsInChildren[(nint)num].enabled = false;
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public FixtureIdleAnimationState GetFixtureIdleAnimationState()
		{
			if (_fixtureIdleAnimation == null)
			{
				global::CP.LogUtility.LogError("FixtureIdleAnimation is null. GetFixtureIdleAnimationStateを取得できません。");
				return FixtureIdleAnimationState.NONE;
			}
			return _fixtureIdleAnimation.CurrentState;
		}

		public global::Sekai.Scripts.FixtureIdleAnimationController GetFixtureIdleAnimationController()
		{
			if (_fixtureIdleAnimation == null)
			{
				global::CP.LogUtility.LogError("FixtureIdleAnimation is null. GetFixtureIdleAnimationControllerを取得できません。");
				return null;
			}
			return _fixtureIdleAnimation.CurrentAction;
		}

		public void ChangeInitializeFixtureIdleAnimation()
		{
			if (!global::CP.GameObjectUtility.IsNull(_fixtureIdleAnimation))
			{
				_fixtureIdleAnimation.ChangeInitializeAnimation();
			}
		}

		public void ChangeIdleIfNeeded()
		{
			if (!global::CP.GameObjectUtility.IsNull(_fixtureIdleAnimation))
			{
				_fixtureIdleAnimation.ChangeIdleIfNeeded();
			}
		}

		public void ChangeNotTalkAnimation()
		{
			if (!global::CP.GameObjectUtility.IsNull(_fixtureIdleAnimation))
			{
				_fixtureIdleAnimation.ChangeNotTalkAnimation();
			}
		}

		public void ChangeTalkWaitAnimation()
		{
			if (!global::CP.GameObjectUtility.IsNull(_fixtureIdleAnimation))
			{
				_fixtureIdleAnimation.ChangeTalkWaitAnimation();
			}
		}

		public void ChangeFixtureCharacterEyePattern(string pattern)
		{
			if (!global::CP.GameObjectUtility.IsNull(_fixtureIdleAnimation))
			{
				_fixtureIdleAnimation.ChangeEyeBlinkPattern(pattern);
			}
		}

		public void ChangeFixtureCharacterMouthPattern(string pattern)
		{
			if (!global::CP.GameObjectUtility.IsNull(_fixtureIdleAnimation))
			{
				_fixtureIdleAnimation.ChangeMouthPattern(pattern);
			}
		}

		public void StartLipSync(global::CriWare.CriAtomExOutputAnalyzer analyzer)
		{
			if (_fixtureIdleAnimation == null)
			{
				global::CP.LogUtility.LogError("FixtureIdleAnimation is null. リップシンクを開始できません。");
			}
			else
			{
				_fixtureIdleAnimation.StartLipSync(analyzer);
			}
		}

		public void StopLipSync()
		{
			if (!(_fixtureIdleAnimation == null))
			{
				_fixtureIdleAnimation.StopLipSync();
			}
		}

		public void UpdateMouth()
		{
			if (!(_fixtureIdleAnimation == null))
			{
				_fixtureIdleAnimation.UpdateMouth();
			}
		}

		public void ChangeFixtureCharacterTalkTimeline(string actionName)
		{
			if (!global::CP.GameObjectUtility.IsNull(_fixtureIdleAnimation))
			{
				_fixtureIdleAnimation.ChangeTalkTimeline(actionName);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowEmoticonAsync(string emoticonName, bool isPlaySe, global::UnityEngine.Camera camera = null)
		{
			if (!global::CP.GameObjectUtility.IsNull(_fixtureIdleAnimation))
			{
				await _fixtureIdleAnimation.ShowEmoticonAsync(emoticonName, isPlaySe, camera);
			}
		}

		public void DeleteEmoticon()
		{
			_fixtureIdleAnimation?.DeleteEmoticon();
		}

		public void LookAtToPlayer(float deltaTime)
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player != null)
			{
				global::UnityEngine.Vector3 position = player.Position;
				global::UnityEngine.Vector3 position2 = transform.position;
				global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = position2.x - position.x,
					z = position2.z - position.z
				});
				global::UnityEngine.Transform target = transform;
				global::UnityEngine.Vector3 vector = rotation.eulerAngles;
				target.DORotate(vector, deltaTime);
			}
		}

		public void LookAtToNpc(int npcCharacterUnitId, float deltaTime)
		{
			NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.FirstOrDefault((NPCAvatarPresenter npc) => npc.CharacterUnitId == npcCharacterUnitId);
			if (nPCAvatarPresenter != null)
			{
				global::UnityEngine.Vector3 position = nPCAvatarPresenter.Position;
				global::UnityEngine.Vector3 position2 = transform.position;
				global::UnityEngine.Quaternion rotation = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = position2.x - position.x,
					z = position2.z - position.z
				});
				global::UnityEngine.Transform target = transform;
				global::UnityEngine.Vector3 vector = rotation.eulerAngles;
				target.DORotate(vector, deltaTime);
			}
		}

		public void LookAtToDirection(Direction dir, float deltaTime)
		{
			global::DG.Tweening.Tweener tweener = transform.DORotate(new global::UnityEngine.Vector3
			{
				y = (int)dir * 90
			}, deltaTime).OnUpdate(OnUpdateRotationAnimation);
			CollisionBox2D.SetRotation((int)dir * 90);
		}
	}
}
