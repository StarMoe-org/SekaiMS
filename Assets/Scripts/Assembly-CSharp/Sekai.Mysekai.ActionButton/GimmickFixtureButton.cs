using System;
using System.Threading;
using CP.Extensions;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ActionButton
{
	[global::UnityEngine.RequireComponent(typeof(global::Sekai.Mysekai.MysekaiCustomButton))]
	public class GimmickFixtureButton : MysekaiActionButtonBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiCustomButton __resekai__button_91212;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader __resekai__iconLoader_91213;

		private global::System.Threading.CancellationTokenSource _iconLoadCts;

		public new global::Sekai.Mysekai.MysekaiCustomButton Button => __resekai__button_91212;

		public void SetupIcon(global::Sekai.Mysekai.PlayerActionButtonType type)
		{
			string iconFileName = GetIconFileName(type);
			if (iconFileName.IsNullOrEmpty())
			{
				__resekai__iconLoader_91213.RawImage.gameObject.SetActive(value: false);
				return;
			}
			_iconLoadCts = new global::System.Threading.CancellationTokenSource();
			__resekai__iconLoader_91213.LoadAsync(global::Sekai.AssetBundleNames.GetMysekaiActionIconName(iconFileName), iconFileName, null, _iconLoadCts.Token).Forget();
		}

		public new void RemoveAllAndAddListener(global::System.Action action)
		{
			__resekai__button_91212.Button.RemoveAllAndAddListener(action);
		}

		public new void Dispose()
		{
			global::Sekai.UI.UITextureLoader iconLoader = __resekai__iconLoader_91213;
			if (iconLoader.LoadStatus == global::Sekai.AssetManager.BundleElementLoadStatus.ResourceLoading)
			{
				DisposeIconLoadCts();
			}
			else
			{
				iconLoader.Unload();
			}
		}

		private void DisposeIconLoadCts()
		{
			global::System.Threading.CancellationTokenSource iconLoadCts = _iconLoadCts;
			if (iconLoadCts != null)
			{
				if (!iconLoadCts.IsCancellationRequested)
				{
					_iconLoadCts.Cancel();
				}
				_iconLoadCts.Dispose();
				_iconLoadCts = null;
			}
		}

		private void OnDestroy()
		{
			Dispose();
		}

		private string GetIconFileName(global::Sekai.Mysekai.PlayerActionButtonType buttonType)
		{
			if ((uint)(buttonType + -1) < 22u && ((2453495u >> (int)(buttonType + -1)) & 1) != 0)
			{
				return buttonType switch
				{
					global::Sekai.Mysekai.PlayerActionButtonType.Talk => "icon_action_talk_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.GimmickFixture => "icon_action_gimmick_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.TimelineFixture => "icon_action_gimmick_wh", 
					(global::Sekai.Mysekai.PlayerActionButtonType)4 => "icon_action_talk_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.HouseEntry => "icon_action_home_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.OpenChest => "icon_action_chest_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.GateEdit => "icon_action_gate_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.OpenCraftTool => "icon_action_crafttool_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.OpenMysekaiInfo => "icon_action_mysekaiinformation_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.OpenMysekaiBGMSelect => "icon_action_bgm_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.OpenMysekaiConvert => "icon_action_convert_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.ChangeActionTarget => "btn_selectchange_h80_wh", 
					(global::Sekai.Mysekai.PlayerActionButtonType)13 => "icon_action_talk_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.OpenOtherMysekai => "icon_action_visit_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.OpenAvatarDressUp => "icon_action_avatardressup_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.Dash => "icon_action_talk_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.OpenSecretShop => "icon_action_secretshop_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.GoHomeSite => "icon_action_talk_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.LeaveMysekai => "icon_exit_room_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.Sketch => "icon_action_talk_wh", 
					global::Sekai.Mysekai.PlayerActionButtonType.Delivery => "icon_action_talk_wh", 
					_ => "icon_birthday_wh", 
				};
			}
			return string.Empty;
		}

		public void SetActive(bool active)
		{
			__resekai__button_91212.gameObject.SetActive(active);
		}

		public bool IsActive()
		{
			return __resekai__button_91212.gameObject.activeSelf;
		}
	}
}
