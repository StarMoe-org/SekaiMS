using UnityEngine;

namespace Sekai.Mysekai
{
	public struct MovePositionData
	{
		private MovePositionDataType _DataType;

		private global::UnityEngine.Vector3 _Position;

		public readonly MovePositionDataType DataType => _DataType;

		public readonly global::UnityEngine.Vector3 Position => _Position;

		public MovePositionData(MovePositionDataType type, global::UnityEngine.Vector3 position)
		{
			this._DataType = type;
			this._Position = position;
		}
	}
}
