using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using FUnit.ListUtilExtensions;

namespace FUnit
{
	[global::System.SerializableAttribute]
	public class SequencerData
	{
		[global::System.SerializableAttribute]
		public class AudioClip
		{
			public string name;

			public float offsetFrame;

			public float frameRate;

			public float OffsetTime => offsetFrame / frameRate;

			public AudioClip(string name, float offsetFrame, float frameRate)
			{
				this.name = name;
				this.offsetFrame = offsetFrame;
				this.frameRate = frameRate;
			}

			public override string ToString()
			{
				object[] array = new object[4] { name, frameRate, offsetFrame, null };
				object obj = offsetFrame / frameRate;
				if (obj != null)
				{
					array[3] = obj;
					return string.Format("{0} : {1} FPS : offset {2} F ({3} s)", array);
				}
				array[3] = obj;
				return string.Format("{0} : {1} FPS : offset {2} F ({3} s)", array);
			}
		}

		[global::System.SerializableAttribute]
		public class CameraShot
		{
			[StructLayout((LayoutKind)3)]
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			internal struct _003C_003Ec__DisplayClass16_0
			{
				public bool shouldUseSplits;

				public global::System.Collections.Generic.IList<bool> shotSplits;
			}

			public string name;

			public float startFrame;

			public float endFrame;

			public float sequenceStartFrame;

			public float sequenceEndFrame;

			public float frameRate;

			public double AnimationStartTime => startFrame / frameRate;

			public double TimelineStartTime => ((double)sequenceStartFrame + -1.0) / (double)frameRate;

			public double TimelineEndTime => sequenceEndFrame / frameRate;

			public double TimelineDuration
			{
				get
				{
					float num = sequenceStartFrame;
					float num2 = sequenceEndFrame;
					float num3 = frameRate;
					return (double)(num2 / num3) - ((double)num + -1.0) / (double)num3;
				}
			}

			public CameraShot(string name, float startFrame, float endFrame, float sequenceStartFrame, float sequenceEndFrame, float frameRate)
			{
				this.name = name;
				this.startFrame = startFrame;
				this.endFrame = endFrame;
				this.sequenceStartFrame = sequenceStartFrame;
				this.sequenceEndFrame = sequenceEndFrame;
				this.frameRate = frameRate;
			}

			public CameraShot Duplicate()
			{
				return new CameraShot(name, startFrame, endFrame, sequenceStartFrame, sequenceEndFrame, frameRate);
			}

			public static global::System.Collections.Generic.IList<global::FUnit.SequencerData.CameraShot> CompactShots(global::System.Collections.Generic.IList<global::FUnit.SequencerData.CameraShot> originalShots, global::System.Collections.Generic.IList<bool> shotSplits = null)
			{
				int count = originalShots.Count;
				if (count >= 2)
				{
					_003C_003Ec__DisplayClass16_0 obj;
					if (shotSplits != null)
					{
						int count2 = shotSplits.Count;
						obj = new _003C_003Ec__DisplayClass16_0
						{
							shouldUseSplits = (count2 == count),
							shotSplits = shotSplits
						};
					}
					else
					{
						obj = new _003C_003Ec__DisplayClass16_0
						{
							shotSplits = shotSplits
						};
					}
					CameraShot cameraShot = originalShots[0].Duplicate();
					global::System.Collections.Generic.List<global::FUnit.SequencerData.CameraShot> list = new global::System.Collections.Generic.List<global::FUnit.SequencerData.CameraShot>(count);
					int num = 1;
					while (true)
					{
						CameraShot cameraShot2 = originalShots[num];
						if (_003CCompactShots_003Eg__AreShotsContiguous_007C16_0(num, cameraShot, cameraShot2, ref obj))
						{
							cameraShot.endFrame = cameraShot2.endFrame;
							cameraShot.sequenceEndFrame = cameraShot2.sequenceEndFrame;
						}
						else
						{
							list.Add(cameraShot);
							cameraShot = cameraShot2.Duplicate();
						}
						if (num + 1 == count)
						{
							break;
						}
						num++;
					}
					list.Add(cameraShot);
					return list;
				}
				return originalShots;
			}

