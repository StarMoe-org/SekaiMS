using System;
using Cysharp.Threading.Tasks;
using Sekai.FSM;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiPhotoFrameSelectState : global::Sekai.FSM.IState, global::System.IDisposable
	{
		private MysekaiSelectFrameView _selectFrameView;

		public MysekaiPhotoFrameSelectState(MysekaiSelectFrameView selectFrameView)
		{
			if (!(selectFrameView == null))
			{
				_selectFrameView = selectFrameView;
				return;
			}
			throw new global::System.ArgumentNullException("selectFrameView is null.");
		}

		public void SetPhotoTexture(global::UnityEngine.Texture2D photoTexture)
		{
			_selectFrameView.SetPhotoTexture(photoTexture);
		}

		public void OnEnter()
		{
			MysekaiUtility.EnableJoyStick(isEnable: false);
			MysekaiUtility.EnableGestureLayer(isEnable: false);
			_selectFrameView.Refresh();
			_selectFrameView.Show();
			_selectFrameView.InitToken();
			_selectFrameView.PlayPhotoShotAnimation().Forget();
		}

		public void OnUpdate()
		{
		}

		public void OnExit()
		{
			_selectFrameView.Hide();
		}

		public void Dispose()
		{
			_selectFrameView.Dispose();
		}
	}
}
