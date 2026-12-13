using System;
using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiItemTab : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiItemTypes")]
		public global::System.Collections.Generic.List<string> mysekaiItemTypes;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiItemType[] MysekaiItemTypes { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			MysekaiItemTypes = new global::Sekai.MysekaiItemType[mysekaiItemTypes.Count];
			global::System.Collections.Generic.List<string> list = mysekaiItemTypes;
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				if (num >= list.Count)
				{
					return;
				}
				global::Sekai.MysekaiItemType[] array = MysekaiItemTypes;
				object obj = global::System.Enum.Parse(typeof(global::Sekai.MysekaiItemType), mysekaiItemTypes[num2]);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Sekai.MysekaiItemType reference = (global::Sekai.MysekaiItemType)obj;
				if ((uint)num >= (uint)array.Length)
				{
					break;
				}
				array[(nint)num] = reference;
				list = mysekaiItemTypes;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}
	}
}
