using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace FUnit
{
	public class TimelineTrackMuterBehaviour : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public struct TrackBinder
		{
			[global::UnityEngine.TooltipAttribute("TimelineUtil.FindTrackFromPathに使えるタイムライントラックのパス。ルートから階層順番に各子トラックを指定するリスト。例： \"Character\", \"Adonis\"")]
			public string[] trackPath;

			public UnityEngine.Object bindTarget;
		}

		[global::UnityEngine.TooltipAttribute("自動的にUpdateにてミュート処理を行う")]
		public bool updateAutomatically = true;

		[global::UnityEngine.SerializeField]
		private TrackBinder[] trackBinders;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Playables.PlayableDirector director;

		private const int InvalidIndex = -1;

		private int[] binderToMuterMap;

		private TimelineTrackMuter trackMuter;

		public global::UnityEngine.Playables.PlayableDirector Director
		{
			get
			{
				return director;
			}
			set
			{
				director = value;
			}
		}

		public TrackBinder[] TrackBinders
		{
			get
			{
				return trackBinders;
			}
			set
			{
				trackBinders = value;
			}
		}

		public int BinderCount => trackBinders?.Length ?? 0;

		public void SetBindTarget(int binderIndex, UnityEngine.Object bindTarget)
		{
			string[] trackPath = trackBinders[binderIndex].trackPath;
			trackBinders[binderIndex] = new TrackBinder
			{
				trackPath = trackPath,
				bindTarget = bindTarget
			};
		}

		public global::UnityEngine.Timeline.TrackAsset GetTrackAsset(int binderIndex)
		{
			int num = binderToMuterMap[binderIndex];
			if (num != -1)
			{
				return trackMuter.GetTrackAsset(num);
			}
			return null;
		}

		public void FindTracks()
		{
			TimelineTrackMuter timelineTrackMuter = trackMuter;
			if (timelineTrackMuter == null)
			{
				trackMuter = new TimelineTrackMuter();
				timelineTrackMuter = trackMuter;
			}
			timelineTrackMuter.ClearTracks();
			TrackBinder[] array = trackBinders;
			if (array != null)
			{
				int num = array.Length;
				binderToMuterMap = new int[num];
				if (num >= 1)
				{
					int[] array2 = binderToMuterMap;
					long num2 = 0L;
					while (true)
					{
						array2[(nint)num2] = -1;
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
				}
				string format;
				if (director == null)
				{
					format = "{0}: directorが指定されていません";
				}
				else
				{
					global::UnityEngine.Playables.PlayableAsset playableAsset = director.playableAsset;
					global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
					if (!(timelineAsset == null))
					{
						if (num < 1)
						{
							return;
						}
						long num3 = 0L;
						while (true)
						{
							global::UnityEngine.Timeline.TrackAsset trackAsset = timelineAsset.FindTrackFromPath(trackBinders[(nint)num3].trackPath);
							bool flag = trackAsset == null;
							int[] array3 = binderToMuterMap;
							if (flag)
							{
								array3[(nint)num3] = -1;
								global::UnityEngine.Debug.LogError(string.Format("{0}: タイムラインにトラックが見つかりません\n{1}", this, ""), gameObject);
							}
							else
							{
								array3[(nint)num3] = trackMuter.AddTrack(trackAsset);
							}
							if ((uint)num == num3 + 1L)
							{
								break;
							}
							num3++;
						}
						return;
					}
					format = "{0}: directorにタイムラインが当たっていません";
				}
				global::UnityEngine.Debug.LogError(string.Format(format, this), gameObject);
			}
			else
			{
				binderToMuterMap = global::System.Array.Empty<int>();
			}
		}

		public void InitializeTrackBindings()
		{
			FindTracks();
			int num = trackBinders.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				int num3 = binderToMuterMap[(nint)num2];
				if (num3 != -1)
				{
					TrackBinder[] array = trackBinders;
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					TimelineTrackMuter timelineTrackMuter = trackMuter;
					if (timelineTrackMuter == null)
					{
						throw new global::System.NullReferenceException();
					}
					timelineTrackMuter.BindTrack(num3, array[(nint)num2].bindTarget);
				}
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
			}
		}

		public void Apply()
		{
			trackMuter?.Apply(director, global::UnityEngine.Time.deltaTime);
		}

		private void Start()
		{
			InitializeTrackBindings();
		}

		private void Update()
		{
			if (updateAutomatically)
			{
				Apply();
			}
		}
	}
}
