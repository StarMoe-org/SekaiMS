using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace FUnit
{
	public static class TimelineUtil
	{
		public static global::System.Collections.Generic.IList<string> GetTrackPath(this global::UnityEngine.Timeline.TrackAsset track)
		{
			if (track == null)
			{
				return global::System.Array.Empty<string>();
			}
			int num = GetAncestorCount(track);
			string[] array = new string[num + 1];
			if ((uint)num >> 31 << 31 != 0)
			{
				return array;
			}
			global::UnityEngine.Timeline.TrackAsset trackAsset = track;
			long num2 = (uint)num;
			while (true)
			{
				string name = trackAsset.name;
				if ((uint)num2 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[num] = name;
				global::UnityEngine.Playables.PlayableAsset parent = trackAsset.parent;
				trackAsset = ((parent is null || !(parent is global::UnityEngine.Timeline.TrackAsset)) ? null : (parent as global::UnityEngine.Timeline.TrackAsset));
				if (num2 <= 0L)
				{
					break;
				}
				num2 += -1L;
				num += -1;
			}
			return array;
			static int GetAncestorCount(global::UnityEngine.Timeline.TrackAsset trackAsset2)
			{
				global::UnityEngine.Playables.PlayableAsset parent2 = trackAsset2.parent;
				global::UnityEngine.Timeline.TrackAsset trackAsset3 = trackAsset2;
				int num3 = 0;
				while (parent2 != null)
				{
					global::UnityEngine.Playables.PlayableAsset parent3 = trackAsset3.parent;
					if (parent3 is null)
					{
						return num3;
					}
					if (!(parent3 is global::UnityEngine.Timeline.TrackAsset))
					{
						return num3;
					}
					trackAsset3 = parent3 as global::UnityEngine.Timeline.TrackAsset;
					parent2 = trackAsset3.parent;
					num3++;
				}
				return num3;
			}
		}

		public static global::UnityEngine.Timeline.TrackAsset FindTrackFromPath(this global::UnityEngine.Timeline.TimelineAsset timeline, global::System.Collections.Generic.IList<string> path)
		{
			bool flag = timeline == null;
			if (path != null)
			{
				if (flag)
				{
					return null;
				}
				if (path.Count == 0)
				{
					return null;
				}
				return FindTrackRecursively(new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>(timeline.GetRootTracks()), path, 0);
			}
			return null;
			static global::UnityEngine.Timeline.TrackAsset FindTrackRecursively(global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TrackAsset> tracks, global::System.Collections.Generic.IList<string> list, int depth)
			{
				int count = list.Count;
				if (count + -1 < depth)
				{
					return null;
				}
				string text = list[depth];
				global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TrackAsset> enumerator = tracks.GetEnumerator();
				global::UnityEngine.Timeline.TrackAsset trackAsset;
				global::System.Exception ex2;
				try
				{
					while (enumerator.MoveNext())
					{
						trackAsset = enumerator.Current;
						if (trackAsset.name != text)
						{
							continue;
						}
						if (count + -1 != depth)
						{
							trackAsset = FindTrackRecursively(new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>(trackAsset.GetChildTracks()), list, depth + 1);
							if (!(trackAsset != null))
							{
								continue;
							}
						}
						goto IL_015a;
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_0190;
				}
				ex2 = null;
				IL_0190:
				if (enumerator != null)
				{
					trackAsset = null;
				}
				else
				{
					trackAsset = null;
					goto IL_01c1;
				}
				IL_01b2:
				enumerator.Dispose();
				goto IL_01c1;
				IL_015a:
				if (enumerator != null)
				{
					ex2 = null;
					goto IL_01b2;
				}
				ex2 = null;
				IL_01c1:
				if (ex2 == null)
				{
					return trackAsset;
				}
				throw ex2;
			}
		}

		public static global::UnityEngine.Timeline.TrackAsset GetRootTrackByName(this global::UnityEngine.Timeline.TimelineAsset timeline, string trackName, global::System.StringComparison comparison = global::System.StringComparison.OrdinalIgnoreCase)
		{
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TrackAsset> enumerator = timeline.GetRootTracks().GetEnumerator();
			global::UnityEngine.Timeline.TrackAsset trackAsset;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					trackAsset = enumerator.Current;
					if (string.Equals(trackAsset.name, trackName, comparison))
					{
						goto IL_009c;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00d2;
			}
			ex2 = null;
			IL_00d2:
			if (enumerator != null)
			{
				trackAsset = null;
				goto IL_00f4;
			}
			trackAsset = null;
			goto IL_0103;
			IL_009c:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_00f4;
			}
			ex2 = null;
			IL_0103:
			if (ex2 == null)
			{
				return trackAsset;
			}
			throw ex2;
			IL_00f4:
			enumerator.Dispose();
			goto IL_0103;
		}

		public static global::System.Collections.Generic.List<T> GetAllTracksOfType<T>(this global::UnityEngine.Timeline.TimelineAsset timeline) where T : global::UnityEngine.Timeline.TrackAsset
		{
			global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>();
			GetAllTracksOfType(new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>(timeline.GetRootTracks()), list);
			return list;
		}

		public static global::System.Collections.Generic.List<T> GetAllTracksOfType<T>(this global::UnityEngine.Timeline.TrackAsset parentTrack) where T : global::UnityEngine.Timeline.TrackAsset
		{
			global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>();
			GetAllTracksOfType(new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>(parentTrack.GetChildTracks()), list);
			return list;
		}

		public static global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TrackAsset> FilterTracksByBindingType<T>(this global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TrackAsset> sourceTracks)
		{
			return sourceTracks.FilterTracksByBindingType(typeof(T));
		}

		public static global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TrackAsset> FilterTracksByBindingType(this global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TrackAsset> sourceTracks, global::System.Type type)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>();
			foreach (global::UnityEngine.Timeline.TrackAsset sourceTrack in sourceTracks)
			{
				if (sourceTrack.outputs == null)
				{
					continue;
				}
				foreach (global::UnityEngine.Playables.PlayableBinding output in sourceTrack.outputs)
				{
					if (!(output.outputTargetType == type))
					{
						continue;
					}
					list.Add(sourceTrack);
					break;
				}
			}
			return list;
		}

		public static global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TrackAsset> GetAllTracksByBindingType<T>(this global::UnityEngine.Timeline.TimelineAsset timeline)
		{
			return timeline.GetAllTracksByBindingType(typeof(T));
		}

		public static global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TrackAsset> GetAllTracksByBindingType(this global::UnityEngine.Timeline.TimelineAsset timeline, global::System.Type type)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>();
			GetAllDescendantTracks(new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>(timeline.GetRootTracks()), list);
			return list.FilterTracksByBindingType(type);
		}

		public static global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TrackAsset> GetAllTracksByBindingType<T>(this global::UnityEngine.Timeline.GroupTrack groupTrack)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>();
			GetAllDescendantTracks(new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>(groupTrack.GetChildTracks()), list);
			return list.FilterTracksByBindingType<T>();
		}

		public static global::UnityEngine.AnimationClip GetAnimationClip(this global::UnityEngine.Timeline.TimelineClip timelineClip)
		{
			UnityEngine.Object asset = timelineClip.asset;
			global::UnityEngine.Timeline.AnimationPlayableAsset animationPlayableAsset = ((asset is null) ? null : (asset as global::UnityEngine.Timeline.AnimationPlayableAsset));
			if (!(animationPlayableAsset != null))
			{
				return null;
			}
			return animationPlayableAsset.clip;
		}

		public static global::UnityEngine.GameObject GetGameObjectBoundToTrack(this global::UnityEngine.Playables.PlayableDirector director, UnityEngine.Object track)
		{
			UnityEngine.Object genericBinding = director.GetGenericBinding(track);
			if (genericBinding is null)
			{
				return null;
			}
			if (!(genericBinding is global::UnityEngine.GameObject))
			{
				if (genericBinding is global::UnityEngine.Component)
				{
					return (genericBinding as global::UnityEngine.Component).gameObject;
				}
				return null;
			}
			return genericBinding as global::UnityEngine.GameObject;
		}

		public static global::UnityEngine.GameObject GetGameObjectBoundToTrack(this global::UnityEngine.Playables.PlayableDirector director, string trackName)
		{
			global::UnityEngine.Playables.PlayableAsset playableAsset = director.playableAsset;
			global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
			global::UnityEngine.GameObject gameObject;
			if (timelineAsset == null)
			{
				gameObject = null;
			}
			else
			{
				string alternateTrackName = trackName + "_N";
				using global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>.Enumerator enumerator = timelineAsset.GetAllTracksOfType<global::UnityEngine.Timeline.TrackAsset>().GetEnumerator();
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						gameObject = null;
						break;
					}
					global::UnityEngine.Timeline.TrackAsset current = enumerator.Current;
					if (DoesTrackNameMatch(current, trackName, alternateTrackName))
					{
						gameObject = director.GetGameObjectBoundToTrack(current);
						if (gameObject != null)
						{
							break;
						}
					}
				}
			}
			return gameObject;
			static bool DoesTrackNameMatch(global::UnityEngine.Timeline.TrackAsset track, string value, string value2)
			{
				if (track.name.Equals(value, global::System.StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				return track.name.Equals(value2, global::System.StringComparison.OrdinalIgnoreCase);
			}
		}

		public static global::UnityEngine.Timeline.AnimationTrack DuplicateAnimationTrackPortion(this global::UnityEngine.Timeline.TimelineAsset timeline, global::UnityEngine.Timeline.AnimationTrack sourceTrack, global::UnityEngine.Timeline.TrackAsset newTrackParent, double sourceStartTime, double sourceEndTime)
		{
			if (VerifyDuplicateTrackParameters(timeline, sourceTrack, newTrackParent))
			{
				global::UnityEngine.Timeline.AnimationTrack animationTrack;
				if (!(sourceStartTime >= sourceEndTime) && !(sourceEndTime < 0.0))
				{
					animationTrack = timeline.CreateTrack<global::UnityEngine.Timeline.AnimationTrack>(newTrackParent, sourceTrack.name);
					CopyAnimationTrackProperties(sourceTrack, animationTrack);
					global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TimelineClip> list = GetClipsInRange(sourceTrack.GetClips(), sourceStartTime, sourceEndTime);
					if (list.Count != 0)
					{
						{
							foreach (global::UnityEngine.Timeline.TimelineClip item in list)
							{
								global::UnityEngine.Timeline.TimelineClip timelineClip = DuplicateTimelineClip(item, animationTrack);
								double start = timelineClip.start;
								double start2;
								if (!(start - sourceStartTime < 0.0))
								{
									start2 = start - sourceStartTime;
								}
								else
								{
									timelineClip.clipIn -= start - sourceStartTime;
									start2 = 0.0;
								}
								timelineClip.start = start2;
								if (timelineClip.end > sourceEndTime - sourceStartTime)
								{
									timelineClip.duration -= timelineClip.end - (sourceEndTime - sourceStartTime);
								}
							}
							return animationTrack;
						}
					}
					global::UnityEngine.Debug.LogWarning($"指定した時間内に複製するクリップがありません: <b>{sourceStartTime}</b> - <b>{sourceEndTime}</b>", timeline);
				}
				else
				{
					global::UnityEngine.Debug.LogError($"AnimationTrackの複製時間が無効です: <b>{sourceStartTime}</b> - <b>{sourceEndTime}</b>", timeline);
					animationTrack = null;
				}
				return animationTrack;
			}
			return null;
			static global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TimelineClip> GetClipsInRange(global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> allClips, double num, double end)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>();
				foreach (global::UnityEngine.Timeline.TimelineClip allClip in allClips)
				{
					if (allClip.end > num + 0.0001 && allClip.start < end + 0.0001)
					{
						list2.Add(allClip);
					}
				}
				return list2;
			}
		}

		public static global::UnityEngine.Timeline.AnimationTrack DuplicateAnimationTrack(this global::UnityEngine.Timeline.TimelineAsset timeline, global::UnityEngine.Timeline.AnimationTrack sourceTrack, global::UnityEngine.Timeline.TrackAsset newTrackParent = null)
		{
			if (VerifyDuplicateTrackParameters(timeline, sourceTrack, newTrackParent))
			{
				global::UnityEngine.Timeline.AnimationTrack animationTrack = timeline.CreateTrack<global::UnityEngine.Timeline.AnimationTrack>(newTrackParent, sourceTrack.name);
				CopyAnimationTrackProperties(sourceTrack, animationTrack);
				{
					foreach (global::UnityEngine.Timeline.TimelineClip clip in sourceTrack.GetClips())
					{
						global::UnityEngine.Timeline.TimelineClip timelineClip = DuplicateTimelineClip(clip, animationTrack);
					}
					return animationTrack;
				}
			}
			return null;
		}

		private static bool VerifyDuplicateTrackParameters(global::UnityEngine.Timeline.TimelineAsset timeline, global::UnityEngine.Timeline.AnimationTrack sourceTrack, global::UnityEngine.Timeline.TrackAsset newTrackParent)
		{
			bool result = default;
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TimelineClip> enumerator;
			global::System.Exception ex2;
			if (!(timeline == null))
			{
				if (sourceTrack == null)
				{
					return false;
				}
				if (newTrackParent != null && newTrackParent.timelineAsset != timeline)
				{
					global::UnityEngine.Debug.LogError($"新しいトラックの親は別のタイムラインにあります。親トラック： <b>{newTrackParent}</b>\n" + $"親タイムライン： <b>{newTrackParent.timelineAsset}</b>\n" + $"現タイムライン： <b>{timeline}</b>", newTrackParent.timelineAsset);
					return false;
				}
				enumerator = sourceTrack.GetClips().GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						if (!(enumerator.Current.animationClip == null))
						{
							continue;
						}
						global::UnityEngine.Debug.LogError("Animationトラック <b>" + sourceTrack.name + "</b> に無効なモーションが配置されています。Timeline: <b>" + timeline.name + "</b>", timeline);
						goto IL_0275;
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_02b7;
				}
				ex2 = null;
				goto IL_02b7;
			}
			return false;
			IL_030e:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_0275:
			if (enumerator == null)
			{
				ex2 = null;
				result = false;
				goto IL_030e;
			}
			ex2 = null;
			result = false;
			IL_02e1:
			enumerator.Dispose();
			if (ex2 != null)
			{
				throw ex2;
			}
			return result;
			IL_02b7:
			if (enumerator != null)
			{
				result = true;
				goto IL_02e1;
			}
			result = true;
			goto IL_030e;
		}

		private static void CopyAnimationTrackProperties(global::UnityEngine.Timeline.AnimationTrack sourceTrack, global::UnityEngine.Timeline.AnimationTrack targetTrack)
		{
			if (targetTrack is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Timeline.TimelineClip.ClipExtrapolation infiniteClipPreExtrapolation = sourceTrack.infiniteClipPreExtrapolation;
			global::UnityEngine.Timeline.TimelineClip.ClipExtrapolation infiniteClipPostExtrapolation = sourceTrack.infiniteClipPostExtrapolation;
			targetTrack.infiniteClipPreExtrapolation = infiniteClipPreExtrapolation;
			targetTrack.infiniteClipPostExtrapolation = infiniteClipPostExtrapolation;
			targetTrack.infiniteClipOffsetPosition = sourceTrack.infiniteClipOffsetPosition;
			targetTrack.infiniteClipOffsetRotation = sourceTrack.infiniteClipOffsetRotation;
			targetTrack.infiniteClipOffsetEulerAngles = sourceTrack.infiniteClipOffsetEulerAngles;
			targetTrack.matchTargetFields = sourceTrack.matchTargetFields;
			targetTrack.position = sourceTrack.position;
			targetTrack.rotation = sourceTrack.rotation;
			targetTrack.eulerAngles = sourceTrack.eulerAngles;
			targetTrack.avatarMask = sourceTrack.avatarMask;
			targetTrack.applyAvatarMask = sourceTrack.applyAvatarMask;
			targetTrack.trackOffset = sourceTrack.trackOffset;
			targetTrack.muted = sourceTrack.muted;
		}

		private static global::UnityEngine.Timeline.TimelineClip DuplicateTimelineClip(global::UnityEngine.Timeline.TimelineClip sourceClip, global::UnityEngine.Timeline.AnimationTrack targetTrack)
		{
			global::UnityEngine.Timeline.TimelineClip timelineClip = targetTrack.CreateClip(sourceClip.animationClip);
			timelineClip.start = sourceClip.start;
			timelineClip.clipIn = sourceClip.clipIn;
			timelineClip.duration = sourceClip.duration;
			timelineClip.timeScale = sourceClip.timeScale;
			timelineClip.easeInDuration = sourceClip.easeInDuration;
			timelineClip.easeOutDuration = sourceClip.easeOutDuration;
			timelineClip.blendInDuration = sourceClip.blendInDuration;
			timelineClip.blendOutDuration = sourceClip.blendOutDuration;
			timelineClip.mixInCurve = DuplicateCurve(sourceClip.mixInCurve);
			timelineClip.mixOutCurve = DuplicateCurve(sourceClip.mixOutCurve);
			global::UnityEngine.Timeline.TimelineClip.BlendCurveMode blendInCurveMode = sourceClip.blendInCurveMode;
			global::UnityEngine.Timeline.TimelineClip.BlendCurveMode blendOutCurveMode = sourceClip.blendOutCurveMode;
			timelineClip.blendInCurveMode = blendInCurveMode;
			timelineClip.blendOutCurveMode = blendOutCurveMode;
			timelineClip.displayName = sourceClip.displayName;
			UnityEngine.Object asset = sourceClip.asset;
			global::UnityEngine.Timeline.AnimationPlayableAsset animationPlayableAsset = ((asset is null) ? null : (asset as global::UnityEngine.Timeline.AnimationPlayableAsset));
			UnityEngine.Object asset2 = timelineClip.asset;
			global::UnityEngine.Timeline.AnimationPlayableAsset animationPlayableAsset2 = ((asset2 is null) ? null : (asset2 as global::UnityEngine.Timeline.AnimationPlayableAsset));
			if (animationPlayableAsset != null)
			{
				if (!(animationPlayableAsset2 != null))
				{
					return timelineClip;
				}
				animationPlayableAsset2.removeStartOffset = animationPlayableAsset.removeStartOffset;
			}
			return timelineClip;
			static global::UnityEngine.AnimationCurve DuplicateCurve(global::UnityEngine.AnimationCurve sourceCurve)
			{
				return (sourceCurve == null) ? null : new global::UnityEngine.AnimationCurve(sourceCurve.keys)
				{
					preWrapMode = sourceCurve.preWrapMode,
					postWrapMode = sourceCurve.postWrapMode
				};
			}
		}

		private static void GetAllTracksOfType<T>(global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TrackAsset> sourceTracks, global::System.Collections.Generic.List<T> matchingTracks) where T : global::UnityEngine.Timeline.TrackAsset
		{
			foreach (global::UnityEngine.Timeline.TrackAsset sourceTrack in sourceTracks)
			{
				if (sourceTrack is T val)
				{
					if (val is null)
					{
						throw new global::System.InvalidCastException();
					}
					matchingTracks.Add(val);
				}
			}
			foreach (global::UnityEngine.Timeline.TrackAsset sourceTrack2 in sourceTracks)
			{
				GetAllTracksOfType(new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>(sourceTrack2.GetChildTracks()), matchingTracks);
			}
		}

		private static void GetAllDescendantTracks(global::System.Collections.Generic.IList<global::UnityEngine.Timeline.TrackAsset> sourceTracks, global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> descendantTracks)
		{
			descendantTracks.AddRange(sourceTracks);
			foreach (global::UnityEngine.Timeline.TrackAsset descendantTrack in descendantTracks)
			{
				GetAllDescendantTracks(new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>(descendantTrack.GetChildTracks()), descendantTracks);
			}
		}
	}
}
