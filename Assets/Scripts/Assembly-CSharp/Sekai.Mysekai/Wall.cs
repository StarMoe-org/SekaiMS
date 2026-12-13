using UnityEngine;

namespace Sekai.Mysekai
{
	public class Wall : global::UnityEngine.MonoBehaviour
	{
		private MysekaiLayoutType _wallType;

		public MysekaiLayoutType WallType => _wallType;

		public void Setup(MysekaiLayoutType wallType)
		{
			_wallType = wallType;
		}
	}
}
