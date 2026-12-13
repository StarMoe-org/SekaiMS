using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "TutorialHousingGuideData", menuName = "Mysekai/ScriptableObject/TutorialHousingGuideData")]
	public class TutorialHousingGuideData : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class GuideData
		{
			[global::UnityEngine.SerializeField]
			private string _fixtureName;

			[global::UnityEngine.HeaderAttribute("ガイドのID")]
			[global::UnityEngine.SerializeField]
			private int _guideId;

			[global::UnityEngine.HeaderAttribute("家具ID")]
			[global::UnityEngine.SerializeField]
			private int _fixtureId;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("TextureId(基本的にデフォルトの1でいいはず)")]
			private int _textureId = 1;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("サイトID")]
			private int _siteId;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("座標")]
			private Position _position;

			[global::UnityEngine.HeaderAttribute("回転")]
			[global::UnityEngine.SerializeField]
			private Direction _rotation;

			[global::UnityEngine.HeaderAttribute("フェンス状態")]
			[global::UnityEngine.SerializeField]
			private FenceView.TutorialPreviewSet _fencePreviewSet;

			[global::UnityEngine.HeaderAttribute("反転が許容されているか")]
			[global::UnityEngine.SerializeField]
			private bool _canReverse;

			[global::UnityEngine.HeaderAttribute("どの向きでも配置可能か")]
			[global::UnityEngine.SerializeField]
			private bool _canAllDirection;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("セクションID")]
			private int _targetSectionId;

			[global::UnityEngine.HeaderAttribute("シーケンスID")]
			[global::UnityEngine.SerializeField]
			private int _targetSequenceId;

			public int GuideId => _guideId;

			public int FixtureId => _fixtureId;

			public int TextureId => _textureId;

			public int SiteId => _siteId;

			public Position Position => _position;

			public Direction Rotation => _rotation;

			public FenceView.TutorialPreviewSet FencePreviewSet => _fencePreviewSet;

			public bool CanReverse => _canReverse;

			public bool CanAllDirection => _canAllDirection;

			public int TargetSectionId => _targetSectionId;

			public int TargetSequenceId => _targetSequenceId;
		}

		[global::System.SerializableAttribute]
		public class Position
		{
			[global::UnityEngine.HeaderAttribute("表示位置")]
			[global::UnityEngine.SerializeField]
			private int _x;

			[global::UnityEngine.SerializeField]
			private int _y;

			[global::UnityEngine.SerializeField]
			private int _z;

			public int X => _x;

			public int Y => _y;

			public int Z => _z;
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.TutorialHousingGuideData.GuideData> GuideDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.TutorialHousingGuideData.GuideData>();
	}
}
