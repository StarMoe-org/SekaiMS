using CP;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterResource
	{
		[global::MessagePack.KeyAttribute("customProfileResourceType")]
		public string customProfileResourceType = string.Empty;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name = string.Empty;

		[global::MessagePack.KeyAttribute("resourceLoadType")]
		public string resourceLoadType = string.Empty;

		[global::MessagePack.KeyAttribute("resourceLoadVal")]
		public string resourceLoadVal = string.Empty;

		[global::MessagePack.KeyAttribute("fileName")]
		public string fileName = string.Empty;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("customProfileResourceCollectionType")]
		public string customProfileResourceCollectionType = string.Empty;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("tag")]
		public string tag;

		[global::MessagePack.KeyAttribute("pronunciation")]
		public string pronunciation;

		[global::MessagePack.IgnoreMemberAttribute]
		public ResourceLoadType ResourceLoadType => global::CP.TextUtility.StringToEnum(resourceLoadType, ResourceLoadType.assetbundle);

		[global::MessagePack.IgnoreMemberAttribute]
		public ResourceType ResourceType => global::CP.TextUtility.StringToEnum(customProfileResourceType, ResourceType.player_info);

		[global::MessagePack.IgnoreMemberAttribute]
		public ResourceCollectionType ResourceCollectionType
		{
			get
			{
				if (string.IsNullOrEmpty(customProfileResourceCollectionType))
				{
					return ResourceCollectionType.none;
				}
				return global::CP.TextUtility.StringToEnum(customProfileResourceCollectionType, ResourceCollectionType.none);
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.CustomProfileResourceCollectionType CustomProfileResourceCollectionType
		{
			get
			{
				if (string.IsNullOrEmpty(customProfileResourceCollectionType))
				{
					return global::Sekai.CustomProfileResourceCollectionType.none;
				}
				return global::CP.TextUtility.StringToEnum(customProfileResourceCollectionType, global::Sekai.CustomProfileResourceCollectionType.can_badge);
			}
		}
	}
}
