using UnityEngine;

namespace Sekai.Mysekai
{
	public struct LineSegment2D
	{
		public global::UnityEngine.Vector2 Point1;

		public global::UnityEngine.Vector2 Point2;

		public LineSegment2D(global::UnityEngine.Vector2 point1, global::UnityEngine.Vector2 point2)
		{
			this.Point1 = point1;
			this.Point2 = point2;
		}
	}
}
