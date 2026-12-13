using System;

namespace Sekai.Mysekai.Data
{
	public static class StencilDefineData
	{
		public const int Wall = 0;

		public const int DoorWallClip = 1;

		public const int WindowWallClip = 2;

		public const int CharacterSihlouette = 2;

		public const int GroundClip = 3;

		public static int GetStencilId(global::Sekai.Mysekai.StencilIdReference reference)
		{
			if ((uint)reference < 6u)
			{
				return reference switch
				{
					global::Sekai.Mysekai.StencilIdReference.Zero => 0, 
					global::Sekai.Mysekai.StencilIdReference.CharacterSilhouette => 2, 
					global::Sekai.Mysekai.StencilIdReference.DoorWallClip => 1, 
					global::Sekai.Mysekai.StencilIdReference.GroundClip => 3, 
					global::Sekai.Mysekai.StencilIdReference.WindowWallClip => 2, 
					_ => 0, 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("reference", reference, null);
		}

		public static int GetCharacterStencilId(int characterIndex)
		{
			return ((characterIndex & 0x3FFFFFFF) << 2) + 4;
		}
	}
}
