using System.Runtime.CompilerServices;
using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Core.Live;


using UnityEngine;

namespace Sekai
{
	public class SkillData
	{
		public int CardId { get; protected set; }

		public int Index { get; protected set; }

		public string UserId { get; }

		public string RandomSeedStr { get; protected set; }

		public SkillSpriteType Type { get; protected set; }

		public int Level { get; protected set; }

		public int? ReferenceTargetCardId { get; protected set; }

		public bool IsReferenceTargetIllustNormal { get; protected set; }

		public int? ReferenceTargetCardIdForEncore { get; protected set; }

		public bool IsReferenceTargetIllustNormalForEncore { get; protected set; }

		

		

		

		

		private bool IsMatchUnitCountSkillCondition(MasterSkillEffect skillEffect, int unitCount)
		{
			ConditionType conditionType = skillEffect.ConditionType;
			if ((uint)conditionType <= 4u)
			{
				return conditionType switch
				{
					ConditionType.equals => skillEffect.activateUnitCount == unitCount, 
					ConditionType.under => skillEffect.activateUnitCount > unitCount, 
					ConditionType.equals_or_under => skillEffect.activateUnitCount >= unitCount, 
					ConditionType.over => skillEffect.activateUnitCount < unitCount, 
					_ => skillEffect.activateUnitCount <= unitCount, 
				};
			}
			global::CP.LogUtility.LogError($"想定外の条件タイプです > IsMatchUnitCountSkillCondition : {skillEffect.ConditionType}");
			return false;
		}

		private int GetExcludeSpecifiedTypeUnitCount(int cardId, LiveDeckMember[] members)
		{
			if (members != null)
			{
				global::System.Collections.Generic.IEnumerable<int> enumerable = members.Select((LiveDeckMember member) => member.CardId);
				if (enumerable != null)
				{
					bool flag = enumerable.Any((int id) => cardId == id);
					bool? flag2 = null;
					flag2 = !flag;
					if ((uint)((flag2.HasValue ? 1 : 0) | (int)(((flag2 == true) ? 1u : 0u) << 8)) <= 255u && flag2.HasValue)
					{
						LiveDeckMember liveDeckMember = members.FirstOrDefault((LiveDeckMember member) => member.CardId == cardId);
						UnitType unitType2;
						if (liveDeckMember != null)
						{
							UnitType unit = liveDeckMember.GetUnit();
							UnitType? unitType = null;
							unitType2 = new UnitType?(unit).GetValueOrDefault();
						}
						else
						{
							unitType2 = UnitType.none;
						}
						UnitType ownUnitType = unitType2;
						return (from member in members
							where member.CardId != cardId && member.GetUnit() != ownUnitType
							select member.GetUnit()).Distinct().Count();
					}
				}
			}
			global::CP.LogUtility.LogError($"指定のcardIdがデッキに存在しません。cardId:{cardId}");
			return 0;
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass1_0
		{
			

			public MasterCard leaderCard;

			
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass1_1
		{
			public int i;

			public _003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals1;

			internal bool _003C_002Ector_003Eb__2(LiveDeckMember x)
			{
				
				int num = i;
				
			 return default; }
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass1_2
		{
			public MasterCard subCard;

			
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			internal bool _003C_002Ector_003Eb__1_0(LiveDeckMember x)
			{
				return x.IsLeader;
			}
		}
	}
}
