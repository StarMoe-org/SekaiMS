using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class VirtualLiveAvatarMotionSelector : VirtualLiveSelectorBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton closeButton;

		[global::UnityEngine.SerializeField]
		private SubWindowAnimationBase _subWindowAnimation;

		private global::System.Collections.Generic.List<global::Sekai.MasterAvatarMotion> cellDataList;

		public global::System.Action<int> OnClickEmote;

		public override void Setup()
		{
			base.Setup();
			if (_subWindowAnimation != null)
			{
				_subWindowAnimation.InitializeAnimation();
			}
			closeButton.RemoveAllAndAddListener(Close);
		}

		protected override void CreateCellList()
		{
			try
			{
				cellDataList = new global::System.Collections.Generic.List<global::Sekai.MasterAvatarMotion>();
				foreach (UserAvatarMotionFavorite item in (from x in global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatarMotionFavorites.ToList()
					orderby x.num
					select x).Take(5).ToList())
				{
					MasterAvatarMotion masterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(item.avatarMotionId);
					cellDataList.Add(masterAvatarMotion);
				}
			}
			catch (global::System.Exception message)
			{
				global::UnityEngine.Debug.LogError(message);
			}
		}

		public override void Open()
		{
			base.Open();
			if (_subWindowAnimation != null)
			{
				_subWindowAnimation.OpenAnimation();
			}
		}

		public override void Close()
		{
			base.Close();
			if (_subWindowAnimation != null)
			{
				global::System.Threading.CancellationToken cancellationTokenOnDestroy = _subWindowAnimation.GetCancellationTokenOnDestroy();
				_subWindowAnimation.CloseAnimation(cancellationTokenOnDestroy).Forget();
			}
		}

		protected override int GetCellNum()
		{
			return cellDataList.Count;
		}

		protected override void OnSetupCell(global::Sekai.UI.ListViewItem item, int index)
		{
			(item as VirtualLiveAvatarMotionCell).Setup(cellDataList[index]);
		}

		protected override void OnInstantiateCell(global::Sekai.UI.ListViewItem item)
		{
			global::System.Action<global::Sekai.MasterAvatarMotion> onClick = OnClickCell;
			VirtualLiveAvatarMotionCell virtualLiveAvatarMotionCell = item as VirtualLiveAvatarMotionCell;
			virtualLiveAvatarMotionCell.OnClick = onClick;
			VirtualLiveAvatarMotionCell virtualLiveAvatarMotionCell2 = virtualLiveAvatarMotionCell;
		}

		private void OnClickCell(MasterAvatarMotion master)
		{
			global::CP.SystemUtility.SafeCallback(OnClickEmote, master.id);
			Close();
		}
	}
}
