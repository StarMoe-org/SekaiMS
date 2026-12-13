using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class NPCAvatarEmoticonPresenter
	{
		private NPCAvatarView _npcAvatarView;

		private IAvatarEmoticonView _view;

		private global::System.Threading.CancellationToken _ct;

		public async global::Cysharp.Threading.Tasks.UniTask ShowEmoticonAsync(string label, NPCAvatarView view, global::System.Threading.CancellationToken ct, global::UnityEngine.Camera targetCamera = null, bool isPlaySE = true, bool useRootTransform = false)
		{
			_ct = ct;
			_npcAvatarView = view;
			_view = await EmoticonFactory.CreateEmoticonAsync(label);
			IAvatarEmoticonView view2 = _view;
			if (view2 != null)
			{
				switch (view2.AvatarEmoticonViewType)
				{
				case AvatarEmoticonViewType.Sprite:
				{
					if (view is null)
					{
						throw new global::System.NullReferenceException();
					}
					IAvatarEmoticonView view4 = _view;
					bool flag4 = isPlaySE;
					if (view4 != null)
					{
						bool flag5 = view4 is AvatarEmoticonSpriteView;
						if (!flag5)
						{
							throw new global::System.InvalidCastException();
						}
						if (!flag5)
						{
							throw new global::System.InvalidCastException();
						}
					}
					view.ShowEmoticon(view4 as AvatarEmoticonSpriteView, targetCamera, flag4);
					break;
				}
				case AvatarEmoticonViewType.Particle:
				{
					if (view is null)
					{
						throw new global::System.NullReferenceException();
					}
					IAvatarEmoticonView view3 = _view;
					bool flag = isPlaySE;
					bool flag2 = useRootTransform;
					if (view3 != null)
					{
						bool flag3 = view3 is AvatarEmoticonParticleView;
						if (!flag3)
						{
							throw new global::System.InvalidCastException();
						}
						if (!flag3)
						{
							throw new global::System.InvalidCastException();
						}
					}
					view.ShowEmoticon(view3 as AvatarEmoticonParticleView, targetCamera, flag, flag2);
					break;
				}
				}
			}
			else
			{
				global::CP.LogUtility.LogError("指定されたエモティコンは存在しませんでした :" + label);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask HideEmoticon()
		{
			await _npcAvatarView.DeleteEmoticonAsync(_ct);
		}
	}
}
