using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.FSM;
using Sekai.Mysekai.Event;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class RoadEditState : LayoutEditorStateBase, global::Sekai.FSM.IState
	{
		private RoadEditStateMachine _subStateMachine;

		public RoadEditModel EditModel { get; } = new RoadEditModel();

		public RoadEditView EditView { get; } = new RoadEditView();

		public LayoutEditData SelectedTarget => EditTarget;

		public global::Sekai.MysekaiSiteType SiteType => Owner.Model.SiteType;

		public TutorialGuideController TutorialGuideController => Owner.TutorialGuideController;

		public RoadEditState(SiteLayoutEditor controller)
			: base(controller)
		{
			_subStateMachine = new RoadEditStateMachine(this);
		}

		public void OnEnter()
		{
			Owner.ChangeLayoutType(MysekaiLayoutType.road);
			EditModel.ChangeLayoutType(MysekaiLayoutType.road);
			_subStateMachine.ChangeTo(SubEditType.Planning);
			EditModel.SetTargetData(null);
			GridData gridData = GetGridData();
			GridData planningGridData = EditModel.PlanningGridData;
			global::UnityEngine.Vector3Int tileCount = gridData.TileCount;
			MysekaiLayoutType layoutType = gridData.LayoutType;
			global::UnityEngine.Vector3Int size = tileCount;
			size.y = 1;
			planningGridData.SetupGridData(layoutType, size);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.SwitchFixtureActiveStatus, OnReceiveSwitchFixtureActiveStatusEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeSubEditType, OnReceiveChangeMultiPutEditModeEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.RotateCamera, OnRotationCameraAction);
			ChangeEditLayoutEventData eventData = new ChangeEditLayoutEventData(MysekaiLayoutType.road);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeLayoutType, eventData);
		}

		public void OnExit()
		{
			_subStateMachine.Exit();
			EditModel.SetTargetData(null);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.SwitchFixtureActiveStatus, OnReceiveSwitchFixtureActiveStatusEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ChangeSubEditType, OnReceiveChangeMultiPutEditModeEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.RotateCamera, OnRotationCameraAction);
			RemovePlannedData();
			Owner.TutorialGuideController.Dispose();
		}

		public void OnUpdate()
		{
		}

		public override void Initialize()
		{
			UnSelectFixture();
			RemovePlannedData();
			SetFocus(MysekaiLayoutType.road, canPlaceFixture: true);
		}

		public void ChangeSubState(SubEditType next)
		{
			_subStateMachine.ChangeTo(next);
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> GetFixturesWithoutRoad()
		{
			return Owner.View.Fixtures.Where((FixtureController fixture) => !MysekaiFixtureUtility.IsRoad(fixture.FixtureId));
		}

		protected override void SetupEditAction()
		{
		}

		public TileData GetTileData(GridPosition gridPosition)
		{
			SiteLayoutEditor owner = Owner;
			return owner.Model.GetTileData(owner.LayoutType, gridPosition);
		}

		public void RemovePlannedData()
		{
			EditModel.ClearPlanningData();
			EditModel.ClearSelectedTile();
			EditView.RemovePlannedData();
		}

		public GridPosition GetSelectTile(global::UnityEngine.Ray ray)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RaycastHit> list = global::UnityEngine.Physics.RaycastAll(ray.origin, ray.direction, float.PositiveInfinity).ToList();
			list.Sort((global::UnityEngine.RaycastHit a, global::UnityEngine.RaycastHit b) => (!(((global::UnityEngine.RaycastHit)a).distance < ((global::UnityEngine.RaycastHit)b).distance)) ? 1 : (-1));
			GridPosition gridPosition;
			foreach (global::UnityEngine.RaycastHit item in list)
			{
				gridPosition = GetSelectTileOnField(item);
				if (!(gridPosition != GridPosition.INVALID_VALUE))
				{
					continue;
				}
				return gridPosition;
			}
			gridPosition = GridPosition.INVALID_VALUE;
			return gridPosition;
		}

		public override FixtureController GetTouchedFixture(global::UnityEngine.Ray ray)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RaycastHit> list = global::UnityEngine.Physics.RaycastAll(ray.origin, ray.direction, float.PositiveInfinity).ToList();
			list.Sort((global::UnityEngine.RaycastHit a, global::UnityEngine.RaycastHit b) => (!(((global::UnityEngine.RaycastHit)a).distance < ((global::UnityEngine.RaycastHit)b).distance)) ? 1 : (-1));
			FixtureController fixtureController;
			using (global::System.Collections.Generic.List<global::UnityEngine.RaycastHit>.Enumerator enumerator = list.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						fixtureController = null;
						break;
					}
					global::UnityEngine.RaycastHit current = enumerator.Current;
					FixtureView view = ((global::UnityEngine.RaycastHit)current).collider.transform.parent.gameObject.GetComponent<FixtureView>();
					if (!(view == null))
					{
						fixtureController = EditView.PlannedFixtureList.FirstOrDefault((FixtureController data) => data.UId == view.UniqueId);
						if (fixtureController != null)
						{
							break;
						}
						fixtureController = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(view.UniqueId);
						if (fixtureController != null && MysekaiFixtureUtility.IsRoad(fixtureController.FixtureId))
						{
							break;
						}
					}
				}
			}
			return fixtureController;
		}

		private GridPosition GetSelectTileOnField(global::UnityEngine.RaycastHit hit)
		{
			global::UnityEngine.RaycastHit hit2 = hit;
			if (hit2.collider.gameObject.CompareTag("RaycastTargetGroup"))
			{
				FieldPosition fieldPosition = FieldPosition.FromRaycastHit(ownerPosition: Owner.View.transform.position, hit: hit2);
				global::UnityEngine.Vector3 vector = fieldPosition.ToVector3();
				float x = MysekaiConstants.TILE_SIZE.x;
				float z = MysekaiConstants.TILE_SIZE.z;
				FieldPosition fieldPosition2 = default;
				fieldPosition2 = new FieldPosition(new global::UnityEngine.Vector3
				{
					x = vector.x - x * 0.5f,
					y = fieldPosition.Y,
					z = vector.z - z * 0.5f
				});
				return fieldPosition2.ToGridPosition();
			}
			return GridPosition.INVALID_VALUE;
		}

		private void RemoveFixtureList()
		{
			GridData gridData = Owner.Model.GetGridData(MysekaiLayoutType.road);
			global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> fixtureUIDList = gridData.FixtureUIDList;
			if (fixtureUIDList.IsNullOrEmpty())
			{
				return;
			}
			MysekaiUniqueID[] array = fixtureUIDList.ToArray();
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				MysekaiUniqueID mysekaiUniqueID = array[(nint)num];
				FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(mysekaiUniqueID);
				if (fixture != null && IsRemoveTarget(fixture))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.RemoveSiteLayoutedData(fixture);
					gridData.RemoveJointData(fixture.LayoutData.Center, fixture.CurrentGridSize, mysekaiUniqueID);
					Owner.View.RemoveFixture(mysekaiUniqueID);
				}
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		private bool IsRemoveTarget(FixtureController fixtureController)
		{
			if (fixtureController != null)
			{
				if (!MysekaiFixtureUtility.IsRoad(fixtureController.FixtureId))
				{
					return false;
				}
				return fixtureController.CanCleanUp();
			}
			return false;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateDummy()
		{
			SiteLayoutEditor owner = Owner;
			RoadTargetData targetData = EditModel.TargetData;
			return await owner.View.CreateDummy(targetData.FixtureID, targetData.ColorID);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateRoad()
		{
			SiteLayoutEditor owner = Owner;
			RoadEditModel roadEditModel = EditModel;
			RoadTargetData targetData = roadEditModel.TargetData;
			return await owner.View.CreateFixture(targetData.FixtureID, targetData.ColorID, roadEditModel.LayoutType);
		}

		public void UpdateTileData(FixtureController target)
		{
			SiteLayoutEditor owner = Owner;
			owner.Model.AddJointData(owner.LayoutType, target.FixtureId, target.UId, target.LayoutData);
			RegisterLayoutCheckCallback();
		}

		public void RemoveOldRoad(FixtureController target)
		{
			SiteLayoutEditor owner = Owner;
			GridData gridData = owner.Model.GetGridData(owner.LayoutType);
			if (gridData != null && !gridData.GetTileData(target.LayoutData.Min).IsNull)
			{
				RemoveAroundTargetTileData(CreateRemoveTargetList(gridData, target.LayoutData.Min, target));
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> CreateRemoveTargetList(GridData gridData, GridPosition min, FixtureController target)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();
			FixtureLayoutData layoutData = target.LayoutData;
			global::UnityEngine.Vector3Int vector3Int = layoutData.GridSize;
			byte b = (byte)vector3Int.z;
			byte b2 = (byte)vector3Int.x;
			GridSize gridSize = layoutData.GridSize;
			if (b2 != 0)
			{
				int num = 0;
				while (true)
				{
					if (b != 0)
					{
						int num2 = 0;
						while (true)
						{
							GridPosition gridPosition = default;
							TileData tileData = gridData.GetTileData(min + new GridPosition(num, 0, num2));
							if (tileData.IsJointExists)
							{
								foreach (MysekaiUniqueID jointFixtureUID in tileData.JointFixtureUIDs)
								{
									FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(jointFixtureUID);
									if (fixture != null && !(fixture.UId == target.UId) && (fixture.FixtureId != target.FixtureId || !(fixture.Center != min)) && !list.Contains(fixture))
									{
										list.Add(fixture);
									}
								}
							}
							if (num2 + 1 == b)
							{
								break;
							}
							num2++;
						}
					}
					if (num + 1 == b2)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private void RemoveAroundTargetTileData(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> targetList)
		{
			SiteLayoutEditor owner = Owner;
			GridData gridData = owner.Model.GetGridData(owner.LayoutType);
			if (gridData == null)
			{
				return;
			}
			foreach (FixtureController target in targetList)
			{
				gridData.RemoveJointData(target.LayoutData.Min, target.LayoutData.GridSize, target.UId);
				Owner.View.RemoveFixture(target.UId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.RemoveSiteLayoutedData(target);
			}
		}

		public void RemovePutData(GridPosition center, global::UnityEngine.Vector3Int size, MysekaiUniqueID uid, int fixtureId)
		{
			SiteLayoutEditor owner = Owner;
			if (owner.Model.GetGridData(owner.LayoutType).FixtureUIDList.Contains(uid))
			{
				SiteLayoutEditor owner2 = Owner;
				owner2.Model.RemoveJointData(owner2.LayoutType, center, size, uid);
			}
		}

		public bool CanPutRoad(FixtureLayoutData layout, int fixtureId, bool simulate)
		{
			global::UnityEngine.Vector3Int vector3Int = layout.GridSize;
			byte b = (byte)vector3Int.z;
			byte b2 = (byte)vector3Int.x;
			byte b3 = (byte)vector3Int.y;
			if (b2 != 0)
			{
				GridPosition min = layout.Min;
				GridPosition gridPosition = default;
				int num = 0;
				while (true)
				{
					if (b != 0)
					{
						int num2 = 0;
						while (true)
						{
							gridPosition = new GridPosition(num + min.X, 0, num2 + min.Z);
							SiteLayoutEditor owner = Owner;
							MysekaiSiteModel model = owner.Model;
							if (model == null)
							{
								throw new global::System.NullReferenceException();
							}
							TileData tileData = model.GetTileData(owner.LayoutType, gridPosition);
							if (!tileData.IsNull)
							{
								if (tileData.IsJointExists)
								{
									if (layout.Center == gridPosition && tileData.Center == gridPosition)
									{
										return false;
									}
									foreach (MysekaiUniqueID jointFixtureUID in tileData.JointFixtureUIDs)
									{
										FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(jointFixtureUID);
										if (global::CP.GameObjectUtility.IsNull(fixture) || fixture.FixtureId == fixtureId)
										{
											continue;
										}
										return false;
									}
								}
								if (num2 + 1 == b)
								{
									break;
								}
								num2++;
								continue;
							}
							return false;
						}
					}
					if (num + 1 == b2)
					{
						break;
					}
					num++;
				}
				if (!simulate)
				{
					return true;
				}
				int num3 = 0;
				while (true)
				{
					if (b != 0)
					{
						int num4 = 0;
						while (true)
						{
							GridPosition gridPosition2 = default;
							gridPosition2 = new GridPosition(num3, 0, num4);
							GridPosition check = min + gridPosition2;
							if (global::System.Linq.Enumerable.Any((global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureLayoutData>)EditModel.SelectedTileList, (FixtureLayoutData data) => data.IsInGrid(check)))
							{
								return false;
							}
							if (b == num4 + 1)
							{
								break;
							}
							num4++;
						}
					}
					if (num3 + 1 == b2)
					{
						break;
					}
					num3++;
				}
				return true;
			}
			return true;
		}

		public bool CanPutRoad(FixtureLayoutData layout, int fixtureId, MysekaiUniqueID ignoreUid)
		{
			global::UnityEngine.Vector3Int vector3Int = layout.GridSize;
			byte b = (byte)vector3Int.z;
			byte b2 = (byte)vector3Int.x;
			byte b3 = (byte)vector3Int.y;
			if (b2 != 0)
			{
				GridPosition min = layout.Min;
				GridPosition gridPosition = default;
				int num = 0;
				while (true)
				{
					if (b != 0)
					{
						int num2 = 0;
						while (true)
						{
							gridPosition = new GridPosition(num + min.X, 0, num2 + min.Z);
							SiteLayoutEditor owner = Owner;
							MysekaiSiteModel model = owner.Model;
							if (model == null)
							{
								throw new global::System.NullReferenceException();
							}
							TileData tileData = model.GetTileData(owner.LayoutType, gridPosition);
							if (!tileData.IsNull)
							{
								if (tileData.IsJointExists)
								{
									if (layout.Center == gridPosition && tileData.Center == gridPosition)
									{
										if (!(tileData.UId == ignoreUid))
										{
											return false;
										}
									}
									else
									{
										foreach (MysekaiUniqueID jointFixtureUID in tileData.JointFixtureUIDs)
										{
											FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(jointFixtureUID);
											if (global::CP.GameObjectUtility.IsNull(fixture) || fixture.FixtureId == fixtureId)
											{
												continue;
											}
											return false;
										}
									}
								}
								if (num2 + 1 == b)
								{
									break;
								}
								num2++;
								continue;
							}
							return false;
						}
					}
					if (num + 1 == b2)
					{
						break;
					}
					num++;
				}
				return true;
			}
			return true;
		}

		public override void SelectFixture(FixtureController fixture)
		{
			LayoutEditData editTarget = EditTarget;
			if (editTarget != null)
			{
				if (editTarget.Fixture.UId == fixture.UId)
				{
					return;
				}
				UnSelectFixture();
			}
			else
			{
				UnSelectFixture();
			}
			EditTarget = new LayoutEditData(fixture.GetGridPosition(), fixture.FixtureDirection, fixture);
			SetFocus(Owner.LayoutType, canPlaceFixture: true, fixture);
			fixture.PlayScaleAnimation();
		}

		public override async global::Cysharp.Threading.Tasks.UniTask OnClickFixtureSelectCell(FixtureSelectorEventData eventData, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			UnSelectFixture();
			RoadEditModel roadEditModel = EditModel;
			int fixtureId = eventData.FixtureId;
			roadEditModel.SetTargetData(new RoadTargetData(gridSize: eventData.MasterFixture.GridSize, fixtureId: fixtureId, colorId: eventData.TextureId));
			Owner.TutorialGuideController.SetupGuild(eventData.FixtureId);
			if (MysekaiTutorialManager.IsTutorial)
			{
				await Owner.TutorialGuideController.ShowTutorialGuideFixture(eventData.FixtureId);
				Owner.TutorialGuideController.UpdateGuideStatus();
				if (Owner.TutorialGuideController.IsTutorialNavigation())
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.SetLock(isLock: true);
					SiteLayoutEditor owner = Owner;
					MysekaiSiteView view = owner.View;
					owner.TutorialGuideController.PublishTapNavigation(view.transform.position);
				}
				else
				{
					SiteLayoutEditor owner2 = Owner;
					MysekaiSiteView view2 = owner2.View;
					owner2.TutorialGuideController.PublishForcusCamera(view2.transform.position);
				}
			}
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public override void OnPushLayoutCheckButton()
		{
			_subStateMachine.GetCurrentIRoadEditState()?.OnPushLayoutCheckButton();
		}

		public override void OnClickDecideButton()
		{
			_subStateMachine.GetCurrentIRoadEditState()?.OnClickDecideButton();
		}

		public override void OnClickCancelButton()
		{
			_subStateMachine.GetCurrentIRoadEditState()?.OnClickCancelButton();
			if (MysekaiTutorialManager.IsTutorial && Owner.TutorialGuideController.IsTutorialNavigation())
			{
				EditModel.SetTargetData(null);
				Owner.TutorialGuideController.RemoveGuideFixture();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.SetLock(isLock: false);
			}
		}

		private void OnReceiveChangeMultiPutEditModeEvent(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is ChangeSubEditTypeEventData)
			{
				ChangeSubEditTypeEventData changeSubEditTypeEventData = eventDataBase as ChangeSubEditTypeEventData;
				RoadEditModel roadEditModel = EditModel;
				SubEditType next = changeSubEditTypeEventData.Next;
				roadEditModel.IsSelectMode = next == SubEditType.Select;
				_subStateMachine.ChangeTo(next);
			}
		}

		public override void RemoveFixture()
		{
			UnSelectFixture();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData> list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)EditModel.PlanningDataList;
			if (list == null || !global::System.Linq.Enumerable.Any(list))
			{
				return;
			}
			foreach (LayoutPlanningData item in (global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.LayoutPlanningData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)EditModel.PlanningDataList)
			{
				if (global::CP.GameObjectUtility.IsNull(item.Fixture))
				{
					return;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.RemoveSiteLayoutedData(item.Fixture);
				SiteLayoutEditor owner = Owner;
				FixtureController fixture = item.Fixture;
				owner.Model.RemoveJointData(owner.LayoutType, item.StartPosition, fixture.LayoutData.GridSize, item.Fixture.UId);
				SiteLayoutEditor owner2 = Owner;
				FixtureController fixture2 = item.Fixture;
				owner2.View.RemoveFixture(fixture2.UId);
			}
			SetFocus(Owner.LayoutType, canPlaceFixture: true);
			RemovePlannedData();
			SiteLayoutUtility.UpdateConnectRoad(Owner.Model.SiteId);
			UnSelectFixture();
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.None);
			RegisterLayoutCheckCallback();
			ChangeSubState((SubEditType)((EditModel.IsSelectMode ? 1u : 0u) << 1));
		}

		public override void RemoveFixtureAll()
		{
			UnSelectFixture();
			RemoveFixtureList();
			SetFocus(MysekaiLayoutType.road, canPlaceFixture: true);
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.None);
			RegisterLayoutCheckCallback();
			ChangeSubState((SubEditType)((EditModel.IsSelectMode ? 1u : 0u) << 1));
		}

		private void HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType setType)
		{
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, setType);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
		}

		protected override void OnTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			_subStateMachine.GetCurrentIRoadEditState()?.OnTap(eventData, ray);
		}

		protected override void OnLongTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			_subStateMachine.GetCurrentIRoadEditState()?.OnLongTap(eventData, ray);
		}

		protected override void OnDragStart(global::UnityEngine.Ray ray)
		{
			_subStateMachine.GetCurrentIRoadEditState()?.OnDragStart(ray);
		}

		protected override void OnDrag(global::UnityEngine.Ray ray, GestureEventData data)
		{
			_subStateMachine.GetCurrentIRoadEditState()?.OnDrag(ray);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiRoadDrawManager>.Instance.RefreshRoadMatrix();
		}

		protected override void OnDragEnd(global::UnityEngine.Ray ray)
		{
			_subStateMachine.GetCurrentIRoadEditState()?.OnDragEnd(ray);
		}

		protected override void OnReceivePinchInOutEventData(GestureEventData data)
		{
			_subStateMachine.GetCurrentIRoadEditState()?.OnReceivePinchInOutEventData(data);
		}

		protected override void OnReceiveDuoDragEventData(GestureEventData data)
		{
			_subStateMachine.GetCurrentIRoadEditState()?.OnReceiveDuoDragEventData(data);
		}

		protected override void OnReceiveDuoTapEventData(GestureEventData data)
		{
			_subStateMachine.GetCurrentIRoadEditState()?.OnReceiveDuoTapEventData(data);
		}

		private void OnReceiveSwitchFixtureActiveStatusEvent(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is SwitchFixtureActiveStatusEventData && eventDataBase is SwitchFixtureActiveStatusEventData switchFixtureActiveStatusEventData)
			{
				SiteLayoutEditor owner = Owner;
				if (switchFixtureActiveStatusEventData.IsActive)
				{
					owner.ToggleOnShowFixture(global::Sekai.MysekaiFixtureHandleType.road);
				}
				else
				{
					owner.ToggleOffShowFixture(global::Sekai.MysekaiFixtureHandleType.road);
				}
			}
		}

		public GridData GetGridData()
		{
			SiteLayoutEditor owner = Owner;
			return owner.Model.GetGridData(owner.LayoutType);
		}

		public void UpdateConnectRoad()
		{
			SiteLayoutUtility.UpdateConnectRoad(Owner.Model.SiteId);
		}

		public void UpdatePlacedRoadList()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();
			SiteLayoutEditor owner = Owner;
			foreach (MysekaiUniqueID placedFixtureUniqueId in owner.Model.GetPlacedFixtureUniqueIdList(owner.LayoutType))
			{
				FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(placedFixtureUniqueId);
				if (fixture != null && MysekaiFixtureUtility.IsRoad(fixture.FixtureId))
				{
					fixture.SetVisible(visible: true);
					list.Add(fixture);
				}
			}
			EditView.SetPlacedRoadList(list);
		}

		public void UpdateConnectPreview()
		{
			EditModel.PlanningGridData.RemoveAllTileData();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>(((global::System.Collections.Generic.List<global::Sekai.Mysekai.LayoutPlanningData>)EditModel.PlanningDataList).Select((LayoutPlanningData x) => x.Fixture));
			foreach (FixtureController placedPutRoad in EditView.PlacedPutRoadList)
			{
				if (!list.Contains(placedPutRoad))
				{
					placedPutRoad.ViewObject.SetActive(value: true);
					RoadEditModel roadEditModel = EditModel;
					int fixtureId = placedPutRoad.FixtureId;
					MysekaiUniqueID uId = placedPutRoad.UId;
					FixtureLayoutData layoutData = placedPutRoad.LayoutData;
					roadEditModel.PlanningGridData.AddJointData(fixtureId, uId, layoutData);
				}
			}
			foreach (FixtureController item in list)
			{
				if (item.ViewObject.activeSelf && CanPutRoad(item.LayoutData, item.FixtureId, item.UId))
				{
					RemovePreviewFixture(item);
					RoadEditModel roadEditModel2 = EditModel;
					int fixtureId2 = item.FixtureId;
					MysekaiUniqueID uId2 = item.UId;
					FixtureLayoutData layoutData2 = item.LayoutData;
					roadEditModel2.PlanningGridData.AddJointData(fixtureId2, uId2, layoutData2);
					item.ViewObject.SetActive(value: true);
				}
			}
			list.AddRange(EditView.PlacedPutRoadList.Where((FixtureController x) => x.ViewObject.activeSelf).ToList());
			SiteLayoutUtility.UpdateConnectRoad(EditModel.PlanningGridData, list);
		}

		private void RemovePreviewFixture(FixtureController target)
		{
			GridPosition center = target.Center;
			TileData tileData = EditModel.PlanningGridData.GetTileData(center);
			if (tileData.IsExists && !(tileData.Center != center))
			{
				MysekaiUniqueID uId = tileData.UId;
				if (!(uId == target.UId))
				{
					EditView.HidePlacedFixture(uId);
					EditModel.RemovePreviewJointData(target.LayoutData.Min, target.LayoutData.GridSize, target.UId);
				}
			}
		}

		private void OnRotationCameraAction(MysekaiEventDataBase obj)
		{
			if (obj != null && obj is global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData)
			{
				global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData onPushCameraRotationButtonEventData = obj as global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData;
				_subStateMachine.GetCurrentIRoadEditState()?.OnClickCameraRotationButton();
			}
		}

		public void RemoveOverlapRoad()
		{
			foreach (FixtureController placedPutRoad in EditView.PlacedPutRoadList)
			{
				if (SiteLayoutUtility.IsOverlapJointObject(size: placedPutRoad.GridSizeOrigin, gridData: GetGridData(), min: placedPutRoad.LayoutData.Min, targetUid: placedPutRoad.UId, fixtureId: placedPutRoad.FixtureId))
				{
					SiteLayoutEditor owner = Owner;
					owner.Model.RemoveTileData(owner.LayoutType, placedPutRoad.UId);
					Owner.View.RemoveFixture(placedPutRoad.UId);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.RemoveSiteLayoutedData(placedPutRoad);
				}
			}
		}
	}
}
