using System;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiPhenomenaTimePeriodTypeIntValue : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaTimePeriodType")]
		public string mysekaiPhenomenaTimePeriodType;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiPhenomenaTimePeriodType MysekaiPhenomenaTimePeriodType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			if (!string.IsNullOrEmpty(mysekaiPhenomenaTimePeriodType))
			{
				object obj = global::System.Enum.Parse(typeof(global::Sekai.MysekaiPhenomenaTimePeriodType), mysekaiPhenomenaTimePeriodType);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				MysekaiPhenomenaTimePeriodType = (global::Sekai.MysekaiPhenomenaTimePeriodType)obj;
			}
		}
	}
}
