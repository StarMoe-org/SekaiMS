using System;
using Sekai.FSM;

namespace Sekai.Mysekai
{
	public class GameStateMachine : global::Sekai.FSM.StateMachine<global::Sekai.Mysekai.GameStateType>
	{
		public GameStateMachine()
			: base(global::System.Enum.GetValues(typeof(GameStateType)).Length)
		{
			SetUp();
		}

		private void SetUp()
		{
			Add(GameStateType.Normal, new NormalGameState());
			Add(GameStateType.Edit, new EditGameState());
			Add(GameStateType.Talk, new TalkGameState());
			Add(GameStateType.SomeCharacterTalk, new SomeCharacterTalkGameState());
			Add(GameStateType.Harvest, new HarvestGameState());
			Add(GameStateType.CutScene, new CutSceneGameState());
			Add(GameStateType.LearnSiteEnvironment, new LearnSiteEnvironmentGameState());
			Add(GameStateType.PhotoShot, new PhotoShotGameState());
			Add(GameStateType.Sketch, new SketchGameState());
			Add(GameStateType.SiteMove, new SiteMoveGameState());
			Add(GameStateType.LevelUpMyRoomSite, new LevelUpMyRoomSiteGameState());
			Add(GameStateType.Delivery, new DeliveryGameState());
		}
	}
}
