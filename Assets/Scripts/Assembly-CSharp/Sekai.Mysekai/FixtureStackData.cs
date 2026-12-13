using System.Collections.Generic;
using CP;
using JetBrains.Annotations;
using Sekai.Extensions;

namespace Sekai.Mysekai
{
	public class FixtureStackData
	{
		public global::CP.D2Array<bool> StackEnables;

		public float Height { get; private set; }

		public global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID> StackFixtureUIdList { get; private set; } = new global::System.Collections.Generic.HashSet<global::Sekai.Mysekai.MysekaiUniqueID>();

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public MysekaiUniqueID UnderFixtureUId { get; private set; }

		public FixtureStackData(FixtureBundleMeta meta)
		{
			if (!(meta == null))
			{
				StackEnables = meta.stackEnables;
				Height = meta.stackHeight;
			}
		}

		public void SetUnderFixtureUId(MysekaiUniqueID uid)
		{
			UnderFixtureUId = uid;
		}

		public void AddStackFixtureUId(MysekaiUniqueID uid)
		{
			StackFixtureUIdList?.Add(uid);
		}

		public void ClearUnderFixtureUId()
		{
			UnderFixtureUId = null;
		}

		public void ClearStackFixtureUIdList()
		{
			StackFixtureUIdList?.Clear();
		}

		public void RemoveStackFixtureUId(MysekaiUniqueID uid)
		{
			if (!StackFixtureUIdList.IsNullOrEmpty())
			{
				StackFixtureUIdList.Remove(uid);
			}
		}
	}
}
