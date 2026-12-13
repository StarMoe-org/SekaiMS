using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class NPCAvatarUtility
	{
		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter> CreateCharacterRandomPosition(int characterId, global::System.Threading.CancellationToken ct, int maxDistance = 3)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.IsExistNPC(characterId), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			NPCAvatarPresenter character = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(characterId);
			NPCAvatarPresenter result;
			if (character != null)
			{
				ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.home_site);
				if (site == null)
				{
					result = null;
				}
				else
				{
					site.SiteModel.UpdateWalkableGridPositionList();
					global::UnityEngine.Vector3 randomPosition = GetRandomPosition(site);
					await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => !character.IsInitialized(), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
					character.ForceSetPosition(randomPosition);
					character.Show();
					if (character.TryCancelCurrentObjective())
					{
						character.ForceUpdateObjective();
					}
					result = character;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		private static global::UnityEngine.Vector3 GetRandomPosition(ISiteController siteController)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.GridPosition> walkableGridPositionList = siteController.SiteModel.WalkableGridPositionList;
			float z;
			float y2;
			float x2;
			if (walkableGridPositionList.Any())
			{
				global::UnityEngine.Vector3 vector = walkableGridPositionList.RandomPick().ToFieldPosition().ToVector3();
				float x = vector.x;
				float y = vector.y;
				z = vector.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				x2 = global::UnityEngine.Vector3.zero.x;
				y2 = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}
	}
}
