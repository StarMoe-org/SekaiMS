using CP.Extensions;
using MessagePack;

using Sekai.Mysekai.Multi;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserProfileHonor
	{
		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("profileHonorType")]
		public string profileHonorType = string.Empty;

		[global::MessagePack.KeyAttribute("honorId")]
		public int honorId;

		[global::MessagePack.KeyAttribute("bondsHonorViewType")]
		public string bondsHonorViewType = string.Empty;

		[global::MessagePack.KeyAttribute("bondsHonorWordId")]
		public int bondsHonorWordId;

		[global::MessagePack.KeyAttribute("honorLevel")]
		public int honorLevel;

		[global::MessagePack.KeyAttribute("honorBackgroundId")]
		public int? honorBackgroundId;

		[global::MessagePack.KeyAttribute("honorWordId")]
		public int? honorWordId;

		[global::MessagePack.IgnoreMemberAttribute]
		public HonorType Type => profileHonorType.TryGetEnum(HonorType.empty);

		[global::MessagePack.IgnoreMemberAttribute]
		public HonorViewType BondsViewType => bondsHonorViewType.TryGetEnum(HonorViewType.normal);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool useUnitVirtualSinger
		{
			get
			{
				HonorViewType bondsViewType = BondsViewType;
				if (bondsViewType == HonorViewType.normal_unit_virtual_singer)
				{
					return (byte)(bondsViewType & (HonorViewType)0xFF) != 0;
				}
				return BondsViewType == HonorViewType.reverse_unit_virtual_singer;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsEmpty
		{
			get
			{
				if (string.IsNullOrEmpty(profileHonorType))
				{
					return true;
				}
				return honorId == 0;
			}
		}

		public UserProfileHonor()
		{
			seq = 0;
			profileHonorType = string.Empty;
			honorId = 0;
			bondsHonorWordId = 0;
			bondsHonorViewType = HonorViewType.none.ToString();
		}

		public UserProfileHonor(int seq, int honorId, int honorLevel, int? honorBackgroundId = null, int? honorWordId = null)
		{
			this.seq = seq;
			this.honorId = honorId;
			profileHonorType = HonorType.normal.ToString();
			bondsHonorViewType = HonorViewType.none.ToString();
			this.honorLevel = honorLevel;
			this.honorBackgroundId = honorBackgroundId;
			this.honorWordId = honorWordId;
		}

		public UserProfileHonor(int seq)
		{
			this.seq = seq;
			honorId = 0;
			profileHonorType = string.Empty;
			bondsHonorViewType = HonorViewType.none.ToString();
			honorLevel = 0;
		}

		

		

		public UserProfileHonor(Sekai.Mysekai.Multi.RoomUserHonorInfo info)
		{
			profileHonorType = ((HonorType)info.Type).ToString();
			honorId = info.Id;
			honorLevel = info.Level;
			bondsHonorViewType = ((HonorViewType)info.BondsViewType).ToString();
			bondsHonorWordId = info.BondsWordId;
			int num = info.HonorBackgroundId;
			int? num2;
			if (num >= 1)
			{
				num2 = null;
				num2 = num;
			}
			else
			{
				num2 = null;
			}
			honorBackgroundId = num2;
			int num3 = info.HonorWordId;
			int? num4;
			if (num3 >= 1)
			{
				num4 = null;
				num4 = num3;
			}
			else
			{
				num4 = null;
			}
			honorWordId = num4;
		}

		public UserProfileHonor(UserBondsHonor profileDataUserHonor)
		{
			profileHonorType = HonorType.bonds.ToString();
			honorId = profileDataUserHonor.bondsHonorId;
			honorLevel = profileDataUserHonor.level;
		}

		public UserProfileHonor(int seq, int honorId, int honorLevel, int wordId, bool reverse, bool useUnitVirtualSinger)
		{
			this.seq = seq;
			this.honorId = honorId;
			this.honorLevel = honorLevel;
			profileHonorType = HonorType.bonds.ToString();
			bondsHonorViewType = (useUnitVirtualSinger ? ((!reverse) ? HonorViewType.normal_unit_virtual_singer : HonorViewType.reverse_unit_virtual_singer) : ((!reverse) ? HonorViewType.normal : HonorViewType.reverse)).ToString();
			bondsHonorWordId = wordId;
		}
	}
}
