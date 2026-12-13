using System.Collections.Generic;
using UnityEngine;

namespace FUnit.Legacy
{
	public static class LegacyAnimationLoading
	{
		public const int HeaderEntryCount = 4;

		public static bool ParseHeader(string[] inEntries, string inHeaderName, int inMinSupportedVersion, int inMaxSupportedVersion, out int outVersionNum, ref int frameCount, ref float length, ref float frameRate)
		{
			outVersionNum = -1;
			if (inEntries.Length >= 4 && !(inHeaderName != inEntries[0]) && int.TryParse(inEntries[1], out var result))
			{
				if (result >= inMinSupportedVersion && result <= inMaxSupportedVersion)
				{
					if (int.TryParse(inEntries[2], out var result2) && float.TryParse(inEntries[3], out var result3) && !((double)result3 < 1E-05))
					{
						outVersionNum = result;
						frameCount = result2;
						length = (float)result2 / result3;
						frameRate = result3;
						return true;
					}
				}
				else
				{
					global::UnityEngine.Debug.LogError($"対応されていないアニメーションバージョン（{result}）");
				}
			}
			return false;
		}

		public static global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Vector3>> ReadVectorKeyFrames(string[] inEntries, ref int ioEntryIndex)
		{
			global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Vector3>> list = new global::System.Collections.Generic.List<global::FUnit.KeyFrame<global::UnityEngine.Vector3>>();
			int num = ioEntryIndex;
			if (num < inEntries.Length)
			{
				if (!int.TryParse(inEntries[num], out var result))
				{
					list = null;
				}
				else
				{
					int num2 = ioEntryIndex;
					ioEntryIndex = num2 + 1;
					if (result >= 1 && num2 + 1 < inEntries.Length + -3)
					{
						long num3 = (uint)(num2 + 1);
						int num4 = 0;
						while (true)
						{
							if (int.TryParse(inEntries[(nint)num3], out var result2) && float.TryParse(inEntries[ioEntryIndex + 1], out var result3) && float.TryParse(inEntries[ioEntryIndex + 2], out var result4) && float.TryParse(inEntries[ioEntryIndex + 3], out var result5))
							{
								list.Add(new global::FUnit.KeyFrame<global::UnityEngine.Vector3>(result2, new global::UnityEngine.Vector3
								{
									x = result3,
									y = result4,
									z = result5
								}));
							}
							int num5 = ioEntryIndex;
							ioEntryIndex = num5 + 4;
							if (num4 + 1 >= result || num5 + 4 >= inEntries.Length + -3)
							{
								break;
							}
							num3 = (uint)(num5 + 4);
							num4++;
						}
					}
					if (list.Count != result)
					{
						list = null;
					}
				}
			}
			else
			{
				list = null;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::FUnit.KeyFrame<float>> ReadFloatKeyFrames(string[] inEntries, ref int ioEntryIndex)
		{
			global::System.Collections.Generic.List<global::FUnit.KeyFrame<float>> list = new global::System.Collections.Generic.List<global::FUnit.KeyFrame<float>>();
			int num = ioEntryIndex;
			if (num < inEntries.Length)
			{
				if (!int.TryParse(inEntries[num], out var result))
				{
					list = null;
				}
				else
				{
					int num2 = ioEntryIndex;
					ioEntryIndex = num2 + 1;
					if (result >= 1 && num2 + 1 < inEntries.Length + -1)
					{
						long num3 = (uint)(num2 + 1);
						int num4 = 0;
						while (true)
						{
							if (int.TryParse(inEntries[(nint)num3], out var result2) && float.TryParse(inEntries[ioEntryIndex + 1], out var result3))
							{
								list.Add(new global::FUnit.KeyFrame<float>(result2, result3));
							}
							int num5 = ioEntryIndex;
							ioEntryIndex = num5 + 2;
							if (num4 + 1 >= result || num5 + 2 >= inEntries.Length + -1)
							{
								break;
							}
							num3 = (uint)(num5 + 2);
							num4++;
						}
					}
					if (list.Count != result)
					{
						list = null;
					}
				}
			}
			else
			{
				list = null;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::FUnit.KeyFrame<int>> ReadIntKeyFrames(string[] inEntries, ref int ioEntryIndex)
		{
			global::System.Collections.Generic.List<global::FUnit.KeyFrame<int>> list = new global::System.Collections.Generic.List<global::FUnit.KeyFrame<int>>();
			int num = ioEntryIndex;
			if (num < inEntries.Length)
			{
				if (!int.TryParse(inEntries[num], out var result))
				{
					list = null;
				}
				else
				{
					int num2 = ioEntryIndex;
					ioEntryIndex = num2 + 1;
					if (result >= 1 && num2 + 1 < inEntries.Length + -1)
					{
						long num3 = (uint)(num2 + 1);
						int num4 = 0;
						while (true)
						{
							if (int.TryParse(inEntries[(nint)num3], out var result2) && int.TryParse(inEntries[ioEntryIndex + 1], out var result3))
							{
								list.Add(new global::FUnit.KeyFrame<int>(result2, result3));
							}
							int num5 = ioEntryIndex;
							ioEntryIndex = num5 + 2;
							if (num4 + 1 >= result || num5 + 2 >= inEntries.Length + -1)
							{
								break;
							}
							num3 = (uint)(num5 + 2);
							num4++;
						}
					}
					if (list.Count != result)
					{
						list = null;
					}
				}
			}
			else
			{
				list = null;
			}
			return list;
		}
	}
}
