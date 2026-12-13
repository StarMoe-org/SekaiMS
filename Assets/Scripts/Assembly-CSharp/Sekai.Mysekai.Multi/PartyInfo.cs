using System;

namespace Sekai.Mysekai.Multi
{
	[global::System.SerializableAttribute]
	public struct PartyInfo
	{
		public PartyMember[] Members;

		public PartyInfo(int maxPlayer)
		{
			Members = new PartyMember[maxPlayer];
			if (maxPlayer < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				PartyMember[] members = Members;
				PartyMember partyMember = new PartyMember();
				if (members == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (partyMember != null)
				{
					object obj = partyMember;
					if (((!members.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				members[(nint)num] = partyMember;
				if ((uint)maxPlayer == num + 1L)
				{
					break;
				}
				num++;
			}
		}

		public void Reset()
		{
			PartyMember[] members = Members;
			int num = 0;
			long num2 = 0L;
			while (num < members.Length)
			{
				members[(nint)num2].Reset();
				members = Members;
				num++;
				num2++;
			}
		}

		public PartyMember GetPartyMember(string userId)
		{
			PartyMember[] members = Members;
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				int num3 = members.Length;
				if (num + -4 >= num3)
				{
					break;
				}
				if ((uint)(num + -4) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (!(members[(nint)(num2 + -4L)].UserId == userId))
				{
					members = Members;
					num++;
					num2++;
					continue;
				}
				PartyMember[] members2 = Members;
				if ((uint)(num + -4) >= (uint)members2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return members2[(nint)(num2 + -4L)];
			}
			return null;
		}
	}
}
