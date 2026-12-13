using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Mysekai.ActionButton
{
	public class MysekaiActionButtonsView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private MysekaiActionButtonBase[] _actionButtonBases;

		public MysekaiActionButtonBase[] ActionButtonBases => _actionButtonBases;

		public void ShowButton(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerActionButtonType> addButtonTypes)
		{
			MysekaiActionButtonBase[] actionButtonBases = _actionButtonBases;
			if (actionButtonBases.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MysekaiActionButtonBase mysekaiActionButtonBase = actionButtonBases[(nint)num];
					mysekaiActionButtonBase.ShowObject(mysekaiActionButtonBase._type == actionButtonType);
					if (num2 + 1 >= actionButtonBases.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				UpdateAddButtons(addButtonTypes);
			}
			else
			{
				UpdateAddButtons(addButtonTypes);
			}
		}

		public MysekaiActionButtonBase GetView(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType)
		{
			return _actionButtonBases.FirstOrDefault((MysekaiActionButtonBase x) => x._type == actionButtonType);
		}

		public void SetChangeButton(bool flag)
		{
			MysekaiActionButtonBase[] actionButtonBases = _actionButtonBases;
			if (actionButtonBases.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MysekaiActionButtonBase mysekaiActionButtonBase = actionButtonBases[(nint)num];
				if (mysekaiActionButtonBase._type == global::Sekai.Mysekai.PlayerActionButtonType.ChangeActionTarget)
				{
					mysekaiActionButtonBase.ShowObject(flag);
				}
				if (num2 + 1 >= actionButtonBases.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void HideButton(global::Sekai.Mysekai.PlayerActionButtonType type)
		{
			MysekaiActionButtonBase[] actionButtonBases = _actionButtonBases;
			if (actionButtonBases.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MysekaiActionButtonBase mysekaiActionButtonBase = actionButtonBases[(nint)num];
				if (mysekaiActionButtonBase._type == type)
				{
					mysekaiActionButtonBase.ShowObject(flag: false);
				}
				if (num2 + 1 >= actionButtonBases.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void OneTimeShowButton(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType)
		{
			MysekaiActionButtonBase[] actionButtonBases = _actionButtonBases;
			if (actionButtonBases.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MysekaiActionButtonBase mysekaiActionButtonBase = actionButtonBases[(nint)num];
				if (mysekaiActionButtonBase._type == actionButtonType)
				{
					mysekaiActionButtonBase.ShowObject(flag: true);
				}
				if (num2 + 1 >= actionButtonBases.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void HideAllButtons()
		{
			MysekaiActionButtonBase[] actionButtonBases = _actionButtonBases;
			if (actionButtonBases.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				actionButtonBases[(nint)num].ShowObject(flag: false);
				if (num2 + 1 >= actionButtonBases.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Dispose()
		{
			MysekaiActionButtonBase[] actionButtonBases = _actionButtonBases;
			if (actionButtonBases.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				actionButtonBases[(nint)num].Dispose();
				if (num2 + 1 >= actionButtonBases.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void UpdateAddButtons(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerActionButtonType> addButtonTypes)
		{
			MysekaiActionButtonBase[] actionButtonBases = _actionButtonBases;
			if (actionButtonBases.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MysekaiActionButtonBase mysekaiActionButtonBase = actionButtonBases[(nint)num];
				if (addButtonTypes.Contains(mysekaiActionButtonBase._type))
				{
					mysekaiActionButtonBase.ShowObject(flag: true);
				}
				if (num2 + 1 >= actionButtonBases.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void HideActionButtonIgnoreAddButtons(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerActionButtonType> addButtonTypes)
		{
			MysekaiActionButtonBase[] actionButtonBases = _actionButtonBases;
			if (actionButtonBases.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MysekaiActionButtonBase mysekaiActionButtonBase = actionButtonBases[(nint)num];
				if (!addButtonTypes.Contains(mysekaiActionButtonBase._type))
				{
					mysekaiActionButtonBase.ShowObject(flag: false);
				}
				if (num2 + 1 >= actionButtonBases.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void ShowAddButtonOnly(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerActionButtonType> modelAddButtonTypes)
		{
			MysekaiActionButtonBase[] actionButtonBases = _actionButtonBases;
			if (actionButtonBases.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MysekaiActionButtonBase mysekaiActionButtonBase = actionButtonBases[(nint)num];
				mysekaiActionButtonBase.ShowObject(modelAddButtonTypes.Contains(mysekaiActionButtonBase._type));
				if (num2 + 1 >= actionButtonBases.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void UpdateButtonsView(global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.PlayerActionButtonType> disableActionButtonTypes = null)
		{
			MysekaiActionButtonBase[] actionButtonBases = _actionButtonBases;
			if (actionButtonBases.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				actionButtonBases[(nint)num].ChangeEnableView(disableActionButtonTypes);
				if (num2 + 1 >= actionButtonBases.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
