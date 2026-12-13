using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserTutorial
	{
		[global::MessagePack.KeyAttribute("tutorialStatus")]
		public string tutorialStatus;

		[global::MessagePack.KeyAttribute("tutorialEndAt")]
		public long tutorialEndAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public TutorialManager.Status TutorialStatus => global::CP.TextUtility.StringToEnum(tutorialStatus, TutorialManager.Status.start);
	}
}
