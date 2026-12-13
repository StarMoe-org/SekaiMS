using System;
using MessagePack;
using UnityEngine;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCustomFixture : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiFixtureId")]
		public int mysekaiFixtureId;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureType")]
		public string mysekaiCustomFixtureType;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureOrnamentType")]
		public string mysekaiCustomFixtureOrnamentType;

		[global::MessagePack.KeyAttribute("customProfileResourceCollectionType")]
		public string customProfileResourceCollectionType;

		[global::MessagePack.KeyAttribute("width")]
		public int width;

		[global::MessagePack.KeyAttribute("height")]
		public int height;

		[global::MessagePack.KeyAttribute("depth")]
		public int depth;

		[global::MessagePack.KeyAttribute("baseAssetBundleName")]
		public string baseAssetBundleName;

		[global::MessagePack.KeyAttribute("ornamentAssetBundleName")]
		public string ornamentAssetBundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::UnityEngine.Vector3Int GridSize { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.CustomProfileResourceCollectionType CustomProfileResourceCollectionType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiCustomFixtureOrnamentType MysekaiCustomFixtureOrnamentType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiCustomFixtureType MysekaiCustomFixtureType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string value = customProfileResourceCollectionType;
			GridSize = new global::UnityEngine.Vector3Int(width, height, depth);
			if (!string.IsNullOrEmpty(value))
			{
				object obj = global::System.Enum.Parse(typeof(global::Sekai.CustomProfileResourceCollectionType), customProfileResourceCollectionType);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				CustomProfileResourceCollectionType = (global::Sekai.CustomProfileResourceCollectionType)obj;
			}
			if (!string.IsNullOrEmpty(customProfileResourceCollectionType))
			{
				object obj2 = global::System.Enum.Parse(typeof(global::Sekai.CustomProfileResourceCollectionType), customProfileResourceCollectionType);
				if (obj2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				CustomProfileResourceCollectionType = (global::Sekai.CustomProfileResourceCollectionType)obj2;
			}
			if (!string.IsNullOrEmpty(mysekaiCustomFixtureOrnamentType))
			{
				object obj3 = global::System.Enum.Parse(typeof(global::Sekai.MysekaiCustomFixtureOrnamentType), mysekaiCustomFixtureOrnamentType);
				if (obj3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				MysekaiCustomFixtureOrnamentType = (global::Sekai.MysekaiCustomFixtureOrnamentType)obj3;
			}
			if (!string.IsNullOrEmpty(mysekaiCustomFixtureType))
			{
				object obj4 = global::System.Enum.Parse(typeof(global::Sekai.MysekaiCustomFixtureType), mysekaiCustomFixtureType);
				if (obj4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				MysekaiCustomFixtureType = (global::Sekai.MysekaiCustomFixtureType)obj4;
			}
		}
	}
}
