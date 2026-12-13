using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public abstract class Grid2DBase : global::UnityEngine.MonoBehaviour
	{
		protected Grid2DModel Model { get; private set; }

		protected global::UnityEngine.Vector3 MinPosition { get; private set; }

		protected global::UnityEngine.Vector3 MaxPosition { get; private set; }

		protected MysekaiGridSettings Settings { get; private set; }

		public virtual void Setup(Grid2DModel model, MysekaiGridSettings settings)
		{
			Model = model;
			Settings = settings;
			Grid2DTileCount tileCount = model.RoomGridBound2D.TileCount;
			Grid2DIndex grid2DIndex = default;
			grid2DIndex = new Grid2DIndex(0, 0);
			Grid2DIndex grid2DIndex2 = default;
			grid2DIndex2 = new Grid2DIndex(tileCount.X + -1, tileCount.Y + -1);
			MinPosition = global::Sekai.Mysekai.ValueObjectConvertExtensions.GetLocation(bound: model.RoomGridBound3D, gridIndex: grid2DIndex, gridType: model.GridType).Min;
			MaxPosition = global::Sekai.Mysekai.ValueObjectConvertExtensions.GetLocation(bound: model.RoomGridBound3D, gridIndex: grid2DIndex2, gridType: model.GridType).Max;
		}
	}
}
