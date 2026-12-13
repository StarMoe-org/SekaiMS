using System;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureSlotView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _fadeCanvasGroup;

		[global::UnityEngine.SerializeField]
		private SystemFixtureIcon _systemFixtureIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _blahImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _animationRoot;

		[global::UnityEngine.SerializeField]
		private MysekaiConvertFurnitureSlotCellView[] _slotCellViews;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsReleaseConditionsBalloon _unlockSlotBalloon;

		private MysekaiConvertFurnitureSlotAnimation _animation;

		public void Setup(MysekaiConvertFurnitureSlotModel[] models, global::System.Action<global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel> onSelectedSlot, global::System.Action<global::Sekai.Mysekai.MysekaiConvertFurnitureSlotModel> onShortenSlot)
		{
			HideAll();
			int num = models.Length;
			if (num >= 1)
			{
				long num2 = 4L;
				uint num3 = (uint)num;
				while (true)
				{
					MysekaiConvertFurnitureSlotCellView[] slotCellViews = _slotCellViews;
					int num4 = slotCellViews.Length;
					if (num2 + -4L < num4)
					{
						if ((uint)(num2 + -4L) >= (uint)num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num2 + -4L) >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						MysekaiConvertFurnitureSlotCellView mysekaiConvertFurnitureSlotCellView = slotCellViews[(nint)(num2 + -4L)];
						if (mysekaiConvertFurnitureSlotCellView is null)
						{
							throw new global::System.NullReferenceException();
						}
						mysekaiConvertFurnitureSlotCellView.Setup(models[(nint)(num2 + -4L)], onSelectedSlot, onShortenSlot);
						_slotCellViews[(nint)(num2 + -4L)].Show();
					}
					int num5 = models.Length;
					if (num2 + -3L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
				}
			}
			_systemFixtureIcon.Setup(global::Sekai.MysekaiSystemFixtureType.convert).Forget();
			_blahImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("mysekai/ui/mysekai_convert_furniture", "blah_circle_wh");
			_unlockSlotBalloon.Initialize();
		}

		public void SetupAnimation()
		{
			try
			{
				_animation = UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/ui/mysekai_convert_furniture", "fx_mysekai_convert_furniture"), _animationRoot).AddComponent<MysekaiConvertFurnitureSlotAnimation>();
				_animation.Setup();
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is global::System.NullReferenceException))
				{
					throw ex;
				}
				global::CP.LogUtility.LogException(ex);
			}
			MysekaiConvertFurnitureSlotCellView[] slotCellViews = _slotCellViews;
			if (slotCellViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				slotCellViews[(nint)num].SetupEffect();
				if (num2 + 1 >= slotCellViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void PlayAnimation()
		{
			if (!global::CP.GameObjectUtility.IsNull(_animation))
			{
				_animation.Play();
			}
		}

		public void PauseAnimation()
		{
			if (!global::CP.GameObjectUtility.IsNull(_animation))
			{
				_animation.Pause();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayConvertStartAsync(int slotId)
		{
			MysekaiConvertFurnitureSlotCellView mysekaiConvertFurnitureSlotCellView = _slotCellViews.FirstOrDefault((MysekaiConvertFurnitureSlotCellView x) => x.SlotId == slotId);
			if (mysekaiConvertFurnitureSlotCellView != null)
			{
				await mysekaiConvertFurnitureSlotCellView.PlayConvertStartAsync();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlaySlotReceiveAsync(int slotId, float fromProgress, float toProgress)
		{
			MysekaiConvertFurnitureSlotCellView mysekaiConvertFurnitureSlotCellView = _slotCellViews.FirstOrDefault((MysekaiConvertFurnitureSlotCellView x) => x.SlotId == slotId);
			if (mysekaiConvertFurnitureSlotCellView != null)
			{
				await mysekaiConvertFurnitureSlotCellView.PlayReceiveAsync(fromProgress, toProgress);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayShortenAsync(int slotId, float currentProgress)
		{
			MysekaiConvertFurnitureSlotCellView mysekaiConvertFurnitureSlotCellView = _slotCellViews.FirstOrDefault((MysekaiConvertFurnitureSlotCellView x) => x.SlotId == slotId);
			if (mysekaiConvertFurnitureSlotCellView != null)
			{
				await mysekaiConvertFurnitureSlotCellView.PlayShortenAsync(currentProgress);
			}
		}

		public void UpdateSlotView(int slotId)
		{
			MysekaiConvertFurnitureSlotCellView mysekaiConvertFurnitureSlotCellView = _slotCellViews.FirstOrDefault((MysekaiConvertFurnitureSlotCellView x) => x.SlotId == slotId);
			if (mysekaiConvertFurnitureSlotCellView != null)
			{
				mysekaiConvertFurnitureSlotCellView.UpdateSlotView();
			}
		}

		public void Show()
		{
			_fadeCanvasGroup.alpha = 1f;
			_fadeCanvasGroup.interactable = true;
			_fadeCanvasGroup.blocksRaycasts = true;
		}

		public void Hide()
		{
			_fadeCanvasGroup.alpha = 0f;
			_fadeCanvasGroup.interactable = false;
			_fadeCanvasGroup.blocksRaycasts = false;
		}

		public void ShowAll()
		{
			MysekaiConvertFurnitureSlotCellView[] slotCellViews = _slotCellViews;
			if (slotCellViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				slotCellViews[(nint)num].Show();
				if (num2 + 1 >= slotCellViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void HideAll()
		{
			MysekaiConvertFurnitureSlotCellView[] slotCellViews = _slotCellViews;
			if (slotCellViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				slotCellViews[(nint)num].Hide();
				if (num2 + 1 >= slotCellViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void ShowUnlockSlotBalloon(global::System.Action onTransition)
		{
			global::Sekai.UI.UIPartsReleaseConditionsBalloon.ViewData viewData = new global::Sekai.UI.UIPartsReleaseConditionsBalloon.ViewData(global::Sekai.WordingManager.Get("MSG_RELEASING_AT_MYSEKAI_COLORFUL_PASS_PURCHASE"), onTransition);
			_unlockSlotBalloon.Setup(viewData);
			_unlockSlotBalloon.Show();
			global::UnityEngine.RectTransform[] array = _slotCellViews.Where((MysekaiConvertFurnitureSlotCellView x) => x.IsLocked).Select((MysekaiConvertFurnitureSlotCellView x) =>
			{
				global::UnityEngine.Transform transform2 = x.transform;
				return (transform2 is null) ? null : (transform2 as global::UnityEngine.RectTransform);
			}).ToArray();
			int num = array.Length;
			float num7;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				float num4 = 0f;
				global::UnityEngine.Vector3 localPosition;
				while (true)
				{
					localPosition = array[(nint)num2].localPosition;
					num = array.Length;
					if (num3 + 1 >= num)
					{
						break;
					}
					ulong num5 = (uint)(num3 + 1);
					int num6 = num3 + 1;
					num4 += localPosition.x;
					num3 = num6;
					num2 = (long)num5;
				}
				num7 = num4 + localPosition.x;
			}
			else
			{
				num7 = 0f;
			}
			global::UnityEngine.Transform transform = _unlockSlotBalloon.transform;
			global::UnityEngine.Vector2 anchoredPosition = (transform as global::UnityEngine.RectTransform).anchoredPosition;
			((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
			{
				x = num7 / (float)num,
				y = anchoredPosition.y
			};
		}

		public void Dispose()
		{
			_animationRoot.DestroyAllChildren();
			MysekaiConvertFurnitureSlotCellView[] slotCellViews = _slotCellViews;
			if (slotCellViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				slotCellViews[(nint)num].Dispose();
				if (num2 + 1 >= slotCellViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
