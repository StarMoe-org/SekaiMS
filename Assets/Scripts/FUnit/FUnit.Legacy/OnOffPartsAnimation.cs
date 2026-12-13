using System;
using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Legacy
{
	[global::System.SerializableAttribute]
	public class OnOffPartsAnimation : global::FUnit.AnimationBase
	{
		[global::System.SerializableAttribute]
		public class SerializedVisibleAnimation
		{
			[global::System.SerializableAttribute]
			public class NamedValues
			{
				public string name;

				public int[] values;
			}

			public string id;

			public int version;

			public int length;

			public float frameRate;

			public NamedValues[] values;
		}

		[global::UnityEngine.SerializeField]
		private global::FUnit.AnimationChannelInt[] animationChannels;

		[global::UnityEngine.SerializeField]
		private string[] channelNames;

		private global::System.Collections.Generic.Dictionary<string, int> channelMap;

		public global::System.Collections.Generic.IList<string> ChannelNames => channelNames;

		public int GetValueAtTime(string inChannelName, float inTime)
		{
			if (channelMap.TryGetValue(inChannelName, out var value))
			{
				return GetValueAtFrame(inFrame: RoundTimeToFrame(inTime), inChannel: value);
			}
			return -1;
		}

		public int GetValueAtFrame(string inChannelName, int inFrame)
		{
			if (channelMap.TryGetValue(inChannelName, out var value))
			{
				return GetValueAtFrame(value, inFrame);
			}
			return -1;
		}

		public int GetValueAtTime(int inChannel, float inTime)
		{
			return GetValueAtFrame(inChannel, RoundTimeToFrame(inTime));
		}

		public int GetValueAtFrame(int inChannel, int inFrame)
		{
			if ((uint)inChannel >> 31 << 31 == 0)
			{
				global::FUnit.AnimationChannelInt[] array = animationChannels;
				if (array.Length <= inChannel)
				{
					return -1;
				}
				return array[inChannel].GetValueAtFrame(inFrame, frameCount, wrapMode, -1);
			}
			return -1;
		}

		public void RecacheInternalData()
		{
			global::System.Collections.Generic.Dictionary<string, int> dictionary = channelMap;
			if (dictionary == null)
			{
				channelMap = new global::System.Collections.Generic.Dictionary<string, int>();
				dictionary = channelMap;
			}
			BuildItemToIndexDictionary<string>(channelNames, dictionary);
			static void BuildItemToIndexDictionary<T>(global::System.Collections.Generic.IList<T> sourceItems, global::System.Collections.Generic.IDictionary<T, int> dictionary2)
			{
				if (sourceItems != null && dictionary2 != null)
				{
					int count = sourceItems.Count;
					dictionary2.Clear();
					if (count >= 1)
					{
						int num = 0;
						while (true)
						{
							dictionary2[sourceItems[num]] = num;
							if (num + 1 == count)
							{
								break;
							}
							num++;
						}
					}
				}
			}
		}

		public static OnOffPartsAnimation CreateFromString(string inStringData)
		{
			OnOffPartsAnimation onOffPartsAnimation = global::UnityEngine.ScriptableObject.CreateInstance<OnOffPartsAnimation>();
			return (!onOffPartsAnimation.LoadFromString(inStringData)) ? null : onOffPartsAnimation;
		}

		public static OnOffPartsAnimation CreateFromTextAsset(string assetName, string assetText)
		{
			OnOffPartsAnimation onOffPartsAnimation = global::UnityEngine.ScriptableObject.CreateInstance<OnOffPartsAnimation>();
			return (!onOffPartsAnimation.LoadFromTextAsset(assetName, assetText)) ? null : onOffPartsAnimation;
		}

		public static string GetFixedName(string inOriginalName)
		{
			return global::FUnit.AnimationBase.GetFixedName(inOriginalName, "_P");
		}

		public bool LoadFromString(string inStringData)
		{
			SerializedAnimationData serializedAnimationData = SerializedAnimationData.FromJson(inStringData);
			if (serializedAnimationData != null)
			{
				if (!LoadFromSerializedAnimation(serializedAnimationData))
				{
					return LoadFromLegacyAnimData(inStringData);
				}
				return true;
			}
			return LoadFromLegacyAnimData(inStringData);
		}

		public bool LoadFromTextAsset(string assetName, string assetText)
		{
			bool flag = LoadFromString(assetText);
			if (flag)
			{
				name = GetFixedName(assetName);
			}
			return flag;
		}

		private void SetFixedName(string inOriginalName)
		{
			name = GetFixedName(inOriginalName);
		}

		private bool LoadFromSerializedAnimation(SerializedAnimationData sourceData)
		{
			SerializedVisibleAnimation visibleAnimation = sourceData.visibleAnimation;
			if (!(visibleAnimation.id != "FU_VisibleAnim"))
			{
				if (visibleAnimation.version != 2)
				{
					return false;
				}
				int capacity = visibleAnimation.values.Length;
				global::System.Collections.Generic.List<global::FUnit.AnimationChannelInt> list = new global::System.Collections.Generic.List<global::FUnit.AnimationChannelInt>(capacity);
				global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>(capacity);
				SerializedVisibleAnimation.NamedValues[] values = visibleAnimation.values;
				if (values.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						SerializedVisibleAnimation.NamedValues namedValues = values[(nint)num];
						int num3 = namedValues.values.Length;
						global::FUnit.KeyFrame<int>[] array = new global::FUnit.KeyFrame<int>[(int)((uint)((num3 < 0) ? (num3 + 1) : num3) >> 1 << 1) >> 1];
						if (num3 >= 2)
						{
							long num4 = 0L;
							while (true)
							{
								long num5 = ((num4 & 0x3FFFFFFFFFFFFFFFL) * 2L) & 0x3FFFFFFFFFFFFFFFL;
								int[] values2 = namedValues.values;
								int num6 = values2.Length;
								if ((uint)(num4 * 2L) >= (uint)num6)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)(num4 * 2L + 1L) >= (uint)num6)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								global::FUnit.KeyFrame<int> keyFrame = new global::FUnit.KeyFrame<int>(values2[(nint)num5], values2[(nint)((num5 << 2 >> 2) + 1L)]);
								if (array == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (keyFrame != null && !(keyFrame is global::FUnit.KeyFrame<int>))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array[(nint)num4] = keyFrame;
								if ((ulong)(uint)((int)((uint)((num3 < 0) ? (num3 + 1) : num3) >> 1 << 1) >> 1) << 1 == (ulong)(num4 * 2L + 2L))
								{
									break;
								}
								num4++;
							}
						}
						list.Add(new global::FUnit.AnimationChannelInt(array));
						list2.Add(namedValues.name);
						if (num2 + 1 >= values.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
				}
				animationChannels = list.ToArray();
				channelNames = list2.ToArray();
				RecacheInternalData();
				return true;
			}
			return false;
		}

		private bool LoadFromLegacyAnimData(string inStringData)
		{
			AnimData animData = new AnimData();
			string text = (animData.SplitAnimData(inStringData) ? animData.VisibleString : inStringData);
			if (text.Length != 0)
			{
				string[] inEntries = text.Split(" \t\n".ToCharArray());
				if (!ParseHeader(inEntries, out var _))
				{
					return false;
				}
				return ParseKeyFrames(inEntries);
			}
			return false;
		}

		private bool ParseHeader(string[] inEntries, out int outVersionNum)
		{
			return LegacyAnimationLoading.ParseHeader(inEntries, "RTU_VisibleAnim", 1, 1, out outVersionNum, ref frameCount, ref length, ref frameRate);
		}

		private bool ParseKeyFrames(string[] inEntries)
		{
			global::System.Collections.Generic.List<global::FUnit.AnimationChannelInt> list = new global::System.Collections.Generic.List<global::FUnit.AnimationChannelInt>();
			global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>();
			int num = inEntries.Length;
			if (num + -1 >= 5)
			{
				int num2 = 4;
				long num3 = 4L;
				do
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					string s = inEntries[num2 + 1];
					string text = inEntries[(nint)num3];
					if (int.TryParse(s, out var result))
					{
						global::System.Collections.Generic.List<global::FUnit.KeyFrame<int>> list3 = new global::System.Collections.Generic.List<global::FUnit.KeyFrame<int>>();
						if (result >= 1)
						{
							if (num2 + 2 >= inEntries.Length + -1)
							{
								global::UnityEngine.Debug.LogError($"{text}の全てのキーを読み込めませんでした（{result}個の中、{0}個しか読み込めませんでした");
								return false;
							}
							int num4 = 0;
							num3 = (uint)(num2 + 4);
							num2 += 4;
							while (true)
							{
								string text2;
								if (int.TryParse(inEntries[num2 + -2], out var result2))
								{
									if (int.TryParse(inEntries[num2 + -1], out var result3))
									{
										list3.Add(new global::FUnit.KeyFrame<int>(result2, result3));
										if (num4 + 1 >= result)
										{
											break;
										}
										if (num2 < inEntries.Length + -1)
										{
											num4++;
											num3 = (uint)(num2 + 2);
											num2 += 2;
											continue;
										}
										global::UnityEngine.Debug.LogError($"{text}の全てのキーを読み込めませんでした（{result}個の中、{num4 + 1}個しか読み込めませんでした");
										return false;
									}
									text2 = "のキー情報が間違っています";
								}
								else
								{
									text2 = "のキー情報が間違っています";
								}
								global::UnityEngine.Debug.LogError(text + text2);
								return false;
							}
						}
						else
						{
							num3 = (uint)(num2 + 2);
							num2 += 2;
						}
						list.Add(new global::FUnit.AnimationChannelInt(list3.ToArray()));
						list2.Add(text);
						num = inEntries.Length;
						continue;
					}
					global::UnityEngine.Debug.LogError(text + "：キー数を取得できませんでした");
					return false;
				}
				while (num2 < num + -1);
			}
			animationChannels = list.ToArray();
			channelNames = list2.ToArray();
			RecacheInternalData();
			return true;
		}
	}
}
