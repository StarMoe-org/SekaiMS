using System;
using System.Collections.Generic;
using FUnit.Legacy;
using UnityEngine;

namespace FUnit
{
	public class CharaAnimationPlayer : global::UnityEngine.MonoBehaviour
	{
		public interface IEventListener
		{
			void OnPlayAnimation(CharaAnimationPlayer animator, int layer, string animationName);

			void OnStopAnimation(CharaAnimationPlayer animator, int layer);
		}

		public string initialAnimationName;

		public global::UnityEngine.WrapMode initialAnimationWrapMode;

		public float crossFadeTime = 0.3f;

		public float animationSpeed = 1f;

		public global::FUnit.Legacy.CharaAnimationSet[] initialAnimationSets;

		private AssetSetDatabase<global::FUnit.Legacy.CharaAnimationAsset> animationDatabase;

		private global::FUnit.Legacy.ISkinAnimator skinAnimator = new global::FUnit.Legacy.NullSkinAnimator();

		private global::FUnit.Legacy.MultiBlendShapeAnimator multiBlendShapeAnimator;

		private global::FUnit.Legacy.OnOffPartsController onOffController;

		private global::FUnit.Legacy.CharaCameraAnimator cameraAnimator;

		private ActionQueue animationQueue;

		private global::System.Collections.Generic.List<global::FUnit.CharaAnimationPlayer.IEventListener> eventListeners;

		public AssetSetDatabase<global::FUnit.Legacy.CharaAnimationAsset> AnimationDatabase => animationDatabase;

		public IAnimationSyncSource ActiveAnimationSource => skinAnimator.GetSyncSource(0);

		public bool EnableCameraAnimation
		{
			get
			{
				if (null != cameraAnimator)
				{
					return cameraAnimator.enableAnimation;
				}
				return false;
			}
			set
			{
				if (null != cameraAnimator)
				{
					cameraAnimator.enableAnimation = value;
				}
			}
		}

		public bool EnableMorphAnimation
		{
			get
			{
				if (null != multiBlendShapeAnimator)
				{
					return multiBlendShapeAnimator.enableAnimation;
				}
				return false;
			}
			set
			{
				if (null != multiBlendShapeAnimator)
				{
					multiBlendShapeAnimator.enableAnimation = value;
				}
			}
		}

		public bool EnableOnOffAnimation
		{
			get
			{
				if (null != onOffController)
				{
					return onOffController.enableAnimation;
				}
				return false;
			}
			set
			{
				if (null != onOffController)
				{
					onOffController.enableAnimation = value;
				}
			}
		}

		public float AnimationFrameRate
		{
			get
			{
				if (onOffController != null)
				{
					return onOffController.GetCurrentAnimationFrameRate(0);
				}
				if (null != cameraAnimator)
				{
					return cameraAnimator.GetCurrentAnimationFrameRate();
				}
				return 60f;
			}
		}

		public void AddListener(IEventListener newListener)
		{
			global::System.Collections.Generic.List<global::FUnit.CharaAnimationPlayer.IEventListener> list = eventListeners;
			if (list == null)
			{
				eventListeners = new global::System.Collections.Generic.List<global::FUnit.CharaAnimationPlayer.IEventListener>();
				list = eventListeners;
			}
			if (!list.Contains(newListener))
			{
				eventListeners.Add(newListener);
			}
		}

		public void RemoveListener(IEventListener listenerToRemove)
		{
			global::System.Collections.Generic.List<global::FUnit.CharaAnimationPlayer.IEventListener> list = eventListeners;
			if (list != null && list.Contains(listenerToRemove))
			{
				eventListeners.Remove(listenerToRemove);
			}
		}

		public global::System.Collections.Generic.IList<string> GetAnimationNames()
		{
			return skinAnimator.GetAnimationNames();
		}

		public global::FUnit.Legacy.BlendShapeSet GetBlendShapeSet()
		{
			if (!(multiBlendShapeAnimator != null))
			{
				return null;
			}
			return multiBlendShapeAnimator.BlendShapes;
		}

