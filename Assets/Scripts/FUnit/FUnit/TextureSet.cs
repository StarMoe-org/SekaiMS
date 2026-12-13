using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace FUnit
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "FlightUnit/TextureSet")]
	public class TextureSet : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class MaterialEntry
		{
			[global::UnityEngine.TooltipAttribute("マテリアル名")]
			[global::UnityEngine.SerializeField]
			private string materialName;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.TooltipAttribute("テクスチャの指定")]
			private TextureEntry[] textureEntries;

			public string MaterialName => materialName;

			public TextureEntry[] TextureEntries => textureEntries;

			public MaterialEntry(string materialName, TextureEntry[] textureEntries)
			{
				this.materialName = materialName;
				this.textureEntries = ((textureEntries == null) ? global::System.Array.Empty<TextureEntry>() : textureEntries);
			}

			public override string ToString()
			{
				return materialName;
			}
		}

		[global::System.SerializableAttribute]
		public class TextureEntry
		{
			[global::UnityEngine.SerializeField]
			[global::UnityEngine.TooltipAttribute("シェーダーでのテクスチャプロパティ名")]
			private string propertyName;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.TooltipAttribute("当てたいテクスチャ")]
			private global::UnityEngine.Texture texture;

			public string PropertyName => propertyName;

			public global::UnityEngine.Texture Texture => texture;

			public TextureEntry(string propertyName, global::UnityEngine.Texture texture)
			{
				this.propertyName = propertyName;
				this.texture = texture;
			}

			public override string ToString()
			{
				return $"{propertyName} : {texture}";
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003C_003Ec__DisplayClass16_0
		{
			public global::UnityEngine.GameObject rootObject;

			public TextureSet _003C_003E4__this;
		}

		[global::UnityEngine.TooltipAttribute("対象のキャラ名")]
		[global::UnityEngine.SerializeField]
		private string characterName;

		[global::UnityEngine.TooltipAttribute("対象の衣装名")]
		[global::UnityEngine.SerializeField]
		private string costumeName;

		[global::UnityEngine.TooltipAttribute("各マテリアルとそのテクスチャの指定")]
		[global::UnityEngine.SerializeField]
		private MaterialEntry[] materialEntries;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("メッシュ情報")]
		private MeshSet meshSet;

		public string CharacterName
		{
			get
			{
				return characterName;
			}
			set
			{
				characterName = value;
			}
		}

		public string CostumeName
		{
			get
			{
				return costumeName;
			}
			set
			{
				costumeName = value;
			}
		}

		public MaterialEntry[] MaterialEntries
		{
			get
			{
				return materialEntries;
			}
			set
			{
				materialEntries = value;
			}
		}

		public MeshSet MeshSet
		{
			get
			{
				return meshSet;
			}
			set
			{
				meshSet = value;
			}
		}

		public void ApplyTo(global::UnityEngine.GameObject rootObject)
		{
			_003C_003Ec__DisplayClass16_0 obj = new _003C_003Ec__DisplayClass16_0
			{
				rootObject = rootObject,
				_003C_003E4__this = this
			};
			if (_003CApplyTo_003Eg__CanApply_007C16_0(ref obj))
			{
				((!obj.rootObject.TryGetComponent<TextureSetter>(out var component)) ? obj.rootObject.AddComponent<TextureSetter>() : component).AddSet(this);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private bool _003CApplyTo_003Eg__CanApply_007C16_0(ref _003C_003Ec__DisplayClass16_0 P_0)
		{
			if (P_0.rootObject != null)
			{
				MaterialEntry[] array = materialEntries;
				if (array == null)
				{
					return false;
				}
				return array.Length != 0;
			}
			return false;
		}
	}
}
