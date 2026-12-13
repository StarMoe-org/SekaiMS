using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using CP;
using Sekai.Avatar;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class AudienceRenderStudio : ModelRenderStudioBase
	{
		private global::Sekai.Avatar.RenderAudienceAvatar renderAudienceAvatar;

		public async void CreateModel(global::Sekai.Avatar.AvatarData data, int layer, global::System.Action onFinished, global::System.Threading.CancellationToken token)
		{
			await UnloadModel();
			if (!token.IsCancellationRequested)
			{
				renderAudienceAvatar = await global::Sekai.Utility.AvatarUtility.CreateRenderAudienceAvatarAsync(data, stageRoot, layer, token);
				if (!token.IsCancellationRequested)
				{
					renderAudienceAvatar.transform.localPosition = global::UnityEngine.Vector3.zero;
					model = renderAudienceAvatar.gameObject;
					global::CP.SystemUtility.SafeCallback(onFinished);
				}
			}
		}

		public async void ChangeModel(global::Sekai.Avatar.AvatarData data, int layer, global::System.Action onFinished, global::System.Threading.CancellationToken token)
		{
			if (renderAudienceAvatar != null)
			{
				await renderAudienceAvatar.UpdateAvatarAsync(data, layer);
			}
			if (!token.IsCancellationRequested)
			{
				global::CP.SystemUtility.SafeCallback(onFinished);
			}
		}

		public void PlayMotion(MasterAvatarMotion motion, float fadeTime, global::CP.PlayableAnimatorLoopType loopType)
		{
			renderAudienceAvatar?.ChangeMotion(motion, fadeTime, loopType);
		}

		public void PlayIdle()
		{
			renderAudienceAvatar?.PlayIdle();
		}
	}
}
