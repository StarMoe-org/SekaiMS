using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	[global::System.SerializableAttribute]
	public class LoopFlagClip : global::UnityEngine.Playables.PlayableAsset
	{
		[global::UnityEngine.SerializeField]
		private bool _loopFlag = true;

		[global::UnityEngine.SerializeField]
		private bool _enableTalkFlag = true;

		private global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, global::Sekai.Mysekai.Timeline.LoopFlagBehaviour> _behaviourDict = new global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, global::Sekai.Mysekai.Timeline.LoopFlagBehaviour>();

		public bool LoopFlag => _loopFlag;

		public bool EnableTalkFlag => _enableTalkFlag;

		public global::System.Action OnBehaviourPlayAction { get; set; }

		public global::System.Action OnBehaviourEndAction { get; set; }

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.LoopFlagBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Mysekai.Timeline.LoopFlagBehaviour>.Create(graph);
			LoopFlagBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.OnBehaviourPlayAction = OnBehaviourPlayAction;
			behaviour.OnBehaviourEndAction = OnBehaviourEndAction;
			behaviour.clip = this;
			behaviour.LoopFlag = true;
			behaviour.director = owner.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			_behaviourDict[owner] = behaviour;
			return scriptPlayable;
		}

		public void ChangeLoopFlagState(bool state, global::UnityEngine.GameObject owner)
		{
			if (_behaviourDict.TryGetValue(owner, out var value))
			{
				value.LoopFlag = state;
			}
		}

		public bool IsLoopStarted(global::UnityEngine.GameObject owner)
		{
			if (_behaviourDict.TryGetValue(owner, out var value))
			{
				return value.IsStarted;
			}
			return false;
		}

		public void SetSkipLoopFlag(global::UnityEngine.GameObject owner)
		{
			if (_behaviourDict.TryGetValue(owner, out var value))
			{
				value.LoopFlag = false;
				value.SkipFlag = true;
			}
		}

		public void ResetSkipLoopFlag(global::UnityEngine.GameObject owner)
		{
			if (_behaviourDict.TryGetValue(owner, out var value))
			{
				value.SkipFlag = false;
			}
		}

		public void SkipLoop(global::UnityEngine.GameObject owner)
		{
			if (_behaviourDict.TryGetValue(owner, out var value))
			{
				global::UnityEngine.Playables.PlayableDirector director = value.director;
				value.LoopFlag = false;
				value.SkipFlag = true;
				director.time = value.EndTime;
			}
		}
	}
}
