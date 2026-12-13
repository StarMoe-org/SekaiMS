using CP;
using Cysharp.Threading.Tasks;

namespace Sekai.Mysekai
{
	public static class MysekaiPlayerFixtureAction
	{
		public static void OnClickGimmickAction(MysekaiUniqueID uid)
		{
			FixtureController fixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(uid);
			if (!global::CP.GameObjectUtility.IsNull(fixture) && !fixture.IsPlayOneShotGimmick())
			{
				fixture.SwitchGimmickFixtureState();
				PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				player.ActionData.SetLookAtTarget(fixture.ViewObject);
				player.ChangeState(PlayerActionState.SwitchGimmick);
			}
		}

		public static void OnClickTimelineFixtureAction(MysekaiUniqueID uniqueID)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.OnClickFixtureTimelineButtonAsync(uniqueID).Forget();
		}
	}
}
