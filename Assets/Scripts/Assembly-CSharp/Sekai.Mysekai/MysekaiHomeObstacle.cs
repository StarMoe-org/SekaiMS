using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiHomeObstacle
	{
		public int Level { get; private set; }

		public global::UnityEngine.GameObject Obstacle { get; private set; }

		public MysekaiHomeObstacle(int level, global::UnityEngine.GameObject obstacle)
		{
			Obstacle = obstacle;
			Level = level;
		}
	}
}
