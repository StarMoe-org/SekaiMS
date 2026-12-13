using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiBlueprint3DPreview : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private sealed class ShaderNameStringsCollection
		{
			public readonly string ShaderName;

			public readonly string ShaderFileName;

			public ShaderNameStringsCollection(string shaderName, string fileName)
			{
				ShaderName = shaderName;
				ShaderFileName = fileName;
			}

			public override string ToString()
			{
				return "ShaderName:" + ShaderName + ", ShaderFileName:" + ShaderFileName;
			}
		}

		private struct LoadTarget : global::System.IEquatable<global::Sekai.Mysekai.MysekaiBlueprint3DPreview.LoadTarget>
		{
			public enum LoadTypeEnum
			{
				None,
				Blueprint,
				Fixture
			}

			public LoadTypeEnum LoadType;

			public int Id;

			public int ColorId;

			public LoadTarget(LoadTypeEnum loadType, int id, int colorId)
			{
				this.LoadType = loadType;
				this.Id = id;
				this.ColorId = colorId;
			}

			public bool Equals(LoadTarget other)
			{
				if (LoadType == other.LoadType)
				{
					if (Id != other.Id)
					{
						return false;
					}
					return ColorId == other.ColorId;
				}
				return false;
			}

			public override int GetHashCode()
			{
				return global::System.HashCode.Combine(LoadType, Id, ColorId);
			}
		}

		public enum SetupStatus : byte
		{
			Ready,
			Loading,
			Complete
		}

		private static readonly global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.MysekaiBlueprint3DPreview.ShaderNameStringsCollection> _outgameShaderReplaceMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Mysekai.MysekaiBlueprint3DPreview.ShaderNameStringsCollection>
		{
			{
				"Mysekai/Fixture/Basic",
				new ShaderNameStringsCollection("Mysekai/Fixture/Basic-OutGame", "Mysekai-Fixture-Basic-OutGame")
			},
			{
				"Mysekai/Site/Tree",
				new ShaderNameStringsCollection("Mysekai/Site/Tree-OutGame", "Mysekai-Site-Tree-OutGame")
			},
			{
				"Mysekai/Fixture/Rug",
				new ShaderNameStringsCollection("Mysekai/Fixture/Rug-OutGame", "Mysekai-Fixture-Rug-OutGame")
			},
			{
				"Mysekai/Effect/UberUnlit",
				new ShaderNameStringsCollection("Mysekai/Effect/UberUnlit-OutGame", "Mysekai-Effect-UberUnlit-OutGame")
			},
			{
				"Mysekai/Object",
				new ShaderNameStringsCollection("Mysekai/Object-OutGame", "Mysekai-Object-OutGame")
			}
		};

		private static readonly string[] IgnoreShaderNames = new string[4] { "Mysekai/Fixture/ShadowMesh", "Standard", "Particles/Standard Unlit", "Universal Render Pipeline/Lit" };

		private static readonly global::System.Collections.Generic.Dictionary<string, string> _windowPreviewBundleNames = new global::System.Collections.Generic.Dictionary<string, string>
		{
			{ "mdl_env0006_window_window1", "mdl_viewer_env0006_window_window1" },
			{ "mdl_env0009_window_window1", "mdl_viewer_env0009_window_window1" },
			{ "mdl_ext0033_window_window1", "mdl_viewer_ext0033_window_window1" },
			{ "mdl_ext0033_window_window2", "mdl_viewer_ext0033_window_window2" }
		};

		private const string DOOR_ROOT_NAME = "Loc_door";

		private const float LOADING_TIMEOUT = 15f;

		[global::UnityEngine.SerializeField]
		private float _previewScale = 0.9f;

		[global::UnityEngine.SerializeField]
		private Object3DPreview _object3DPreview;

		private global::Sekai.ApiData.MasterMysekaiBlueprint _selectedBlueprint;

		private global::UnityEngine.GameObject _toolModelClone;

		private FixtureController[] _fixtureControllerCache;

		private FixtureController _fixtureController;

		private FixtureColorDataCollection _fixtureColorDataCollection;

		private bool _isNeedRotator;

		private FixtureView _doorFixtureView;

		private global::System.Threading.CancellationToken _token;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		private float _minLength;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.WallView> _wallViews = new global::System.Collections.Generic.List<global::Sekai.Mysekai.WallView>();

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::Sekai.AssetBundleLoader _wallLoader;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private string _wallAssetBundleName;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private FloorView _floorView;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::Sekai.AssetBundleLoader _floorLoader;

		private string _floorAssetBundleName;

		private string _doorAssetBundleName;

		private global::UnityEngine.Renderer _doorFixtureRenderer;

		private global::UnityEngine.Material _doorFixtureMaterial;

		private global::UnityEngine.GameObject _windowPreviewObject;

		private string _windowPreviewBundleName;

		private SetupStatus _status;

		private LoadTarget _currentLoadTarget;

		private LoadTarget _nextLoadTarget;

		public FixtureController FixtureController => _fixtureController;

		public float PreviewScale => _previewScale;

		private async global::Cysharp.Threading.Tasks.UniTask WaitLoadingStatus()
		{
			float time = 0f;
			while (_status != SetupStatus.Loading)
			{
				float num = time;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				time = num + deltaTime;
				if (num + deltaTime >= 15f)
				{
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
		}

		private void OnEnable()
		{
			_currentLoadTarget.ColorId = 0;
			_nextLoadTarget.LoadType = LoadTarget.LoadTypeEnum.None;
			_currentLoadTarget.LoadType = LoadTarget.LoadTypeEnum.None;
			_currentLoadTarget.Id = 0;
			_nextLoadTarget.Id = 0;
			_nextLoadTarget.ColorId = 0;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> WaitLoading(LoadTarget loadTarget)
		{
			LoadTarget currentLoadTarget = _currentLoadTarget;
			bool result;
			if (_nextLoadTarget.Equals(currentLoadTarget))
			{
				result = false;
			}
			else
			{
				if (_status == SetupStatus.Loading)
				{
					await WaitLoadingStatus();
					if (!_nextLoadTarget.Equals(loadTarget))
					{
						result = false;
						return result;
					}
				}
				result = true;
				return result;
			}
			return result;
		}

		private void Initialize()
		{
			_currentLoadTarget = default;
			_nextLoadTarget = default;
		}

		public void CancelSetupAsync()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDisposeNotAssignNull(ref _cancellationTokenSource);
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint, int colorId, bool isNeedRotator = true, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = null)
		{
			int id = masterMysekaiBlueprint.id;
			_nextLoadTarget.LoadType = LoadTarget.LoadTypeEnum.Blueprint;
			_nextLoadTarget.Id = id;
			LoadTarget.LoadTypeEnum loadType = _nextLoadTarget.LoadType;
			int id2 = _nextLoadTarget.Id;
			_nextLoadTarget.ColorId = colorId;
			if (await WaitLoading(new LoadTarget
			{
				LoadType = loadType,
				Id = id2,
				ColorId = colorId
			}))
			{
				int id3 = masterMysekaiBlueprint.id;
				_fixtureColorDataCollection = null;
				_currentLoadTarget = new LoadTarget
				{
					LoadType = LoadTarget.LoadTypeEnum.Blueprint,
					Id = id3,
					ColorId = colorId
				};
				_status = SetupStatus.Loading;
				_selectedBlueprint = masterMysekaiBlueprint;
				_isNeedRotator = isNeedRotator;
				SetMinLength(masterMysekaiBlueprint);
				_object3DPreview.HidePreviewImage();
				_object3DPreview.ShowLoadingCircle();
				await global::Cysharp.Threading.Tasks.UniTask.Delay(200);
				_cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
				global::System.Threading.CancellationToken token = _cancellationTokenSource.Token;
				switch (masterMysekaiBlueprint.MysekaiCraftType)
				{
				case global::Sekai.MysekaiCraftType.mysekai_tool:
					await SetToolAsync(token);
					break;
				case global::Sekai.MysekaiCraftType.mysekai_fixture:
				case global::Sekai.MysekaiCraftType.mysekai_canvas:
					await SetFixtureAsync(token);
					SetupFixtureColorData(masterMysekaiBlueprint, term);
					break;
				}
				await SetShader(token);
				_status = SetupStatus.Complete;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(global::Sekai.ApiData.MasterMysekaiFixture fixture, int colorId, bool isNeedRotator = true)
		{
			if (await WaitLoading(_nextLoadTarget = new LoadTarget(LoadTarget.LoadTypeEnum.Fixture, fixture.id, colorId)))
			{
				LoadTarget currentLoadTarget = new LoadTarget(LoadTarget.LoadTypeEnum.Fixture, fixture.id, colorId);
				_status = SetupStatus.Loading;
				_currentLoadTarget = currentLoadTarget;
				bool isNeedRotator2 = isNeedRotator;
				Object3DPreview object3DPreview = _object3DPreview;
				_minLength = 0f;
				_isNeedRotator = isNeedRotator2;
				object3DPreview.HidePreviewImage();
				_object3DPreview.ShowLoadingCircle();
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
				await SetFixtureAsync(_cancellationTokenSource.Token, fixture);
				SetupFixtureColorData(fixture);
				await SetShader(_cancellationTokenSource.Token);
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
				_status = SetupStatus.Complete;
			}
		}

		private void SetupFixtureColorData(global::Sekai.ApiData.MasterMysekaiBlueprint selectedBlueprint, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = null)
		{
			if (!MysekaiFixtureUtility.IsCustomFixture(selectedBlueprint.craftTargetId))
			{
				if (selectedBlueprint.MysekaiCraftType == global::Sekai.MysekaiCraftType.mysekai_canvas)
				{
					_fixtureColorDataCollection = null;
				}
				else
				{
					SetupFixtureColorData(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(selectedBlueprint.craftTargetId), term);
				}
			}
			else
			{
				_fixtureColorDataCollection = null;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetShader(global::System.Threading.CancellationToken ct)
		{
			if (ct.IsCancellationRequested || (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != global::Sekai.SceneManager.Scene.OutGame && global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != global::Sekai.SceneManager.Scene.SuperVirtualLiveLobby) || _fixtureController == null || ct.IsCancellationRequested)
			{
				return;
			}
			global::UnityEngine.Renderer[] componentsInChildren = _fixtureController.ViewObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				global::UnityEngine.Renderer[] array = componentsInChildren;
				if (num2 >= array.Length)
				{
					break;
				}
				global::UnityEngine.Renderer r = array[(nint)num3];
				global::UnityEngine.Material[] instanceMaterials = r.materials;
				int i = 0;
				int num4 = 0;
				global::UnityEngine.Renderer renderer;
				while (true)
				{
					int num5 = r.sharedMaterials.Length;
					renderer = r;
					if (num4 >= num5)
					{
						break;
					}
					global::UnityEngine.Shader shader = renderer.sharedMaterials[i]?.shader;
					if (!(shader == null) && !IgnoreShaderNames.Contains(shader.name))
					{
						if (_outgameShaderReplaceMap.TryGetValue(shader.name, out var value))
						{
							global::UnityEngine.Shader shader2 = await LoadShader(value, ct);
							if (ct.IsCancellationRequested)
							{
								return;
							}
							if (!(shader2 == null))
							{
								MysekaiMaterialUtility.ReplaceMaterialShader(instanceMaterials[i], shader2);
							}
						}
						else
						{
							global::CP.LogUtility.LogError("想定していないシェーダー" + shader.name + "が適用されています。 階層:" + global::CP.GameObjectUtility.GetHierarchyPath(r.transform));
						}
					}
					int num6 = i;
					i = num6 + 1;
					num4 = num6 + 1;
				}
				renderer.materials = instanceMaterials;
				int num7 = num;
				num = num7 + 1;
				num2 = num7 + 1;
				num3 = (uint)(num7 + 1);
			}
			global::UnityEngine.Transform transform = _fixtureController.ViewObject.transform.FindDeep("mdl_shadow");
			if (transform != null)
			{
				transform.gameObject.SetActive(value: false);
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Shader> LoadShader(ShaderNameStringsCollection data, global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.Shader shader = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.Shader>("mysekai/shader", data.ShaderFileName, disposeAssetBundle: false, token);
			if (shader == null)
			{
				global::CP.LogUtility.LogError("シェーダーがロードできませんでした ShaderFileName:" + data.ShaderFileName);
			}
			return shader;
		}

		private void SetupFixtureColorData(global::Sekai.ApiData.MasterMysekaiFixture master, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term = null)
		{
			_fixtureColorDataCollection = FixtureColorDataCollectionFactory.CreateByResourceName(master, master.assetbundleName, term);
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupCanvasAsync(int canvasId, int cardId, bool isTraining, bool isNeedRotator, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			bool isNeedRotator2 = isNeedRotator;
			Object3DPreview object3DPreview = _object3DPreview;
			_isNeedRotator = isNeedRotator2;
			object3DPreview.HidePreviewImage();
			_object3DPreview.ShowLoadingCircle();
			_minLength = 0f;
			DisposeFixtureController();
			_fixtureController = await FixtureFactory.CreateCanvasFixtureAsync(canvasId, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixtures().FirstOrDefault((global::Sekai.ApiData.MasterMysekaiFixture fixture) => fixture.FixtureType == global::Sekai.MysekaiFixtureType.canvas && fixture.id == canvasId).assetbundleName, cardId, isTraining, token);
			FixtureController fixtureController = _fixtureController;
			Object3DPreview object3DPreview2 = _object3DPreview;
			if (fixtureController != null)
			{
				global::UnityEngine.GameObject viewObject = fixtureController.ViewObject;
				bool isNeedRotator3 = _isNeedRotator;
				object3DPreview2.Setup(viewObject, isNeedRotator3, CalcPreviewScale(), _minLength, _fixtureController);
			}
			else
			{
				object3DPreview2.Release();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetFixtureAsync(global::System.Threading.CancellationToken token)
		{
			await SetFixtureAsync(token, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_selectedBlueprint.craftTargetId));
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetFixtureAsync(global::System.Threading.CancellationToken token, global::Sekai.ApiData.MasterMysekaiFixture master)
		{
			DisposeFixtureController();
			string value = default;
			if (MysekaiFixtureUtility.IsFloorAppearance(master.id))
			{
				SetupFloorAppearancePreview();
			}
			else if (MysekaiFixtureUtility.IsWallAppearance(master.id))
			{
				SetupWallAppearancePreview();
			}
			else if (string.IsNullOrEmpty(master.assetbundleName) || !_windowPreviewBundleNames.TryGetValue(master.assetbundleName, out value))
			{
				await SetupFixturePreviewAsync(master, _currentLoadTarget.ColorId, token);
			}
			else
			{
				SetupWindowPreview(value);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> SetupFixturePreviewAsync(global::Sekai.ApiData.MasterMysekaiFixture master, int colorId, global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.GameObject model = master.FixtureType switch
			{
				global::Sekai.MysekaiFixtureType.canvas => await SetupCanvasFixtureAsync(master, token), 
				global::Sekai.MysekaiFixtureType.custom => await SetupCustomFixtureAsync(master, token), 
				_ => await SetupDefaultFixtureAsync(master, colorId, token), 
			};
			FixtureController result;
			if (_fixtureController != null)
			{
				SetupObject3DPreview(model);
				result = _fixtureController;
			}
			else
			{
				_object3DPreview.Release();
				result = null;
			}
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> SetupCustomFixtureAsync(global::Sekai.ApiData.MasterMysekaiFixture master, global::System.Threading.CancellationToken token)
		{
			_fixtureController = await FixtureFactory.CreateCustomFixtureSampleAsync(MysekaiFixtureUtility.GetSampleCustomFixture(master.id).id, token);
			return _fixtureController.ViewObject;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> SetupCanvasFixtureAsync(global::Sekai.ApiData.MasterMysekaiFixture master, global::System.Threading.CancellationToken token)
		{
			_fixtureController = await FixtureFactory.CreateCanvasSampleFixtureAsync(master.assetbundleName, token);
			return _fixtureController.ViewObject;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> SetupDefaultFixtureAsync(global::Sekai.ApiData.MasterMysekaiFixture master, int colorId, global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.GameObject result;
			if (MysekaiFixtureUtility.IsRoad(master.id))
			{
				result = await SetupRoadFixtureAsync(master, colorId, token);
			}
			else if (MysekaiFixtureUtility.IsFence(master.id))
			{
				result = await SetupFenceFixtureAsync(master, colorId, token);
			}
			else
			{
				global::Sekai.MysekaiFixtureHandleType fixtureHandleType = master.FixtureHandleType;
				int id = master.id;
				if (fixtureHandleType == global::Sekai.MysekaiFixtureHandleType.idle_timeline)
				{
					_fixtureController = await FixtureFactory.CreateFixtureAsync(id, colorId, isUseCache: false, token);
					_fixtureController.SetupCharacterFixturePreview(master.id, colorId);
					result = _fixtureController.ViewObject;
				}
				else
				{
					_fixtureController = await FixtureFactory.CreateFixtureAsync(id, colorId, isUseCache: false, token);
					result = _fixtureController?.ViewObject;
				}
			}
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> SetupGroundPreviewAsync(global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.GameObject viewObject = null;
			SetupGroundPreview((global::UnityEngine.GameObject _) =>
			{
				viewObject = _;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => viewObject != null, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token);
			return viewObject;
		}

		private void SetupGroundPreview(global::System.Action<global::UnityEngine.GameObject> callback)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync("mysekai/site/my_room_asset/mdl_pre001_preview_base1", (global::Sekai.AssetBundleLoader loader) =>
			{
				this.OnLoadedGroundPreview((global::Sekai.AssetLoader)loader, callback);
			});
		}

		private void OnLoadedGroundPreview(global::Sekai.AssetLoader loader, global::System.Action<global::UnityEngine.GameObject> callback)
		{
			callback?.Invoke(loader.LoadResource<global::UnityEngine.GameObject>("mdl_pre001_preview_base1"));
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> SetupRoadFixtureAsync(global::Sekai.ApiData.MasterMysekaiFixture master, int colorId, global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.GameObject prefab = await SetupGroundPreviewAsync(token);
			_fixtureControllerCache = new FixtureController[3];
			int i = 0;
			int num = 0;
			while (true)
			{
				FixtureController[] fixtureControllerCache = _fixtureControllerCache;
				if (num >= fixtureControllerCache.Length)
				{
					_fixtureController = fixtureControllerCache[0];
					global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(prefab);
					SetupRoadPreview(_fixtureControllerCache, gameObject.transform);
					return gameObject;
				}
				FixtureController[] array = fixtureControllerCache;
				int num2 = i;
				FixtureController fixtureController = await FixtureFactory.CreateFixtureAsync(master.id, colorId, isUseCache: false, token, isPreviewFixture: true);
				FixtureController[] array2 = array;
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num3 = num2;
				if (fixtureController != null)
				{
					object obj = fixtureController;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						break;
					}
				}
				array2[num3] = fixtureController;
				int num4 = i;
				i = num4 + 1;
				num = num4 + 1;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		private void SetupRoadPreview(FixtureController[] roads, global::UnityEngine.Transform parent)
		{
			if (roads.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				RoadView component = roads[(nint)num].ViewObject.GetComponent<RoadView>();
				if (!(component == null))
				{
					component.transform.SetParent(parent, worldPositionStays: false);
					component.UpdateViewForPreview(num2);
					roads[(nint)num].ViewObject.SetActive(value: true);
					component.SetupRenderer(preview: true);
				}
				if (num2 + 1 >= roads.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> SetupFenceFixtureAsync(global::Sekai.ApiData.MasterMysekaiFixture master, int colorId, global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.GameObject prefab = await SetupGroundPreviewAsync(token);
			_fixtureControllerCache = new FixtureController[2];
			int i = 0;
			int num = 0;
			while (true)
			{
				FixtureController[] fixtureControllerCache = _fixtureControllerCache;
				if (num >= fixtureControllerCache.Length)
				{
					_fixtureController = fixtureControllerCache[0];
					global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(prefab);
					SetupFencePreview(_fixtureControllerCache, gameObject.transform);
					return gameObject;
				}
				FixtureController[] array = fixtureControllerCache;
				int num2 = i;
				FixtureController fixtureController = await FixtureFactory.CreateFixtureAsync(master.id, colorId, isUseCache: false, token, isPreviewFixture: true);
				FixtureController[] array2 = array;
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num3 = num2;
				if (fixtureController != null)
				{
					object obj = fixtureController;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						break;
					}
				}
				array2[num3] = fixtureController;
				int num4 = i;
				i = num4 + 1;
				num = num4 + 1;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		private void SetupFencePreview(FixtureController[] fences, global::UnityEngine.Transform parent)
		{
			if (fences.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				FenceView component = fences[(nint)num].ViewObject.GetComponent<FenceView>();
				if (!(component == null))
				{
					component.transform.SetParent(parent, worldPositionStays: false);
					component.SetupPreview(num2);
				}
				if (num2 + 1 >= fences.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetupWindowPreview(string previewModelName)
		{
			_windowPreviewBundleName = previewModelName;
			string abName = "mysekai/custom_fixture_attach/" + previewModelName;
			_windowPreviewObject = global::CP.GameObjectUtility.Instantiate(global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(abName).LoadResource<global::UnityEngine.GameObject>(previewModelName));
			_object3DPreview.Setup(_windowPreviewObject, _isNeedRotator, CalcPreviewScale(), _minLength);
			_object3DPreview.SetExDisposeCallback(() =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(abName);
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(abName, (global::Sekai.AssetBundleLoader loader) =>
			{
				MysekaiBlueprint3DPreview mysekaiBlueprint3DPreview = this;
				mysekaiBlueprint3DPreview.SetCurrentColorOnWindowPreview(loader, mysekaiBlueprint3DPreview._windowPreviewObject);
			});
		}

		private void SetCurrentColorOnWindowPreview(global::Sekai.AssetBundleLoader loader, global::UnityEngine.GameObject dummy)
		{
			string format = _windowPreviewBundleName.Replace("mdl_viewer", "tex") + "{0}_{1}";
			global::UnityEngine.MeshRenderer[] componentsInChildren = dummy.GetComponentsInChildren<global::UnityEngine.MeshRenderer>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Material[] sharedMaterials = componentsInChildren[(nint)num].sharedMaterials;
				if (sharedMaterials.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						global::UnityEngine.Material material = sharedMaterials[(nint)num3];
						if (material.name.Contains("_base"))
						{
							global::UnityEngine.Texture2D texture2D = loader.FindAssetByPattern<global::UnityEngine.Texture2D>(loader, new global::System.Text.RegularExpressions.Regex(string.Format(format, "", _currentLoadTarget.ColorId)));
							if (texture2D != null)
							{
								material.SetTexture(ShaderPropertyId.MainTex, texture2D);
							}
						}
						if (material.name.Contains("_dep"))
						{
							global::UnityEngine.Texture2D texture2D2 = loader.FindAssetByPattern<global::UnityEngine.Texture2D>(loader, new global::System.Text.RegularExpressions.Regex(string.Format(format, "_dep1", _currentLoadTarget.ColorId)));
							if (texture2D2 != null)
							{
								material.SetTexture(ShaderPropertyId.MainTex, texture2D2);
							}
						}
						if (num4 + 1 >= sharedMaterials.Length)
						{
							break;
						}
						num3 = (uint)(num4 + 1);
						num4++;
					}
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void SetupWallAppearancePreview()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync("mysekai/site/my_room_asset/common", OnWallAppearanceAssetBundleLoaded);
		}

		private void OnWallAppearanceAssetBundleLoaded(global::Sekai.AssetBundleLoader loader)
		{
			global::UnityEngine.GameObject dummy = global::CP.GameObjectUtility.Instantiate(loader.LoadResource<global::UnityEngine.GameObject>("mdl_preview_wall"));
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.WallView> collection = from r in dummy.GetComponentsInChildren<global::UnityEngine.Renderer>()
				where r.gameObject.name.Contains("wall")
				select r.gameObject.GetComponentOrAdd<WallView>();
			_wallViews.AddRange(collection);
			string assetBundleName = MysekaiFixtureUtility.GetSurfaceAppearanceAssetBundleName(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_selectedBlueprint.craftTargetId).id);
			string assetPath = global::Sekai.AssetBundleNames.GetMyRoomSkinAssetBundleName(assetBundleName);
			_object3DPreview.Setup(dummy, _isNeedRotator, CalcPreviewScale(), _minLength);
			_object3DPreview.SetExDisposeCallback(() =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/site/my_room_asset/common");
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(assetPath);
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(assetPath, (global::Sekai.AssetBundleLoader loader2) =>
			{
				OnMyRoomSkinAssetBundleLoaded(loader2, dummy, assetBundleName);
			});
		}

		private void OnMyRoomSkinAssetBundleLoaded(global::Sekai.AssetBundleLoader loader, global::UnityEngine.GameObject dummy, string wallAssetBundleName)
		{
			_wallLoader = loader;
			_wallAssetBundleName = wallAssetBundleName;
			string myRoomSurfaceAppearanceAssetBundleName = global::Sekai.AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(global::Sekai.ClientConfig.Mysekai.MyRoomWallAppearanceAssetName, wallAssetBundleName, _currentLoadTarget.ColorId);
			global::UnityEngine.Texture2D texture2D = loader.FindAssetByPattern<global::UnityEngine.Texture2D>(loader, new global::System.Text.RegularExpressions.Regex(myRoomSurfaceAppearanceAssetBundleName));
			if (texture2D != null)
			{
				foreach (WallView wallView in _wallViews)
				{
					wallView.ChangeWallAppearance(texture2D, myRoomSurfaceAppearanceAssetBundleName);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("壁材のテクスチャが読み込めないため、壁材の見た目を変更できません BundleName=" + loader.BundleName + " name=" + myRoomSurfaceAppearanceAssetBundleName);
			}
			CreateDoor(loader, dummy, wallAssetBundleName);
		}

		private void CreateDoor(global::Sekai.AssetBundleLoader loader, global::UnityEngine.GameObject dummy, string assetBundleName)
		{
			global::UnityEngine.Transform transform = dummy.GetComponentsInChildren<global::UnityEngine.Transform>().FirstOrDefault((global::UnityEngine.Transform obj) => string.Equals(obj.name, "Loc_door", global::System.StringComparison.OrdinalIgnoreCase));
			if (transform == null)
			{
				return;
			}
			global::UnityEngine.GameObject gameObject = loader.LoadResource<global::UnityEngine.GameObject>(global::Sekai.AssetBundleNames.GetMysekaiHouseDoorAssetName(assetBundleName));
			if (!(gameObject == null))
			{
				global::UnityEngine.GameObject gameObject2 = global::CP.GameObjectUtility.Instantiate(gameObject, transform);
				gameObject2.SetLayer(dummy.layer);
				_doorFixtureView = gameObject2.GetComponentInChildren<FixtureView>();
				_doorFixtureRenderer = gameObject2.GetComponentsInChildren<global::UnityEngine.Renderer>().FirstOrDefault((global::UnityEngine.Renderer rendererObj) => rendererObj.name.Contains(assetBundleName));
				if (_doorFixtureMaterial != null)
				{
					UnityEngine.Object.Destroy(_doorFixtureMaterial);
					_doorFixtureMaterial = null;
				}
				if (_doorFixtureRenderer != null)
				{
					_doorFixtureMaterial = _doorFixtureRenderer.material;
					SetDoorTexture(_currentLoadTarget.ColorId);
				}
				_doorFixtureView.SetupRendererForPreview();
			}
		}

		private void SetupFloorAppearancePreview()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync("mysekai/site/my_room_asset/common", OnFloorAppearanceAssetBundleLoaded);
		}

		private void OnFloorAppearanceAssetBundleLoaded(global::Sekai.AssetBundleLoader loader)
		{
			global::UnityEngine.GameObject dummy = global::CP.GameObjectUtility.Instantiate(loader.LoadResource<global::UnityEngine.GameObject>("mdl_preview_floor"));
			_floorView = dummy.GetComponentInChildren<global::UnityEngine.MeshRenderer>().gameObject.GetComponentOrAdd<FloorView>();
			string floorAssetBundleName = MysekaiFixtureUtility.GetSurfaceAppearanceAssetBundleName(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(_selectedBlueprint.craftTargetId).id);
			string assetPath = global::Sekai.AssetBundleNames.GetMyRoomSkinAssetBundleName(floorAssetBundleName);
			_object3DPreview.Setup(dummy, _isNeedRotator, CalcPreviewScale(), _minLength);
			_object3DPreview.SetExDisposeCallback(() =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/site/my_room_asset/common");
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(assetPath);
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(assetPath, (global::Sekai.AssetBundleLoader loader2) =>
			{
				OnMyRoomSkinAssetBundleLoaded(null, loader2, floorAssetBundleName);
			});
		}

		private void OnMyRoomSkinAssetBundleLoaded(global::UnityEngine.GameObject dummy, global::Sekai.AssetBundleLoader loader, string floorAssetBundleName)
		{
			_floorLoader = loader;
			_floorAssetBundleName = floorAssetBundleName;
			MysekaiFixtureUtility.SetFloorTextureAndMaterial(loader, global::Sekai.AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(global::Sekai.ClientConfig.Mysekai.MyRoomFloorAssetName, floorAssetBundleName, _currentLoadTarget.ColorId), _floorView);
		}

		private void SetupObject3DPreview(global::UnityEngine.GameObject model)
		{
			if (!(model == null) && !global::CP.GameObjectUtility.IsNull(_object3DPreview) && !global::CP.GameObjectUtility.IsNull(gameObject))
			{
				_object3DPreview.Setup(model, _isNeedRotator, CalcPreviewScale(), _minLength);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetToolAsync(global::System.Threading.CancellationToken token)
		{
			DisposeToolModelClone();
			global::Sekai.ApiData.MasterMysekaiTool master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(_selectedBlueprint.craftTargetId);
			_toolModelClone = await CreateToolModelAsync(master.assetbundleName, token);
			_object3DPreview.Setup(_toolModelClone, _isNeedRotator, CalcPreviewScale(), _minLength);
			_object3DPreview.SetExDisposeCallback(() =>
			{
				global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = master;
				this.DiposeAssetBundle(masterMysekaiTool.assetbundleName);
			});
		}

		private void DiposeAssetBundle(string assetBundleName)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/tool/" + assetBundleName, unloadLoadedAssets: true);
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.GameObject> CreateToolModelAsync(string assetbundleName, global::System.Threading.CancellationToken token)
		{
			global::UnityEngine.GameObject gameObject = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.GameObject>("mysekai/tool/" + assetbundleName, assetbundleName, disposeAssetBundle: false, token);
			return (gameObject == null) ? null : global::CP.GameObjectUtility.Instantiate(gameObject);
		}

		public void ResetRotation()
		{
			_object3DPreview.ResetRotation();
		}

		public global::UnityEngine.Texture GetPreviewTexture()
		{
			return _object3DPreview.GetTexture();
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> CreateTextureAsync(global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint, int colorId, bool isNeedRotator, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			await SetupAsync(masterMysekaiBlueprint, colorId, _isNeedRotator = isNeedRotator);
			return (await WaitEndOfFrame().ToUniTask(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct).SuppressCancellationThrow()) ? null : (await _object3DPreview.CreateTextureAsync(ct));
		}

		private global::System.Collections.IEnumerator WaitEndOfFrame()
		{
			yield return new global::UnityEngine.WaitForEndOfFrame();
		}

		public void Dispose()
		{
			Object3DPreview object3DPreview = _object3DPreview;
			_currentLoadTarget.ColorId = 0;
			_nextLoadTarget.LoadType = LoadTarget.LoadTypeEnum.None;
			_currentLoadTarget.LoadType = LoadTarget.LoadTypeEnum.None;
			_currentLoadTarget.Id = 0;
			_nextLoadTarget.Id = 0;
			_nextLoadTarget.ColorId = 0;
			object3DPreview.Release();
		}

		public FixtureColorData[] GetColors()
		{
			FixtureColorData[] array = _fixtureColorDataCollection?.Colors;
			if (array == null)
			{
				array = global::System.Array.Empty<FixtureColorData>();
			}
			return array;
		}

		public void SetColorId(int colorTextureId)
		{
			FixtureController fixtureController = _fixtureController;
			_currentLoadTarget.ColorId = colorTextureId;
			fixtureController?.SetColorId(colorTextureId);
			if (_wallViews.Count >= 1)
			{
				if (_wallLoader != null)
				{
					MysekaiFixtureUtility.SetWallTextureAndMaterial(assetBundleName: global::Sekai.AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(global::Sekai.ClientConfig.Mysekai.MyRoomWallAppearanceAssetName, _wallAssetBundleName, _currentLoadTarget.ColorId), wallViews: _wallViews, loader: _wallLoader);
				}
				else
				{
					global::CP.LogUtility.LogError("_wallLoaderが存在しないため、壁材のテクスチャを差し替えできません");
				}
				if (_doorFixtureRenderer != null)
				{
					SetDoorTexture(colorTextureId);
				}
			}
			if (_floorView != null)
			{
				if (_floorLoader != null)
				{
					MysekaiFixtureUtility.SetFloorTextureAndMaterial(assetBundleName: global::Sekai.AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(global::Sekai.ClientConfig.Mysekai.MyRoomFloorAssetName, _floorAssetBundleName, _currentLoadTarget.ColorId), floorView: _floorView, loader: _floorLoader);
				}
				else
				{
					global::CP.LogUtility.LogError("_floorLoaderが存在しないため、床材のテクスチャを差し替えできません");
				}
			}
			if (_windowPreviewObject != null && !string.IsNullOrEmpty(_windowPreviewBundleName))
			{
				string bundleName = "mysekai/custom_fixture_attach/" + _windowPreviewBundleName;
				global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(bundleName, (global::Sekai.AssetBundleLoader loader) =>
				{
					SetCurrentColorOnWindowPreview(loader, _windowPreviewObject);
				});
			}
			FixtureController[] fixtureControllerCache = _fixtureControllerCache;
			if (fixtureControllerCache == null)
			{
				return;
			}
			int num = fixtureControllerCache.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				FixtureController fixtureController2 = fixtureControllerCache[(nint)num2];
				if (fixtureController2 != null)
				{
					fixtureController2.SetColorId(colorTextureId);
					num3 = (uint)fixtureControllerCache.Length;
				}
				if (num2 + 1L >= (int)num3)
				{
					break;
				}
				num2++;
			}
		}

		private void SetDoorTexture(int colorTextureId)
		{
			string myRoomSurfaceAppearanceAssetBundleName = global::Sekai.AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(global::Sekai.ClientConfig.Mysekai.MyRoomDoorAppearanceAssetName, _wallAssetBundleName, colorTextureId);
			global::UnityEngine.Texture2D texture2D = _wallLoader.LoadResource<global::UnityEngine.Texture2D>(myRoomSurfaceAppearanceAssetBundleName);
			if (!(texture2D == null) && !(_doorFixtureMaterial == null))
			{
				_doorFixtureMaterial.SetTexture(ShaderPropertyId.MainTex, texture2D);
			}
		}

		public int GetColorCount()
		{
			return _fixtureColorDataCollection?.Colors.Length ?? 0;
		}

		public global::UnityEngine.Texture GetTexture()
		{
			return _object3DPreview.GetTexture();
		}

		private void DisposeFixtureController()
		{
			FixtureController fixtureController = _fixtureController;
			if (fixtureController != null)
			{
				fixtureController.Dispose();
				_fixtureController = null;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.WallView> wallViews = _wallViews;
			int count = wallViews.Count;
			wallViews.Clear();
			_wallLoader = null;
			_wallAssetBundleName = "";
			_floorView = null;
			_floorAssetBundleName = "";
			FixtureController[] fixtureControllerCache = _fixtureControllerCache;
			if (fixtureControllerCache != null)
			{
				int num = fixtureControllerCache.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						FixtureController fixtureController2 = fixtureControllerCache[(nint)num2];
						if (fixtureController2 != null)
						{
							fixtureController2.Dispose();
							num3 = (uint)fixtureControllerCache.Length;
						}
						if (num2 + 1L >= (int)num3)
						{
							break;
						}
						num2++;
					}
					_fixtureControllerCache = null;
				}
				else
				{
					_fixtureControllerCache = null;
				}
			}
			_doorAssetBundleName = "";
			_doorFixtureRenderer = null;
			if (_doorFixtureMaterial != null)
			{
				UnityEngine.Object.Destroy(_doorFixtureMaterial);
				_doorFixtureMaterial = null;
			}
			_windowPreviewObject = null;
			_windowPreviewBundleName = null;
		}

		private void DisposeToolModelClone()
		{
			if (_toolModelClone != null)
			{
				UnityEngine.Object.Destroy(_toolModelClone);
				_toolModelClone = null;
			}
		}

		private float CalcPreviewScale()
		{
			global::UnityEngine.Rect rect = (transform as global::UnityEngine.RectTransform).rect;
			float previewSize = _object3DPreview.PreviewSize;
			float previewScale = _previewScale;
			return rect.width / previewSize * previewScale;
		}

		private void Update()
		{
			if (!(_doorFixtureView == null))
			{
				global::UnityEngine.Vector3 cameraForward = _object3DPreview.CameraForward;
				global::UnityEngine.Vector3 forward = _doorFixtureView.transform.forward;
				_doorFixtureView.SetDither((!(cameraForward.z * forward.z + (cameraForward.x * forward.x + cameraForward.y * forward.y) < 0f)) ? 1f : 0f);
			}
		}

		private void SetMinLength(global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint)
		{
			if (masterMysekaiBlueprint.MysekaiCraftType != global::Sekai.MysekaiCraftType.mysekai_fixture)
			{
				if (masterMysekaiBlueprint.MysekaiCraftType != global::Sekai.MysekaiCraftType.mysekai_canvas)
				{
					_minLength = 0f;
				}
				else
				{
					_minLength = 0.34f;
				}
				return;
			}
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(masterMysekaiBlueprint.craftTargetId);
			if (masterFixture == null)
			{
				return;
			}
			if (MysekaiFixtureUtility.IsBlock(masterMysekaiBlueprint.craftTargetId))
			{
				_minLength = 0.5f;
				return;
			}
			global::Sekai.ApiData.MasterMysekaiFixtureMainGenre mysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(masterFixture.mysekaiFixtureMainGenreId);
			if (mysekaiFixtureMainGenre != null && mysekaiFixtureMainGenre.assetbundleName == "icon_stuffed_toy")
			{
				_minLength = 0.5f;
				return;
			}
			global::Sekai.ApiData.MasterMysekaiFixtureSubGenre mysekaiFixtureSubGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureSubGenre(masterFixture.mysekaiFixtureSubGenreId);
			if (mysekaiFixtureSubGenre == null)
			{
				_minLength = 0f;
			}
			else if (mysekaiFixtureSubGenre.assetbundleName == "icon_stuffed_toy")
			{
				_minLength = 0.5f;
			}
			else
			{
				_minLength = 0f;
			}
		}
	}
}
