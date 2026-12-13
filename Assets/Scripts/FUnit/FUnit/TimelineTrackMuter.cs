using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace FUnit
{
	public class TimelineTrackMuter
	{
		private struct TrackBindingState
		{
			public UnityEngine.Object target;

			public bool lastEnabledState;

			public TrackBindingState(UnityEngine.Object target)
			{
				this.target = target;
				lastEnabledState = false;
			}
		}

		private readonly struct TrackRangeSet
		{
			public readonly global::UnityEngine.Timeline.TrackAsset track;

			private readonly Range[] ranges;

			private static Range.StartComparer rangeComparer = new Range.StartComparer();

			public TrackRangeSet(global::UnityEngine.Timeline.TrackAsset track)
			{
				this.track = track;
				ranges = BuildRanges(track);
				static Range[] BuildRanges(global::UnityEngine.Timeline.TrackAsset trackAsset)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>(trackAsset.GetClips());
					int count = list.Count;
					Range[] array = new Range[count];
					if (count >= 1)
					{
						int num = 0;
						long num2 = 0L;
						while (true)
						{
							global::UnityEngine.Timeline.TimelineClip timelineClip = list[num];
							array[(nint)num2] = new Range(timelineClip.start, timelineClip.end);
							if ((uint)count == num2 + 1L)
							{
								break;
							}
							num++;
							num2++;
						}
					}
					if (rangeComparer == null)
					{
						rangeComparer = new Range.StartComparer();
					}
					global::System.Array.Sort(array, rangeComparer);
					return array;
				}
			}

			public bool Contains(double time)
			{
				Range[] array = ranges;
				int num = array.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					long num3 = (uint)num;
					while (true)
					{
						double start = array[(nint)num2].start;
						if (start > time)
						{
							return false;
						}
						if (start <= time && array[(nint)num2].Contains(time))
						{
							return true;
						}
						if (num3 == 1L)
						{
							break;
						}
						num2++;
						num3 += -1L;
					}
					return false;
				}
				return false;
			}
		}

		public struct Range
		{
			public class StartComparer : global::System.Collections.Generic.Comparer<global::FUnit.TimelineTrackMuter.Range>
			{
				public override int Compare(Range x, Range y)
				{
					return ((double)x.start).CompareTo(y.start);
				}
			}

			public double start;

			private double end;

			public Range(global::UnityEngine.Timeline.TimelineClip clip)
			{
				start = clip.start;
				end = clip.end;
			}

			public Range(double start, double end)
			{
				this.start = start;
				this.end = end;
			}

			public bool Contains(double time)
			{
				if (!(start <= time))
				{
					return false;
				}
				return end >= time;
			}
		}

		private readonly global::System.Collections.Generic.List<global::FUnit.TimelineTrackMuter.TrackRangeSet> trackRangeSets = new global::System.Collections.Generic.List<global::FUnit.TimelineTrackMuter.TrackRangeSet>();

		private readonly global::System.Collections.Generic.List<global::FUnit.TimelineTrackMuter.TrackBindingState> trackBindings = new global::System.Collections.Generic.List<global::FUnit.TimelineTrackMuter.TrackBindingState>();

		public int TrackCount => trackRangeSets.Count;

		public global::UnityEngine.Timeline.TrackAsset GetTrackAsset(int index)
		{
			return trackRangeSets[index].track;
		}

		public UnityEngine.Object GetTrackBindingTarget(int index)
		{
			return trackBindings[index].target;
		}

		public void ClearTracks()
		{
			global::System.Collections.Generic.List<global::FUnit.TimelineTrackMuter.TrackRangeSet> list = trackRangeSets;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<global::FUnit.TimelineTrackMuter.TrackBindingState> list2 = trackBindings;
			int count2 = list2.Count;
			list2.Clear();
		}

		public int AddTrack(global::UnityEngine.Timeline.TrackAsset track)
		{
			int num;
			global::System.Collections.Generic.List<global::FUnit.TimelineTrackMuter.TrackRangeSet> list;
			int count;
			if (track == null)
			{
				num = -1;
			}
			else
			{
				list = trackRangeSets;
				count = list.Count;
				if (count < 1)
				{
					goto IL_00f5;
				}
				num = 0;
				while (!(list[num].track == track))
				{
					list = trackRangeSets;
					if (count == num + 1)
					{
						goto IL_00f5;
					}
					num++;
				}
			}
			return num;
			IL_00f5:
			TrackRangeSet trackRangeSet = default;
			list.Add(new TrackRangeSet(track));
			trackBindings.Add(default);
			num = count;
			return num;
		}

		public bool BindTrack(global::UnityEngine.Timeline.TrackAsset track, UnityEngine.Object objectToBind)
		{
			global::System.Collections.Generic.List<global::FUnit.TimelineTrackMuter.TrackRangeSet> list = trackRangeSets;
			int count = list.Count;
			bool result;
			if (count >= 1)
			{
				int num = 1;
				result = true;
				while (true)
				{
					if (!(list[num + -1].track == track))
					{
						if (count == num)
						{
							result = num < count;
							global::UnityEngine.Debug.LogWarning($"トラックが見つかりません: <b>{track}</b>");
							break;
						}
						list = trackRangeSets;
						int num2 = num + 1;
						result = num < count;
						num = num2;
						continue;
					}
					trackBindings[num + -1] = new TrackBindingState
					{
						target = objectToBind
					};
					break;
				}
			}
			else
			{
				result = false;
				global::UnityEngine.Debug.LogWarning($"トラックが見つかりません: <b>{track}</b>");
			}
			return result;
		}

		public void BindTrack(int trackIndex, UnityEngine.Object objectToBind)
		{
			if ((uint)trackIndex >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::FUnit.TimelineTrackMuter.TrackBindingState> list = trackBindings;
				if (list.Count > trackIndex)
				{
					list[trackIndex] = new TrackBindingState
					{
						target = objectToBind
					};
				}
			}
		}

		public void Apply(global::UnityEngine.Playables.PlayableDirector director)
		{
			Apply(director, global::UnityEngine.Time.deltaTime);
		}

		public void Apply(global::UnityEngine.Playables.PlayableDirector director, float deltaTime)
		{
			double time = GetNewTime(director, deltaTime);
			global::System.Collections.Generic.List<global::FUnit.TimelineTrackMuter.TrackRangeSet> list = trackRangeSets;
			int count = list.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				bool flag = list[num].Contains(time);
				TrackBindingState trackBindingState = trackBindings[num];
				if (flag == !trackBindingState.lastEnabledState)
				{
					director.SetGenericBinding(trackRangeSets[num].track, (!flag) ? null : trackBindingState.target);
					trackBindings[num] = new TrackBindingState
					{
						target = trackBindingState.target,
						lastEnabledState = flag
					};
				}
				if (count + -1 == num)
				{
					break;
				}
				list = trackRangeSets;
				num++;
			}
			static double GetNewTime(global::UnityEngine.Playables.PlayableDirector playableDirector, float num2)
			{
				double time2 = playableDirector.time;
				return (playableDirector.state != global::UnityEngine.Playables.PlayState.Playing) ? time2 : (time2 + (double)num2);
			}
		}
	}
}