			public override string ToString()
			{
				return string.Format("{0} startFrame {1} endFrame {2}", name, startFrame, endFrame) + $" sequenceStartFrame {sequenceStartFrame} sequenceEndFrame {sequenceEndFrame}" + $" frameRate {frameRate}";
			}

			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			private static bool _003CCompactShots_003Eg__AreShotsContiguous_007C16_0(int shotIndex, CameraShot previousShot, CameraShot nextShot, ref _003C_003Ec__DisplayClass16_0 P_3)
			{
				if (P_3.shouldUseSplits)
				{
					global::System.Collections.Generic.IList<bool> list = P_3.shotSplits;
					if (list == null)
					{
						return global::System.Math.Abs(nextShot.startFrame - previousShot.endFrame) <= 1.001f;
					}
					if (!list[shotIndex])
					{
						return global::System.Math.Abs(nextShot.startFrame - previousShot.endFrame) <= 1.001f;
					}
					return false;
				}
				return global::System.Math.Abs(nextShot.startFrame - previousShot.endFrame) <= 1.001f;
			}
		}

		[global::System.SerializableAttribute]
		public class CameraShotGroup
		{
			public string name;

			public CameraShot[] shots;

			public CameraShotGroup(string name, global::System.Collections.Generic.IList<global::FUnit.SequencerData.CameraShot> shots)
			{
				this.name = ((name != null) ? name : "");
				this.shots = shots.CopyToArray();
			}

			public override string ToString()
			{
				return string.Format("{0} : {1}", name, shots.Length);
			}
		}

		public readonly float frameRate;

		public readonly CameraShot[] cameraShots;

		public readonly CameraShotGroup[] subCameraGroups;

		public readonly AudioClip[] audioClips;

		private static global::System.Collections.Generic.IList<global::FUnit.SequencerData.AudioClip> ReadAudioClips(SectionalDatabase sourceDatabase, global::System.Collections.Generic.IList<global::FUnit.SequencerData.CameraShot> mainCameraShots, float frameRate)
		{
			SectionalDatabase.Section section = sourceDatabase.GetSection("Audio");
			if (section != null)
			{
				float num = GetAudioStartOffset(mainCameraShots);
				global::System.Collections.Generic.List<global::FUnit.SequencerData.AudioClip> list = new global::System.Collections.Generic.List<global::FUnit.SequencerData.AudioClip>();
				foreach (SectionalDatabase.SectionEntry entry in section.Entries)
				{
					if (entry.Values.Count < 1)
					{
						continue;
					}
					string text = RemoveSurroundingQuotes(entry.Name);
					if (text.Length >= 1)
					{
						global::System.Collections.Generic.List<string> values = entry.Values;
						float output = 0f;
						if (TextRecordParsing.GetFloat(values, 0, ref output))
						{
							list.Add(new AudioClip(text, output - num, frameRate));
						}
					}
				}
				list.Sort((AudioClip a, AudioClip b) =>
				{
					float offsetFrame = a.offsetFrame;
					float offsetFrame2 = b.offsetFrame;
					int result;
					if (offsetFrame - offsetFrame2 + 0.5f == float.PositiveInfinity)
					{
						result = int.MinValue;
					}
					else
					{
						float num2 = offsetFrame - offsetFrame2 + 0.5f;
						result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
					}
					return result;
				});
				return list;
			}
			return global::System.Array.Empty<AudioClip>();
			static float GetAudioStartOffset(global::System.Collections.Generic.IList<global::FUnit.SequencerData.CameraShot> list2)
			{
				int count = list2.Count;
				if (count != 0)
				{
					float num2 = list2[0].sequenceStartFrame;
					if (count < 2)
					{
						return num2;
					}
					int num3 = 1;
					float sequenceStartFrame;
					while (true)
					{
						sequenceStartFrame = list2[num3].sequenceStartFrame;
						if (num3 + 1 == count)
						{
							break;
						}
						int num4 = num3 + 1;
						num2 = ((!(sequenceStartFrame < num2)) ? num2 : sequenceStartFrame);
						num3 = num4;
					}
					return (!(sequenceStartFrame < num2)) ? num2 : sequenceStartFrame;
				}
				return 0f;
			}
		}

		private static global::System.Collections.Generic.IList<global::FUnit.SequencerData.CameraShot> ReadMainCameraShots(SectionalDatabase database, float frameRate)
		{
			SectionalDatabase.Section section = database.GetSection("CameraShots");
			if (section == null)
			{
				section = database.GetRootSection();
			}
			return ReadCameraShots(section, frameRate);
		}

