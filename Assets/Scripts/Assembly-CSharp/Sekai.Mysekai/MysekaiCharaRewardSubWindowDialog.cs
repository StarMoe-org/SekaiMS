using Sekai.UI;

namespace Sekai.Mysekai
{
	public class MysekaiCharaRewardSubWindowDialog : global::Sekai.CommonRewardSubWindowDialog
	{
		public void Setup(global::Sekai.UserResource[] resources, string itemName)
		{
			Setup(resources, 0, global::Sekai.DialogBase.OpenSE.Default, "MSG_CHARA_MATERIAL_DROP");
			global::Sekai.UI.CustomTextMesh customTextMesh = messageBodyText;
			object[] array = new object[1];
			if (itemName != null)
			{
				array[0] = itemName;
				customTextMesh.SetWordingText("MSG_CHARA_MATERIAL_DROP", array);
			}
			else
			{
				array[0] = itemName;
				customTextMesh.SetWordingText("MSG_CHARA_MATERIAL_DROP", array);
			}
		}
	}
}
