using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using Sekai.Mysekai.Event;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	public class LoopFlagBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::System.Collections.Generic.List<int> _npcList = new global::System.Collections.Generic.List<int>();

		private bool _isOnPlayActionCalled;

		private bool _isOnEndActionCalled;

		public LoopFlagClip clip;

		public global::UnityEngine.Playables.PlayableDirector director { get; set; }

		public global::System.Action OnBehaviourPlayAction { get; set; }

		public global::System.Action OnBehaviourEndAction { get; set; }

		public bool LoopFlag { get; set; }

		public bool SkipFlag { get; set; }

		public bool EnableTalkFlag { get; set; }

		public double EndTime { get; set; }

		public bool IsStarted { get; private set; }

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			EnableTalkFlag = clip.EnableTalkFlag;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (EnableTalkFlag && global::UnityEngine.Application.isPlaying)
			{
				if (!_isOnPlayActionCalled)
				{
					global::System.Action action = OnBehaviourPlayAction;
					_isOnPlayActionCalled = true;
					action?.Invoke();
				}
				bool flag = TryCacheNPCList();
				SetNPCEnableTalk(enable: true);
				SetNPCIsFixtureActionAndTimelineLoop(enable: false);
				if (!CheckIsTalkingNPC())
				{
					SetNPCChangeFixtureActionIdleState();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.UpdateTalkActionButtonState, new global::Sekai.Mysekai.Event.UpdateTalkActionButtonStateEventData(global::Sekai.Mysekai.MysekaiEventType.UpdateTalkActionButtonState));
			}
			double time = director.time;
			double duration = playable.GetDuration();
			bool flag2 = SkipFlag;
			EndTime = time + duration;
			if (flag2)
			{
				director.time = time + duration;
			}
			IsStarted = true;
		}

		private void SetNPCChangeFixtureActionIdleState()
		{
			foreach (int npc in _npcList)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(npc)?.ChangeState(global::Sekai.Mysekai.NPCActionStateType.FixtureActionIdle);
			}
		}

		private void SetNPCEnableTalk(bool enable)
		{
			foreach (int npc in _npcList)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(npc)?.SetTalkEnabled(enable);
			}
		}

		private void SetNPCIsFixtureActionAndTimelineLoop(bool enable)
		{
			foreach (int npc in _npcList)
			{
				global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(npc);
			}
		}

		private void SetNPCEnableIK(bool enable)
		{
			foreach (int npc in _npcList)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(npc)?.SetIKEnabled(enable);
			}
		}

		private bool TryCacheNPCList()
		{
			if (_npcList.IsNullOrEmpty())
			{
				global::Sekai.Mysekai.FixtureView fixtureView = director.gameObject.transform.parent.GetComponent<global::Sekai.Mysekai.FixtureView>();
				foreach (FixtureTimelineData item in ((global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.FixtureTimelineData>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>.Instance.NpcFixtureTimelineDataList).Where((FixtureTimelineData x) => x.Controller.FixtureUID == fixtureView.UniqueId))
				{
					foreach (global::Sekai.Mysekai.NPCAvatarPresenter actionPresenter in item.ActionPresenters)
					{
						if (!_npcList.Contains(actionPresenter.CharacterUnitId))
						{
							_npcList.Add(actionPresenter.CharacterUnitId);
						}
					}
				}
				return true;
			}
			return true;
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			if (!IsStarted || director == null)
			{
				return;
			}
			if (LoopFlag)
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = director;
				playableDirector.time -= playable.GetDuration();
			}
			else if (EnableTalkFlag && global::UnityEngine.Application.isPlaying)
			{
				SetNPCEnableTalk(enable: false);
				SetNPCIsFixtureActionAndTimelineLoop(enable: false);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(global::Sekai.Mysekai.MysekaiEventType.UpdateTalkActionButtonState, new global::Sekai.Mysekai.Event.UpdateTalkActionButtonStateEventData(global::Sekai.Mysekai.MysekaiEventType.UpdateTalkActionButtonState));
				if (!_isOnEndActionCalled)
				{
					global::System.Action action = OnBehaviourEndAction;
					_isOnEndActionCalled = true;
					action?.Invoke();
				}
			}
		}

		private bool CheckIsTalkingNPC()
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<int>.Enumerator enumerator = _npcList.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					int current = enumerator.Current;
					global::Sekai.Mysekai.NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(current);
					if (nPCAvatarPresenter == null || !nPCAvatarPresenter.IsTalking)
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}
	}
}
