using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiMissionStartPlayer : global::UnityEngine.MonoBehaviour
	{
		private static readonly string AnimationName = "clip_mysekai_mission_start";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _missionNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _titleTextRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		public global::UnityEngine.Animator Animator => _animator;

		public void Setup(string missionNameText)
		{
			_missionNameText.SetDefaultFontDB();
			_missionNameText.text = missionNameText;
			global::Sekai.UI.CustomTextMesh[] componentsInChildren = _titleTextRoot.GetComponentsInChildren<global::Sekai.UI.CustomTextMesh>();
			if (componentsInChildren == null || componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				componentsInChildren[(nint)num].SetDefaultFontEB();
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void SkipPlay(float time)
		{
			_animator.Play(AnimationName, 0, time);
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayAsync(global::System.Threading.CancellationToken ctx = default(global::System.Threading.CancellationToken))
		{
			await _animator.PlayAsync(AnimationName, ctx);
		}
	}
}
