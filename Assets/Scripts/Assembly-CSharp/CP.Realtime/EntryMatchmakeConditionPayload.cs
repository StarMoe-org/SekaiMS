using System.Collections.Generic;
using MessagePack;

namespace CP.Realtime
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public struct EntryMatchmakeConditionPayload
	{
		[global::MessagePack.KeyAttribute("MatchingName")]
		public string matchingName;

		[global::MessagePack.KeyAttribute("SearchProps")]
		public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>> searchProps;

		[global::MessagePack.KeyAttribute("IsScaleUp")]
		public bool isScaleUp;

		[global::MessagePack.KeyAttribute("MatchingTTL")]
		public int matchingTtl;

		[global::MessagePack.KeyAttribute("AutoRefresh")]
		public bool autoRefresh;

		public EntryMatchmakeConditionPayload(string matchName, int matchingTtl)
		{
			searchProps = new global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>>();
			matchingName = matchName;
			isScaleUp = false;
			this.matchingTtl = matchingTtl;
			autoRefresh = false;
		}

		public EntryMatchmakeConditionPayload(string matchName, global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>> searchProps, bool isScaleUp, int matchingTtl)
		{
			matchingName = matchName;
			this.searchProps = searchProps;
			this.isScaleUp = isScaleUp;
			this.matchingTtl = matchingTtl;
			autoRefresh = false;
		}

		public EntryMatchmakeConditionPayload(string matchName, global::System.Collections.Generic.Dictionary<string, int> searchProp, bool isScaleUp, int matchingTtl)
		{
			this = default;
			matchingName = matchName;
			global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>> list = (searchProps = new global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>>());
			global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, int>> list2 = searchProps;
			list.Add(searchProp);
			this.matchingTtl = matchingTtl;
			this.isScaleUp = isScaleUp;
			autoRefresh = false;
		}

		public override string ToString()
		{
			object[] array = new object[5] { matchingName, searchProps, isScaleUp, matchingTtl, null };
			object obj = autoRefresh;
			if (obj != null)
			{
				array[4] = obj;
				return string.Format("=====EntryMatchMakeConditionPayload=====\nMatchingName: {0}\nSearchProps: {1}\nIsScaleUp: {2}\nMatchingTTL: {3}\nAutoRefresh: {4}", array);
			}
			array[4] = obj;
			return string.Format("=====EntryMatchMakeConditionPayload=====\nMatchingName: {0}\nSearchProps: {1}\nIsScaleUp: {2}\nMatchingTTL: {3}\nAutoRefresh: {4}", array);
		}
	}
}
