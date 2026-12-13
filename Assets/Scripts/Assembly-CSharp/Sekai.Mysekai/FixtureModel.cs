using System.Collections.Generic;
using System.Linq;
using CP;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class FixtureModel
	{
		private global::Sekai.MysekaiSystemFixtureType? _SystemFixtureType;

		public MysekaiUniqueID UId { get; private set; }

		public int FixtureId { get; private set; }

		public int ColorId { get; private set; }

		public int PutSoundId { get; private set; }

		public FixtureCustomData CustomData { get; private set; } = new FixtureCustomData();

		public FixtureColorDataCollection FixtureColorDataCollection { get; private set; }

		public FixtureLayoutData LayoutData { get; private set; }

		public global::Sekai.MysekaiFixtureType FixtureType { get; private set; } = global::Sekai.MysekaiFixtureType.normal;

		public global::Sekai.MysekaiSettableLayoutType SettableLayoutType { get; private set; }

		public global::Sekai.MysekaiFixturePutType FixturePutType { get; private set; } = global::Sekai.MysekaiFixturePutType.none;

		public GimmickFixtureStateType GimmickFixtureStateType { get; private set; }

		public global::Sekai.MysekaiFixturePlayerActionType PlayerFixtureActionType { get; private set; }

		public bool IsGameCharacterAction { get; private set; }

		public global::Sekai.MysekaiSystemFixtureType? SystemFixtureType
		{
			get
			{
				return _SystemFixtureType;
			}
			private set
			{
				_SystemFixtureType = value;
			}
		}

		public global::Sekai.MysekaiFixtureHandleType FixtureHandleType { get; private set; } = global::Sekai.MysekaiFixtureHandleType.none;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.StackEnableData> _stackEnableData = new global::System.Collections.Generic.List<global::Sekai.Mysekai.StackEnableData>();

		public global::Sekai.MysekaiSiteType LocatedSiteType { get; private set; }

		public float StackHeight => StackData?.Height ?? 0f;

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.StackEnableData> StackEnableData => _stackEnableData;

		private FixtureStackData StackData { get; set; }

		private GridAreaData MotionArea { get; set; }

		private GridAreaData CutsceneArea { get; set; }

		private GridAreaData AddUsingGrid { get; set; }

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData> PlayerTimelineLocates { get; private set; }

		public global::System.Collections.Generic.Dictionary<int, bool> ActionSlots { get; private set; } = new global::System.Collections.Generic.Dictionary<int, bool>();

		public string AssetBundleName { get; private set; }

		public bool IsMotionAreaOverlap => MotionArea.IsOverlap;

		public bool IsCutsceneAreaOverlap => CutsceneArea.IsOverlap;

		public bool IsCutsceneAreaWithinGrid { get; private set; } = true;

		public bool HasCutsceneArea { get; private set; }

		public void Setup(int fixtureId, int colorId, MysekaiUniqueID uId, MysekaiLayoutType layoutType, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint> viewActionPoints)
		{
			UId = uId;
			FixtureId = fixtureId;
			ColorId = colorId;
			CustomData.CustomFixtureId = 0;
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(FixtureId);
			FixtureType = masterFixture.FixtureType;
			global::Sekai.ApiData.MasterMysekaiSystemFixture masterSystemFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSystemFixture(masterFixture);
			global::Sekai.MysekaiSystemFixtureType? mysekaiSystemFixtureType2;
			if (masterSystemFixture != null)
			{
				global::Sekai.MysekaiSystemFixtureType mysekaiSystemFixtureType = masterSystemFixture.MysekaiSystemFixtureType;
				mysekaiSystemFixtureType2 = null;
				mysekaiSystemFixtureType2 = mysekaiSystemFixtureType;
			}
			else
			{
				mysekaiSystemFixtureType2 = null;
			}
			_SystemFixtureType = mysekaiSystemFixtureType2;
			SettableLayoutType = masterFixture.SettableLayoutType;
			FixturePutType = masterFixture.FixturePutType;
			PlayerFixtureActionType = masterFixture.FixturePlayerActionType;
			IsGameCharacterAction = masterFixture.isGameCharacterAction;
			FixtureHandleType = masterFixture.FixtureHandleType;
			PutSoundId = masterFixture.mysekaiFixturePutSoundId;
			LayoutData = new FixtureLayoutData(gridSize: masterFixture.GridSize, gridPosition: GridPosition.INVALID_VALUE, direction: Direction.Front, layoutType: layoutType);
			AssetBundleName = masterFixture.assetbundleName;
			SetupSlots(viewActionPoints);
			SetupPlayerTimelineLocateIndexes(viewActionPoints);
		}

		private void SetupPlayerTimelineLocateIndexes(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint> viewActionPoints)
		{
			if (PlayerFixtureActionType != global::Sekai.MysekaiFixturePlayerActionType.timeline)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixturePlayerTimeline> masterMysekaiFixturePlayerTimelines = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiFixturePlayerTimelines(FixtureId);
			if (masterMysekaiFixturePlayerTimelines.IsNullOrEmpty())
			{
				global::CP.LogUtility.LogError($"mysekaiFixtureIdのパラメータに{FixtureId}を紐づけたMysekaiFixturePlayerTimelinesが存在しません. マスタを確認してください.");
				return;
			}
			PlayerTimelineLocates = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixturePlayerActionLocateData>();
			for (int num = 0; num < viewActionPoints.Count; num++)
			{
				if (MysekaiTalkUtility.TryGenerateFixturePlayerActionLocateData(masterMysekaiFixturePlayerTimelines, viewActionPoints[num], num, out var data))
				{
					PlayerTimelineLocates.Add(data);
				}
			}
		}

		public void SetupCustom(int id, int customFixtureId, MysekaiUniqueID uId, MysekaiLayoutType layoutType)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(id);
			if (masterFixture != null)
			{
				UId = uId;
				FixtureId = id;
				ColorId = 1;
				CustomData.CustomFixtureId = customFixtureId;
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(customFixtureId);
				global::UnityEngine.Vector3Int gridSize;
				if (masterCustomFixture != null)
				{
					gridSize = masterCustomFixture.GridSize;
				}
				else
				{
					global::CP.LogUtility.LogError($"Id:{customFixtureId}のカスタム家具マスタが取得できませんでした。");
					gridSize = masterFixture.GridSize;
				}
				global::Sekai.MysekaiFixtureType fixtureType = masterFixture.FixtureType;
				_SystemFixtureType = null;
				FixtureType = fixtureType;
				SettableLayoutType = masterFixture.SettableLayoutType;
				FixturePutType = masterFixture.FixturePutType;
				PlayerFixtureActionType = masterFixture.FixturePlayerActionType;
				IsGameCharacterAction = masterFixture.isGameCharacterAction;
				AssetBundleName = masterFixture.assetbundleName;
				PutSoundId = masterFixture.mysekaiFixturePutSoundId;
				LayoutData = new FixtureLayoutData(GridPosition.INVALID_VALUE, gridSize, Direction.Front, layoutType);
			}
			else
			{
				global::CP.LogUtility.LogError($"Id:{id}の家具マスタが取得できませんでした。");
			}
		}

		public void SetupDummy(int id, int colorId)
		{
			UId = new MysekaiUniqueID();
			FixtureId = id;
			ColorId = colorId;
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(FixtureId);
			LayoutData = new FixtureLayoutData(gridSize: masterFixture.GridSize, gridPosition: GridPosition.INVALID_VALUE, direction: Direction.Front, layoutType: MysekaiLayoutType.none);
			FixturePutType = masterFixture.FixturePutType;
			FixtureHandleType = masterFixture.FixtureHandleType;
			AssetBundleName = masterFixture.assetbundleName;
		}

		public void AttachMeta(FixtureBundleMeta meta, FixtureColorDataCollection fixtureColorDataCollection)
		{
			StackData = new FixtureStackData(meta);
			FixtureColorDataCollection = fixtureColorDataCollection;
			SetupGridCountList(meta);
		}

		public void SetCenter(GridPosition grid)
		{
			LayoutData?.SetCenter(grid);
			CreateStackEnableData();
		}

		public void SetRotate(Direction direction)
		{
			LayoutData.SetRotate(direction);
			CreateStackEnableData();
		}

		public void RotationSquareToRight()
		{
			LayoutData.RotationSquareToRight();
			CreateStackEnableData();
		}

		public void SetCustomFixtureRotation(float rotation)
		{
			FixtureCustomData fixtureCustomData = CustomData;
			if (fixtureCustomData != null)
			{
				fixtureCustomData.Rotation = rotation;
			}
		}

		public void SetLocatedSiteType(global::Sekai.MysekaiSiteType siteType)
		{
			LocatedSiteType = siteType;
		}

		public global::UnityEngine.Vector3Int GetCurrentGridSize()
		{
			FixtureLayoutData fixtureLayoutData = LayoutData;
			if (fixtureLayoutData != null)
			{
				return fixtureLayoutData.GetCurrentGridSize();
			}
			global::CP.LogUtility.LogError("LayoutData is null");
			return global::UnityEngine.Vector3Int.one;
		}

		public GridBound GetBoundingBox()
		{
			FixtureLayoutData fixtureLayoutData = LayoutData;
			GridPosition min = fixtureLayoutData.Min;
			GridPosition max = fixtureLayoutData.Max;
			GridBound gridBound = default;
			return new GridBound(min, max);
		}

		public FieldPosition GetFieldPosition()
		{
			global::UnityEngine.Vector3 fieldPosition = LayoutData.GetFieldPosition();
			FieldPosition fieldPosition2 = default;
			return new FieldPosition(fieldPosition);
		}

		public void SetGimmickFixtureStateType(GimmickFixtureStateType type)
		{
			GimmickFixtureStateType = type;
		}

		private void CreateStackEnableData()
		{
			_stackEnableData.Clear();
			int rowCount = StackData.StackEnables.RowCount;
			int columnCount = StackData.StackEnables.ColumnCount;
			if (rowCount >= 1)
			{
				StackEnableData stackEnableData = default;
				int num = 0;
				while (true)
				{
					if (columnCount >= 1)
					{
						int num2 = 0;
						while (true)
						{
							GridPosition center = LayoutData.Center;
							int maxY = LayoutData.MaxY;
							GridPosition center2 = LayoutData.Center;
							GridPosition tilePos = default;
							tilePos = new GridPosition(0 - ((int)((uint)((columnCount + -1 >= 0) ? (columnCount + -1) : columnCount) >> 1 << 1) >> 1) + num2 + center.X, maxY, num + (0 - ((int)((uint)((rowCount + -1 >= 0) ? (rowCount + -1) : rowCount) >> 1 << 1) >> 1)) + center2.Z);
							stackEnableData = new StackEnableData(SiteLayoutUtility.AdjustRotatePosition(SiteLayoutUtility.CalculateRotatedPosition(tilePos, LayoutData.GetSquareMin(), LayoutData.Direction), LayoutData.GridSize, LayoutData.Direction), StackData.StackEnables[num, num2]);
							if (stackEnableData.IsEnable)
							{
								_stackEnableData.Add(stackEnableData);
							}
							if (columnCount == num2 + 1)
							{
								break;
							}
							num2++;
						}
					}
					if (num + 1 == rowCount)
					{
						break;
					}
					num++;
				}
			}
			_stackEnableData = (from tile in _stackEnableData
				orderby tile.TilePosition.X, tile.TilePosition.Z
				select tile).ToList();
		}

		private void SetupGridCountList(FixtureBundleMeta meta)
		{
			MotionArea = new GridAreaData();
			global::CP.D2Array<bool> motionArea = meta.motionArea;
			if (motionArea != null)
			{
				MotionArea.Setup(motionArea);
			}
			CutsceneArea = new GridAreaData();
			HasCutsceneArea = false;
			global::CP.D2Array<bool> cutsceneArea = meta.cutsceneArea;
			if (cutsceneArea != null)
			{
				CutsceneArea.Setup(cutsceneArea);
				HasCutsceneArea = true;
			}
			AddUsingGrid = new GridAreaData();
			global::CP.D2Array<bool> addUsingGrid = meta.AddUsingGrid;
			if (addUsingGrid != null)
			{
				AddUsingGrid.Setup(addUsingGrid);
			}
		}

		public GridAreaData GetCurrentMotionAreaGridList()
		{
			if (LayoutData != null)
			{
				return GetGridAreaDataWithCurrentRotation(MotionArea);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "LayoutDataがnullです");
			return null;
		}

		public GridAreaData GetCurrentCutsceneAreaGridList(bool isCenterZero = true)
		{
			if (LayoutData != null)
			{
				return GetGridAreaDataWithCurrentRotation(CutsceneArea, isCenterZero);
			}
			global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "LayoutDataがnullです");
			return null;
		}

		public GridAreaData GetCurrentAddUsingGridList()
		{
			if (LayoutData != null)
			{
				return GetGridAreaDataWithCurrentRotation(AddUsingGrid);
			}
			global::CP.LogUtility.LogError("LayoutData is null");
			return null;
		}

		private GridAreaData GetGridAreaDataWithCurrentRotation(GridAreaData gridAreaData, bool isCenterZero = true)
		{
			GridAreaData gridAreaData2;
			if (LayoutData != null)
			{
				gridAreaData2 = new GridAreaData(gridAreaData);
				gridAreaData2.Rotate(LayoutData.Direction, isCenterZero);
			}
			else
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "LayoutDataがnullです");
				gridAreaData2 = null;
			}
			return gridAreaData2;
		}

		private void SetupSlots(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureAttachPoint> viewActionPoints)
		{
			foreach (FixtureAttachPoint viewActionPoint in viewActionPoints)
			{
				if (MysekaiTalkUtility.TryParseActionPointNameToSlotId(viewActionPoint, out var slotId))
				{
					bool flag = ActionSlots.TryAdd(slotId, value: false);
				}
			}
		}

		public void UpdateMotionAreaOverlap(FixtureController fixtureController, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureController> otherFixtureList)
		{
			MotionArea.SetOverlapState(fixtureController.IsMotionAreaOverlapWith(otherFixtureList));
		}

		public void UpdateCutsceneAreaOverlap(FixtureController fixtureController, global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.FixtureController> otherFixtureList)
		{
			CutsceneArea.SetOverlapState(fixtureController.IsCutsceneAreaOverlapWith(otherFixtureList));
		}

		public void UpdateCutsceneAreaWithinGrid(GridData gridData)
		{
			IsCutsceneAreaWithinGrid = GetCurrentCutsceneAreaGridList(isCenterZero: false).GetInnerState(LayoutData, gridData);
		}

		public void AddStackFixtureUid(MysekaiUniqueID uid)
		{
			StackData?.AddStackFixtureUId(uid);
		}

		public void SetUnderFixtureUid(MysekaiUniqueID uid)
		{
			StackData?.SetUnderFixtureUId(uid);
		}

		public void RemoveStackFixtureUid(MysekaiUniqueID uid)
		{
			StackData?.RemoveStackFixtureUId(uid);
		}

		public void ClearStackFixtureUidList()
		{
			StackData?.ClearStackFixtureUIdList();
		}

		public void ClearUnderFixtureUid()
		{
			StackData?.SetUnderFixtureUId(null);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> GetStackFixtureUidList()
		{
			return StackData?.StackFixtureUIdList;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public MysekaiUniqueID GetUnderFixtureUid()
		{
			return StackData?.UnderFixtureUId;
		}

		public bool IsWithInGridPosition(GridPosition gridPosition)
		{
			if (LayoutData.Min.X <= gridPosition.X)
			{
				if (LayoutData.Max.X < gridPosition.X)
				{
					return false;
				}
				if (LayoutData.Min.Z > gridPosition.Z)
				{
					return false;
				}
				return LayoutData.Max.Z >= gridPosition.Z;
			}
			return false;
		}
	}
}
