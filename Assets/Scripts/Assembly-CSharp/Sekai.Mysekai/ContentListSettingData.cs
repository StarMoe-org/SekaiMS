using System;
using Sekai.Mysekai.ContentList;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::System.SerializableAttribute]
	public class ContentListSettingData
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ContentList.ContentListType _listType;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ContentList.ContentListBase _contentListBasePrefab;

		public global::Sekai.Mysekai.ContentList.ContentListType ListType => _listType;

		public global::Sekai.Mysekai.ContentList.ContentListBase ContentListBasePrefab => _contentListBasePrefab;
	}
}
