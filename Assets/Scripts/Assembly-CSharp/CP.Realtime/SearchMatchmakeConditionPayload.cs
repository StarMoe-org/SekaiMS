using System.Collections.Generic;
using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct SearchMatchmakeConditionPayload
	{
		[global::MessagePack.KeyAttribute("MatchingName")]
		public string matchingName;

		[global::MessagePack.KeyAttribute("SearchProp")]
		public global::System.Collections.Generic.Dictionary<string, int> searchProp;

		[global::MessagePack.KeyAttribute("IsScaleUp")]
		public bool isScaleUp;

		public SearchMatchmakeConditionPayload(string matchName)
		{
			searchProp = new global::System.Collections.Generic.Dictionary<string, int>();
			matchingName = matchName;
			isScaleUp = false;
		}

		public SearchMatchmakeConditionPayload(string matchName, global::System.Collections.Generic.Dictionary<string, int> searchProp, bool isScaleUp)
		{
			matchingName = matchName;
			this.searchProp = searchProp;
			this.isScaleUp = isScaleUp;
		}

		public override string ToString()
		{
			return string.Format("=====SearchMatchMakeConditionPayload=====\nmatchingName: {0}\nsearchProps: {1}\nisScaleUp: {2}", matchingName, searchProp, isScaleUp);
		}
	}
}
