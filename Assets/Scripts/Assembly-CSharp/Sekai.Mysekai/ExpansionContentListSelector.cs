using System;
using System.Collections.Generic;
using CP;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.ContentList;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.Mysekai
{
	public class ExpansionContentListSelector : global::Sekai.Mysekai.ContentList.ContentListSelector
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform baseContentRectTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.EventSystems.EventTrigger eventTrigger;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject handleObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.GraphicButtonTapEffect handleTapEffect;

		[global::UnityEngine.SerializeField]
		private float viewBaseHide = -240f;

		[global::UnityEngine.SerializeField]
		private float viewBaseWidth = 976f;

		[global::UnityEngine.SerializeField]
		private float viewMaxWidth = 1492f;

		private global::DG.Tweening.Tweener doTween;

		private int dragCount;

		private global::UnityEngine.Vector3 dragStartPos;

		private global::Sekai.Mysekai.ContentList.ContentListType? _contentListType;

		public global::System.Action<global::Sekai.Mysekai.FixtureContentListGenreData> OnSelectGenreAction { get; set; }

		public global::Sekai.Mysekai.ContentList.ContentListType ContentListType
		{
			get
			{
				if (((global::Sekai.Mysekai.ContentList.ContentListType?)_contentListType).HasValue)
				{
					return ((global::Sekai.Mysekai.ContentList.ContentListType?)_contentListType).GetValueOrDefault();
				}
				return SelectList.contentListType;
			}
		}

		private string TabSe { get; set; }

		public override void Setup(global::Sekai.Mysekai.ContentList.ContentListType[] tabGroupTypes, global::System.Action<global::Sekai.Mysekai.ContentList.ContentListBase, object, int> onSelectContentCell, bool isCalcColumnCount = true, global::System.Action onSelectNull = null, global::System.Action onSelectGenreTab = null)
		{
			ResetWidth();
			Initialize(tabGroupTypes);
			global::Sekai.Mysekai.ContentList.ContentListBase[] listViews = _listViews;
			int num = 0;
			long num2 = 0L;
			global::System.Action<global::Sekai.Mysekai.ContentList.ContentListBase, object, int> action2 = default;
			while (true)
			{
				int num3 = listViews.Length;
				if (num >= num3)
				{
					break;
				}
				if ((uint)num >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Action<global::Sekai.Mysekai.ContentList.ContentListBase, object, int> action = action2;
				global::Sekai.Mysekai.ContentList.ContentListBase contentListBase = listViews[(nint)num2];
				if (action == null)
				{
					action = (action2 = (global::Sekai.Mysekai.ContentList.ContentListBase contentList, object data, int index) =>
					{
						OnClickListViewCell(data, 0);
						onSelectContentCell?.Invoke(contentList, data, index);
					});
				}
				contentListBase.OnClickListViewCellAction = action;
				if (contentListBase is global::Sekai.Mysekai.ContentList.FixtureContentList)
				{
					global::Sekai.Mysekai.ContentList.FixtureContentList fixtureContentList = contentListBase as global::Sekai.Mysekai.ContentList.FixtureContentList;
					fixtureContentList.OnSelectGenreAction = OnSelectGenre;
					fixtureContentList.ChangeTabParent(transform.parent, num == _upperTabGroup.CurrentSelectedIndex);
					fixtureContentList.SetOnTryShowSelector(() =>
					{
						onSelectGenreTab?.Invoke();
						return OnTryShowSelector();
					});
				}
				else if (!(contentListBase is global::Sekai.Mysekai.ContentList.SiteEditContentList))
				{
					if (contentListBase is global::Sekai.Mysekai.ContentList.SiteEnvironmentContentList)
					{
						global::Sekai.Mysekai.ContentList.SiteEnvironmentContentList siteEnvironmentContentList = contentListBase as global::Sekai.Mysekai.ContentList.SiteEnvironmentContentList;
						siteEnvironmentContentList.ChangeTabParent(transform.parent, num == _upperTabGroup.CurrentSelectedIndex);
						siteEnvironmentContentList.SetOnTryShowSelector(() =>
						{
							onSelectGenreTab?.Invoke();
							return OnTryShowSelector();
						});
					}
				}
				else
				{
					global::Sekai.Mysekai.ContentList.SiteEditContentList siteEditContentList = contentListBase as global::Sekai.Mysekai.ContentList.SiteEditContentList;
					siteEditContentList.ChangeTabParent(transform.parent, num == _upperTabGroup.CurrentSelectedIndex);
					siteEditContentList.SetOnTryShowSelector(() =>
					{
						onSelectGenreTab?.Invoke();
						return OnTryShowSelector();
					});
				}
				listViews = _listViews;
				num++;
				num2++;
			}
			dragCount = 0;
			ReCreateViewItem();
			SetupEventTrigger();
			ChangeEditLayoutType();
		}

		private void ResetWidth()
		{
			if (_listViews != null)
			{
				SetPositionX(viewBaseWidth);
				SelectList.ListView.ColumnCount = CalcColumnCount();
			}
		}

		private bool OnTryShowSelector()
		{
			float positionX = GetPositionX();
			float num = viewBaseWidth;
			if (!(positionX > num + -1f))
			{
				SetTweenTargetPosition(num);
			}
			return !(positionX > num + -1f);
		}

		public bool IsHideSelectTab()
		{
			return GetPositionX() > viewBaseWidth + -1f;
		}

		public void SetMissionTarget(int index, bool isMission)
		{
			_cells[index].SetMission(isMission);
		}

		protected override void PreInitializeContentList(global::Sekai.Mysekai.ContentList.ContentListBase contentList)
		{
		}

		public void SetCurrentTabType(global::Sekai.Mysekai.ContentList.ContentListType? type)
		{
			_contentListType = type;
		}

		public void HideSelector()
		{
			SetTweenTargetPosition(viewBaseHide);
		}

		public void ShowSelector()
		{
			SetTweenTargetPosition(viewBaseWidth);
		}

		public void ShowMaxSelector()
		{
			SetTweenTargetPosition(viewMaxWidth);
		}

		private void SetupEventTrigger()
		{
			if (!(eventTrigger == null))
			{
				global::System.Collections.Generic.List<global::UnityEngine.EventSystems.EventTrigger.Entry> triggers = eventTrigger.triggers;
				int count = triggers.Count;
				triggers.Clear();
				eventTrigger.triggers.Add(MysekaiUtility.CreateEventTriggerEntry(global::UnityEngine.EventSystems.EventTriggerType.BeginDrag, OnBeginDrag));
				eventTrigger.triggers.Add(MysekaiUtility.CreateEventTriggerEntry(global::UnityEngine.EventSystems.EventTriggerType.Drag, OnDrag));
				eventTrigger.triggers.Add(MysekaiUtility.CreateEventTriggerEntry(global::UnityEngine.EventSystems.EventTriggerType.EndDrag, OnEndDrag));
				eventTrigger.triggers.Add(MysekaiUtility.CreateEventTriggerEntry(global::UnityEngine.EventSystems.EventTriggerType.PointerClick, OnPointerClick));
				eventTrigger.triggers.Add(MysekaiUtility.CreateEventTriggerEntry(global::UnityEngine.EventSystems.EventTriggerType.PointerDown, OnPointerDownHandle));
				eventTrigger.triggers.Add(MysekaiUtility.CreateEventTriggerEntry(global::UnityEngine.EventSystems.EventTriggerType.PointerUp, OnPointerUpHandle));
			}
		}

		private void OnBeginDrag(global::UnityEngine.EventSystems.BaseEventData baseEventData)
		{
			int num = dragCount;
			global::UnityEngine.RectTransform rectTransform = baseContentRectTransform;
			dragCount = num + 1;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			global::UnityEngine.Vector2 sizeDelta = baseContentRectTransform.sizeDelta;
			if (baseEventData == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (!(baseEventData is global::UnityEngine.EventSystems.PointerEventData))
			{
				throw new global::System.InvalidCastException();
			}
			global::UnityEngine.EventSystems.PointerEventData pointerEventData = baseEventData as global::UnityEngine.EventSystems.PointerEventData;
			float x = pointerEventData.position.x;
			float y = pointerEventData.position.y;
			global::UnityEngine.Vector2 vector = GetLocalPosition(transform: baseContentRectTransform, position: new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			});
			dragStartPos = new global::UnityEngine.Vector3
			{
				x = anchoredPosition.x + sizeDelta.x - vector.x,
				y = anchoredPosition.y + sizeDelta.y - vector.y
			};
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_mysekai_ui_select");
			handleTapEffect.OnPressed();
		}

		private void OnEndDrag(global::UnityEngine.EventSystems.BaseEventData baseEventData)
		{
			handleTapEffect.OnReleased();
			int num = dragCount;
			dragCount = num + -1;
			if (num + -1 > 0)
			{
				return;
			}
			float positionX = GetPositionX();
			float num2 = viewBaseWidth;
			if (positionX > num2)
			{
				ReCreateViewItem();
				SelectList.ResetContentPositionOnUnScrollable();
				return;
			}
			if (positionX < num2 * 0.5f)
			{
				num2 = viewBaseHide;
			}
			else
			{
				float num3 = viewMaxWidth;
				if (!(positionX < num2 + (num3 - num2) * 0.5f))
				{
					num2 = num3;
				}
			}
			SetTweenTargetPosition(num2);
		}

		private void OnDrag(global::UnityEngine.EventSystems.BaseEventData baseEventData)
		{
			if (dragCount >= 1)
			{
				if (baseEventData == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(baseEventData is global::UnityEngine.EventSystems.PointerEventData))
				{
					throw new global::System.InvalidCastException();
				}
				global::UnityEngine.EventSystems.PointerEventData pointerEventData = baseEventData as global::UnityEngine.EventSystems.PointerEventData;
				float x = pointerEventData.position.x;
				float y = pointerEventData.position.y;
				global::UnityEngine.Vector2 vector = GetLocalPosition(transform: transform, position: new global::UnityEngine.Vector3
				{
					x = x,
					y = y
				});
				float x2 = dragStartPos.x;
				SetPositionX(vector.x + x2);
			}
		}

		private void OnPointerClick(global::UnityEngine.EventSystems.BaseEventData baseEventData)
		{
			if (dragCount <= 0)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_mysekai_ui_select");
				float positionX = GetPositionX();
				float num = viewBaseWidth;
				if (positionX > num + -1f)
				{
					num = viewBaseHide;
				}
				SetTweenTargetPosition(num);
			}
		}

		private void OnPointerDownHandle(global::UnityEngine.EventSystems.BaseEventData baseEventData)
		{
			handleTapEffect.OnPressed();
		}

		private void OnPointerUpHandle(global::UnityEngine.EventSystems.BaseEventData baseEventData)
		{
			handleTapEffect.OnReleased();
		}

		private void SetTweenTargetPosition(float targetPosition, float time = 0.25f)
		{
			global::DG.Tweening.Tweener tweener = doTween;
			if (tweener != null && tweener.IsActive() && !tweener.IsComplete())
			{
				doTween.SafeKill(callOnComplete: false);
			}
			doTween = global::DG.Tweening.DOTween.To(GetPositionX, SetPositionX, targetPosition, time).SetEase(global::DG.Tweening.Ease.InOutSine).OnComplete(ReCreateViewItem);
			doTween.Play();
		}

		private void ReCreateViewItem()
		{
			SelectList.ReCreateViewItem(CalcColumnCount());
		}

		private float GetPositionX()
		{
			global::UnityEngine.Vector2 anchoredPosition = baseContentRectTransform.anchoredPosition;
			global::UnityEngine.Vector2 sizeDelta = baseContentRectTransform.sizeDelta;
			return anchoredPosition.x + sizeDelta.x;
		}

		private void SetPositionX(float targetPositionX)
		{
			global::Sekai.Mysekai.ContentList.ContentListBase selectList = SelectList;
			if (selectList is not null && selectList is global::Sekai.Mysekai.ContentList.FixtureContentList)
			{
				(selectList as global::Sekai.Mysekai.ContentList.FixtureContentList).HideSubTabList();
			}
			if (handleObject != null)
			{
				handleObject.transform.localRotation = global::UnityEngine.Quaternion.Euler(0f, 0f, 180f);
			}
			float num = viewBaseWidth;
			global::UnityEngine.RectTransform rectTransform = baseContentRectTransform;
			if (!(num >= targetPositionX))
			{
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				baseContentRectTransform.anchoredPosition = new global::UnityEngine.Vector2
				{
					y = anchoredPosition.y
				};
				float num2 = viewMaxWidth;
				if (num2 < targetPositionX)
				{
					global::UnityEngine.RectTransform rectTransform2 = baseContentRectTransform;
					global::UnityEngine.Vector2 sizeDelta = rectTransform2.sizeDelta;
					rectTransform2.sizeDelta = new global::UnityEngine.Vector2
					{
						x = num2,
						y = sizeDelta.y
					};
					if (handleObject != null)
					{
						handleObject.transform.localRotation = global::UnityEngine.Quaternion.Euler(default(global::UnityEngine.Vector3));
					}
				}
				else if (viewBaseWidth < targetPositionX)
				{
					global::UnityEngine.RectTransform rectTransform3 = baseContentRectTransform;
					global::UnityEngine.Vector2 sizeDelta2 = rectTransform3.sizeDelta;
					rectTransform3.sizeDelta = new global::UnityEngine.Vector2
					{
						x = targetPositionX,
						y = sizeDelta2.y
					};
				}
			}
			else
			{
				global::UnityEngine.Vector2 sizeDelta3 = rectTransform.sizeDelta;
				rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = num,
					y = sizeDelta3.y
				};
				global::UnityEngine.Vector2 anchoredPosition2 = baseContentRectTransform.anchoredPosition;
				global::UnityEngine.RectTransform rectTransform4 = baseContentRectTransform;
				float num3 = viewBaseWidth;
				rectTransform4.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = targetPositionX - num3,
					y = anchoredPosition2.y
				};
				global::UnityEngine.RectTransform rectTransform5 = baseContentRectTransform;
				float num4 = viewBaseHide;
				float num5 = viewBaseWidth;
				if (rectTransform5.anchoredPosition.x < num4 - num5)
				{
					global::UnityEngine.RectTransform rectTransform6 = baseContentRectTransform;
					float num6 = viewBaseWidth;
					rectTransform6.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = -num6,
						y = anchoredPosition2.y
					};
				}
			}
		}

		private static global::UnityEngine.Vector2 GetLocalPosition(global::UnityEngine.Vector3 position, global::UnityEngine.Transform transform)
		{
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(transform.parent.GetComponent<global::UnityEngine.RectTransform>(), cam: global::UnityEngine.Camera.main, screenPoint: new global::UnityEngine.Vector2
			{
				x = position.x,
				y = position.y
			}, localPoint: out var localPoint);
			return localPoint;
		}

		protected override void OnSelectorCell(int index)
		{
			base.OnSelectorCell(index);
			SelectList.UpdateView();
			ReCreateViewItem();
			ChangeEditLayoutType();
		}

		private void OnClickListViewCell(object data, int index)
		{
			if (data != null && data is UIPartsFixtureThumbnail.FixtureThumbnailData)
			{
				UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = data as UIPartsFixtureThumbnail.FixtureThumbnailData;
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = fixtureThumbnailData.MasterFixture;
				if (masterFixture.FixtureType != global::Sekai.MysekaiFixtureType.surface_appearance && SiteEditModeUtility.CanPutFixtureInCurrentSite(masterFixture.id, fixtureThumbnailData.TextureId))
				{
					SetTweenTargetPosition(viewBaseHide);
				}
			}
		}

		private void OnSelectGenre(FixtureContentListGenreData genreData)
		{
			OnSelectGenreAction?.Invoke(genreData);
		}

		private void ChangeEditLayoutType()
		{
			global::Sekai.Mysekai.ContentList.ContentListType contentListType = ((!((global::Sekai.Mysekai.ContentList.ContentListType?)_contentListType).HasValue) ? SelectList.contentListType : ((global::Sekai.Mysekai.ContentList.ContentListType?)_contentListType).GetValueOrDefault());
			if (contentListType == global::Sekai.Mysekai.ContentList.ContentListType.Road)
			{
				global::Sekai.Mysekai.ContentList.ContentListBase selectList = SelectList;
				global::Sekai.Mysekai.ContentList.FixtureContentList fixtureContentList = ((selectList is null) ? null : (selectList as global::Sekai.Mysekai.ContentList.FixtureContentList));
				if (fixtureContentList == null)
				{
					return;
				}
				global::Sekai.ApiData.MasterMysekaiFixtureMainGenre mysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(fixtureContentList.SelectTabId);
				if (mysekaiFixtureMainGenre == null)
				{
					return;
				}
				contentListType = ((mysekaiFixtureMainGenre.MainGenreType != global::Sekai.MysekaiFixtureMainGenreType.fence) ? global::Sekai.Mysekai.ContentList.ContentListType.Road : global::Sekai.Mysekai.ContentList.ContentListType.Fence);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeSiteEditState, new ChangeSiteEditStateEventData(contentListType));
		}
	}
}
