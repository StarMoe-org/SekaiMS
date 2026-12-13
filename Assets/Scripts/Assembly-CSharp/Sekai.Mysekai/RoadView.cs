using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class RoadView : global::UnityEngine.MonoBehaviour
	{
		private static readonly RoadCell.NeighbourData[][] RoadSampleNeighbourData;

		private static readonly global::UnityEngine.Vector3[] RoadSamplePositions;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadViewData> _roadViewDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadViewData>();

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.RoadViewData> RoadViewDataList => _roadViewDataList;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::UnityEngine.Mesh RoadMesh { get; private set; }

		public void SetupRenderer(bool preview)
		{
			foreach (RoadViewData roadViewData in _roadViewDataList)
			{
				if (roadViewData == null)
				{
					continue;
				}
				RoadCell cell = roadViewData.Cell;
				if (!(cell == null))
				{
					cell.SetupRenderer(preview);
					if (RoadMesh is null)
					{
						RoadMesh = cell.Mesh;
					}
				}
			}
		}

		public void UpdateView(int fixtureId, GridData gridData, FixtureLayoutData layoutData)
		{
			RoadViewData roadViewData = _roadViewDataList.Find((RoadViewData data) => data.CellType == RoadCellType.Left_Down);
			RoadViewData roadViewData2 = _roadViewDataList.Find((RoadViewData data) => data.CellType == RoadCellType.Left_Up);
			RoadViewData roadViewData3 = _roadViewDataList.Find((RoadViewData data) => data.CellType == RoadCellType.Right_Down);
			RoadViewData roadViewData4 = _roadViewDataList.Find((RoadViewData data) => data.CellType == RoadCellType.Right_Up);
			GridPosition min = layoutData.Min;
			RoadCell cell = roadViewData.Cell;
			if (cell is null)
			{
				throw new global::System.NullReferenceException();
			}
			RoadCell.NeighbourData neighbourData = default;
			cell.UpdateView(new RoadCell.NeighbourData(new TileNeighbourData(min, fixtureId, gridData)));
			RoadCell cell2 = roadViewData2.Cell;
			GridPosition gridPosition = default;
			gridPosition = new GridPosition(min.X, 0, min.Z + 1);
			if (cell2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			RoadCell.NeighbourData neighbourData2 = default;
			cell2.UpdateView(new RoadCell.NeighbourData(new TileNeighbourData(gridPosition, fixtureId, gridData)));
			RoadCell cell3 = roadViewData3.Cell;
			GridPosition gridPosition2 = default;
			gridPosition2 = new GridPosition(min.X + 1, 0, min.Z);
			if (cell3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			RoadCell.NeighbourData neighbourData3 = default;
			cell3.UpdateView(new RoadCell.NeighbourData(new TileNeighbourData(gridPosition2, fixtureId, gridData)));
			RoadCell cell4 = roadViewData4.Cell;
			GridPosition gridPosition3 = default;
			gridPosition3 = new GridPosition(min.X + 1, 0, min.Z + 1);
			if (cell4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			RoadCell.NeighbourData neighbourData4 = default;
			cell4.UpdateView(new RoadCell.NeighbourData(new TileNeighbourData(gridPosition3, fixtureId, gridData)));
		}

		public void UpdateViewForPreview(int i)
		{
			RoadCell.NeighbourData[] roadSampleNeighbourData = GetRoadSampleNeighbourData(i);
			RoadViewData roadViewData = _roadViewDataList.Find((RoadViewData data) => data.CellType == RoadCellType.Left_Down);
			RoadViewData roadViewData2 = _roadViewDataList.Find((RoadViewData data) => data.CellType == RoadCellType.Left_Up);
			RoadViewData roadViewData3 = _roadViewDataList.Find((RoadViewData data) => data.CellType == RoadCellType.Right_Down);
			RoadViewData roadViewData4 = _roadViewDataList.Find((RoadViewData data) => data.CellType == RoadCellType.Right_Up);
			roadViewData.Cell.ChangeUseLocalPosition(use: true);
			roadViewData2.Cell.ChangeUseLocalPosition(use: true);
			roadViewData3.Cell.ChangeUseLocalPosition(use: true);
			roadViewData4.Cell.ChangeUseLocalPosition(use: true);
			if (roadSampleNeighbourData.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			RoadCell cell = roadViewData.Cell;
			if (cell is null)
			{
				throw new global::System.NullReferenceException();
			}
			cell.UpdateView(roadSampleNeighbourData[0]);
			if (1u >= (uint)roadSampleNeighbourData.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			RoadCell cell2 = roadViewData2.Cell;
			if (cell2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			cell2.UpdateView(roadSampleNeighbourData[1]);
			if (2u >= (uint)roadSampleNeighbourData.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			RoadCell cell3 = roadViewData3.Cell;
			if (cell3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			cell3.UpdateView(roadSampleNeighbourData[2]);
			if (3u >= (uint)roadSampleNeighbourData.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			RoadCell cell4 = roadViewData4.Cell;
			if (cell4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			cell4.UpdateView(roadSampleNeighbourData[3]);
			transform.localPosition = GetRoadSamplePosition(i);
		}

		private static RoadCell.NeighbourData[] GetRoadSampleNeighbourData(int index)
		{
			return RoadSampleNeighbourData[index];
		}

		private static global::UnityEngine.Vector3 GetRoadSamplePosition(int index)
		{
			return RoadSamplePositions[index];
		}

		static RoadView()
		{
			RoadCell.NeighbourData[][] array = new RoadCell.NeighbourData[3][];
			RoadCell.NeighbourData[] array2 = new RoadCell.NeighbourData[4];
			int num = array2.Length;
			array2[0] = new RoadCell.NeighbourData
			{
				CanConnectR = true,
				CanConnectU = true,
				CanConnectRU = true
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[1] = new RoadCell.NeighbourData
			{
				CanConnectR = true,
				CanConnectD = true,
				CanConnectRD = true
			};
			array2[2] = new RoadCell.NeighbourData
			{
				CanConnectL = true,
				CanConnectR = true,
				CanConnectU = true,
				CanConnectLU = true,
				CanConnectRU = true,
				CanConnectRD = true
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[3] = new RoadCell.NeighbourData
			{
				CanConnectL = true,
				CanConnectR = true,
				CanConnectD = true,
				CanConnectLD = true,
				CanConnectRD = true
			};
			array[0] = array2;
			RoadCell.NeighbourData[] array3 = new RoadCell.NeighbourData[4];
			int num2 = array3.Length;
			array3[0] = new RoadCell.NeighbourData
			{
				CanConnectR = true,
				CanConnectU = true,
				CanConnectRU = true
			};
			if (num2 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[1] = new RoadCell.NeighbourData
			{
				CanConnectR = true,
				CanConnectU = true,
				CanConnectD = true,
				CanConnectLU = true,
				CanConnectRU = true,
				CanConnectRD = true
			};
			array3[2] = new RoadCell.NeighbourData
			{
				CanConnectL = true,
				CanConnectU = true,
				CanConnectLU = true
			};
			if (num2 == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array3[3] = new RoadCell.NeighbourData
			{
				CanConnectL = true,
				CanConnectU = true,
				CanConnectD = true,
				CanConnectLU = true,
				CanConnectLD = true
			};
			array[1] = array3;
			RoadCell.NeighbourData[] array4 = new RoadCell.NeighbourData[4];
			int num3 = array4.Length;
			array4[0] = new RoadCell.NeighbourData
			{
				CanConnectL = true,
				CanConnectR = true,
				CanConnectU = true,
				CanConnectD = true,
				CanConnectLU = true,
				CanConnectRU = true,
				CanConnectRD = true
			};
			if (num3 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array4[1] = new RoadCell.NeighbourData
			{
				CanConnectL = true,
				CanConnectR = true,
				CanConnectD = true,
				CanConnectLD = true,
				CanConnectRD = true
			};
			array4[2] = new RoadCell.NeighbourData
			{
				CanConnectL = true,
				CanConnectU = true,
				CanConnectD = true,
				CanConnectLU = true,
				CanConnectLD = true
			};
			if (num3 == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array4[3] = new RoadCell.NeighbourData
			{
				CanConnectL = true,
				CanConnectD = true,
				CanConnectLD = true
			};
			array[2] = array4;
			RoadSampleNeighbourData = array;
			global::UnityEngine.Vector3[] array5 = new global::UnityEngine.Vector3[3];
			int num4 = array5.Length;
			array5[0] = new global::UnityEngine.Vector3
			{
				x = -0.25f,
				z = 0.25f
			};
			if (num4 == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array5[1] = new global::UnityEngine.Vector3
			{
				x = 0.25f,
				z = -0.25f
			};
			if (2u >= (uint)num4)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array5[2] = new global::UnityEngine.Vector3
			{
				x = 0.25f,
				z = 0.25f
			};
			RoadSamplePositions = array5;
		}
	}
}
