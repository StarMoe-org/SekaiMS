using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::System.SerializableAttribute]
	public class PoleViewData
	{
		[global::UnityEngine.SerializeField]
		private PoleType _poleType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _view;

		public PoleType PoleType => _poleType;

		public global::UnityEngine.GameObject View => _view;
	}
}
