using System;
using System.Collections.Generic;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.Mysekai.Multi
{
	public class MysekaiChatWindow : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler
	{
		public enum WindowStatus
		{
			Close,
			Open,
			Hide
		}

		private const int ChatWindowOffsetX = 24;

		private const int ChatWindowArrowOffsetSizeY = 20;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect _customScrollRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _openButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _arrwow;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _listViewCanvas;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _lastTwoListWrap;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _cellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _bg;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _front;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _chatWrapCanvas;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _smallChatWrapCanvas;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _scrollBar;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _cellRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _windowRectTransform;

		[global::UnityEngine.SerializeField]
		private int _maxWrappedChatCellCount = 3;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ChatButtonList _buttonRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _hideButton;

		[global::UnityEngine.SerializeField]
		private global::CP.ClickDetector _clickDetector;

		private global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell.ViewData> _cellDataList;

		private global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell> _allLogCells;

		private global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell> _wrappedLogCells;

		private global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell>> _chatLogMap = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell>>();

		private global::UnityEngine.Vector2 _cellPutPosition;

		private global::UnityEngine.Vector2 _scrollRectArea;

		private global::UnityEngine.Vector2 _beginDragOffset;

		private global::UnityEngine.RectTransform _parentRectTransform;

		private global::Sekai.Mysekai.MysekaiRoomKickoutService _kickoutService = new global::Sekai.Mysekai.MysekaiRoomKickoutService();

		public WindowStatus Status { get; private set; }

		public bool HasLog => _cellDataList.Count > 0;

		private void Awake()
		{
			_cellDataList = new global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell.ViewData>();
			_allLogCells = new global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell>();
			_wrappedLogCells = new global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell>(_maxWrappedChatCellCount);
			global::CP.GameObjectUtility.DestroyInTransform(_cellRoot);
			global::UnityEngine.RectTransform cellRoot = _cellRoot;
			_cellPutPosition = global::UnityEngine.Vector2.zero;
			global::UnityEngine.Vector2 sizeDelta = cellRoot.sizeDelta;
			global::UnityEngine.RectTransform cellRoot2 = _cellRoot;
			_scrollRectArea = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x
			};
			cellRoot2.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x
			};
			global::UnityEngine.Transform parent = _windowRectTransform.parent;
			if (parent is not null)
			{
				_parentRectTransform = parent as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = parent as global::UnityEngine.RectTransform;
			}
			else
			{
				_parentRectTransform = null;
			}
		}

		private void OnDestroy()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnChangePlayerMute = null;
		}

		public void Initialize()
		{
			WindowStatus windowStatus = ((_cellDataList.Count == 0) ? WindowStatus.Hide : Status);
			global::Sekai.UI.CustomButton openButton = _openButton;
			Status = windowStatus;
			openButton.onClick.RemoveAllListeners();
			_openButton.onClick.AddListener(OnClickOpen);
			_hideButton.RemoveAllAndAddListener(OnHide);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.OnChangePlayerMute = OnChangePlayerMute;
			UpdateWindowStatusView();
			Hide();
		}

		private void SetupButtonList(string otherUserId, int index, global::UnityEngine.Vector3 buttonRootPosition)
		{
			_buttonRoot.SetupButton(otherUserId, () =>
			{
				ShowReportDialog(index, otherUserId);
			}, () =>
			{
				OnClickPlayerDetail(otherUserId);
			}, () =>
			{
				_kickoutService.ExecuteKickout(otherUserId);
			}, buttonRootPosition);
		}

		public void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(cam: global::Sekai.ScreenManager.Instance.GetUICamera(), rect: _parentRectTransform, screenPoint: eventData.position, localPoint: out var localPoint);
			global::UnityEngine.Vector2 anchoredPosition = _windowRectTransform.anchoredPosition;
			_beginDragOffset = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x - localPoint.x,
				y = anchoredPosition.y - localPoint.y
			};
		}

		public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(cam: global::Sekai.ScreenManager.Instance.GetUICamera(), rect: _parentRectTransform, screenPoint: eventData.position, localPoint: out var localPoint);
			global::UnityEngine.Vector2 beginDragOffset = _beginDragOffset;
			SetPosition(new global::UnityEngine.Vector2
			{
				x = localPoint.x + beginDragOffset.x,
				y = localPoint.y + beginDragOffset.y
			});
		}

		private void SetPosition(global::UnityEngine.Vector2 newPosition)
		{
			global::UnityEngine.Rect rect = _windowRectTransform.rect;
			global::UnityEngine.Rect rect2 = _windowRectTransform.rect;
			global::UnityEngine.Rect rect3 = _parentRectTransform.rect;
			global::UnityEngine.Rect rect4 = _parentRectTransform.rect;
			global::UnityEngine.RectTransform windowRectTransform = _windowRectTransform;
			global::UnityEngine.Vector2 anchoredPosition = new global::UnityEngine.Vector2
			{
				x = ((newPosition.x < 0f) ? 0f : ((!(newPosition.x > rect3.width - rect.width)) ? newPosition.x : (rect3.width - rect.width)))
			};
			float y2;
			if (!(newPosition.y < rect2.height + 20f - rect4.height))
			{
				float y = newPosition.y;
				float num = 0f;
				float num2 = y;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				y2 = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
			}
			else
			{
				y2 = rect2.height + 20f - rect4.height;
			}
			anchoredPosition.y = y2;
			windowRectTransform.anchoredPosition = anchoredPosition;
		}

		public void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			_buttonRoot.SetButtonListX();
		}

		public void AddLog(global::Sekai.ApiData.UserReportChat chatLog)
		{
			string text = chatLog.postedUserId.ToString();
			global::Sekai.LobbyChatLogCell.ViewData viewData = new global::Sekai.LobbyChatLogCell.ViewData();
			viewData.UserId = text;
			viewData.UserName = chatLog.postedUserName;
			viewData.Message = chatLog.postedMessage;
			viewData.PostedAt = chatLog.postedAt;
			_cellDataList.Add(viewData);
			global::Sekai.LobbyChatLogCell cell = global::CP.GameObjectUtility.Instantiate<global::Sekai.LobbyChatLogCell>(_cellPrefab, _cellRoot);
			cell.Setup(viewData);
			cell.gameObject.SetActive(value: true);
			int index = _cellDataList.Count + -1;
			cell.OnClick = (string id) =>
			{
				SetCellClickEvent(id, index, cell);
			};
			cell.ChangeBlockStatus(global::Sekai.Utility.UserDataUtility.IsOwnBlockedUser(text));
			_allLogCells.Add(cell);
			if (!_chatLogMap.ContainsKey(text))
			{
				_chatLogMap.Add(text, new global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell>());
			}
			_chatLogMap[text].Add(cell);
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.IsMutedUserId(text);
			global::Sekai.LobbyChatLogCell lobbyChatLogCell = cell;
			if (flag)
			{
				lobbyChatLogCell.gameObject.SetActive(value: false);
				if (_allLogCells.All((global::Sekai.LobbyChatLogCell obj) => !obj.gameObject.activeSelf))
				{
					Status = WindowStatus.Hide;
				}
			}
			else
			{
				global::UnityEngine.RectTransform component = lobbyChatLogCell.GetComponent<global::UnityEngine.RectTransform>();
				global::UnityEngine.Vector2 anchoredPosition = component.anchoredPosition;
				float y = _cellPutPosition.y;
				component.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition.x,
					y = y
				};
				float cellHeight = cell.GetCellHeight();
				float y2 = _cellPutPosition.y;
				float y3 = _scrollRectArea.y;
				global::UnityEngine.RectTransform cellRoot = _cellRoot;
				_cellPutPosition.y = y2 - cellHeight;
				_scrollRectArea.y = cellHeight + y3;
				float x = _scrollRectArea.x;
				cellRoot.sizeDelta = new global::UnityEngine.Vector2
				{
					x = x,
					y = cellHeight + y3
				};
				float y4 = global::CP.MathUtility.ClampMin(_scrollRectArea.y + -536f, 0f);
				_cellRoot.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = 24f,
					y = y4
				};
				AddLogToWrappedList(viewData, index);
			}
			UpdateWindowStatusView();
		}

		private void SetCellClickEvent(string id, int index, global::Sekai.LobbyChatLogCell cell)
		{
			SetupButtonList(id, index, cell.ButtonRootPosition);
			if (cell.selected)
			{
				_buttonRoot.Show();
			}
			else
			{
				HideChatButtonList();
			}
			_allLogCells.ForEach((global::Sekai.LobbyChatLogCell logCell) =>
			{
				if (!(logCell == cell))
				{
					logCell.Selected = false;
				}
			});
			_wrappedLogCells.ForEach((global::Sekai.LobbyChatLogCell logCell) =>
			{
				if (!(logCell == cell))
				{
					logCell.Selected = false;
				}
			});
		}

		private void AddLogToWrappedList(global::Sekai.LobbyChatLogCell.ViewData data, int dataIndex)
		{
			global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell> wrappedLogCells = _wrappedLogCells;
			if (wrappedLogCells.Count < _maxWrappedChatCellCount)
			{
				global::Sekai.LobbyChatLogCell lobbyChatLogCell = global::CP.GameObjectUtility.Instantiate<global::Sekai.LobbyChatLogCell>(_cellPrefab, _lastTwoListWrap);
				lobbyChatLogCell.gameObject.SetActive(value: true);
				lobbyChatLogCell.name = _wrappedLogCells.Count.ToString();
				_wrappedLogCells.Add(lobbyChatLogCell);
			}
			else
			{
				global::Sekai.LobbyChatLogCell value = wrappedLogCells[0];
				global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell> wrappedLogCells2 = _wrappedLogCells;
				int num = 0;
				int count;
				while (true)
				{
					count = wrappedLogCells2.Count;
					if (num >= count + -1)
					{
						break;
					}
					wrappedLogCells2[num] = wrappedLogCells2[num + 1];
					_wrappedLogCells[num + 1] = null;
					wrappedLogCells2 = _wrappedLogCells;
					num++;
				}
				wrappedLogCells2[count + -1] = value;
			}
			global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell> wrappedLogCells3 = _wrappedLogCells;
			global::Sekai.LobbyChatLogCell updateTarget = wrappedLogCells3[wrappedLogCells3.Count + -1];
			updateTarget.Setup(data);
			updateTarget.OnClick = (string id) =>
			{
				SetCellClickEvent(id, dataIndex, updateTarget);
			};
			string userId = data.UserId;
			updateTarget.ChangeBlockStatus(global::Sekai.Utility.UserDataUtility.IsOwnBlockedUser(userId));
		}

		private void OnChangePlayerMute(string userId, bool isMute)
		{
			UpdateWrappedLogCells();
			if (_chatLogMap.TryGetValue(userId, out var value))
			{
				foreach (global::Sekai.LobbyChatLogCell item in value)
				{
					item.gameObject.SetActive(!isMute);
				}
			}
			HideChatButtonList();
			UpdateListTransform();
		}

		private void UpdateWrappedLogCells()
		{
			global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell.ViewData> list = _cellDataList.Where((global::Sekai.LobbyChatLogCell.ViewData x) => !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.IsMutedUserId(x.UserId)).ToList();
			global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell> wrappedLogCells = _wrappedLogCells;
			int count = wrappedLogCells.Count;
			int count2 = list.Count;
			if (count - count2 >= 1)
			{
				int num = (count - count2) & ~((int)((uint)(count - count2) >> 31 << 31) >> 31);
				while (true)
				{
					UnityEngine.Object.Destroy(wrappedLogCells[wrappedLogCells.Count + -1].gameObject);
					global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell> wrappedLogCells2 = _wrappedLogCells;
					wrappedLogCells2.RemoveAt(wrappedLogCells2.Count + -1);
					if (num == 1)
					{
						break;
					}
					wrappedLogCells = _wrappedLogCells;
					num += -1;
				}
				count2 = list.Count;
			}
			int maxWrappedChatCellCount = _maxWrappedChatCellCount;
			int num2 = count2 - maxWrappedChatCellCount;
			if ((num2 & ~((int)((uint)num2 >> 31 << 31) >> 31)) >= count2)
			{
				return;
			}
			int num3 = 0;
			while (true)
			{
				int num4 = count2 - maxWrappedChatCellCount;
				int num5 = (num4 & ~((int)((uint)num4 >> 31 << 31) >> 31)) + num3;
				int count3 = _wrappedLogCells.Count;
				global::Sekai.LobbyChatLogCell.ViewData viewData = list[num5];
				if (count3 > num3)
				{
					_wrappedLogCells[num3].Setup(viewData);
					_wrappedLogCells[num3].ChangeBlockStatus(global::Sekai.Utility.UserDataUtility.IsOwnBlockedUser(viewData.UserId));
				}
				else
				{
					AddLogToWrappedList(viewData, num5);
				}
				int num6 = count2 - maxWrappedChatCellCount;
				if ((num6 & ~((int)((uint)num6 >> 31 << 31) >> 31)) + (num3 + 1) >= list.Count)
				{
					break;
				}
				num3++;
			}
		}

		private void UpdateListTransform()
		{
			global::UnityEngine.RectTransform cellRoot = _cellRoot;
			_cellPutPosition = global::UnityEngine.Vector2.zero;
			global::UnityEngine.Vector2 sizeDelta = cellRoot.sizeDelta;
			_scrollRectArea = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x
			};
			if (_cellRoot != null)
			{
				_cellRoot.sizeDelta = _scrollRectArea;
			}
			foreach (global::Sekai.LobbyChatLogCell allLogCell in _allLogCells)
			{
				if (allLogCell.gameObject.activeSelf)
				{
					global::UnityEngine.Transform transform = allLogCell.transform;
					global::UnityEngine.Vector2 anchoredPosition = (transform as global::UnityEngine.RectTransform).anchoredPosition;
					float y = _cellPutPosition.y;
					((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition.x,
						y = y
					};
					float cellHeight = allLogCell.GetCellHeight();
					float y2 = _cellPutPosition.y;
					float y3 = _scrollRectArea.y;
					global::UnityEngine.RectTransform cellRoot2 = _cellRoot;
					_cellPutPosition.y = y2 - cellHeight;
					_scrollRectArea.y = cellHeight + y3;
					if (cellRoot2 != null)
					{
						_cellRoot.sizeDelta = _scrollRectArea;
					}
				}
			}
			global::UnityEngine.Transform transform2 = _customScrollRect.transform;
			float y4;
			global::UnityEngine.RectTransform cellRoot3;
			if (((transform2 is not null) ? (transform2 as global::UnityEngine.RectTransform) : null) != null)
			{
				y4 = global::CP.MathUtility.ClampMin(_scrollRectArea.y + -536f, 0f);
				cellRoot3 = _cellRoot;
			}
			else
			{
				cellRoot3 = _cellRoot;
				y4 = 0f;
			}
			cellRoot3.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = 24f,
				y = y4
			};
			UpdateWindowStatusView();
		}

		public void UpdateContent()
		{
			UpdateWrappedLogCells();
			if (_cellDataList.Count() >= 1)
			{
				int num = 0;
				while (true)
				{
					global::Sekai.LobbyChatLogCell.ViewData viewData = _cellDataList[num];
					_allLogCells[num].ChangeBlockStatus(global::Sekai.Utility.UserDataUtility.IsOwnBlockedUser(viewData.UserId));
					if (num + 1 >= _cellDataList.Count())
					{
						break;
					}
					num++;
				}
				UpdateListTransform();
			}
			else
			{
				UpdateListTransform();
			}
		}

		private void UpdateWrappedChatlogsPosition()
		{
			global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell> wrappedLogCells = _wrappedLogCells;
			int num = 0;
			float num2 = 0f;
			while (num < wrappedLogCells.Count)
			{
				float cellHeight = wrappedLogCells[num].GetCellHeight();
				wrappedLogCells = _wrappedLogCells;
				num++;
				num2 += cellHeight;
			}
			global::UnityEngine.Rect rect = _lastTwoListWrap.rect;
			global::System.Collections.Generic.List<global::Sekai.LobbyChatLogCell> wrappedLogCells2 = _wrappedLogCells;
			if (num2 < rect.height)
			{
				int num3 = 0;
				float num4 = 0f;
				while (num3 < wrappedLogCells2.Count)
				{
					global::UnityEngine.Transform transform = wrappedLogCells2[num3].transform;
					global::UnityEngine.Vector2 anchoredPosition = (transform as global::UnityEngine.RectTransform).anchoredPosition;
					((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition.x,
						y = num4
					};
					float cellHeight2 = _wrappedLogCells[num3].GetCellHeight();
					wrappedLogCells2 = _wrappedLogCells;
					num3++;
					num4 -= cellHeight2;
				}
				return;
			}
			int count = wrappedLogCells2.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num5 = count + -1;
			float num6 = 0f;
			while (true)
			{
				float cellHeight3 = wrappedLogCells2[num5].GetCellHeight();
				global::UnityEngine.Transform transform2 = _wrappedLogCells[num5].transform;
				global::UnityEngine.Vector2 anchoredPosition2 = (transform2 as global::UnityEngine.RectTransform).anchoredPosition;
				global::UnityEngine.Rect rect2 = _lastTwoListWrap.rect;
				((global::UnityEngine.RectTransform)transform2).anchoredPosition = new global::UnityEngine.Vector2
				{
					x = anchoredPosition2.x,
					y = -(rect2.height - (num6 + cellHeight3))
				};
				if (num5 + -1 < 0)
				{
					break;
				}
				wrappedLogCells2 = _wrappedLogCells;
				num5 += -1;
				num6 += cellHeight3;
			}
		}

		private void OnClickOpen()
		{
			Status = (WindowStatus)(((!Status.Equals(WindowStatus.Open)) ? 1 : 0) & 1);
			HideChatButtonList();
			UpdateWindowStatusView();
		}

		private void OnHide()
		{
			Hide();
		}

		private void UpdateWindowStatusView()
		{
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			switch (Status)
			{
			case WindowStatus.Hide:
				_chatWrapCanvas.alpha = 0f;
				_chatWrapCanvas.interactable = false;
				_chatWrapCanvas.blocksRaycasts = false;
				_smallChatWrapCanvas.alpha = 0f;
				_smallChatWrapCanvas.interactable = false;
				_smallChatWrapCanvas.blocksRaycasts = false;
				_scrollBar.SetActive(value: false);
				_listViewCanvas.alpha = 0f;
				_openButton.gameObject.SetActive(value: false);
				_buttonRoot.Hide();
				SetClickEnable(state: false);
				break;
			case WindowStatus.Open:
			{
				_chatWrapCanvas.alpha = 1f;
				_chatWrapCanvas.interactable = true;
				_chatWrapCanvas.blocksRaycasts = true;
				_smallChatWrapCanvas.alpha = 0f;
				_smallChatWrapCanvas.interactable = false;
				_smallChatWrapCanvas.blocksRaycasts = false;
				_scrollBar.SetActive(value: true);
				_listViewCanvas.alpha = 1f;
				global::UnityEngine.Vector2 sizeDelta4 = rectTransform.sizeDelta;
				rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta4.x,
					y = 560f
				};
				global::UnityEngine.RectTransform bg3 = _bg;
				global::UnityEngine.Vector2 sizeDelta5 = bg3.sizeDelta;
				bg3.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta5.x,
					y = 560f
				};
				global::UnityEngine.RectTransform bg4 = _bg;
				global::UnityEngine.RectTransform front2 = _front;
				global::UnityEngine.Vector2 sizeDelta6 = bg4.sizeDelta;
				front2.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta6.x,
					y = 560f
				};
				_arrwow.transform.localScale = new global::UnityEngine.Vector3
				{
					x = 1f,
					y = -1f,
					z = 1f
				};
				_openButton.gameObject.SetActive(value: true);
				SetClickEnable(state: true);
				SetPosition(_windowRectTransform.anchoredPosition);
				break;
			}
			case WindowStatus.Close:
			{
				_listViewCanvas.alpha = 0f;
				_scrollBar.SetActive(value: false);
				_chatWrapCanvas.alpha = 1f;
				_chatWrapCanvas.interactable = false;
				_chatWrapCanvas.blocksRaycasts = false;
				_smallChatWrapCanvas.alpha = 1f;
				_smallChatWrapCanvas.interactable = true;
				_smallChatWrapCanvas.blocksRaycasts = true;
				global::UnityEngine.Vector2 sizeDelta = rectTransform.sizeDelta;
				rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta.x,
					y = 224f
				};
				global::UnityEngine.RectTransform bg = _bg;
				global::UnityEngine.Vector2 sizeDelta2 = bg.sizeDelta;
				bg.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta2.x,
					y = 224f
				};
				global::UnityEngine.RectTransform bg2 = _bg;
				global::UnityEngine.RectTransform front = _front;
				global::UnityEngine.Vector2 sizeDelta3 = bg2.sizeDelta;
				front.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta3.x,
					y = 224f
				};
				_openButton.gameObject.SetActive(value: true);
				_arrwow.transform.localScale = global::UnityEngine.Vector3.one;
				SetClickEnable(state: true);
				if (gameObject.activeInHierarchy)
				{
					UpdateWrappedChatlogsPosition();
				}
				break;
			}
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickPlayerDetail(string userId)
		{
			HideChatButtonList();
			
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.OtherProfile);
			
			{
				return;
			}
			
			
		}

		

		private void ShowReportDialog(int index, string otherUserId)
		{
			global::Sekai.CommunityReportUtility.ShowCommunityReportDialog().OnClick = (global::Sekai.CommunityReportUtility.CommunityReportCategory isProfile, global::System.Collections.Generic.List<global::Sekai.CommunityReportUtility.CommunityReportType> list) =>
			{
				global::Sekai.CommunityReportUtility.ExecutePostChekiCommunityReport(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.RoomId, global::CP.TextUtility.StringToLong(otherUserId), global::CP.TextUtility.StringToLong(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.MysekaiOwnerId), list.ToArray(), global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.ChatLogManager>.Instance.GetReportContextLogs(index).ToArray(), () =>
				{
					MysekaiChatWindow mysekaiChatWindow = this;
					string source = otherUserId;
					mysekaiChatWindow._buttonRoot.SetEnableReportButton(global::CP.TextUtility.StringToLong(source));
				});
			};
		}

		public void HideChatButtonList()
		{
			_buttonRoot.Hide();
			_allLogCells.ForEach((global::Sekai.LobbyChatLogCell logCell) =>
			{
				logCell.Selected = false;
			});
			_wrappedLogCells.ForEach((global::Sekai.LobbyChatLogCell logCell) =>
			{
				logCell.Selected = false;
			});
		}

		public void Hide()
		{
			Status = WindowStatus.Hide;
			UpdateWindowStatusView();
			_hideButton.SetActive(isActive: false);
		}

		public void Show()
		{
			Status = (WindowStatus)((((_cellDataList.Count == 0) ? 1 : 0) & 1) << 1);
			UpdateWindowStatusView();
			_hideButton.SetActive(Status != WindowStatus.Hide);
		}

		private void SetClickEnable(bool state)
		{
			if (_clickDetector != null)
			{
				_clickDetector.enabled = state;
			}
			else
			{
				global::CP.LogUtility.LogError("ClickDetector is null");
			}
		}
	}
}
