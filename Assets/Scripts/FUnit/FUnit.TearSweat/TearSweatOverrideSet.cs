using System;
using UnityEngine;

namespace FUnit.TearSweat
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/TearSweat/TearSweatOverrideSet", fileName = "TearSweatOverrideSet")]
	public class TearSweatOverrideSet : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("キャラ専用")]
		[global::UnityEngine.TooltipAttribute("プロパティ元のマテリアル名の先端の文字列。対象のキャラフォルダーからその文字列から始まるマテリアルを使用します。")]
		private string materialPrefix;

		[global::UnityEngine.TooltipAttribute("各CustomCoordテクスチャの名前。対象のキャラフォルダーからその名前のテクスチャを使用します。")]
		[global::UnityEngine.SerializeField]
		private string[] customCoordTextureNames;

		[global::UnityEngine.HeaderAttribute("デフォルト")]
		[global::UnityEngine.TooltipAttribute("デフォルトマテリアル。キャラ専用のものがない場合はこちらが使用されます。未指定の場合はTearSweatControllerのマテリアルプロパティを上書きしません。")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material defaultMaterial;

		[global::UnityEngine.TooltipAttribute("デフォルトCustomCoordテクスチャ。キャラ専用のものがない場合はこちらが使用されます。")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture[] defaultCustomCoordTextures;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("デフォルトアセット")]
		private TearSweatOverride defaultOverride;

		[global::UnityEngine.HeaderAttribute("キャラ専用アセット")]
		[global::UnityEngine.SerializeField]
		private TearSweatOverride[] characterOverrides;

		public string MaterialPrefix
		{
			get
			{
				string text = materialPrefix;
				return (text != null) ? text : "";
			}
			set
			{
				materialPrefix = ((value != null) ? value : "");
			}
		}

		public string[] CustomCoordTextureNames
		{
			get
			{
				string[] array = customCoordTextureNames;
				if (array == null)
				{
					array = global::System.Array.Empty<string>();
				}
				return array;
			}
			set
			{
				customCoordTextureNames = ((value != null) ? value : global::System.Array.Empty<string>());
			}
		}

		public global::UnityEngine.Material DefaultMaterial
		{
			get
			{
				return defaultMaterial;
			}
			set
			{
				defaultMaterial = value;
			}
		}

		public global::UnityEngine.Texture[] DefaultCustomCoordTextures
		{
			get
			{
				global::UnityEngine.Texture[] array = defaultCustomCoordTextures;
				if (array == null)
				{
					array = global::System.Array.Empty<global::UnityEngine.Texture>();
				}
				return array;
			}
			set
			{
				defaultCustomCoordTextures = ((value != null) ? value : global::System.Array.Empty<global::UnityEngine.Texture>());
			}
		}

		public TearSweatOverride DefaultOverride
		{
			get
			{
				return defaultOverride;
			}
			set
			{
				defaultOverride = value;
			}
		}

		public TearSweatOverride[] CharacterOverrides
		{
			get
			{
				TearSweatOverride[] array = characterOverrides;
				if (array == null)
				{
					array = global::System.Array.Empty<TearSweatOverride>();
				}
				return array;
			}
			set
			{
				characterOverrides = ((value != null) ? value : global::System.Array.Empty<TearSweatOverride>());
			}
		}

		public TearSweatOverride FindCharacterOverride(string characterName, bool useDefaultIfNotFound = true)
		{
			TearSweatOverride[] array = characterOverrides;
			TearSweatOverride tearSweatOverride;
			if (array == null || array.Length < 1)
			{
				tearSweatOverride = ((!useDefaultIfNotFound) ? null : defaultOverride);
			}
			else
			{
				long num = 0L;
				while (true)
				{
					tearSweatOverride = array[(nint)num];
					if (tearSweatOverride != null && string.Equals(characterName, tearSweatOverride.CharacterName, global::System.StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
					if (num + 1L >= array.Length)
					{
						tearSweatOverride = ((!useDefaultIfNotFound) ? null : defaultOverride);
						return tearSweatOverride;
					}
					num++;
				}
				return tearSweatOverride;
			}
			return tearSweatOverride;
		}
	}
}
