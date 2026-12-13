using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.Multi;

namespace Sekai.Mysekai
{
	public class ImmediatelyTimelineLowerState : NPCLowerStateBase
	{
		private enum Phase
		{
			PlayingTimeline,
			Done
		}

		private readonly string _timelineAssetBundleName;

		private readonly string _timelineAssetName;

		private readonly MysekaiUniqueID _fixtureUId;

		private readonly NPCAvatarPresenter _mainCharacter;

		private readonly global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> _npcAvatarPresenters;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> _fixtureNpcActionLocateDataList;

		private Phase _phase;

		private bool _isTimelineCompleted;

		private global::System.Threading.CancellationTokenSource _cts;

		private FixtureController _targetFixture;

		public override bool CanBeRecruited => false;

		public override bool CanInterrupt => false;

		public ImmediatelyTimelineLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters, global::System.Collections.Generic.List<global::Sekai.Mysekai.Multi.FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
			: base(presenter, model, arrivalContext)
		{
			_timelineAssetBundleName = timelineAssetBundleName;
			_timelineAssetName = timelineAssetName;
			_fixtureUId = fixtureUId;
			_mainCharacter = mainCharacter;
			_npcAvatarPresenters = npcAvatarPresenters;
			_fixtureNpcActionLocateDataList = fixtureNpcActionLocateDataList;
		}

		protected override void OnEnter()
		{
			_phase = Phase.Done;
			_isTimelineCompleted = false;
			_targetFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(_fixtureUId);
			if (_targetFixture != null)
			{
				global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline = new global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureTimeline();
				masterMysekaiCharacterTalkFixtureTimeline.id = 0;
				masterMysekaiCharacterTalkFixtureTimeline.assetbundleName = _timelineAssetName;
				masterMysekaiCharacterTalkFixtureTimeline.groupId = 0;
				masterMysekaiCharacterTalkFixtureTimeline.mysekaiCharacterTalkActionPointId = 0;
				NPCAvatarAITalkData nPCAvatarAITalkData = NPCAvatarAITalkData.CreateImmediatelyTimelineTalkData(_targetFixture, _timelineAssetBundleName, _timelineAssetName, _mainCharacter, _npcAvatarPresenters?.ToList(), _fixtureNpcActionLocateDataList, masterMysekaiCharacterTalkFixtureTimeline);
				_model.AIModel.SetTweetId(nPCAvatarAITalkData.MasterMysekaiCharacterTalk);
				_model.AIModel.SetAITalkDataDirectly(nPCAvatarAITalkData);
				NPCAvatarModel model = _model;
				_targetFixture.SetNPCOnlyTalkUsingFlag(isUsing: true, model.CharacterUnitId, NPCAvatarAITalkType.ImmediatelyFixture);
				_presenter.ChangeStateTypeOnly(NPCActionStateType.FixtureAction);
				_cts = new global::System.Threading.CancellationTokenSource();
				PlayTimelineBridgeAsync().Forget();
				_phase = Phase.PlayingTimeline;
			}
		}

		protected override void OnUpdate()
		{
			Phase phase = _phase;
			switch (phase)
			{
			case Phase.PlayingTimeline:
				if (_isTimelineCompleted)
				{
					_phase = Phase.Done;
				}
				break;
			case Phase.Done:
				IsComplete = (phase & (Phase)0xFF) != 0;
				break;
			}
		}

		protected override void OnExit()
		{
			global::System.Threading.CancellationTokenSource cts = _cts;
			if (cts != null)
			{
				cts.Cancel();
				_cts?.Dispose();
			}
			_cts = null;
			if (_targetFixture != null)
			{
				FixtureManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance;
				NPCAvatarModel model = _model;
				instance.ReleaseUsingFixture(targetFixture: _targetFixture, characterUnitId: model.CharacterUnitId);
			}
			_model.AIModel.ClearAITalkData();
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid PlayTimelineBridgeAsync()
		{
			try
			{
				await NPCFixtureTimelineUtility.PlaySingleFixtureTimelineAsync(_presenter, _model, _cts.Token).SuppressCancellationThrow();
			}
			finally
			{
				_isTimelineCompleted = true;
			}
		}
	}
}
