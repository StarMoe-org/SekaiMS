using Sekai.Core.VirtualLive;
using UnityEngine.U2D;

namespace Sekai
{
	public sealed class VirtualLivePenlightSelectorUnitIconConfiguration
	{
		private readonly Character2DModel _character2D;

		private readonly bool _isUseAssetBundle;

		public MasterPenlightColorModel MasterPenlightColor { get; }

		public MasterSubGameCharacterPenlightColorModel MasterSubGameCharacterPenlightColor { get; }

		public global::Sekai.Core.VirtualLive.PenlightColorData ColorData { get; }

		public bool ExistMasterPenlightColor => MasterPenlightColor?.IsExist ?? false;

		public bool ExistMasterSubGameCharacterPenlightColor => MasterSubGameCharacterPenlightColor?.IsExist ?? false;

		public global::UnityEngine.U2D.SpriteAtlas Atlas { get; }

		public VirtualLivePenlightSelectorUnitIconConfiguration(global::Sekai.Core.VirtualLive.PenlightColorData colorData)
		{
			Atlas = colorData.SpriteAtlas;
			ColorData = colorData;
			MasterPenlightColor = colorData.MasterPenlightColor;
			MasterSubGameCharacterPenlightColor = colorData.SubGameCharacterPenlightColor;
		}
	}
}
