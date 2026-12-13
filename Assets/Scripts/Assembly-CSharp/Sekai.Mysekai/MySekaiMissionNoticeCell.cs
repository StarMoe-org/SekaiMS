using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai.Mysekai
{
	public class MySekaiMissionNoticeCell : global::UnityEngine.MonoBehaviour, ISlideNoticeCell
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _missionNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _progressText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _iconImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _clearMarkObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsGauge _progressGauge;

		private float _current;

		private global::DG.Tweening.Tweener _tweener;

		private MySekaiMissionNoticeViewData _data;

		public void Setup(NoticeViewDataBase viewDataBase)
		{
			if (viewDataBase != null)
			{
				_data = viewDataBase as MySekaiMissionNoticeViewData;
				if (viewDataBase is MySekaiMissionNoticeViewData)
				{
					MySekaiMissionNoticeViewData mySekaiMissionNoticeViewData = viewDataBase as MySekaiMissionNoticeViewData;
				}
			}
			else
			{
				_data = null;
			}
			MySekaiMissionNoticeViewData data = _data;
			if (data != null)
			{
				if (!data.IsUpdate)
				{
					_clearMarkObj.SetActive(value: false);
					MySekaiMissionNoticeViewData data2 = _data;
					_missionNameText.text = data2.MissionName;
					MySekaiMissionNoticeViewData data3 = _data;
					SetProgressText(data3.BeforeProgress, data3.MaxProgress);
					MySekaiMissionNoticeViewData data4 = _data;
					_progressGauge.Setup(data4.BeforeProgress, data4.MaxProgress);
					_current = _data.BeforeProgress;
				}
				KillTween();
				PlayAnimation(0f, _data.AfterProgress);
			}
		}

		private void SetProgressText(int current, int max)
		{
			_progressText.text = $"{current}/{max}";
		}

		private void KillTween()
		{
			global::DG.Tweening.Tweener tweener = _tweener;
			if (tweener != null)
			{
				tweener.Kill();
				_tweener = null;
			}
		}

		private void PlayAnimation(float before, float after)
		{
			_tweener = global::DG.Tweening.DOTween.To(() => _current, (float x) =>
			{
				MySekaiMissionNoticeViewData data = _data;
				_current = x;
				int maxProgress = data.MaxProgress;
				int current;
				if (x == float.PositiveInfinity)
				{
					current = int.MinValue;
				}
				else
				{
					current = ((x == x) ? ((!(x < 2.1474836E+09f)) ? int.MaxValue : ((x > -2.1474836E+09f) ? ((int)x) : int.MinValue)) : 0);
				}
				SetProgressText(current, maxProgress);
				MySekaiMissionNoticeViewData data2 = _data;
				_progressGauge.Setup(_current, data2.MaxProgress);
			}, after, 0.75f).SetEase(global::DG.Tweening.Ease.OutCubic).OnComplete(OnFinishAnimation);
		}

		private void OnFinishAnimation()
		{
			if (_data.IsComplete)
			{
				_iconImage.color = global::Sekai.PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_pk);
				_clearMarkObj.SetActive(value: true);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_notice_mission_clear");
			}
		}

		public void Open()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_notice_mission_progress");
		}

		public void Close()
		{
		}

		public void Sleep()
		{
			gameObject.SetActive(value: false);
		}

		public void Wakeup()
		{
			gameObject.SetActive(value: true);
		}
	}
}
