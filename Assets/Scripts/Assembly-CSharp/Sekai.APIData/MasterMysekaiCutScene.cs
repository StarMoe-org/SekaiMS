using System;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCutScene : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiCutSceneConditionType MysekaiCutSceneConditionType;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("timelineAssetbundleName")]
		public string timelineAssetbundleName;

		[global::MessagePack.KeyAttribute("mysekaiCutSceneConditionType")]
		public string mysekaiCutSceneConditionType;

		[global::MessagePack.KeyAttribute("externalId")]
		public int externalId;

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
			if (!string.IsNullOrEmpty(mysekaiCutSceneConditionType))
			{
				object obj = global::System.Enum.Parse(typeof(global::Sekai.MysekaiCutSceneConditionType), mysekaiCutSceneConditionType);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				MysekaiCutSceneConditionType = (global::Sekai.MysekaiCutSceneConditionType)obj;
			}
		}
	}
}
