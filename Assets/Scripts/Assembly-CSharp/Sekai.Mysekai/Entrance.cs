using UnityEngine;

namespace Sekai.Mysekai
{
	public class Entrance : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject upStairs;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject upWall;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject downStairs;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject downWall;

		public void ShowUpStairs()
		{
			upStairs.SetActive(value: true);
			upWall.SetActive(value: false);
		}

		public void ShowDownStairs()
		{
			downStairs.SetActive(value: true);
			downWall.SetActive(value: false);
		}

		public void HideUpStairs()
		{
			upStairs.SetActive(value: false);
			upWall.SetActive(value: true);
		}

		public void HideDownStairs()
		{
			downStairs.SetActive(value: false);
			downWall.SetActive(value: true);
		}
	}
}
