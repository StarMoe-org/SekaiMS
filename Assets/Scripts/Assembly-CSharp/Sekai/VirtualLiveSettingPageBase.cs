using System;
using UnityEngine;

namespace Sekai
{
	public abstract class VirtualLiveSettingPageBase : global::UnityEngine.MonoBehaviour
	{
		public global::System.Action<bool, global::Sekai.VirtualLiveSettingPageBase> OnShowed;

		public global::System.Action<bool, global::Sekai.VirtualLiveSettingPageBase> OnChanged;

		public global::System.Action OnSetting;

		public bool ExistsUnreadHistory { get; protected set; }

		public bool EnableChangedData { get; set; } = true;

		public abstract void InitializeData();

		public abstract void Show();

		public abstract void Hide();

		public abstract void Setup();

		public abstract void Decide();

		public abstract string GetName();

		protected string GetEmptyName()
		{
			return WordingManager.Get("WORD_NO_SELECTING");
		}
	}
}
