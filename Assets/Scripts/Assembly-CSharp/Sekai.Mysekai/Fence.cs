using UnityEngine;

namespace Sekai.Mysekai
{
	public class Fence : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _front;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _back;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _left;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _right;

		public void Initialize()
		{
			_front.SetActive(value: false);
			_back.SetActive(value: false);
			_left.SetActive(value: false);
			_right.SetActive(value: false);
		}

		public void UpdateView(TileNeighbourData neighbourData)
		{
			TileNeighbourData tileNeighbourData = neighbourData;
			if (tileNeighbourData.CanConnectR)
			{
				_right.SetActive(value: true);
			}
			if (tileNeighbourData.CanConnectU)
			{
				_back.SetActive(value: true);
			}
		}
	}
}
