using CP;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public class ToolDataModel
	{
		public global::Sekai.ApiData.MasterMysekaiTool MasterMysekaiTool { get; }

		public int Durability { get; private set; }

		public int ToolQuantity { get; private set; }

		public global::Sekai.MysekaiToolType ToolType
		{
			get
			{
				global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = MasterMysekaiTool;
				if (masterMysekaiTool != null)
				{
					return masterMysekaiTool.MysekaiToolType;
				}
				global::CP.LogUtility.LogError("ToolModelのマスタがnullです");
				return global::Sekai.MysekaiToolType.pickaxe;
			}
		}

		public ToolDataModel(global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool, int durability, int toolQuantity)
		{
			MasterMysekaiTool = masterMysekaiTool;
			Durability = durability;
			ToolQuantity = toolQuantity;
		}

		public void DecreaseToolCount()
		{
			ToolQuantity += -1;
		}

		public void DecreaseDurability()
		{
			Durability += -1;
		}

		public void ResetDurability()
		{
			Durability = MasterMysekaiTool.maxDurability;
		}
	}
}
