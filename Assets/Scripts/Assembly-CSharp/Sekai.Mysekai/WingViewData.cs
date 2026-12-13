using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::System.SerializableAttribute]
	public class WingViewData
	{
		[global::UnityEngine.SerializeField]
		private WingType _wingType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _view;

		public WingType WingType => _wingType;

		public global::UnityEngine.GameObject View => _view;
	}
}
