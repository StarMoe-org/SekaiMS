using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class EffectManager : MysekaiSingletonMonoBehaviour<EffectManager>
	{
		private const int EFFECT_MODEL_POOL_SIZE = 128;

		private const string EFFECT_RESOURCE_DATA_PATH = "Mysekai/Effects/EffectResourceData";

		private global::Sekai.ResourcePool<global::Sekai.Mysekai.EffectModel> _effectModelPool;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.EffectType, global::Sekai.ResourcePool<global::Sekai.Mysekai.ManagedEffect>> _assetPool;

		private EffectResourceData _resourceData;

		private readonly global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Sekai.ResourcePool<global::Sekai.Mysekai.ManagedEffect>>> _activePool = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Sekai.ResourcePool<global::Sekai.Mysekai.ManagedEffect>>>();

		private readonly global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.EffectType> _ignoreEmitList = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.EffectType>();

		public void Setup()
		{
			CreateEffectModelPool();
			CreateAssetsPool().Forget();
		}

		private void CreateEffectModelPool()
		{
			_effectModelPool = new global::Sekai.ResourcePool<global::Sekai.Mysekai.EffectModel>(128);
			int num = 128;
			while (true)
			{
				_effectModelPool.Add(new EffectModel());
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask CreateAssetsPool()
		{
			_resourceData = global::UnityEngine.Resources.Load<EffectResourceData>("Mysekai/Effects/EffectResourceData");
			_assetPool = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.EffectType, global::Sekai.ResourcePool<global::Sekai.Mysekai.ManagedEffect>>();
			global::UnityEngine.GameObject rootObject = new global::UnityEngine.GameObject("EffectRoot");
			if (_resourceData == null)
			{
				global::CP.LogUtility.LogError("EffectResourceData が見つかりません.");
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.EffectResourceDataElement>.Enumerator enumerator = _resourceData.resources.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					EffectType effectType = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.EffectResourceDataElement>.Enumerator)enumerator).Current.effectType;
					string assetBundleName = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.EffectResourceDataElement>.Enumerator)enumerator).Current.assetBundleName;
					string prefabName = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.EffectResourceDataElement>.Enumerator)enumerator).Current.prefabName;
					int num = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.EffectResourceDataElement>.Enumerator)enumerator).Current.poolSize;
					global::UnityEngine.GameObject gameObject = (string.IsNullOrEmpty(assetBundleName) ? global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(prefabName) : global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName)?.LoadResource<global::UnityEngine.GameObject>(prefabName));
					if (global::CP.GameObjectUtility.IsNull(gameObject))
					{
						global::CP.LogUtility.LogError("エフェクト用prefabが見つかりません " + prefabName);
						continue;
					}
					global::Sekai.ResourcePool<global::Sekai.Mysekai.ManagedEffect> resourcePool = new global::Sekai.ResourcePool<global::Sekai.Mysekai.ManagedEffect>();
					ManagedEffect managedEffect = global::CP.GameObjectUtility.Instantiate<ManagedEffect>(gameObject, rootObject.transform, effectType.ToString());
					if (managedEffect == null)
					{
						global::CP.LogUtility.LogError("ManagedEffectがアタッチされていないエフェクトprefabが登録されています " + prefabName);
						continue;
					}
					managedEffect.Finish();
					if (num >= 1)
					{
						while (true)
						{
							resourcePool.Add(global::UnityEngine.Object.Instantiate(managedEffect.gameObject, rootObject.transform).GetComponent<ManagedEffect>());
							if (num == 1)
							{
								break;
							}
							num += -1;
						}
					}
					global::UnityEngine.Object.Destroy(managedEffect.gameObject);
					if (!_assetPool.ContainsKey(effectType))
					{
						_assetPool.Add(effectType, resourcePool);
						await global::Cysharp.Threading.Tasks.UniTask.Yield();
						continue;
					}
					global::CP.LogUtility.LogError($"重複して登録されているEffectTypeがあります {effectType}");
					break;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public ManagedEffect Emit(EffectType effectType, global::UnityEngine.Vector3 position, string poolKey = "DefaultEffect")
		{
			ManagedEffect managedEffect;
			if (!_ignoreEmitList.Contains(effectType))
			{
				if (!_assetPool.ContainsKey(effectType))
				{
					managedEffect = null;
				}
				else
				{
					EffectModel resource = _effectModelPool.GetResource();
					resource.OnFinish = null;
					resource.OnStop = null;
					resource.EffectType = effectType;
					resource.Position = position;
					managedEffect = _assetPool[effectType].GetResource();
					managedEffect.Emit(resource);
					AddPoolList(poolKey, _assetPool[effectType]);
				}
			}
			else
			{
				managedEffect = null;
			}
			return managedEffect;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public ManagedEffect Emit(EffectType effectType, global::UnityEngine.Vector3 position, global::UnityEngine.Quaternion rotation, string poolKey = "DefaultEffect")
		{
			ManagedEffect managedEffect;
			if (!_ignoreEmitList.Contains(effectType))
			{
				if (!_assetPool.ContainsKey(effectType))
				{
					managedEffect = null;
				}
				else
				{
					EffectModel resource = _effectModelPool.GetResource();
					resource.OnFinish = null;
					resource.OnStop = null;
					resource.EffectType = effectType;
					resource.Position = position;
					global::UnityEngine.Vector3 vector = rotation.eulerAngles;
					resource.Rotate = vector;
					managedEffect = _assetPool[effectType].GetResource();
					managedEffect.Emit(resource);
					AddPoolList(poolKey, _assetPool[effectType]);
				}
			}
			else
			{
				managedEffect = null;
			}
			return managedEffect;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public ManagedEffect Emit(EffectType effectType, global::UnityEngine.Vector3 position, global::UnityEngine.Transform target, global::UnityEngine.Vector3 offset, string poolKey = "DefaultEffect")
		{
			ManagedEffect managedEffect;
			if (!_ignoreEmitList.Contains(effectType))
			{
				if (!_assetPool.ContainsKey(effectType))
				{
					managedEffect = null;
				}
				else
				{
					EffectModel resource = _effectModelPool.GetResource();
					resource.OnFinish = null;
					resource.OnStop = null;
					resource.Transform = target;
					resource.EffectType = effectType;
					resource.Position = position;
					resource.Offset = offset;
					managedEffect = _assetPool[effectType].GetResource();
					managedEffect.Emit(resource);
					AddPoolList(poolKey, _assetPool[effectType]);
				}
			}
			else
			{
				managedEffect = null;
			}
			return managedEffect;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public ManagedEffect EmitFollowTargetTransForm(EffectType effectType, global::UnityEngine.Transform target, global::UnityEngine.Vector3 offsetPos, bool inhertRotate, bool rotateFreezeX = false, bool rotateFreezeY = false, bool rotateFreezeZ = false, string poolKey = "DefaultEffect")
		{
			ManagedEffect managedEffect;
			if (!_ignoreEmitList.Contains(effectType))
			{
				if (!_assetPool.ContainsKey(effectType))
				{
					managedEffect = null;
				}
				else
				{
					EffectModel resource = _effectModelPool.GetResource();
					resource.OnFinish = null;
					resource.OnStop = null;
					resource.Transform = target;
					resource.EffectType = effectType;
					resource.Offset = offsetPos;
					resource.RotateFreezeX = rotateFreezeX;
					resource.RotateFreezeY = rotateFreezeY;
					resource.RotateFreezeZ = rotateFreezeZ;
					resource.InheritRotate = inhertRotate;
					managedEffect = _assetPool[effectType].GetResource();
					managedEffect.Emit(resource);
					AddPoolList(poolKey, _assetPool[effectType]);
				}
			}
			else
			{
				managedEffect = null;
			}
			return managedEffect;
		}

		private void AddPoolList(string poolKey, global::Sekai.ResourcePool<global::Sekai.Mysekai.ManagedEffect> pool)
		{
			if (!_activePool.ContainsKey(poolKey))
			{
				_activePool.Add(poolKey, new global::System.Collections.Generic.List<global::Sekai.ResourcePool<global::Sekai.Mysekai.ManagedEffect>>());
			}
			_activePool[poolKey].Add(pool);
		}

		public void Stop(EffectType effectType)
		{
			if (_assetPool.ContainsKey(effectType))
			{
				_assetPool[effectType].GetResource().Stop();
			}
		}

		public void Stop(string poolKey)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::System.Collections.Generic.List<global::Sekai.ResourcePool<global::Sekai.Mysekai.ManagedEffect>>> item in _activePool)
			{
				if (!(item.Key == poolKey))
				{
					continue;
				}
				foreach (global::Sekai.ResourcePool<global::Sekai.Mysekai.ManagedEffect> item2 in item.Value)
				{
					item2.GetResource().Stop();
				}
			}
		}

		public void Pause(EffectType effectType)
		{
			if (_assetPool.ContainsKey(effectType))
			{
				_assetPool[effectType].GetResource().Pause();
			}
		}

		public void Pause(string poolKey)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::System.Collections.Generic.List<global::Sekai.ResourcePool<global::Sekai.Mysekai.ManagedEffect>>> item in _activePool)
			{
				if (!(item.Key == poolKey))
				{
					continue;
				}
				foreach (global::Sekai.ResourcePool<global::Sekai.Mysekai.ManagedEffect> item2 in item.Value)
				{
					item2.GetResource().Pause();
				}
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public ManagedEffect Emit(EffectModel model, string poolKey = "DefaultEffect")
		{
			ManagedEffect managedEffect;
			if (!_ignoreEmitList.Contains(model.EffectType))
			{
				if (!_assetPool.ContainsKey(model.EffectType))
				{
					managedEffect = null;
				}
				else
				{
					managedEffect = _assetPool[model.EffectType].GetResource();
					managedEffect.Emit(model);
					AddPoolList(poolKey, _assetPool[model.EffectType]);
				}
			}
			else
			{
				managedEffect = null;
			}
			return managedEffect;
		}

		public EffectModel GetModelResourece()
		{
			EffectModel resource = _effectModelPool.GetResource();
			resource.OnFinish = null;
			resource.OnStop = null;
			return resource;
		}

		public void AddIgnoreEmit(EffectType effectType)
		{
			if (!_ignoreEmitList.Contains(effectType))
			{
				_ignoreEmitList.Add(effectType);
			}
		}

		public void RemoveIgnoreEmit(EffectType effectType)
		{
			if (_ignoreEmitList.Contains(effectType))
			{
				_ignoreEmitList.Remove(effectType);
			}
		}

		public void ClearIgnoreEmit()
		{
			_ignoreEmitList.Clear();
		}

		public override bool IsDontDestroy()
		{
			return false;
		}

		private new void OnDestroy()
		{
			ClearIgnoreEmit();
			if (_resourceData == null)
			{
				return;
			}
			foreach (EffectResourceDataElement resource in _resourceData.resources)
			{
				if (!string.IsNullOrEmpty(resource.assetBundleName))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(resource.assetBundleName);
				}
			}
		}
	}
}
