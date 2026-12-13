using System;
using CP;
using Coffee.UIExtensions;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateInvitationPostView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::System.SerializableAttribute]
		internal class IdleParticleColorInfo
		{
			[global::UnityEngine.SerializeField]
			private global::Sekai.UnitType _unitType;

			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Color _color;

			public global::Sekai.UnitType UnitType => _unitType;

			public global::UnityEngine.Color Color => _color;
		}

		private const string FX_MYSEKAI_POST_NAME = "fx_mysekai_post";

		private const string POST_OBJ_NAME = "Post";

		private const string POST_BASE_OBJ_NAME = "PostBase";

		private const string IDLE_PT_OBJ_NAME = "IdlePt";

		private const string SEKAI_PT_OBJ_NAME = "SekaiPt";

		private const string IDLE_ANIMATION_STATE_NAME = "idle";

		private const string POST_ANIMATION_STATE_NAME = "clip_mysekai_post";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _fxRoot;

		[global::UnityEngine.SerializeField]
		private IdleParticleColorInfo[] _idleParticleColorArray;

		private global::UnityEngine.Gradient _shuffleIdleParticleGradient;

		private global::UnityEngine.Animator _animator;

		private global::Sekai.UI.CustomImage _postImage;

		private global::Coffee.UIExtensions.UIParticle _idleParticle;

		private global::Coffee.UIExtensions.UIParticle _sekaiParticle;

		private bool _inInvitation;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		public void Setup(global::Sekai.UnitType unitType, MysekaiGateViewType viewType, bool inInvitation)
		{
			_inInvitation = inInvitation;
			Setup();
			SetupPostImage(unitType, viewType);
			SetupIdleParticleColor(unitType, viewType);
		}

		public void SetupAnimation()
		{
			RefreshAnimation();
		}

		private void Setup()
		{
			_assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui/mysekai_gate");
			global::UnityEngine.GameObject gameObject = _assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("fx_mysekai_post");
			if (global::CP.GameObjectUtility.IsNull(gameObject))
			{
				global::CP.LogUtility.LogError("fxPrefab is null. name: fx_mysekai_post");
				Hide();
				return;
			}
			global::UnityEngine.Transform[] componentsInChildren = UnityEngine.Object.Instantiate(gameObject, _fxRoot).GetComponentsInChildren<global::UnityEngine.Transform>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Transform transform = componentsInChildren[(nint)num];
				switch (transform.name)
				{
				case "Post":
					_animator = transform.GetComponent<global::UnityEngine.Animator>();
					break;
				case "PostBase":
					_postImage = transform.GetComponent<global::Sekai.UI.CustomImage>();
					break;
				case "IdlePt":
					_idleParticle = transform.GetComponent<global::Coffee.UIExtensions.UIParticle>();
					break;
				case "SekaiPt":
					_sekaiParticle = transform.GetComponent<global::Coffee.UIExtensions.UIParticle>();
					break;
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetupIdleParticleColor(global::Sekai.UnitType unitType, MysekaiGateViewType viewType)
		{
			global::UnityEngine.ParticleSystem.MinMaxGradient idleParticleStartColor = GetIdleParticleStartColor(unitType, viewType);
			foreach (global::UnityEngine.ParticleSystem particle in _idleParticle.particles)
			{
				global::UnityEngine.ParticleSystem.MainModule main = particle.main;
				main.startColor = idleParticleStartColor;
			}
		}

		private global::UnityEngine.ParticleSystem.MinMaxGradient GetIdleParticleStartColor(global::Sekai.UnitType unitType, MysekaiGateViewType viewType)
		{
			global::UnityEngine.ParticleSystem.MinMaxGradient minMaxGradient;
			if (viewType == MysekaiGateViewType.Shuffle)
			{
				global::UnityEngine.Gradient shuffleIdleParticleGradient = GetShuffleIdleParticleGradient();
				minMaxGradient = default;
				minMaxGradient = new global::UnityEngine.ParticleSystem.MinMaxGradient(shuffleIdleParticleGradient);
				minMaxGradient.mode = global::UnityEngine.ParticleSystemGradientMode.RandomColor;
			}
			else
			{
				global::UnityEngine.Color unitIdleParticleColor = GetUnitIdleParticleColor(unitType);
				minMaxGradient = default;
				minMaxGradient = new global::UnityEngine.ParticleSystem.MinMaxGradient(unitIdleParticleColor);
			}
			return minMaxGradient;
		}

		private global::UnityEngine.Gradient GetShuffleIdleParticleGradient()
		{
			global::UnityEngine.Gradient shuffleIdleParticleGradient = _shuffleIdleParticleGradient;
			if (shuffleIdleParticleGradient == null)
			{
				_shuffleIdleParticleGradient = new global::UnityEngine.Gradient();
				if (_idleParticleColorArray.IsNullOrEmpty())
				{
					global::CP.LogUtility.LogError("MysekaiGateInvitationPostView._idleParticleColorArray is empty. Check the prefab setting. gameObject: " + gameObject.name);
					global::UnityEngine.Gradient shuffleIdleParticleGradient2 = _shuffleIdleParticleGradient;
					global::UnityEngine.GradientColorKey[] array = new global::UnityEngine.GradientColorKey[1];
					global::UnityEngine.Color wHITE_ALPHA_ = global::Sekai.ColorUtility.WHITE_ALPHA_1;
					global::UnityEngine.GradientColorKey gradientColorKey = default;
					array[0] = new global::UnityEngine.GradientColorKey(wHITE_ALPHA_, 0f);
					global::UnityEngine.GradientAlphaKey[] array2 = new global::UnityEngine.GradientAlphaKey[1];
					float a = global::Sekai.ColorUtility.WHITE_ALPHA_1.a;
					global::UnityEngine.GradientAlphaKey gradientAlphaKey = default;
					array2[0] = new global::UnityEngine.GradientAlphaKey(a, 0f);
					shuffleIdleParticleGradient2.SetKeys(array, array2);
				}
				else
				{
					global::UnityEngine.GradientColorKey[] array3 = new global::UnityEngine.GradientColorKey[_idleParticleColorArray.Length];
					global::UnityEngine.GradientAlphaKey[] array4 = new global::UnityEngine.GradientAlphaKey[_idleParticleColorArray.Length];
					IdleParticleColorInfo[] idleParticleColorArray = _idleParticleColorArray;
					long num = 4L;
					int num2 = 4;
					long num3 = 0L;
					while (true)
					{
						int num4 = idleParticleColorArray.Length;
						if (num + -4L >= num4)
						{
							break;
						}
						IdleParticleColorInfo idleParticleColorInfo = idleParticleColorArray[(nint)(num + -4L)];
						global::UnityEngine.Color color = idleParticleColorInfo.Color;
						float a2 = idleParticleColorInfo.Color.a;
						global::UnityEngine.GradientColorKey gradientColorKey2 = default;
						gradientColorKey2 = new global::UnityEngine.GradientColorKey(color, (float)(num2 + -3) / (float)num4);
						if ((uint)(num + -4L) >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array3[(nint)num3] = gradientColorKey2;
						global::UnityEngine.GradientAlphaKey gradientAlphaKey2 = default;
						array4[(nint)(num + -4L)] = new global::UnityEngine.GradientAlphaKey(a2, (float)(num2 + -3) / (float)num4);
						idleParticleColorArray = _idleParticleColorArray;
						num++;
						num2++;
						num3++;
					}
					_shuffleIdleParticleGradient.SetKeys(array3, array4);
					_shuffleIdleParticleGradient.mode = global::UnityEngine.GradientMode.Fixed;
				}
				shuffleIdleParticleGradient = _shuffleIdleParticleGradient;
			}
			return shuffleIdleParticleGradient;
		}

		private global::UnityEngine.Color GetUnitIdleParticleColor(global::Sekai.UnitType unitType)
		{
			IdleParticleColorInfo idleParticleColorInfo = _idleParticleColorArray.FirstOrDefault((IdleParticleColorInfo x) => x.UnitType == unitType);
			float r;
			float g;
			float b;
			float a;
			if (idleParticleColorInfo != null)
			{
				r = idleParticleColorInfo.Color.r;
				g = idleParticleColorInfo.Color.g;
				b = idleParticleColorInfo.Color.b;
				a = idleParticleColorInfo.Color.a;
			}
			else
			{
				object[] array = new object[4];
				string text;
				if ("MysekaiGateInvitationPostView" != null)
				{
					if (!("MysekaiGateInvitationPostView" is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text = "MysekaiGateInvitationPostView";
				}
				else
				{
					text = null;
				}
				array[0] = text;
				string text2;
				if ("_idleParticleColorArray" != null)
				{
					if (!("_idleParticleColorArray" is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text2 = "_idleParticleColorArray";
				}
				else
				{
					text2 = null;
				}
				array[1] = text2;
				array[2] = unitType;
				array[3] = gameObject.name;
				global::CP.LogUtility.LogError(string.Format("{0}.{1} has no entry for unitType: {2}. Check the prefab setting. gameObject: {3}", array));
				r = global::Sekai.ColorUtility.WHITE_ALPHA_1.r;
				g = global::Sekai.ColorUtility.WHITE_ALPHA_1.g;
				b = global::Sekai.ColorUtility.WHITE_ALPHA_1.b;
				a = global::Sekai.ColorUtility.WHITE_ALPHA_1.a;
			}
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}

		public void RefreshAppearance(global::Sekai.UnitType unitType, MysekaiGateViewType viewType)
		{
			if (!(_postImage == null) && !(_idleParticle == null))
			{
				SetupPostImage(unitType, viewType);
				SetupIdleParticleColor(unitType, viewType);
			}
		}

		public void Refresh(bool inInvitation)
		{
			if (_inInvitation != inInvitation)
			{
				_inInvitation = inInvitation;
				RefreshAnimation();
			}
		}

		public void RefreshAnimation()
		{
			if (_inInvitation)
			{
				PlayPostAnimation();
				PlaySekaiParticle();
			}
			else
			{
				PlayIdleAnimation();
				StopSekaiParticle();
			}
		}

		private void SetupPostImage(global::Sekai.UnitType unitType, MysekaiGateViewType viewType)
		{
			_postImage.sprite = _assetBundleLoader.LoadResource<global::UnityEngine.Sprite>(MysekaiGateUtility.GetPostImageName(unitType, viewType));
		}

		private void PlayIdleAnimation()
		{
			_animator.CrossFade("idle", 0.2f);
		}

		private void PlayPostAnimation()
		{
			_animator.CrossFade("clip_mysekai_post", 0.2f);
		}

		private void PlaySekaiParticle()
		{
			_sekaiParticle.gameObject.SetActive(value: true);
			_sekaiParticle.Play();
		}

		private void StopSekaiParticle()
		{
			_sekaiParticle.Stop();
			_sekaiParticle.gameObject.SetActive(value: false);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public void Dispose()
		{
			_animator = null;
			_postImage = null;
			_idleParticle = null;
			_sekaiParticle = null;
			_shuffleIdleParticleGradient = null;
			_fxRoot.DestroyAllChildren();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(_assetBundleLoader.BundleName, unloadLoadedAssets: true);
		}
	}
}
