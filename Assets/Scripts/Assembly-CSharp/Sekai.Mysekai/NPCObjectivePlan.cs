using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class NPCObjectivePlan
	{
		public global::System.Func<global::Sekai.Mysekai.NPCUpperStateBase> CreateUpper { get; }

		public global::System.Func<global::Sekai.Mysekai.NPCUpperStateResult, global::Sekai.Mysekai.NPCLowerStateBase> CreateLowerOverride { get; }

		public FixtureController TargetFixture { get; }

		public global::UnityEngine.Vector3? ActionPointPosition { get; }

		public NPCAvatarAITalkData TalkData { get; }

		public NPCObjectivePlan(global::System.Func<global::Sekai.Mysekai.NPCUpperStateBase> createUpper, global::System.Func<global::Sekai.Mysekai.NPCUpperStateResult, global::Sekai.Mysekai.NPCLowerStateBase> createLowerOverride = null, FixtureController targetFixture = null, global::UnityEngine.Vector3? actionPointPosition = null, NPCAvatarAITalkData talkData = null)
		{
			CreateUpper = createUpper;
			CreateLowerOverride = createLowerOverride;
			TargetFixture = targetFixture;
			TalkData = talkData;
			ActionPointPosition = actionPointPosition;
		}
	}
}
