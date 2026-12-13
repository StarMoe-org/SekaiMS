using UnityEngine;

namespace FUnit.Legacy
{
	public class CustomTextParser
	{
		private string sourceText = "";

		private int textIndex;

		public int TextIndex
		{
			get
			{
				return textIndex;
			}
			set
			{
				textIndex = value;
			}
		}

		public CustomTextParser()
		{
		}

		public CustomTextParser(string inText)
		{
			SetSource(inText);
		}

		public void SetSource(string inText)
		{
			sourceText = ((inText != null) ? inText : "");
			textIndex = 0;
		}

		public void Clear()
		{
			sourceText = "";
			textIndex = 0;
		}

		public bool SkipWhitespace()
		{
			return SkipWhitespace(sourceText, ref textIndex);
		}

		public string GetNextWord()
		{
			return GetNextWord(sourceText, ref textIndex);
		}

		public string GetNextQuotedWord()
		{
			return GetNextQuotedWord(sourceText, ref textIndex);
		}

		public int GetNextInt()
		{
			return GetNextInt(sourceText, ref textIndex);
		}

		public float GetNextFloat()
		{
			return GetNextFloat(sourceText, ref textIndex);
		}

		public global::UnityEngine.Vector3 GetNextVector3()
		{
			float nextFloat = GetNextFloat(sourceText, ref textIndex);
			float nextFloat2 = GetNextFloat(sourceText, ref textIndex);
			float nextFloat3 = GetNextFloat(sourceText, ref textIndex);
			return new global::UnityEngine.Vector3
			{
				x = nextFloat,
				y = nextFloat2,
				z = nextFloat3
			};
		}

		public bool SkipNextOpenBrace()
		{
			return GetNextWord(sourceText, ref textIndex) == "{";
		}

		public bool SkipNextCloseBrace()
		{
			return GetNextWord(sourceText, ref textIndex) == "}";
		}

		public bool ReadBlockCount(string inBlockName, out int outCount)
		{
			outCount = 0;
			if (GetNextWord(sourceText, ref textIndex) != inBlockName)
			{
				return false;
			}
			int nextInt = GetNextInt(sourceText, ref textIndex);
			if (SkipNextOpenBrace())
			{
				outCount = nextInt;
				return true;
			}
			return false;
		}

		public bool ReadBlockHeader(string inBlockName)
		{
			if (GetNextWord(sourceText, ref textIndex) == inBlockName)
			{
				return SkipNextOpenBrace();
			}
			return false;
		}

		public bool ReadVectorList(string inBlockName, out global::UnityEngine.Vector3[] outVerts)
		{
			outVerts = null;
			if (!ReadBlockCount(inBlockName, out var outCount))
			{
				return false;
			}
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[outCount];
			if (outCount >= 1)
			{
				long num = 0L;
				while (true)
				{
					float nextFloat = GetNextFloat(sourceText, ref textIndex);
					float nextFloat2 = GetNextFloat(sourceText, ref textIndex);
					float nextFloat3 = GetNextFloat(sourceText, ref textIndex);
					array[(nint)num] = new global::UnityEngine.Vector3
					{
						x = nextFloat,
						y = nextFloat2,
						z = nextFloat3
					};
					if ((uint)outCount == num + 1L)
					{
						break;
					}
					num++;
				}
			}
			if (SkipNextCloseBrace())
			{
				outVerts = array;
				return true;
			}
			return false;
		}

		public bool ReadAnimHeader(string inName, out int outFrameCount, out float outFrameRate)
		{
			outFrameCount = 0;
			outFrameRate = 30f;
			if (GetNextWord(sourceText, ref textIndex) != "name")
			{
				return false;
			}
			string nextQuotedWord = GetNextQuotedWord(sourceText, ref textIndex);
			if (!(GetNextWord(sourceText, ref textIndex) != "duration"))
			{
				int nextInt = GetNextInt(sourceText, ref textIndex);
				if (GetNextWord(sourceText, ref textIndex) != "frameRate")
				{
					return false;
				}
				float nextFloat = GetNextFloat(sourceText, ref textIndex);
				if (nextFloat < 0.001f)
				{
					global::UnityEngine.Debug.LogError("アニメーション「" + inName + "」のフレームレートは無効になっています！");
					return false;
				}
				outFrameCount = nextInt;
				outFrameRate = nextFloat;
				return true;
			}
			return false;
		}

		private static bool SkipWhitespace(string inStr, ref int ioIndex)
		{
			int num = ioIndex;
			int length = inStr.Length;
			if (num < length)
			{
				while (true)
				{
					bool flag = char.IsWhiteSpace(inStr[num]);
					num = ioIndex;
					if (flag)
					{
						ioIndex = num + 1;
						length = inStr.Length;
						if (num + 1 < length)
						{
							num++;
							continue;
						}
						num++;
						break;
					}
					length = inStr.Length;
					break;
				}
			}
			return num < length;
		}

		private static string GetNextWord(string inStr, ref int ioIndex)
		{
			bool flag = SkipWhitespace(inStr, ref ioIndex);
			int num = ioIndex;
			if (num < inStr.Length)
			{
				int index = num;
				int num2;
				while (true)
				{
					bool flag2 = char.IsWhiteSpace(inStr[index]);
					num2 = ioIndex;
					if (flag2)
					{
						return inStr.Substring(num, num2 - num);
					}
					ioIndex = num2 + 1;
					if (num2 + 1 >= inStr.Length)
					{
						break;
					}
					index = num2 + 1;
				}
				return inStr.Substring(num, num2 + 1 - num);
			}
			return inStr.Substring(num, num - num);
		}

		private static string GetNextQuotedWord(string inStr, ref int ioIndex)
		{
			bool flag = SkipWhitespace(inStr, ref ioIndex);
			if (inStr[ioIndex] == '"')
			{
				int num = ioIndex;
				ioIndex = num + 1;
				int num2;
				if (num + 1 >= inStr.Length)
				{
					num2 = num + 1;
				}
				else
				{
					int index = num + 1;
					while (true)
					{
						char c = inStr[index];
						num2 = ioIndex;
						if (c == '"')
						{
							break;
						}
						ioIndex = num2 + 1;
						if (num2 + 1 >= inStr.Length)
						{
							num2++;
							break;
						}
						index = num2 + 1;
					}
				}
				string result = inStr.Substring(num + 1, num2 - (num + 1));
				int num3 = ioIndex;
				if (num3 < inStr.Length)
				{
					ioIndex = num3 + 1;
				}
				return result;
			}
			return GetNextWord(inStr, ref ioIndex);
		}

		private static int GetNextInt(string inStr, ref int ioIndex)
		{
			string nextWord = GetNextWord(inStr, ref ioIndex);
			if (!char.IsDigit(nextWord[0]))
			{
				if (nextWord[0] == '-')
				{
					return int.Parse(nextWord);
				}
				return 0;
			}
			return int.Parse(nextWord);
		}

		private static float GetNextFloat(string inStr, ref int ioIndex)
		{
			string nextWord = GetNextWord(inStr, ref ioIndex);
			if (!char.IsDigit(nextWord[0]))
			{
				if (nextWord[0] == '-')
				{
					return float.Parse(nextWord);
				}
				return 0f;
			}
			return float.Parse(nextWord);
		}
	}
}
