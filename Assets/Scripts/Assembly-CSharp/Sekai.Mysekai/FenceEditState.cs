using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.FSM;
using Sekai.Mysekai.Event;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FenceEditState : LayoutEditorStateBase, global::Sekai.FSM.IState
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass45_0
		{
			public Direction prevDir;

			public FixtureController fixtureController;

			public FenceEditState _003C_003E4__this;
		}

		private FenceEditStateMachine _subStateMachine;

		public FenceEditView EditorView { get; private set; } = new FenceEditView();

		public FenceEditModel EditorModel { get; private set; } = new FenceEditModel();

		public LayoutEditData SelectedTarget => EditTarget;

		public global::Sekai.MysekaiSiteType SiteType => Owner.Model.SiteType;

		public TutorialGuideController TutorialGuideController => Owner.TutorialGuideController;

		public FenceEditState(SiteLayoutEditor controller)
			: base(controller)
		{
			_subStateMachine = new FenceEditStateMachine(this);
		}

		public void OnEnter()
		{
			Owner.ChangeLayoutType(MysekaiLayoutType.floor);
			EditorModel.ChangeLayoutType(MysekaiLayoutType.floor);
			UnSelectFixture();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.SwitchFixtureActiveStatus, OnReceiveSwitchFixtureActiveStatusEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeSubEditType, OnReceiveChangeMultiPutEditModeEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.RotateCamera, OnRotationCameraAction);
			ChangeEditLayoutEventData eventData = new ChangeEditLayoutEventData(MysekaiLayoutType.floor);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeLayoutType, eventData);
			_subStateMachine.ChangeTo(SubEditType.Planning);
			EditorModel.ClearTargetData();
			GridData gridData = GetGridData();
			GridData planningGridData = EditorModel.PlanningGridData;
			global::UnityEngine.Vector3Int tileCount = gridData.TileCount;
			MysekaiLayoutType layoutType = gridData.LayoutType;
			global::UnityEngine.Vector3Int size = tileCount;
			size.y = 1;
			planningGridData.SetupGridData(layoutType, size);
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.None);
		}

		public void OnExit()
		{
			_subStateMachine.Exit();
			EditorModel.SetTargetData(null);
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
			SetFocus(MysekaiLayoutType.floor, canPlaceFixture: true);
		}

		public void ChangeSubState(SubEditType next)
		{
			_subStateMachine.ChangeTo(next);
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> GetFixturesWithoutFence()
		{
			return Owner.View.Fixtures.Where((FixtureController fixture) => !MysekaiFixtureUtility.IsFence(fixture.FixtureId));
		}

		protected override void SetupEditAction()
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.EditActionType, global::System.Action> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.Mysekai.EditActionType, global::System.Action>();
			dictionary.Add(EditActionType.Rotation, OnPushRotationButton);
			editActionList = dictionary;
		}

		public void SetEditTarget(FixtureController fixture)
		{
			EditTarget = new LayoutEditData(fixture.GetGridPosition(), fixture.FixtureDirection, fixture);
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

		public TileData GetTileData(GridPosition gridPosition)
		{
			SiteLayoutEditor owner = Owner;
			return owner.Model.GetTileData(owner.LayoutType, gridPosition);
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

		public override FixtureController GetTouchedFixture(global::UnityEngine.Ray ray)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RaycastHit> list = global::UnityEngine.Physics.RaycastAll(ray.origin, ray.direction, float.PositiveInfinity).ToList();
			list.Sort((global::UnityEngine.RaycastHit a, global::UnityEngine.RaycastHit b) => (!(((global::UnityEngine.RaycastHit)a).distance < ((global::UnityEngine.RaycastHit)b).distance)) ? 1 : (-1));
			FixtureController fixtureController = GetTouchedEditTarget(list);
			if (fixtureController == null)
			{
				using global::System.Collections.Generic.List<global::UnityEngine.RaycastHit>.Enumerator enumerator = list.GetEnumerator();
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
						fixtureController = EditorView.PlannedFixtureList.FirstOrDefault((FixtureController data) => data.UId == view.UniqueId);
						if (fixtureController != null)
						{
							break;
						}
						fixtureController = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(view.UniqueId);
						if (fixtureController != null && MysekaiFixtureUtility.IsFence(fixtureController.FixtureId))
						{
							break;
						}
					}
				}
			}
			return fixtureController;
		}

		private FixtureController GetTouchedEditTarget(global::System.Collections.Generic.List<global::UnityEngine.RaycastHit> result)
		{
			FixtureController result2;
			if (EditorModel.PlanningDataList.IsNullOrEmpty())
			{
				result2 = null;
			}
			else
			{
				using (global::System.Collections.Generic.List<global::UnityEngine.RaycastHit>.Enumerator enumerator = result.GetEnumerator())
				{
					int num;
					do
					{
						IL_0057:
						if (!enumerator.MoveNext())
						{
							result2 = null;
							break;
						}
						FixtureView component = enumerator.Current.collider.transform.parent.gameObject.GetComponent<FixtureView>();
						if (component == null)
						{
							goto IL_0057;
						}
						global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.LayoutPlanningData> enumerator2 = EditorModel.PlanningDataList.GetEnumerator();
						LayoutPlanningData current;
						global::System.Exception ex2;
						try
						{
							while (enumerator2.MoveNext())
							{
								current = enumerator2.Current;
								if (current.Fixture.UId == component.UniqueId)
								{
									goto IL_01ed;
								}
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							if (enumerator2 != null)
							{
								num = 0;
								result2 = null;
								goto IL_0275;
							}
							num = 0;
							result2 = null;
							goto IL_0284;
						}
						if (enumerator2 != null)
						{
							ex2 = null;
							num = 3;
							result2 = null;
						}
						else
						{
							ex2 = null;
							num = 3;
							result2 = null;
							goto IL_0284;
						}
						IL_0275:
						enumerator2.Dispose();
						goto IL_0284;
						IL_01ed:
						result2 = current.Fixture;
						if (enumerator2 != null)
						{
							ex2 = null;
							num = 7;
							goto IL_0275;
						}
						ex2 = null;
						num = 7;
						IL_0284:
						if (ex2 != null)
						{
							throw ex2;
						}
					}
					while (num == 3);
				}
			}
			return result2;
		}

		public override void SelectFixture(FixtureController fixtureController)
		{
			LayoutEditData editTarget = EditTarget;
			if (editTarget == null || editTarget.Fixture != fixtureController)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_pick_furniture");
				UnSelectFixture();
				EditTarget = new LayoutEditData(fixtureController.GetGridPosition(), fixtureController.FixtureDirection, fixtureController);
				LayoutEditEventData layoutEditEventData = new LayoutEditEventData(EditActionType.Select);
				layoutEditEventData.SetUID(fixtureController.UId);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, layoutEditEventData);
				SetFocus(Owner.LayoutType, canPlaceFixture: true, fixtureController);
				fixtureController.PlayScaleAnimation();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateDummy()
		{
			SiteLayoutEditor owner = Owner;
			FenceTargetData targetData = EditorModel.TargetData;
			return await owner.View.CreateDummy(targetData.FixtureID, targetData.ColorID);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFence()
		{
			SiteLayoutEditor owner = Owner;
			FenceEditModel fenceEditModel = EditorModel;
			FenceTargetData targetData = fenceEditModel.TargetData;
			return await owner.View.CreateFixture(targetData.FixtureID, targetData.ColorID, fenceEditModel.LayoutType);
		}

		public void RemoveOldFence(FixtureController target)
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

		private bool IsRemoveTarget(FixtureController fixture)
		{
			if (fixture != null)
			{
				if (!MysekaiFixtureUtility.IsFence(fixture.FixtureId))
				{
					return false;
				}
				return fixture.CanCleanUp();
			}
			return false;
		}

		public bool CanPutFence(FixtureLayoutData layout, int fixtureId, bool simulate)
		{
			global::UnityEngine.Vector3Int vector3Int = layout.GridSize;
			if (vector3Int.x >= 1)
			{
				GridPosition min = layout.Min;
				int num = 0;
				while (true)
				{
					if (vector3Int.z >= 1)
					{
						int num2 = 0;
						while (true)
						{
							GridPosition gridPosition = default;
							GridPosition gridPosition2 = min + new GridPosition(num, 0, num2);
							SiteLayoutEditor owner = Owner;
							TileData tileData = owner.Model.GetTileData(owner.LayoutType, gridPosition2);
							if (!tileData.IsNull)
							{
								if (tileData.IsExists && !MysekaiFixtureUtility.IsFence(tileData.FixtureId))
								{
									return false;
								}
								if (tileData.IsJointExists)
								{
									if (layout.Center == gridPosition2 && tileData.Center == gridPosition2)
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
								if (num2 + 1 == vector3Int.z)
								{
									break;
								}
								num2++;
								continue;
							}
							return false;
						}
					}
					if (num + 1 == vector3Int.x)
					{
						break;
					}
					num++;
				}
				if (vector3Int.x < 1)
				{
					return true;
				}
				if (!simulate)
				{
					return true;
				}
				int num3 = 0;
				while (true)
				{
					if (vector3Int.z >= 1)
					{
						int num4 = 0;
						while (true)
						{
							GridPosition gridPosition3 = default;
							GridPosition check = min + new GridPosition(num3, 0, num4);
							if (EditorModel.SelectedTileList.Any((FixtureLayoutData data) => data.IsInGrid(check)))
							{
								return false;
							}
							if (vector3Int.z == num4 + 1)
							{
								break;
							}
							num4++;
						}
					}
					if (num3 + 1 == vector3Int.x)
					{
						break;
					}
					num3++;
				}
				return true;
			}
			return true;
		}

		private bool CanPutFence(FixtureLayoutData layout, int fixtureId, MysekaiUniqueID ignoreUid)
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
						sbyte num2 = min.Z;
						int num3 = b;
						int num4 = num2;
						while (true)
						{
							gridPosition = new GridPosition(num + min.X, 0, num4);
							SiteLayoutEditor owner = Owner;
							TileData tileData = owner.Model.GetTileData(owner.LayoutType, gridPosition);
							if (!tileData.IsNull)
							{
								if (tileData.IsExists)
								{
									if (!MysekaiFixtureUtility.IsFence(tileData.FixtureId))
									{
										return false;
									}
									if (tileData.UId == ignoreUid)
									{
										goto IL_028c;
									}
								}
								if (tileData.IsJointExists)
								{
									MysekaiUniqueID uid = tileData.JointFixtureUIDs.First();
									FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uid);
									if (fixture != null && fixture.FixtureId != fixtureId)
									{
										return false;
									}
								}
							}
							else
							{
								return false;
							}
							IL_028c:
							if (num3 == 1)
							{
								break;
							}
							num4++;
							num3 += -1;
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

		private void RemoveFixtureList()
		{
			SiteLayoutEditor owner = Owner;
			GridData gridData = owner.Model.GetGridData(owner.LayoutType);
			if (gridData == null)
			{
				return;
			}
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

		public void UpdateTileData(FixtureController target)
		{
			SiteLayoutEditor owner = Owner;
			owner.Model.AddJointData(owner.LayoutType, target.FixtureId, target.UId, target.LayoutData);
			RegisterLayoutCheckCallback();
		}

		public void RemovePutData(GridPosition center, global::UnityEngine.Vector3Int size, MysekaiUniqueID uid)
		{
			SiteLayoutEditor owner = Owner;
			GridData gridData = owner.Model.GetGridData(owner.LayoutType);
			if (gridData != null && gridData.FixtureUIDList.Contains(uid))
			{
				SiteLayoutEditor owner2 = Owner;
				owner2.Model.RemoveJointData(owner2.LayoutType, center, size, uid);
			}
		}

		public void RemovePlannedData()
		{
			EditorModel.ClearPlanningData();
			EditorView.ClearPlannedFixtureList();
		}

		public override void RemoveFixture()
		{
			UnSelectFixture();
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.LayoutPlanningData> planningDataList = EditorModel.PlanningDataList;
			if (planningDataList == null || !planningDataList.Any())
			{
				return;
			}
			foreach (LayoutPlanningData planningData in EditorModel.PlanningDataList)
			{
				if (global::CP.GameObjectUtility.IsNull(planningData.Fixture))
				{
					return;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.RemoveSiteLayoutedData(planningData.Fixture);
				SiteLayoutEditor owner = Owner;
				FixtureController fixture = planningData.Fixture;
				owner.Model.RemoveJointData(owner.LayoutType, planningData.StartPosition, fixture.LayoutData.GridSize, planningData.Fixture.UId);
				SiteLayoutEditor owner2 = Owner;
				FixtureController fixture2 = planningData.Fixture;
				owner2.View.RemoveFixture(fixture2.UId);
			}
			SetFocus(Owner.LayoutType, canPlaceFixture: true);
			RemovePlannedData();
			UpdateConnectFence();
			UnSelectFixture();
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.None);
			RegisterLayoutCheckCallback();
			ChangeSubState((SubEditType)((EditorModel.IsSelectMode ? 1u : 0u) << 1));
		}

		public override void RemoveFixtureAll()
		{
			UnSelectFixture();
			RemoveFixtureList();
			SetFocus(Owner.LayoutType, canPlaceFixture: true);
			HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType.None);
			RegisterLayoutCheckCallback();
			ChangeSubState((SubEditType)((EditorModel.IsSelectMode ? 1u : 0u) << 1));
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.RefreshFenceMatrix(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture());
		}

		private void HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType setType)
		{
			UpdateEditActionSelectorEventData eventData = new UpdateEditActionSelectorEventData(global::UnityEngine.Vector3.zero, ActionSelectorVisibility.Hidden, setType);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateEditActionSelector, eventData);
		}

		private void OnPushRotationButton()
		{
			if (global::CP.GameObjectUtility.IsNull(EditTarget) || global::CP.GameObjectUtility.IsNull(EditTarget.Fixture))
			{
				return;
			}
			FixtureController fixtureController = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(EditTarget.Fixture.UId);
			Direction fixtureDirection = fixtureController.FixtureDirection;
			_003C_003Ec__DisplayClass45_0 obj = new _003C_003Ec__DisplayClass45_0
			{
				prevDir = fixtureDirection,
				fixtureController = fixtureController,
				_003C_003E4__this = this
			};
			while (true)
			{
				fixtureController.RotationSquareToRight();
				if (_003COnPushRotationButton_003Eg__IsRotationEnd_007C45_0(ref obj))
				{
					break;
				}
				if (obj.fixtureController == null)
				{
					throw new global::System.NullReferenceException();
				}
				fixtureController = obj.fixtureController;
			}
			SetFocus(Owner.LayoutType, canPlaceFixture: true, obj.fixtureController);
			UpdateConnectPreview();
		}

		protected override void OnTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			_subStateMachine.GetCurrentIFenceEditState()?.OnTap(eventData, ray);
		}

		protected override void OnLongTap(GestureEventData eventData, global::UnityEngine.Ray ray)
		{
			_subStateMachine.GetCurrentIFenceEditState()?.OnLongTap(eventData, ray);
		}

		protected override void OnDragStart(global::UnityEngine.Ray ray)
		{
			if (!(GetSelectTile(ray) == GridPosition.INVALID_VALUE))
			{
				_subStateMachine.GetCurrentIFenceEditState()?.OnDragStart(ray);
			}
		}

		protected override void OnDrag(global::UnityEngine.Ray ray, GestureEventData data)
		{
			_subStateMachine.GetCurrentIFenceEditState()?.OnDrag(ray);
		}

		protected override void OnDragEnd(global::UnityEngine.Ray ray)
		{
			_subStateMachine.GetCurrentIFenceEditState()?.OnDragEnd(ray);
		}

		protected override void OnReceivePinchInOutEventData(GestureEventData data)
		{
			_subStateMachine.GetCurrentIFenceEditState()?.OnReceivePinchInOutEventData(data);
		}

		protected override void OnReceiveDuoDragEventData(GestureEventData data)
		{
			_subStateMachine.GetCurrentIFenceEditState()?.OnReceiveDuoDragEventData(data);
		}

		protected override void OnReceiveDuoTapEventData(GestureEventData data)
		{
			_subStateMachine.GetCurrentIFenceEditState()?.OnReceiveDuoTapEventData(data);
		}

		public override async global::Cysharp.Threading.Tasks.UniTask OnClickFixtureSelectCell(FixtureSelectorEventData eventData, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			UnSelectFixture();
			FenceEditModel fenceEditModel = EditorModel;
			int fixtureId = eventData.FixtureId;
			fenceEditModel.SetTargetData(new FenceTargetData(gridSize: eventData.MasterFixture.GridSize, fixtureId: fixtureId, colorId: eventData.TextureId));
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
			_subStateMachine.GetCurrentIFenceEditState()?.OnPushLayoutCheckButton();
		}

		public override void OnClickDecideButton()
		{
			_subStateMachine.GetCurrentIFenceEditState()?.OnClickDecideButton();
		}

		public override void OnClickCancelButton()
		{
			_subStateMachine.GetCurrentIFenceEditState()?.OnClickCancelButton();
			if (MysekaiTutorialManager.IsTutorial)
			{
				EditorModel.ClearTargetData();
				Owner.TutorialGuideController.RemoveGuideFixture();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.SetLock(isLock: false);
			}
		}

		private void OnReceiveChangeMultiPutEditModeEvent(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is ChangeSubEditTypeEventData)
			{
				ChangeSubEditTypeEventData changeSubEditTypeEventData = eventDataBase as ChangeSubEditTypeEventData;
				FenceEditModel fenceEditModel = EditorModel;
				SubEditType next = changeSubEditTypeEventData.Next;
				fenceEditModel.IsSelectMode = next == SubEditType.Select;
				_subStateMachine.ChangeTo(next);
			}
		}

		private void OnReceiveSwitchFixtureActiveStatusEvent(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is SwitchFixtureActiveStatusEventData && eventDataBase is SwitchFixtureActiveStatusEventData switchFixtureActiveStatusEventData)
			{
				SiteLayoutEditor owner = Owner;
				if (switchFixtureActiveStatusEventData.IsActive)
				{
					owner.ToggleOnShowFixture(global::Sekai.MysekaiFixtureHandleType.fence);
				}
				else
				{
					owner.ToggleOffShowFixture(global::Sekai.MysekaiFixtureHandleType.fence);
				}
			}
		}

		public GridData GetGridData()
		{
			SiteLayoutEditor owner = Owner;
			return owner.Model.GetGridData(owner.LayoutType);
		}

		public void UpdateConnectFence()
		{
			SiteLayoutUtility.UpdateConnectFence(Owner.Model.SiteId);
		}

		public void UpdatePlacedFenceList()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>();
			SiteLayoutEditor owner = Owner;
			foreach (MysekaiUniqueID placedFixtureUniqueId in owner.Model.GetPlacedFixtureUniqueIdList(owner.LayoutType))
			{
				FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(placedFixtureUniqueId);
				if (fixture != null && MysekaiFixtureUtility.IsFence(fixture.FixtureId))
				{
					fixture.SetVisible(visible: true);
					list.Add(fixture);
				}
			}
			EditorView.SetPlacedFenceList(list);
		}

		public void UpdateConnectPreview()
		{
			EditorModel.ClearPlanningGridData();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController>(EditorModel.PlanningDataList.Select((LayoutPlanningData x) => x.Fixture));
			foreach (FixtureController placedPutFence in EditorView.PlacedPutFenceList)
			{
				if (!list.Contains(placedPutFence))
				{
					placedPutFence.ViewObject.SetActive(value: true);
					EditorModel.AddJointData(placedPutFence.FixtureId, placedPutFence.UId, placedPutFence.LayoutData);
				}
			}
			foreach (FixtureController item in list)
			{
				if (item.ViewObject.activeSelf && CanPutFence(item.LayoutData, item.FixtureId, item.UId))
				{
					RemovePreviewFixture(item);
					EditorModel.AddJointData(item.FixtureId, item.UId, item.LayoutData);
					item.ViewObject.SetActive(value: true);
				}
			}
			list.AddRange(EditorView.PlacedPutFenceList.Where((FixtureController x) => x.ViewObject.activeSelf).ToList());
			SiteLayoutUtility.UpdateConnectFence(EditorModel.PlanningGridData, list);
		}

		private void RemovePreviewFixture(FixtureController target)
		{
			GridPosition center = target.Center;
			TileData tileData = EditorModel.PlanningGridData.GetTileData(center);
			if (tileData.IsExists && !(tileData.Center != center))
			{
				MysekaiUniqueID uId = tileData.UId;
				if (!(uId == target.UId))
				{
					EditorView.HidePlacedFixture(uId);
					EditorModel.RemovePreviewJointData(target.LayoutData.Min, target.LayoutData.GridSize, uId);
				}
			}
		}

		private void OnRotationCameraAction(MysekaiEventDataBase obj)
		{
			if (obj != null && obj is global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData)
			{
				global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData onPushCameraRotationButtonEventData = obj as global::Sekai.Mysekai.Event.OnPushCameraRotationButtonEventData;
				_subStateMachine.GetCurrentIFenceEditState()?.OnClickCameraRotationButton();
			}
		}

		public void RemoveOverlapFence()
		{
			foreach (FixtureController placedPutFence in EditorView.PlacedPutFenceList)
			{
				if (SiteLayoutUtility.IsOverlapJointObject(size: placedPutFence.GridSizeOrigin, gridData: GetGridData(), min: placedPutFence.LayoutData.Min, targetUid: placedPutFence.UId, fixtureId: placedPutFence.FixtureId))
				{
					SiteLayoutEditor owner = Owner;
					owner.Model.RemoveTileData(owner.LayoutType, placedPutFence.UId);
					Owner.View.RemoveFixture(placedPutFence.UId);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.RemoveSiteLayoutedData(placedPutFence);
				}
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private bool _003COnPushRotationButton_003Eg__IsRotationEnd_007C45_0(ref _003C_003Ec__DisplayClass45_0 P_0)
		{
			FixtureController fixtureController = P_0.fixtureController;
			if (P_0.prevDir == fixtureController.FixtureDirection)
			{
				return true;
			}
			SiteLayoutEditor owner = Owner;
			return SiteLayoutUtility.CanPutFloor(owner.LayoutType, P_0.fixtureController, owner);
		}
	}
}
