using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class AvatarFactory
	{
		public static NPCAvatarPresenter CreateNPCAvatarForMulti(int characterId, NPCAvatarView npcAvatarView, int visitCount)
		{
			NPCAvatarPresenter nPCAvatarPresenter = new NPCAvatarPresenter();
			nPCAvatarPresenter.SetUpForMulti(characterId, npcAvatarView, visitCount);
			return nPCAvatarPresenter;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask CreatePlayerAvatar(bool isSolo, MysekaiAudienceAvatarInfo audienceAvatarInfo, global::UnityEngine.Transform parent, PlayerAvatarView playerView, global::System.Threading.CancellationToken ct)
		{
			await new PlayerAvatarPresenter().SetUp(audienceAvatarInfo, playerView, parent, ct);
		}
	}
}
