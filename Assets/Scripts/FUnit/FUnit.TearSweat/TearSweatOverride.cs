using System;
using UnityEngine;

namespace FUnit.TearSweat
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/TearSweat/TearSweatOverride", fileName = "TearSweatOverride")]
	public class TearSweatOverride : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.TooltipAttribute("キャラ名")]
		[global::UnityEngine.SerializeField]
		private string characterName;

		[global::UnityEngine.TooltipAttribute("プロパティコピー元のマテリアル。未指定の場合はTearSweatControllerのマテリアルプロパティを上書きしません。")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material material;

		[global::UnityEngine.TooltipAttribute("CustomCoordテクスチャ。")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture[] customCoordTextures;

		public string CharacterName
		{
			get
			{
				string text = characterName;
				return (text != null) ? text : "";
			}
			set
			{
				characterName = ((value != null) ? value : "");
			}
		}

		public global::UnityEngine.Material SourceMaterial
		{
			get
			{
				return material;
			}
			set
			{
				material = value;
			}
		}

		public global::UnityEngine.Texture[] CustomCoordTextures
		{
			get
			{
				global::UnityEngine.Texture[] array = customCoordTextures;
				if (array == null)
				{
					array = global::System.Array.Empty<global::UnityEngine.Texture>();
				}
				return array;
			}
			set
			{
				customCoordTextures = ((value != null) ? value : global::System.Array.Empty<global::UnityEngine.Texture>());
			}
		}

		public void ApplyToController(TearSweatController controller)
		{
			if (!(controller == null))
			{
				global::UnityEngine.Debug.Log($"<b>{this}</b> : <b>{controller}</b> に適用", this);
				string message;
				if (material != null)
				{
					global::UnityEngine.Debug.Log($"<b>{controller}</b> : マテリアルからプロパティを適用: <b>{material}</b>", material);
					controller.AssignMaterialProperties(material);
					message = $"<b>{this}</b> : <b>{controller}</b> にCustomCoordテクスチャを適用";
				}
				else
				{
					global::UnityEngine.Debug.Log($"<b>{controller}</b> : 元プロパティのマテリアルがありません", this);
					message = $"<b>{this}</b> : <b>{controller}</b> にCustomCoordテクスチャを適用";
				}
				global::UnityEngine.Debug.Log(message, controller.gameObject);
				controller.SetCustomCoordTextures(customCoordTextures);
			}
		}
	}
}
