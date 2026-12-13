using System.Diagnostics.CodeAnalysis;
using CP;
using UnityEngine.Playables;

namespace Sekai.Mysekai.Timeline
{
	public class EnableIKTalkBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private EnableIKTalkTrack track;

		private global::Sekai.Mysekai.NPCAvatarView NPCAvatarViewReference
		{
			[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
			get
			{
				if (track == null)
				{
					return null;
				}
				return track.GetBindingCharacter();
			}
		}

		public void Initialize(EnableIKTalkTrack track)
		{
			this.track = track;
		}

		[return: global::System.Diagnostics.CodeAnalysis.MaybeNullAttribute]
		private global::Sekai.Mysekai.NPCAvatarView GetNPCAvatarView()
		{
			if (NPCAvatarViewReference == null)
			{
				return null;
			}
			return NPCAvatarViewReference;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			global::Sekai.Mysekai.NPCAvatarView nPCAvatarView = GetNPCAvatarView();
			if (!global::CP.GameObjectUtility.IsNull(nPCAvatarView))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(nPCAvatarView.CharacterUnitId)?.SetTalkIKEnabled(enabled: true);
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			global::Sekai.Mysekai.NPCAvatarView nPCAvatarView = GetNPCAvatarView();
			if (!global::CP.GameObjectUtility.IsNull(nPCAvatarView))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(nPCAvatarView.CharacterUnitId)?.SetTalkIKEnabled(enabled: false);
			}
		}
	}
}