		private static global::System.Collections.Generic.IList<global::FUnit.SequencerData.CameraShot> ReadCameraShots(SectionalDatabase.Section section, float frameRate)
		{
			global::System.Collections.Generic.List<global::FUnit.SequencerData.CameraShot> list;
			if (section == null)
			{
				list = null;
			}
			else
			{
				global::System.Collections.Generic.List<global::FUnit.SectionalDatabase.SectionEntry> entries = section.Entries;
				list = new global::System.Collections.Generic.List<global::FUnit.SequencerData.CameraShot>(entries.Count);
				foreach (SectionalDatabase.SectionEntry item in entries)
				{
					if (item.Values.Count < 4)
					{
						continue;
					}
					string text = RemoveSurroundingQuotes(item.Name);
					if (text.Length < 1)
					{
						continue;
					}
					global::System.Collections.Generic.List<string> values = item.Values;
					float output = 0f;
					if (!TextRecordParsing.GetFloat(values, 0, ref output))
					{
						continue;
					}
					global::System.Collections.Generic.List<string> values2 = item.Values;
					float output2 = 0f;
					if (!TextRecordParsing.GetFloat(values2, 1, ref output2))
					{
						continue;
					}
					global::System.Collections.Generic.List<string> values3 = item.Values;
					float output3 = 0f;
					if (TextRecordParsing.GetFloat(values3, 2, ref output3))
					{
						global::System.Collections.Generic.List<string> values4 = item.Values;
						float output4 = 0f;
						if (TextRecordParsing.GetFloat(values4, 3, ref output4))
						{
							list.Add(new CameraShot(text, output, output2, output3, output4, frameRate));
						}
					}
				}
				list.Sort((CameraShot a, CameraShot b) =>
				{
					float sequenceStartFrame = a.sequenceStartFrame;
					float sequenceStartFrame2 = b.sequenceStartFrame;
					int result;
					if (sequenceStartFrame - sequenceStartFrame2 + 0.5f == float.PositiveInfinity)
					{
						result = int.MinValue;
					}
					else
					{
						float num = sequenceStartFrame - sequenceStartFrame2 + 0.5f;
						result = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
					}
					return result;
				});
			}
			return list;
		}

		private static global::System.Collections.Generic.IList<global::FUnit.SequencerData.CameraShotGroup> ReadSubCameraGroups(SectionalDatabase database, float frameRate)
		{
			global::System.Collections.Generic.IList<string> sectionNames = database.GetSectionNames();
			global::System.Collections.Generic.List<global::FUnit.SequencerData.CameraShotGroup> list = new global::System.Collections.Generic.List<global::FUnit.SequencerData.CameraShotGroup>(sectionNames.Count);
			foreach (string item in sectionNames)
			{
				if (item.StartsWith("SubCamera ", global::System.StringComparison.OrdinalIgnoreCase))
				{
					list.Add(new CameraShotGroup(GetGroupName(item), ReadCameraShots(database.GetSection(item), frameRate)));
				}
			}
			list.Sort((CameraShotGroup a, CameraShotGroup b) => string.Compare(a.name, b.name, global::System.StringComparison.OrdinalIgnoreCase));
			return list;
			static string GetGroupName(string sectionName)
			{
				int length = "SubCamera ".Length;
				return sectionName.Substring(length, sectionName.Length - length).Trim();
			}
		}

		public SequencerData(float frameRate, global::System.Collections.Generic.IList<global::FUnit.SequencerData.CameraShot> cameraShots, global::System.Collections.Generic.IList<global::FUnit.SequencerData.CameraShotGroup> subCameraGroups, global::System.Collections.Generic.IList<global::FUnit.SequencerData.AudioClip> audioClips)
		{
			this.frameRate = frameRate;
			this.cameraShots = cameraShots.CopyToArray();
			this.subCameraGroups = subCameraGroups.CopyToArray();
			this.audioClips = audioClips.CopyToArray();
		}

		public static SequencerData ParseFromSourceText(string sourceText)
		{
			SectionalDatabase sectionalDatabase = SectionalDatabase.FromText(sourceText);
			float num = ReadFrameRate(sectionalDatabase);
			global::System.Collections.Generic.IList<global::FUnit.SequencerData.CameraShot> list = ReadMainCameraShots(sectionalDatabase, num);
			if (list == null)
			{
				return null;
			}
			return new SequencerData(num, list, ReadSubCameraGroups(sectionalDatabase, num), ReadAudioClips(sectionalDatabase, list, num));
			static float ReadFrameRate(SectionalDatabase sourceDatabase)
			{
				return sourceDatabase.GetSection("Properties")?.GetFloat("FrameRate", 60f) ?? 60f;
			}
		}

		private static string RemoveSurroundingQuotes(string sourceString)
		{
			if (sourceString.Length >= 2)
			{
				if (!sourceString.StartsWith("\""))
				{
					return sourceString;
				}
				if (!sourceString.EndsWith("\""))
				{
					return sourceString;
				}
				return sourceString.Substring(1, sourceString.Length + -2);
			}
			return sourceString;
		}
	}
}
