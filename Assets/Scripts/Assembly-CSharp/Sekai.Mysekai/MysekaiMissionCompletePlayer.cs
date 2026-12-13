using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiMissionCompletePlayer : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _missionNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		public global::UnityEngine.Animator Animator => _animator;

		public void Setup(string missionNameText)
		{
			_missionNameText.SetDefaultFontDB();
			_missionNameText.text = missionNameText;
		}
	}
}
