using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class RoomController
	{
		private const string ENTRANCE_SENSOR_NAME = "Loc_inside";

		private const string DOOR_SENSOR_OBJ_NAME = "gimmick_door";

		private const string ENTRANCE_MESH_NAME = "entrance";

		private const string DOOR_ROOT_NAME = "Loc_door";

		public const string DOOR_OPEN_ANIMATION_NAME = "Open";

		public const string DOOR_CLOSE_ANIMATION_NAME = "Close";

		private MysekaiSiteView _view;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::UnityEngine.GameObject _floor;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private FloorView _floorView;

		private global::UnityEngine.GameObject _entrance;

		private global::UnityEngine.GameObject _door;

		private global::UnityEngine.GameObject _wallParent;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.Wall> _wallList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Wall>();

		private PlayerActionSensor _doorSensor;

		private global::UnityEngine.Transform _doorActionPoint;

		private global::UnityEngine.Animator _doorAnimator;

		private DoorSeView _doorSeView;

		public global::UnityEngine.GameObject Door => _door;

		public global::UnityEngine.Transform DoorActionPoint => _doorActionPoint;

		public global::UnityEngine.Vector3 DoorSensorPosition => _doorSensor.Position;

		public void Setup(MysekaiSiteView view)
		{
			_view = view;
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupRoom(int level, int floorId, int wallId, int floorColorId, int wallColorId)
		{
			await SetupFloor(level, floorId, floorColorId);
			await SetupWall(level, wallId, wallColorId);
			RemoveCollisionSensorEvent();
			SetupEntrance();
			await SetUpDoor(wallId, wallColorId);
			SetupDoorSensor();
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupFloor(int level, int floorId, int colorId)
		{
			SafeDestroy(_floor);
			bool isFinish = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(global::Sekai.AssetBundleNames.GetMysekaiHouseAssetName(level), (global::Sekai.AssetBundleLoader loader) =>
			{
				string mysekaiHouseFloorAssetName = global::Sekai.AssetBundleNames.GetMysekaiHouseFloorAssetName();
				global::UnityEngine.GameObject gameObject = loader.LoadResource<global::UnityEngine.GameObject>(mysekaiHouseFloorAssetName);
				if (gameObject == null)
				{
					global::CP.LogUtility.LogError("床材がロードできませんでした bundleName=" + loader.BundleName + " assetName=" + mysekaiHouseFloorAssetName);
				}
				else
				{
					gameObject.transform.position = global::UnityEngine.Vector3.zero;
					gameObject.transform.rotation = global::UnityEngine.Quaternion.identity;
					RoomController roomController = this;
					roomController._floor = UnityEngine.Object.Instantiate(gameObject, roomController._view.transform);
					if (_floor != null)
					{
						RoomController roomController2 = this;
						roomController2._floorView = roomController2._floor.gameObject.GetComponentOrAdd<FloorView>();
					}
				}
				isFinish = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinish);
			ChangeFloorAppearance(floorId, colorId);
		}

		private void DisposeFloor()
		{
			SafeDestroy(_floor);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupWall(int level, int wallId, int colorId)
		{
			if (!_wallList.IsNullOrEmpty())
			{
				_wallList.ForEach((Wall wall) =>
				{
					RoomController roomController = this;
					global::UnityEngine.GameObject gameObject = wall.gameObject;
					roomController.SafeDestroy(gameObject);
				});
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Wall> wallList = _wallList;
				_ = wallList.Count;
				wallList.Clear();
			}
			SafeDestroy(_wallParent);
			bool isFinish = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(global::Sekai.AssetBundleNames.GetMysekaiHouseAssetName(level), (global::Sekai.AssetBundleLoader loader) =>
			{
				string mysekaiHouseWallAssetName = global::Sekai.AssetBundleNames.GetMysekaiHouseWallAssetName();
				global::UnityEngine.GameObject gameObject = loader.LoadResource<global::UnityEngine.GameObject>(mysekaiHouseWallAssetName);
				if (gameObject == null)
				{
					global::CP.LogUtility.LogError("壁材がロードできませんでした bundleName=" + loader.BundleName + " assetName=" + mysekaiHouseWallAssetName);
				}
				else
				{
					gameObject.transform.position = global::UnityEngine.Vector3.zero;
					gameObject.transform.rotation = global::UnityEngine.Quaternion.identity;
					RoomController roomController = this;
					roomController._wallParent = UnityEngine.Object.Instantiate(gameObject, roomController._view.transform);
					RoomController roomController2 = this;
					roomController2.TryAddWall(roomController2._wallParent, MysekaiLayoutType.wall_front, "wall_front");
					RoomController roomController3 = this;
					roomController3.TryAddWall(roomController3._wallParent, MysekaiLayoutType.wall_back, "wall_back");
					RoomController roomController4 = this;
					roomController4.TryAddWall(roomController4._wallParent, MysekaiLayoutType.wall_right, "wall_right");
					RoomController roomController5 = this;
					roomController5.TryAddWall(roomController5._wallParent, MysekaiLayoutType.wall_left, "wall_left");
				}
				isFinish = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinish);
			ChangeWallAppearance(wallId, colorId);
		}

		public void ChangeFloorAppearance(int floorId, int colorId)
		{
			string assetBundleName = MysekaiFixtureUtility.GetSurfaceAppearanceAssetBundleName(floorId);
			string myRoomSkinAssetBundleName = global::Sekai.AssetBundleNames.GetMyRoomSkinAssetBundleName(assetBundleName);
			global::Sekai.ScreenManager.Instance.DisableTapScreen(_view);
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(myRoomSkinAssetBundleName, (global::Sekai.AssetBundleLoader loader) =>
			{
				global::Sekai.ScreenManager.Instance.EnableTapScreen(_view);
				if (!(_floorView == null))
				{
					MysekaiFixtureUtility.SetFloorTextureAndMaterial(loader, global::Sekai.AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(global::Sekai.ClientConfig.Mysekai.MyRoomFloorAssetName, assetBundleName, colorId), _floorView);
				}
			});
		}

		public void ChangeWallAppearance(int wallId, int colorId)
		{
			string assetBundleName = MysekaiFixtureUtility.GetSurfaceAppearanceAssetBundleName(wallId);
			string myRoomSkinAssetBundleName = global::Sekai.AssetBundleNames.GetMyRoomSkinAssetBundleName(assetBundleName);
			global::Sekai.ScreenManager.Instance.DisableTapScreen(_view);
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(myRoomSkinAssetBundleName, (global::Sekai.AssetBundleLoader loader) =>
			{
				global::Sekai.ScreenManager.Instance.EnableTapScreen(_view);
				string myRoomSurfaceAppearanceAssetBundleName = global::Sekai.AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(global::Sekai.ClientConfig.Mysekai.MyRoomWallAppearanceAssetName, assetBundleName, colorId);
				global::UnityEngine.Texture2D texture2D = loader.FindAssetByPattern<global::UnityEngine.Texture2D>(loader, new global::System.Text.RegularExpressions.Regex(myRoomSurfaceAppearanceAssetBundleName));
				if (texture2D == null)
				{
					return;
				}
				foreach (Wall wall in _wallList)
				{
					wall.gameObject.GetComponentOrAdd<WallView>().ChangeWallAppearance(texture2D, myRoomSurfaceAppearanceAssetBundleName);
				}
			});
		}

		public async global::Cysharp.Threading.Tasks.UniTask ChangeDoor(int fixtureId, int textureId)
		{
			await SetUpDoor(fixtureId, textureId);
		}

		private void SetupDoorSensor()
		{
			_doorSensor = null;
			Wall wall = _wallList.FirstOrDefault((Wall wall2) => wall2.WallType == MysekaiLayoutType.wall_front);
			if (!global::CP.GameObjectUtility.IsNull(wall))
			{
				global::UnityEngine.Transform transform = wall.gameObject.GetComponentsInChildren<global::UnityEngine.Transform>().FirstOrDefault((global::UnityEngine.Transform obj) => string.Equals(obj.name, "gimmick_door", global::System.StringComparison.OrdinalIgnoreCase));
				if (!global::CP.GameObjectUtility.IsNull(transform))
				{
					_doorSensor = new PlayerActionSensor(1f, transform);
					_doorSensor.SetSensorType(MysekaiPlayerActionType.Door);
				}
			}
		}

		private static DoorSeView GetDoorSeView(global::UnityEngine.Animator doorAnimator)
		{
			if (doorAnimator == null)
			{
				return null;
			}
			return doorAnimator.gameObject.GetComponent<DoorSeView>();
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetUpDoor(int wallId, int textureId)
		{
			SafeDestroy(_door);
			Wall wall = _wallList.FirstOrDefault((Wall wall2) => wall2.WallType == MysekaiLayoutType.wall_front);
			if (global::CP.GameObjectUtility.IsNull(wall))
			{
				return;
			}
			global::UnityEngine.Transform doorRoot = wall.gameObject.GetComponentsInChildren<global::UnityEngine.Transform>().FirstOrDefault((global::UnityEngine.Transform obj) => string.Equals(obj.name, "Loc_door", global::System.StringComparison.OrdinalIgnoreCase));
			if (global::CP.GameObjectUtility.IsNull(doorRoot))
			{
				return;
			}
			bool isFinish = false;
			string assetBundleName = MysekaiFixtureUtility.GetSurfaceAppearanceAssetBundleName(wallId);
			string myRoomSkinAssetBundleName = global::Sekai.AssetBundleNames.GetMyRoomSkinAssetBundleName(assetBundleName);
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundleAsync(myRoomSkinAssetBundleName, (global::Sekai.AssetBundleLoader loader) =>
			{
				global::UnityEngine.GameObject gameObject = loader.LoadResource<global::UnityEngine.GameObject>(global::Sekai.AssetBundleNames.GetMysekaiHouseDoorAssetName(assetBundleName));
				isFinish = true;
				if (!(gameObject == null))
				{
					_door = UnityEngine.Object.Instantiate(gameObject, doorRoot);
					RoomController roomController = this;
					roomController._doorAnimator = roomController._door.GetComponent<global::UnityEngine.Animator>();
					RoomController roomController2 = this;
					roomController2._doorSeView = GetDoorSeView(roomController2._doorAnimator);
					bool flag = _doorSeView != null;
					RoomController roomController3 = this;
					if (flag)
					{
						roomController3._doorSeView.PreloadDoorSeBundles();
					}
					else
					{
						bool flag2 = roomController3._doorAnimator == null;
					}
					CullingDoor();
					global::UnityEngine.Texture2D texture2D = loader.LoadResource<global::UnityEngine.Texture2D>(global::Sekai.AssetBundleNames.GetMyRoomSurfaceAppearanceAssetBundleName(global::Sekai.ClientConfig.Mysekai.MyRoomDoorAppearanceAssetName, assetBundleName, textureId));
					if (!(texture2D == null))
					{
						_door.GetComponentsInChildren<global::UnityEngine.Renderer>().FirstOrDefault((global::UnityEngine.Renderer rendererObj) => rendererObj.name.Contains(assetBundleName)).sharedMaterial.SetTexture(ShaderPropertyId.MainTex, texture2D);
						global::UnityEngine.Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
						if (componentsInChildren.Length >= 1)
						{
							long num = 0L;
							int num2 = 0;
							while (true)
							{
								global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
								global::UnityEngine.Material[] sharedMaterials = renderer.sharedMaterials;
								if (sharedMaterials.Length >= 1)
								{
									long num3 = 0L;
									while (true)
									{
										if (sharedMaterials[(nint)num3] != null)
										{
											sharedMaterials[(nint)num3].SetPhenomenaLighting(on: true);
										}
										if (num3 + 1L >= sharedMaterials.Length)
										{
											break;
										}
										num3++;
									}
								}
								renderer.sharedMaterials = sharedMaterials;
								if (num2 + 1 >= componentsInChildren.Length)
								{
									break;
								}
								num = (uint)(num2 + 1);
								num2++;
							}
						}
					}
				}
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinish);
		}

		public void CullingDoor()
		{
			global::UnityEngine.Vector3 forward = _door.transform.forward;
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			global::UnityEngine.GameObject door = _door;
			global::UnityEngine.Camera viewCamera = fieldCamera.ViewCamera;
			global::UnityEngine.Vector3 position = door.transform.position;
			global::UnityEngine.Vector3 position2 = viewCamera.transform.position;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 1E-05f)
			{
				float num = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
				float num2 = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
				num3 = (position.y - position2.y) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num4 = global::UnityEngine.Vector3.zero.x;
				num3 = global::UnityEngine.Vector3.zero.y;
				num5 = global::UnityEngine.Vector3.zero.z;
			}
			_door.SetActive(!(forward.z * num5 + (forward.x * num4 + forward.y * num3) < 0f));
		}

		private void SetupEntrance()
		{
			SafeDestroy(_entrance);
			_doorActionPoint = null;
			Wall wall = _wallList.FirstOrDefault((Wall wall2) => wall2.WallType == MysekaiLayoutType.wall_front);
			if (global::CP.GameObjectUtility.IsNull(wall))
			{
				return;
			}
			global::UnityEngine.Transform[] componentsInChildren = wall.gameObject.GetComponentsInChildren<global::UnityEngine.Transform>();
			global::UnityEngine.Transform transform = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform obj) => string.Equals(obj.name, "Loc_inside", global::System.StringComparison.OrdinalIgnoreCase));
			if (!global::CP.GameObjectUtility.IsNull(transform))
			{
				_doorActionPoint = transform;
				global::UnityEngine.Transform transform2 = componentsInChildren.FirstOrDefault((global::UnityEngine.Transform obj) => string.Equals(obj.name, "entrance", global::System.StringComparison.OrdinalIgnoreCase));
				if (!global::CP.GameObjectUtility.IsNull(transform2))
				{
					_entrance = transform2.gameObject;
				}
			}
		}

		private void TryAddWall(global::UnityEngine.GameObject parent, MysekaiLayoutType wallType, string targetName)
		{
			global::UnityEngine.Transform transform = parent.GetComponentsInChildren<global::UnityEngine.Transform>().FirstOrDefault((global::UnityEngine.Transform target) => target.name.Contains(targetName));
			if (!global::CP.GameObjectUtility.IsNull(transform.gameObject))
			{
				Wall wall = transform.gameObject.AddComponent<Wall>();
				wall.Setup(wallType);
				_wallList.Add(wall);
			}
		}

		public Wall GetWall(MysekaiLayoutType targetType)
		{
			return _wallList.FirstOrDefault((Wall wall) => wall.WallType == targetType);
		}

		public void ShowDoor()
		{
			if (!(_door == null))
			{
				_door.gameObject.SetActive(value: true);
			}
		}

		public void HideDoor()
		{
			if (!(_door == null))
			{
				_door.gameObject.SetActive(value: false);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask OpenDoorAsync(global::System.Threading.CancellationToken ct, bool isPlaySe = true)
		{
			if (_doorAnimator == null)
			{
				return;
			}
			ShowDoor();
			if (_doorSeView != null)
			{
				_doorSeView.SetOpenSeEnabled(isPlaySe);
			}
			_doorAnimator.Play("Open");
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			global::UnityEngine.AnimatorStateInfo currentAnimatorStateInfo = _doorAnimator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.length != 0f)
			{
				float num = currentAnimatorStateInfo.length;
				float animationLength = num;
				float currentTime = 0f;
				float num2 = 0f;
				while (num2 < num && !ct.IsCancellationRequested)
				{
					currentTime += global::UnityEngine.Time.deltaTime;
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
					num = animationLength;
					num2 = currentTime;
				}
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask CloseDoorAsync()
		{
			if (_doorAnimator == null)
			{
				return;
			}
			_doorAnimator.Play("Close");
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			global::UnityEngine.AnimatorStateInfo currentAnimatorStateInfo = _doorAnimator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.length != 0f)
			{
				float num = currentAnimatorStateInfo.length;
				float animationLength = num;
				float num2 = 0f;
				while (num2 < num)
				{
					float currentTime = num2 + global::UnityEngine.Time.deltaTime;
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
					num = animationLength;
					num2 = currentTime;
				}
			}
		}

		public void ShowEntrance()
		{
			if (!(_entrance == null))
			{
				_entrance.SetActive(value: true);
			}
		}

		public void HideEntrance()
		{
			if (!(_entrance == null))
			{
				_entrance.SetActive(value: false);
			}
		}

		public void AddCollisionSensorEvent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.RegisterTarget(_doorSensor);
		}

		public void RemoveCollisionSensorEvent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.AddRemoveTarget(_doorSensor);
		}

		private void SafeDestroy(global::UnityEngine.GameObject obj)
		{
			if (!global::CP.GameObjectUtility.IsNull(obj))
			{
				UnityEngine.Object.Destroy(obj);
			}
		}
	}
}
