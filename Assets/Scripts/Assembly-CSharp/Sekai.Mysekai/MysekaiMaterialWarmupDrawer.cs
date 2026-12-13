using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiMaterialWarmupDrawer : global::UnityEngine.MonoBehaviour
	{
		private const string PREFAB_PATH = "Mysekai/Prefabs/Graphics/MysekaiMaterialWarmupDrawer";

		[global::UnityEngine.SerializeField]
		private float _drawDistance = 5f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Mesh _mesh;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private bool _isExecute;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private int _currentMaterialIndex;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private bool _isComplete;

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::UnityEngine.Material[] _materials = global::System.Array.Empty<global::UnityEngine.Material>();

		[global::NaughtyAttributes.ShowNonSerializedFieldAttribute]
		private global::UnityEngine.Camera _camera;

		private global::Sekai.AssetBundleLoader _loader;

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		public static MysekaiMaterialWarmupDrawer Create(global::UnityEngine.Transform parent)
		{
			MysekaiMaterialWarmupDrawer mysekaiMaterialWarmupDrawer = global::UnityEngine.Resources.Load<MysekaiMaterialWarmupDrawer>("Mysekai/Prefabs/Graphics/MysekaiMaterialWarmupDrawer");
			if (mysekaiMaterialWarmupDrawer == null)
			{
				global::CP.LogUtility.LogError("Prefabのロードに失敗しました : Mysekai/Prefabs/Graphics/MysekaiMaterialWarmupDrawer");
				return null;
			}
			return UnityEngine.Object.Instantiate(mysekaiMaterialWarmupDrawer, parent, worldPositionStays: false);
		}

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteWarmup(global::UnityEngine.Camera cam, global::System.Threading.CancellationToken ct)
		{
			if (cam == null)
			{
				global::CP.LogUtility.LogError("Cameraが無いため、Warmupを実行できません");
				return;
			}
			if (_mesh == null)
			{
				global::CP.LogUtility.LogError("Meshが登録されていないため、Warmupを実行できません");
				return;
			}
			_camera = cam;
			_loader = await global::Sekai.AssetBundleUtility.LoadOrDownload_Old("mysekai/warmup_material", ct);
			global::Sekai.AssetBundleLoader loader = _loader;
			if (loader != null)
			{
				bool flag;
				if (TryLoadMaterials(loader, out _materials))
				{
					_isComplete = false;
					_isExecute = true;
					flag = await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _isComplete, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow();
				}
				else
				{
					flag = false;
				}
				_materials = null;
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.ExistsInstance && _loader != null)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(_loader.BundleName);
				}
				_loader = null;
				if (flag)
				{
					throw new global::System.OperationCanceledException();
				}
			}
			else
			{
				global::CP.LogUtility.LogError("Warmup用のマテリアルをロードできません");
			}
		}

		private bool TryLoadMaterials(global::Sekai.AssetBundleLoader loader, out global::UnityEngine.Material[] materials)
		{
			materials = loader.LoadResources<global::UnityEngine.Material>();
			global::UnityEngine.Material[] array = materials;
			if (array != null)
			{
				return array.Length != 0;
			}
			return false;
		}

		private void Update()
		{
			if (_isExecute)
			{
				global::UnityEngine.Material[] materials = _materials;
				if (_currentMaterialIndex < materials.Length)
				{
					global::UnityEngine.Vector3 position = _camera.transform.position;
					global::UnityEngine.Vector3 forward = _camera.transform.forward;
					float nearClipPlane = _camera.nearClipPlane;
					float drawDistance = _drawDistance;
					global::UnityEngine.Graphics.DrawMesh(_mesh, material: _materials[_currentMaterialIndex], rotation: global::UnityEngine.Quaternion.identity, position: new global::UnityEngine.Vector3
					{
						x = position.x + forward.x * (nearClipPlane + drawDistance),
						y = position.y + forward.y * (nearClipPlane + drawDistance),
						z = position.z + forward.z * (nearClipPlane + drawDistance)
					}, layer: 0);
					_currentMaterialIndex++;
				}
				else
				{
					_isComplete = true;
					_isExecute = false;
				}
			}
		}
	}
}
