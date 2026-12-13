using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::System.SerializableAttribute]
	public class RoadViewData
	{
		[global::UnityEngine.SerializeField]
		private RoadCellType _cellType;

		[global::UnityEngine.SerializeField]
		private RoadCell _cell;

		public RoadCellType CellType => _cellType;

		public RoadCell Cell => _cell;
	}
}
