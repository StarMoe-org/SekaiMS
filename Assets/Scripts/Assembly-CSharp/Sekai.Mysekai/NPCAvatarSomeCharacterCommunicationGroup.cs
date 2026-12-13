using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class NPCAvatarSomeCharacterCommunicationGroup
	{
		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.NPCAvatarPresenter> NPCAvatarPresenters { get; }

		public global::System.Threading.CancellationTokenSource CancellationTokenSource { get; } = new global::System.Threading.CancellationTokenSource();

		public float ExecutedTime { get; set; }

		public NPCAvatarSomeCharacterCommunicationGroup(global::System.Collections.Generic.List<global::Sekai.Mysekai.NPCAvatarPresenter> npcAvatarPresenters)
		{
			NPCAvatarPresenters = npcAvatarPresenters;
			ExecutedTime = global::UnityEngine.Time.time;
		}
	}
}
