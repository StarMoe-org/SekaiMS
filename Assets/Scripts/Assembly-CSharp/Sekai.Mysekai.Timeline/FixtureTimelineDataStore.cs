using System.Collections.Generic;
using System.Linq;
using Sekai.Extensions;

namespace Sekai.Mysekai.Timeline
{
	public class FixtureTimelineDataStore : global::Sekai.Mysekai.MysekaiSingletonMonoBehaviour<global::Sekai.Mysekai.Timeline.FixtureTimelineDataStore>
	{
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.FixtureTimelineData> _npcFixtureTimelineDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.FixtureTimelineData>();

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.Timeline.FixtureTimelineData> NpcFixtureTimelineDataList => _npcFixtureTimelineDataList;

		public void Add(global::Sekai.Mysekai.NPCAvatarPresenter character, global::System.Collections.Generic.ICollection<global::Sekai.Mysekai.NPCAvatarPresenter> presenters, NPCFixtureTimelineController controller)
		{
			_npcFixtureTimelineDataList.Add(new FixtureTimelineData(character, presenters, controller));
		}

		public void Remove(NPCFixtureTimelineController controller)
		{
			FixtureTimelineData fixtureTimelineData = _npcFixtureTimelineDataList.FirstOrDefault((FixtureTimelineData data) => data.Controller.FixtureUID == controller.FixtureUID);
			if (fixtureTimelineData != null)
			{
				_npcFixtureTimelineDataList.Remove(fixtureTimelineData);
			}
		}

		public bool TryGetNPCFixtureTimelineData(int characterUnitId, out FixtureTimelineData data)
		{
			FixtureTimelineData fixtureTimelineData = _npcFixtureTimelineDataList.FirstOrDefault((FixtureTimelineData fixtureTimelineData2) => fixtureTimelineData2.ActionPresenters.Any((global::Sekai.Mysekai.NPCAvatarPresenter character) => character.CharacterUnitId == characterUnitId));
			if (fixtureTimelineData != null)
			{
				data = fixtureTimelineData;
			}
			else
			{
				data = null;
			}
			return fixtureTimelineData != null;
		}

		public void Clear()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.FixtureTimelineData> npcFixtureTimelineDataList = _npcFixtureTimelineDataList;
			int count = npcFixtureTimelineDataList.Count;
			npcFixtureTimelineDataList.Clear();
		}

		public void ClearNpcFixtureTimelineAll()
		{
			if (_npcFixtureTimelineDataList.IsNullOrEmpty())
			{
				return;
			}
			FixtureTimelineData[] array = _npcFixtureTimelineDataList.ToArray();
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					array[(nint)num]?.Controller?.Dispose();
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.FixtureTimelineData> npcFixtureTimelineDataList = _npcFixtureTimelineDataList;
				int count = npcFixtureTimelineDataList.Count;
				npcFixtureTimelineDataList.Clear();
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.Timeline.FixtureTimelineData> npcFixtureTimelineDataList = _npcFixtureTimelineDataList;
				int count = npcFixtureTimelineDataList.Count;
				npcFixtureTimelineDataList.Clear();
			}
		}
	}
}