		public bool IsAnimationPlaying(string animationName)
		{
			IAnimationSyncSource activeAnimationSource = ActiveAnimationSource;
			if (activeAnimationSource.Name == animationName)
			{
				if (!activeAnimationSource.Enabled)
				{
					return false;
				}
				if (!(activeAnimationSource.Time < activeAnimationSource.Length - crossFadeTime))
				{
					return activeAnimationSource.WrapMode == global::UnityEngine.WrapMode.Loop;
				}
				return true;
			}
			return false;
		}

		public void PlayAnimation(int layer, string animationName, bool crossFade = true)
		{
			PlayAnimation(layer, animationName, global::UnityEngine.WrapMode.Default, crossFade);
		}

		public void PlayAnimation(int layer, string animName, global::UnityEngine.WrapMode wrapMode, bool crossFade, int syncToLayer = -1, bool restartIfPlaying = false)
		{
			animationQueue.Clear();
			animationQueue.AddAction(new global::FUnit.Legacy.CharaAnimationAction(this, InternalPlayAnimation, layer, animName, wrapMode, crossFade, syncToLayer, restartIfPlaying));
		}

		public void PlayAnimationAndReturnToPrevious(int layer, string animName, global::UnityEngine.WrapMode previousWrapMode, bool crossFade)
		{
			animationQueue.Clear();
			string text = ActiveAnimationSource.Name;
			PlayAnimation(layer, animName, global::UnityEngine.WrapMode.Once, crossFade);
			if (text.Length >= 1)
			{
				QueueAnimation(layer, text, previousWrapMode, crossFade);
			}
		}

		public void StopAnimation(int layer)
		{
			skinAnimator.Stop(layer);
			if (multiBlendShapeAnimator != null)
			{
				multiBlendShapeAnimator.StopAnimation(layer);
			}
			if (onOffController != null)
			{
				onOffController.StopAnimation(layer);
			}
			bool flag = cameraAnimator != null;
			if (layer == 0 && flag)
			{
				cameraAnimator.StopAnimation();
			}
			global::System.Collections.Generic.List<global::FUnit.CharaAnimationPlayer.IEventListener> list = eventListeners;
			if (list == null)
			{
				return;
			}
			foreach (IEventListener item in list)
			{
				item.OnStopAnimation(this, layer);
			}
		}

		public void QueueAnimation(int inLayer, string inAnimName, global::UnityEngine.WrapMode inWrapMode, bool inCrossFade, int inSyncToLayer = -1)
		{
			animationQueue.AddAction(new global::FUnit.Legacy.CharaAnimationAction(this, InternalPlayAnimation, inLayer, inAnimName, inWrapMode, inCrossFade, inSyncToLayer));
		}

		public void PauseAnimation()
		{
			ActiveAnimationSource.Speed = 0f;
		}

		public void SetNormalizedAnimationTime(float inNormalizedTime)
		{
			ActiveAnimationSource.NormalizedTime = inNormalizedTime;
			if (!ActiveAnimationSource.Enabled)
			{
				IAnimationSyncSource animationSyncSource = InternalPlayAnimation(0, ActiveAnimationSource.Name, ActiveAnimationSource.WrapMode, inCrossFade: false);
				ActiveAnimationSource.Speed = 0f;
			}
		}

		public void SetAnimationTime(float inTime)
		{
			ActiveAnimationSource.Time = inTime;
			if (!ActiveAnimationSource.Enabled)
			{
				IAnimationSyncSource animationSyncSource = InternalPlayAnimation(0, ActiveAnimationSource.Name, ActiveAnimationSource.WrapMode, inCrossFade: false);
				ActiveAnimationSource.Speed = 0f;
			}
		}

		public bool HasAnimationSet(string setName)
		{
			return animationDatabase.FindSet(setName) != null;
		}

		public bool HasAnimationSet(global::FUnit.Legacy.CharaAnimationSet set)
		{
			return animationDatabase.HasSet(set);
		}

