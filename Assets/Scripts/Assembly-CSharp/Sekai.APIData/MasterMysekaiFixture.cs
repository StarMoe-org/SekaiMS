using System.Collections.Generic;
using CP;
using MessagePack;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiFixture : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.MessagePackObjectAttribute(false)]
		public class MasterGridSize
		{
			[global::MessagePack.KeyAttribute("width")]
			public int width;

			[global::MessagePack.KeyAttribute("depth")]
			public int depth;

			[global::MessagePack.KeyAttribute("height")]
			public int height;
		}

		public const int DEFAULT_TEXTURE_COLOR_ID = 1;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiFixtureType")]
		public string mysekaiFixtureType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("pronunciation")]
		public string pronunciation;

		[global::MessagePack.KeyAttribute("flavorText")]
		public string flavorText;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("gridSize")]
		public MasterGridSize gridSize;

		[global::MessagePack.KeyAttribute("colorCode")]
		public string colorCode;

		[global::MessagePack.KeyAttribute("mysekaiFixtureMainGenreId")]
		public int mysekaiFixtureMainGenreId;

		[global::MessagePack.KeyAttribute("mysekaiFixtureSubGenreId")]
		public int mysekaiFixtureSubGenreId;

		[global::MessagePack.KeyAttribute("mysekaiFixtureHandleType")]
		public string mysekaiFixtureHandleType;

		[global::MessagePack.KeyAttribute("mysekaiSettableSiteType")]
		public string mysekaiSettableSiteType;

		[global::MessagePack.KeyAttribute("mysekaiSettableLayoutType")]
		public string mysekaiSettableLayoutType;

		[global::MessagePack.KeyAttribute("mysekaiFixturePutType")]
		public string mysekaiFixturePutType;

		[global::MessagePack.KeyAttribute("mysekaiFixtureAnotherColors")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor> mysekaiFixtureAnotherColors;

		[global::MessagePack.KeyAttribute("mysekaiFixtureGameCharacterGroupPerformanceBonusId")]
		public int mysekaiFixtureGameCharacterGroupPerformanceBonusId;

		[global::MessagePack.KeyAttribute("mysekaiFixturePutSoundId")]
		public int mysekaiFixturePutSoundId;

		[global::MessagePack.KeyAttribute("mysekaiFixtureFootstepId")]
		public int mysekaiFixtureFootstepId;

		[global::MessagePack.KeyAttribute("mysekaiFixtureTagGroup")]
		public MasterMysekaiFixtureTagGroup mysekaiFixtureTagGroup;

		[global::MessagePack.KeyAttribute("isAssembled")]
		public bool isAssembled;

		[global::MessagePack.KeyAttribute("isDisassembled")]
		public bool isDisassembled;

		[global::MessagePack.KeyAttribute("mysekaiFixturePlayerActionType")]
		public string mysekaiFixturePlayerActionType;

		[global::MessagePack.KeyAttribute("isGameCharacterAction")]
		public bool isGameCharacterAction;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("firstPutCost")]
		public int firstPutCost;

		[global::MessagePack.KeyAttribute("secondPutCost")]
		public int secondPutCost;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiFixtureType FixtureType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiSettableLayoutType SettableLayoutType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiSettableSiteType SettableSiteType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiFixturePutType FixturePutType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::UnityEngine.Vector3Int GridSize { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiFixturePlayerActionType FixturePlayerActionType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsGameCharacterAction => isGameCharacterAction;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MysekaiFixtureHandleType FixtureHandleType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor> AnotherColors { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int[] FixtureTagIds => mysekaiFixtureTagGroup.GetFixtureTagIds();

		[global::MessagePack.IgnoreMemberAttribute]
		public int FirstPutCost => firstPutCost;

		[global::MessagePack.IgnoreMemberAttribute]
		public int SecondPutCost => secondPutCost;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			FixtureType = global::CP.TextUtility.StringToEnum(mysekaiFixtureType, global::Sekai.MysekaiFixtureType.system);
			SettableLayoutType = global::CP.TextUtility.StringToEnum(mysekaiSettableLayoutType, global::Sekai.MysekaiSettableLayoutType.wall);
			global::Sekai.MysekaiSettableSiteType mysekaiSettableSiteType = global::CP.TextUtility.StringToEnum(this.mysekaiSettableSiteType, global::Sekai.MysekaiSettableSiteType.any);
			string text = mysekaiFixturePutType;
			SettableSiteType = mysekaiSettableSiteType;
			FixturePutType = global::CP.TextUtility.StringToEnum(text, global::Sekai.MysekaiFixturePutType.put_base);
			GridSize = global::Sekai.Mysekai.FieldUtility.GridSizeToVector3Int(gridSize);
			global::Sekai.MysekaiFixturePlayerActionType mysekaiFixturePlayerActionType = global::CP.TextUtility.StringToEnum(this.mysekaiFixturePlayerActionType, global::Sekai.MysekaiFixturePlayerActionType.no_action);
			string text2 = this.mysekaiFixtureHandleType;
			FixturePlayerActionType = mysekaiFixturePlayerActionType;
			global::Sekai.MysekaiFixtureHandleType mysekaiFixtureHandleType = global::CP.TextUtility.StringToEnum(text2, global::Sekai.MysekaiFixtureHandleType.clock);
			global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor> list = mysekaiFixtureAnotherColors;
			FixtureHandleType = mysekaiFixtureHandleType;
			if (list == null)
			{
				global::CP.LogUtility.LogError("mysekaiFixtureAnotherColorsがnullです");
				list = mysekaiFixtureAnotherColors;
				if (list == null)
				{
					list = new global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor>();
				}
			}
			AnotherColors = list;
			global::CP.TextUtility.Intern(ref mysekaiFixtureType);
			global::CP.TextUtility.Intern(ref pronunciation);
			global::CP.TextUtility.Intern(ref this.mysekaiFixtureHandleType);
			global::CP.TextUtility.Intern(ref this.mysekaiSettableSiteType);
			global::CP.TextUtility.Intern(ref mysekaiSettableLayoutType);
			global::CP.TextUtility.Intern(ref mysekaiFixturePutType);
			global::CP.TextUtility.Intern(ref this.mysekaiFixturePlayerActionType);
		}
	}
}
