using System.Diagnostics;
using System.Collections;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiSiteView : global::UnityEngine.MonoBehaviour
	{
		private string _siteName;

		private global::UnityEngine.GameObject _fixtureRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.MeshFilter _soundWaveMeshFilter;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Camera> _mysekaiHousingCompetitionCameras;

		public global::System.Action<global::Sekai.Mysekai.FixtureController> _onPutFixture;

		public global::System.Action<global::Sekai.Mysekai.FixtureController> _onRemoveFixture;

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> Fixtures { get; } = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();

		public RoomController Room { get; private set; }

		public global::UnityEngine.MeshFilter SoundWaveMesh => _soundWaveMeshFilter;

		public global::System.Collections.Generic.IReadOnlyList<global::UnityEngine.Camera> MysekaiHousingCompetitionCameras => _mysekaiHousingCompetitionCameras;

		public bool IsShow { get; private set; } = true;

		public void Initialize(global::System.Action<global::Sekai.Mysekai.FixtureController> onPutFixture, global::System.Action<global::Sekai.Mysekai.FixtureController> onRemoveFixture)
		{
			_fixtureRoot = new global::UnityEngine.GameObject("FixtureRoot");
			_fixtureRoot.transform.SetParent(transform.parent);
			_fixtureRoot.transform.position = transform.position;
			_onPutFixture = onPutFixture;
			_onRemoveFixture = onRemoveFixture;
			OnInitialize();
		}

		protected virtual void OnInitialize()
		{
		}

		public void SetupRoom()
		{
			Room = new RoomController();
			Room.Setup(this);
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupRoom(int level, int floorId, int wallId, int floorColorId, int wallColorId)
		{
			await Room.SetupRoom(level, floorId, wallId, floorColorId, wallColorId);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateDummy(int fixtureId, int colorId)
		{
			FixtureController fixtureController = await FixtureFactory.CreateDummyFixtureAsync(fixtureId, colorId);
			if (fixtureController == null)
			{
				fixtureController = null;
			}
			else
			{
				fixtureController.SetupDummy(fixtureId, colorId);
				fixtureController.SetParent(_fixtureRoot.transform);
			}
			return fixtureController;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixture(int fixtureId, int colorId, MysekaiLayoutType layoutType, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			return await CreateFixture(fixtureId, colorId, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.CreateUniqueId(), layoutType, ct);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixture(int fixtureId, int colorId, MysekaiUniqueID uid, MysekaiLayoutType layoutType, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			FixtureController fixtureController = await FixtureFactory.CreateFixtureAsync(fixtureId, colorId, ct);
			if (fixtureController == null)
			{
				fixtureController = null;
			}
			else
			{
				fixtureController.SetParent(_fixtureRoot.transform);
				fixtureController.Setup(fixtureId, colorId, uid, layoutType);
				Fixtures.Add(fixtureController);
				_onPutFixture(fixtureController);
			}
			return fixtureController;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomizedFixture(int fixtureId, int resourceId, int customFixtureId, MysekaiLayoutType layoutType, int attachFixtureAngle = 0, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			return await CreateCustomizedFixture(0, resourceId, customFixtureId, layoutType, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.CreateUniqueId(), attachFixtureAngle, token);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomizedFixture(int fixtureId, int resourceId, int customFixtureId, MysekaiLayoutType layoutType, MysekaiUniqueID uid, int attachFixtureAngle = 0, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			FixtureController fixtureController = await FixtureFactory.CreateCustomFixtureAsync(customFixtureId, resourceId, uid, layoutType, attachFixtureAngle, token);
			if (fixtureController == null)
			{
				fixtureController = null;
			}
			else
			{
				fixtureController.SetParent(_fixtureRoot.transform);
				fixtureController.ForceSetRotate(Direction.Front);
				fixtureController.HidePreviewObject();
				Fixtures.Add(fixtureController);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
				_onPutFixture(fixtureController);
			}
			return fixtureController;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCanvasFixture(int fixtureId, int colorId, string assetBundleName, int cardId, bool isTraining, MysekaiLayoutType layoutType, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			return await CreateCanvasFixture(fixtureId, colorId, assetBundleName, cardId, isTraining, layoutType, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.CreateUniqueId(), token);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCanvasFixture(int fixtureId, int colorId, string assetBundleName, int cardId, bool isTraining, MysekaiLayoutType layoutType, MysekaiUniqueID uid, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken))
		{
			FixtureController fixtureController = await FixtureFactory.CreateCanvasFixtureAsync(fixtureId, assetBundleName, cardId, isTraining, token);
			if (fixtureController == null)
			{
				fixtureController = null;
			}
			else
			{
				fixtureController.Setup(fixtureId, colorId, uid, layoutType);
				fixtureController.SetParent(_fixtureRoot.transform);
				fixtureController.ForceSetRotate(Direction.Front);
				Fixtures.Add(fixtureController);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
				_onPutFixture(fixtureController);
			}
			return fixtureController;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomizedMusicRecordFixture(int recordId, int fixtureId, int customFixtureId, int? musicAssetVariantId, MysekaiLayoutType layoutType, global::System.Threading.CancellationToken token)
		{
			global::Sekai.MasterMusicAssetVariant masterMusicAssetVariant = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAssetVariant(musicAssetVariantId);
			global::Sekai.ApiData.MasterMysekaiMusicRecord masterMysekaiMusicRecord = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMusicRecord(recordId);
			FixtureController fixtureController;
			if (masterMysekaiMusicRecord == null)
			{
				fixtureController = null;
			}
			else
			{
				global::Sekai.MasterMusicAllModel musicAll = new global::Sekai.MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(masterMysekaiMusicRecord.externalId));
				string jacketFileName;
				if (masterMusicAssetVariant != null)
				{
					jacketFileName = masterMusicAssetVariant.assetbundleName;
				}
				else
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicUtility).TypeHandle);
					jacketFileName = global::Sekai.MusicUtility.GetJacketResourceInfo(musicAll).fileName;
				}
				fixtureController = await FixtureFactory.CreateCustomRecordJacketFixtureAsync(customFixtureId, jacketFileName, masterMysekaiMusicRecord.id, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.CreateUniqueId(), layoutType, musicAssetVariantId, token);
				fixtureController.SetParent(_fixtureRoot.transform);
				fixtureController.ForceSetRotate(Direction.Front);
				fixtureController.HidePreviewObject();
				Fixtures.Add(fixtureController);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
				_onPutFixture(fixtureController);
			}
			return fixtureController;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomizedHonorFixture(int customFixtureId, int resourceId, int honorLevel, int missionProgress, int fixtureID, MysekaiLayoutType layoutType, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken), int honorBackgroundId = 0, int honorWordId = 0)
		{
			return await CreateCustomizedHonorFixture(customFixtureId, resourceId, honorLevel, missionProgress, 0, layoutType, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.CreateUniqueId(), token, honorBackgroundId, honorWordId);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomizedHonorFixture(int customFixtureId, int resourceId, int honorLevel, int missionProgress, int fixtureID, MysekaiLayoutType layoutType, MysekaiUniqueID uid, global::System.Threading.CancellationToken token = default(global::System.Threading.CancellationToken), int honorBackgroundId = 0, int honorWordId = 0)
		{
			FixtureController fixtureController = await FixtureFactory.CreateCustomHonorFixtureAsync(customFixtureId, resourceId, honorLevel, missionProgress, uid, layoutType, token, honorBackgroundId, honorWordId);
			if (fixtureController == null)
			{
				fixtureController = null;
			}
			else
			{
				fixtureController.SetParent(_fixtureRoot.transform);
				fixtureController.ForceSetRotate(Direction.Front);
				fixtureController.HidePreviewObject();
				Fixtures.Add(fixtureController);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
				_onPutFixture(fixtureController);
			}
			return fixtureController;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomizedBondsHonorFixture(int customFixtureId, int resourceId, int level, int wordID, global::Sekai.HonorViewType honorViewType, int fixtureID, MysekaiLayoutType layoutType, global::System.Threading.CancellationToken token)
		{
			return await CreateCustomizedBondsHonorFixture(customFixtureId, resourceId, level, wordID, honorViewType, 0, layoutType, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.CreateUniqueId(), token);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomizedBondsHonorFixture(int customFixtureId, int resourceId, int level, int wordID, global::Sekai.HonorViewType honorViewType, int fixtureID, MysekaiLayoutType layoutType, MysekaiUniqueID uid, global::System.Threading.CancellationToken token)
		{
			FixtureController fixtureController = await FixtureFactory.CreateCustomBondsHonorFixtureAsync(customFixtureId, resourceId, honorViewType, level, wordID, uid, layoutType, token);
			if (fixtureController == null)
			{
				fixtureController = null;
			}
			else
			{
				fixtureController.SetParent(_fixtureRoot.transform);
				fixtureController.ForceSetRotate(Direction.Front);
				fixtureController.HidePreviewObject();
				Fixtures.Add(fixtureController);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
				_onPutFixture(fixtureController);
			}
			return fixtureController;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomizedPhotoFixture(int fixtureID, int customFixtureId, string texturePath, int photoSeq, int photoFilmId, MysekaiLayoutType layoutType, global::System.Threading.CancellationToken token)
		{
			return await CreateCustomizedPhotoFixture(0, customFixtureId, texturePath, photoSeq, photoFilmId, layoutType, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.CreateUniqueId(), token);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateCustomizedPhotoFixture(int fixtureID, int customFixtureId, string texturePath, int photoSeq, int photoFilmId, MysekaiLayoutType layoutType, MysekaiUniqueID uid, global::System.Threading.CancellationToken token)
		{
			FixtureController fixtureController = await FixtureFactory.CreateCustomPhotoFixtureAsync(customFixtureId, texturePath, photoSeq, photoFilmId, uid, layoutType, token);
			if (fixtureController == null)
			{
				fixtureController = null;
			}
			else
			{
				fixtureController.SetParent(_fixtureRoot.transform);
				fixtureController.ForceSetRotate(Direction.Front);
				fixtureController.HidePreviewObject();
				Fixtures.Add(fixtureController);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(fixtureController);
				_onPutFixture(fixtureController);
			}
			return fixtureController;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> AddFixture(int fixtureId, int colorId, GridPosition axis, Direction dir, MysekaiLayoutType layoutType)
		{
			FixtureController fixtureController = await FixtureFactory.CreateFixtureAsync(fixtureId, colorId);
			return (fixtureController == null) ? null : AddFixture(fixtureId, colorId, fixtureController, axis, dir, layoutType);
		}

		public FixtureController AddFixture(int fixtureId, int colorId, FixtureController clone, GridPosition axis, Direction dir, MysekaiLayoutType layoutType)
		{
			if (clone != null)
			{
				clone.Setup(fixtureId, colorId, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.CreateUniqueId(), layoutType);
				clone.SetParent(_fixtureRoot.transform);
				clone.ForceSetRotate(dir);
				clone.SetGridPosition(axis);
				Fixtures.Add(clone);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.AddFixture(clone);
				_onPutFixture(clone);
			}
			return clone;
		}

		public Wall GetWall(MysekaiLayoutType layoutType)
		{
			return Room.GetWall(layoutType);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> UpdateFixture(FixtureController current, int fixtureId, int colorId, MysekaiLayoutType layoutType, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken), bool putEffect = true)
		{
			GridPosition gridPosition = current.GetGridPosition();
			GridPosition gridPosition2 = gridPosition;
			Direction direction = current.FixtureDirection;
			FixtureController clone = await FixtureFactory.CreateFixtureAsync(fixtureId, colorId, ct);
			RemoveFixture(current.UId);
			FixtureController fixtureController = AddFixture(fixtureId, colorId, clone, gridPosition2, direction, layoutType);
			fixtureController.AddObjectCollisionTarget();
			fixtureController.SetVisible(visible: true);
			if (putEffect)
			{
				ShowPutEffect(fixtureController);
			}
			return fixtureController;
		}

		public void ShowPutEffect(FixtureController updatedFixture)
		{
			updatedFixture.PlayScaleAnimation();
			updatedFixture.ShowPutEffect();
		}

		public void ReplaceFixture(FixtureController fixture, FixtureLayoutData layoutData)
		{
			fixture.ForceSetRotate(layoutData.Direction);
			fixture.SetGridPosition(layoutData.Center);
			Fixtures.Add(fixture);
			_onPutFixture(fixture);
		}

		public void RemoveFixture(MysekaiUniqueID uuid)
		{
			FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uuid);
			if (!global::CP.GameObjectUtility.IsNull(fixture))
			{
				if (global::CP.GameObjectUtility.IsNull(fixture.ViewObject))
				{
					global::CP.LogUtility.LogError("Viewだけありません");
					return;
				}
				fixture.SetVisible(visible: false);
				fixture.RemoveObjectCollisionTarget();
				bool flag = Fixtures.Remove(fixture);
				_onRemoveFixture(fixture);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.RemoveFixture(fixture);
			}
		}

		public void RemoveFixtureAll()
		{
			foreach (FixtureController item in new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>(Fixtures))
			{
				RemoveFixture(item.UId);
			}
		}

		public void ShowFixtureAll()
		{
			foreach (FixtureController item in Fixtures)
			{
				item.SetVisible(visible: true);
			}
		}

		public void HideFixtureAll()
		{
			foreach (FixtureController item in Fixtures)
			{
				item.SetVisible(visible: false);
			}
		}

		public void ShowSite(bool isActiveFixtures = true)
		{
			IsShow = true;
			gameObject.SetActive(value: true);
			if (isActiveFixtures)
			{
				SetAllFixtureRendererActive(visible: true);
			}
			SetTransparentBlockRendererActive(visible: false);
		}

		public void HideSite(bool isDeactiveFixtures = true)
		{
			IsShow = false;
			gameObject.SetActive(value: false);
			if (isDeactiveFixtures)
			{
				SetAllFixtureRendererActive(visible: false);
			}
		}

		public void SetAllFixtureRendererActive(bool visible)
		{
			try
			{
				foreach (FixtureController item in Fixtures)
				{
					item.SetRendererActive(visible);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void SetTransparentBlockRendererActive(bool visible)
		{
			foreach (FixtureController item in Fixtures)
			{
				if (item.FixtureHandleType == global::Sekai.MysekaiFixtureHandleType.block_transparent)
				{
					item.SetRendererActive(visible);
				}
			}
		}

		public void ShowDoor()
		{
			Room.ShowDoor();
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CGetFixturesWithoutByType_003Ed__54))]
		public global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> GetFixturesWithoutByType(global::Sekai.MysekaiFixtureHandleType type)
		{
			_003CGetFixturesWithoutByType_003Ed__54 obj = new _003CGetFixturesWithoutByType_003Ed__54(-2);
			obj._003C_003E4__this = this;
			obj._003C_003E3__type = type;
			return obj;
		}

		public void ResetAllFixturesDither()
		{
			foreach (FixtureController item in Fixtures)
			{
				item.SetDither(1f);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView().ResetHouseDither();
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetFixturesWithoutByType_003Ed__54 : global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureController>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal FixtureController _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			public MysekaiSiteView _003C_003E4__this;

			internal global::Sekai.MysekaiFixtureHandleType type;

			public global::Sekai.MysekaiFixtureHandleType _003C_003E3__type;

			internal global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator _003C_003E7__wrap1;

			FixtureController global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureController>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CGetFixturesWithoutByType_003Ed__54(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == 1 || num == -3)
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					if (num != 1)
					{
						if (num != 0)
						{
							return false;
						}
						MysekaiSiteView mysekaiSiteView = _003C_003E4__this;
						_003C_003E1__state = -1;
						_003C_003E7__wrap1 = mysekaiSiteView.Fixtures.GetEnumerator();
						_003C_003E1__state = -3;
					}
					else
					{
						_003C_003E1__state = -3;
					}
					while (_003C_003E7__wrap1.MoveNext())
					{
						FixtureController current = ((global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>.Enumerator)_003C_003E7__wrap1).Current;
						if (MysekaiFixtureUtility.IsSelectMysekaiFixtureHandleType(type, current.FixtureId))
						{
							continue;
						}
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = default;
					return false;
				}
				catch
				{
					//try-fault
					((global::System.IDisposable)this).Dispose();
					throw;
				}
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				_003C_003E7__wrap1.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureController> global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController>.GetEnumerator()
			{
				_003CGetFixturesWithoutByType_003Ed__54 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CGetFixturesWithoutByType_003Ed__54(0)
						{
							_003C_003E4__this = _003C_003E4__this
						};
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CGetFixturesWithoutByType_003Ed__54(0)
					{
						_003C_003E4__this = _003C_003E4__this
					};
				}
				obj.type = _003C_003E3__type;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController>)this).GetEnumerator();
			}
		}
	}
}