		public bool AddAnimationSet(global::FUnit.Legacy.CharaAnimationSet newSet)
		{
			if (!(newSet == null))
			{
				if (!animationDatabase.AddSet(newSet))
				{
					return false;
				}
				skinAnimator.AddAnimationSet(newSet);
				int assetCount = newSet.GetAssetCount();
				if (assetCount >= 1)
				{
					int num = 0;
					while (true)
					{
						global::FUnit.Legacy.CharaAnimationAsset asset = newSet.GetAsset(num);
						if (asset != null && asset.onOffPartsAnimation != null)
						{
							asset.onOffPartsAnimation.RecacheInternalData();
						}
						if (assetCount == num + 1)
						{
							break;
						}
						num++;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		public global::FUnit.Legacy.CharaAnimationSet RemoveAnimationSet(string setName)
		{
			IAssetSet<global::FUnit.Legacy.CharaAnimationAsset> assetSet = animationDatabase.RemoveSet(setName);
			if (assetSet != null)
			{
				bool flag = assetSet is global::FUnit.Legacy.CharaAnimationSet;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
				global::FUnit.Legacy.CharaAnimationSet charaAnimationSet = assetSet as global::FUnit.Legacy.CharaAnimationSet;
				if (!flag)
				{
					throw new global::System.InvalidCastException();
				}
			}
			global::FUnit.Legacy.CharaAnimationSet charaAnimationSet2 = assetSet as global::FUnit.Legacy.CharaAnimationSet;
			if (charaAnimationSet2 == null)
			{
				charaAnimationSet2 = null;
			}
			else
			{
				this.skinAnimator.RemoveAnimationSet(charaAnimationSet2);
				this.skinAnimator.RemoveAllAnimations();
				foreach (IAssetSet<global::FUnit.Legacy.CharaAnimationAsset> item in (global::System.Collections.Generic.IEnumerable<global::FUnit.IAssetSet<global::FUnit.Legacy.CharaAnimationAsset>>)(global::System.Collections.Generic.List<global::FUnit.IAssetSet<global::FUnit.Legacy.CharaAnimationAsset>>)animationDatabase.Sets)
				{
					global::FUnit.Legacy.ISkinAnimator skinAnimator = this.skinAnimator;
					if (skinAnimator == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (item != null)
					{
						bool flag2 = item is global::FUnit.Legacy.CharaAnimationSet;
						if (!flag2)
						{
							throw new global::System.InvalidCastException();
						}
						global::FUnit.Legacy.CharaAnimationSet charaAnimationSet3 = item as global::FUnit.Legacy.CharaAnimationSet;
						if (!flag2)
						{
							throw new global::System.InvalidCastException();
						}
					}
					skinAnimator.AddAnimationSet(item as global::FUnit.Legacy.CharaAnimationSet);
				}
				global::System.Collections.Generic.IList<string> animationNames = this.skinAnimator.GetAnimationNames();
				global::FUnit.Legacy.ISkinAnimator skinAnimator2 = this.skinAnimator;
				for (int num = 0; num < skinAnimator2.LayerCount; num++)
				{
					if (!animationNames.Contains(this.skinAnimator.GetSyncSource(num).Name))
					{
						StopAnimation(num);
					}
					skinAnimator2 = this.skinAnimator;
				}
			}
			return charaAnimationSet2;
		}

		public void RemoveAllAnimationSets()
		{
			foreach (string setName in animationDatabase.GetSetNames())
			{
				global::FUnit.Legacy.CharaAnimationSet charaAnimationSet = RemoveAnimationSet(setName);
			}
		}

		private void CreateSkinAnimator()
		{
			global::FUnit.Legacy.MecanimSkinAnimator mecanimSkinAnimator = global::FUnit.Legacy.MecanimSkinAnimator.Create(gameObject);
			object obj;
			if (mecanimSkinAnimator != null)
			{
				if (mecanimSkinAnimator == null)
				{
					return;
				}
				obj = mecanimSkinAnimator;
			}
			else
			{
				global::FUnit.Legacy.LegacySkinAnimator legacySkinAnimator = global::FUnit.Legacy.LegacySkinAnimator.Create(gameObject, 2);
				if (legacySkinAnimator == null)
				{
					return;
				}
				obj = legacySkinAnimator;
			}
			skinAnimator = (global::FUnit.Legacy.ISkinAnimator)obj;
		}

		private IAnimationSyncSource InternalPlayAnimation(int layer, string inAnimationName, global::UnityEngine.WrapMode inWrapMode, bool inCrossFade, int inSyncToLayer = -1)
		{
			string text = skinAnimator.GetSyncSource(layer)?.Name;
			global::FUnit.Legacy.CharaAnimationAsset charaAnimationAsset = animationDatabase.FindAsset(inAnimationName);
			IAnimationSyncSource animationSyncSource;
			if (charaAnimationAsset != null)
			{
				float inCrossFadeTime = (inCrossFade ? crossFadeTime : 0f);
				if (!skinAnimator.Play(layer, inAnimationName, inWrapMode, inCrossFadeTime))
				{
					animationSyncSource = null;
				}
				else
				{
					animationSyncSource = skinAnimator.GetSyncSource(layer);
					if (inAnimationName != text)
					{
						animationSyncSource.NormalizedTime = 0f;
					}
					if ((uint)inSyncToLayer >> 31 << 31 == 0 && inSyncToLayer != layer)
					{
						animationSyncSource.SyncSource = skinAnimator.GetSyncSource(inSyncToLayer);
					}
					if (multiBlendShapeAnimator != null)
					{
						bool flag = multiBlendShapeAnimator.PlayAnimation(layer, charaAnimationAsset.blendShapeAnimation, inCrossFadeTime, inWrapMode == global::UnityEngine.WrapMode.Loop, animationSyncSource);
					}
					if (onOffController != null)
					{
						bool flag2 = onOffController.PlaySynchedAnimation(layer, charaAnimationAsset.onOffPartsAnimation, inWrapMode == global::UnityEngine.WrapMode.Loop, animationSyncSource);
					}
					if (cameraAnimator != null && charaAnimationAsset.cameraAnimation != null)
					{
						bool flag3 = cameraAnimator.PlaySynchedAnimation(charaAnimationAsset.cameraAnimation, animationSyncSource);
					}
					animationSyncSource.Speed = animationSpeed;
					global::System.Collections.Generic.List<global::FUnit.CharaAnimationPlayer.IEventListener> list = eventListeners;
					if (list != null)
					{
						foreach (IEventListener item in list)
						{
							item.OnPlayAnimation(this, layer, inAnimationName);
						}
					}
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("Animation not found: " + inAnimationName);
				animationSyncSource = null;
			}
			return animationSyncSource;
		}

		private void Awake()
		{
			CreateSkinAnimator();
			multiBlendShapeAnimator = GetComponent<global::FUnit.Legacy.MultiBlendShapeAnimator>();
			onOffController = GetComponent<global::FUnit.Legacy.OnOffPartsController>();
			cameraAnimator = GetComponent<global::FUnit.Legacy.CharaCameraAnimator>();
			animationQueue = gameObject.AddComponent<ActionQueue>();
			animationDatabase = new AssetSetDatabase<global::FUnit.Legacy.CharaAnimationAsset>();
		}

		private void Start()
		{
			global::FUnit.Legacy.CharaAnimationSet[] array = initialAnimationSets;
			if (array != null && array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					bool flag = AddAnimationSet(array[(nint)num]);
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			if (OffsetShadowCastersLocator.TryGetInstance(out var outInstance))
			{
				global::UnityEngine.GameObject rootObject = gameObject;
				outInstance.RegisterCharacter(rootObject);
			}
			if (!string.IsNullOrEmpty(initialAnimationName))
			{
				PlayAnimation(0, initialAnimationName, initialAnimationWrapMode, crossFade: false);
			}
		}

		private void Update()
		{
			IAnimationSyncSource activeAnimationSource = ActiveAnimationSource;
			if (activeAnimationSource.Speed > 0.0001f)
			{
				activeAnimationSource.Speed = animationSpeed;
			}
			skinAnimator.Update(global::UnityEngine.Time.deltaTime);
		}

		private void OnDestroy()
		{
			if (OffsetShadowCastersLocator.TryGetInstance(out var outInstance))
			{
				global::UnityEngine.GameObject rootObject = gameObject;
				outInstance.UnregisterCharacter(rootObject);
			}
			skinAnimator.Destroy();
		}
	}
}
