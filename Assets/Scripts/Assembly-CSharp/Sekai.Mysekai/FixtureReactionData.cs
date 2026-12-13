using System;
using System.Collections.Generic;

namespace Sekai.Mysekai
{
	[global::System.SerializableAttribute]
	public class FixtureReactionData
	{
		public int FixtureId;

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.ReactionCharacter> ReactionCharacter = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ReactionCharacter>();

		public void AddCharacters(int[] characterUnitIds)
		{
			if (CanAdd(characterUnitIds))
			{
				ReactionCharacter reactionCharacter = new ReactionCharacter();
				global::System.Collections.Generic.List<global::Sekai.Mysekai.ReactionCharacter> reactionCharacter2 = ReactionCharacter;
				reactionCharacter.CharacterUnitIds = characterUnitIds;
				reactionCharacter2.Add(reactionCharacter);
			}
		}

		private bool CanAdd(int[] characterUnitIds)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ReactionCharacter> reactionCharacter = ReactionCharacter;
			if (reactionCharacter.Count >= 1)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.ReactionCharacter>.Enumerator enumerator = reactionCharacter.GetEnumerator();
				bool flag;
				int num3;
				while (true)
				{
					try
					{
						flag = enumerator.MoveNext();
						if (flag)
						{
							ReactionCharacter reaction = enumerator.Current;
							int[] characterUnitIds2 = reaction.CharacterUnitIds;
							if (characterUnitIds2.Length == characterUnitIds.Length)
							{
								int i = 0;
								int num = 0;
								while (num < characterUnitIds2.Length)
								{
									if (!characterUnitIds.Any((int x) => reaction.CharacterUnitIds[i] == x))
									{
										flag = true;
										num3 = 6;
										goto IL_026b;
									}
									int num2 = i;
									ReactionCharacter reactionCharacter2 = reaction;
									i = num2 + 1;
									characterUnitIds2 = reactionCharacter2.CharacterUnitIds;
									num = num2 + 1;
								}
								continue;
							}
							num3 = 6;
							goto IL_026b;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							flag = false;
							num3 = 0;
							break;
						}
						throw;
					}
					num3 = 11;
					IL_026b:
					enumerator.Dispose();
					break;
				}
				return flag && num3 == 6;
			}
			return true;
		}
	}
}
