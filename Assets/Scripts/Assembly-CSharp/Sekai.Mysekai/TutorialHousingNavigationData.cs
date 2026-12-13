using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "TutorialHousingNavigationData", menuName = "Mysekai/ScriptableObject/TutorialHousingNavigationData")]
	public class TutorialHousingNavigationData : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class NavigationData
		{
			[global::UnityEngine.SerializeField]
			private string _navigationName;

			[global::UnityEngine.HeaderAttribute("ナビゲーション対象になる家具ID")]
			[global::UnityEngine.SerializeField]
			private int _targetFixtureId;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("複数配置のナビゲーションを表示するか")]
			private bool _isMultiPutNavigation;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("アニメーションの再生をしない")]
			private bool _isNoAnimation;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("ドラッグ開始時のガイドID")]
			private int _dragStartGuideId;

			[global::UnityEngine.HeaderAttribute("ドラッグ終了時のガイドID")]
			[global::UnityEngine.SerializeField]
			private int _dragEndGuideId;

			[global::UnityEngine.HeaderAttribute("ナビゲーションのグループID")]
			[global::UnityEngine.SerializeField]
			private int _navigationGroupId;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("ナビゲーション開始時のカメラ位置")]
			private global::UnityEngine.Vector3 _cameraPosition;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("ナビゲーション開始時の家具設置位置")]
			private global::UnityEngine.Vector3 _fixturePutPosition;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("ナビゲーション開始時のカメラ向き")]
			private float _cameraYaw;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("セクションID")]
			private int _targetSectionId;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("シーケンスID")]
			private int _targetSequenceId;

			public int TargetFixtureId => _targetFixtureId;

			public bool IsMultiPutNavigation => _isMultiPutNavigation;

			public bool IsNoAnimation => _isNoAnimation;

			public int DragStartGuideId => _dragStartGuideId;

			public int DragEndGuideId => _dragEndGuideId;

			public int NavigationGroupId => _navigationGroupId;

			public global::UnityEngine.Vector3 CameraPosition => _cameraPosition;

			public global::UnityEngine.Vector3 FixturePutPosition => _fixturePutPosition;

			public float CameraYaw => _cameraYaw;

			public int TargetSectionId => _targetSectionId;

			public int TargetSequenceId => _targetSequenceId;
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.TutorialHousingNavigationData.NavigationData> NavigationDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.TutorialHousingNavigationData.NavigationData>();
	}
}
