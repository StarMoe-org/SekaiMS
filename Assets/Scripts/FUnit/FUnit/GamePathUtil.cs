using System;
using System.Collections.Generic;
using System.IO;
using FUnit.Costumes;
using FUnit.PathUtilExtensions;

namespace FUnit
{
	public static class GamePathUtil
	{
		public static string GetCharacterNameFromPath(string path)
		{
			if (string.IsNullOrWhiteSpace(path))
			{
				return null;
			}
			string[] array = path.Split("\\/".ToCharArray());
			int num = array.Length;
			long num2 = 0L;
			int num3 = 0;
			while ((uint)((num + -1) & ~((int)((uint)(num + -1) >> 31 << 31) >> 31)) != num2)
			{
				if ((uint)num2 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ("Chara" == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!"Chara".Equals(array[(nint)num2], global::System.StringComparison.OrdinalIgnoreCase))
				{
					num2++;
					num3++;
					continue;
				}
				return array[num3 + 1];
			}
			return null;
		}

		public static global::FUnit.Costumes.CostumePartLocation GetCostumeLocationFromPath(string path)
		{
			if (!string.IsNullOrWhiteSpace(path))
			{
				string[] array = path.Split("/\\".ToCharArray(), global::System.StringSplitOptions.RemoveEmptyEntries);
				int num = FindSubdirectoryStartIndex(array, "Chara");
				if ((uint)num >> 31 << 31 != 0)
				{
					return null;
				}
				int num2 = array.Length;
				if (num + 3 > num2)
				{
					return null;
				}
				if ((uint)num >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num + 1) >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num + 2) >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return new global::FUnit.Costumes.CostumePartLocation(array[num], array[num + 1], array[num + 2]);
			}
			return null;
			static int FindSubdirectoryStartIndex(string[] parts, string parentDirectory)
			{
				int num3 = parts.Length;
				int num4 = 0;
				long num5 = 0L;
				while ((num3 & ~((int)((uint)num3 >> 31 << 31) >> 31)) != num4)
				{
					if (parts[(nint)num5].Equals(parentDirectory, global::System.StringComparison.OrdinalIgnoreCase))
					{
						return num4 + 1;
					}
					num5 = (uint)(num4 + 1);
					num4++;
				}
				return -1;
			}
		}

		public static string GetBaseModelDirectory(string character)
		{
			return "Assets/FU/Game/Model/Chara".AppendPath(character + "/Base");
		}

		public static string GetBaseModelPath(string character)
		{
			return GetBaseModelDirectory(character).AppendPath(character + ".fbx");
		}

		public static string GetBasePrefabAssetPath(string characterName)
		{
			return "Assets/FU/Game/Resources".AppendPath("Prefab/Chara/" + characterName + "/Base/" + characterName + ".prefab");
		}

		public static string GetTextureSetResourcePath(string characterName, string costumeName, string textureSetName)
		{
			return "TextureSets/Chara/" + characterName + "/Costume/" + costumeName + "/" + textureSetName;
		}

		public static global::System.Collections.Generic.IList<string> GetCharacterDirectories()
		{
			return DirectoryUtil.GetDirectories("Assets/FU/Game/Model/Chara");
		}

		public static global::System.Collections.Generic.IList<string> GetCharacterNames()
		{
			global::System.Collections.Generic.IList<string> characterDirectories = GetCharacterDirectories();
			int count = characterDirectories.Count;
			string[] array = new string[count];
			if (count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = global::System.IO.Path.GetFileName(characterDirectories[num]);
					if (num2 + 1L == (uint)count)
					{
						break;
					}
					num++;
					num2++;
				}
				return array;
			}
			return array;
		}

		public static global::System.Collections.Generic.IList<string> GetCostumeDirectories(string characterString)
		{
			return DirectoryUtil.GetDirectories(((!IsProbablyADirectory(characterString)) ? "Assets/FU/Game/Model/Chara".AppendPath(characterString) : characterString) + "/Costume");
			static bool IsProbablyADirectory(string text)
			{
				if (text.Contains('/'))
				{
					return true;
				}
				return text.Contains('\\');
			}
		}

		public static global::System.Collections.Generic.IList<string> GetCostumeNames(string characterString)
		{
			global::System.Collections.Generic.IList<string> costumeDirectories = GetCostumeDirectories(characterString);
			int count = costumeDirectories.Count;
			string[] array = new string[count];
			if (count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = global::System.IO.Path.GetFileName(costumeDirectories[num]);
					if (num2 + 1L == (uint)count)
					{
						break;
					}
					num++;
					num2++;
				}
				return array;
			}
			return array;
		}

		public static string GetModelDirectory(string characterName, string partType, string partName)
		{
			return "Assets/FU/Game/Model/Chara".AppendPath(characterName + "/" + partType + "/" + partName);
		}

		public static string GetModelAssetPath(string characterName, string partType, string partName)
		{
			return "Assets/FU/Game/Model/Chara".AppendPath(characterName + "/" + partType + "/" + partName + "/" + partName + ".fbx");
		}

		public static global::System.Collections.Generic.IList<string> GetColorVariantPaths(string character, string costume)
		{
			string textureSetDirectory = GetTextureSetDirectory(character, costume);
			if (global::System.IO.Directory.Exists(textureSetDirectory))
			{
				return DirectoryUtil.GetFiles(textureSetDirectory, "Another*.asset");
			}
			return global::System.Array.Empty<string>();
		}

		public static global::System.Collections.Generic.IList<string> GetColorVariantNames(string character, string costume)
		{
			global::System.Collections.Generic.IList<string> colorVariantPaths = GetColorVariantPaths(character, costume);
			int count = colorVariantPaths.Count;
			string[] array = new string[count];
			if (count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = global::System.IO.Path.GetFileNameWithoutExtension(colorVariantPaths[num]);
					if (num2 + 1L == (uint)count)
					{
						break;
					}
					num++;
					num2++;
				}
				return array;
			}
			return array;
		}

		public static string GetTextureSetDirectory(string character, string costume)
		{
			return "Assets/FU/Game/Resources".AppendPath("TextureSets/Chara/" + character + "/Costume/" + costume);
		}

		public static string GetMaterialDirectory(string characterName, string partType, string partName)
		{
			return GetMaterialDirectory(GetModelDirectory(characterName, partType, partName));
		}

		public static string GetMaterialDirectory(string modelDirectory)
		{
			return modelDirectory.AppendPath("Materials");
		}

		public static string GetTextureDirectory(string characterName, string partType, string partName)
		{
			return GetTextureDirectory(GetModelDirectory(characterName, partType, partName));
		}

		public static string GetTextureDirectory(string modelDirectory)
		{
			return modelDirectory.AppendPath("Texture");
		}

		public static global::System.Collections.Generic.IList<string> GetTexturePathsByPattern(string directory, string pattern, global::System.IO.SearchOption searchOption = global::System.IO.SearchOption.TopDirectoryOnly)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			string[] textureFileExtensions = ProjectPaths.GetTextureFileExtensions();
			if (textureFileExtensions.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					list.AddRange(DirectoryUtil.GetFiles(directory, pattern + textureFileExtensions[(nint)num], searchOption));
					if (num + 1L >= textureFileExtensions.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}
	}
}
