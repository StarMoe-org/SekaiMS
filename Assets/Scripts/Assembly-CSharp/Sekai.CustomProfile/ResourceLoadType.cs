using System;

namespace Sekai.CustomProfile
{
	public enum ResourceLoadType
	{
		assetbundle = 0,
		prefab = 1,
		[global::System.ObsoleteAttribute("誤字修正済み。コードからは assetbundle を使用してください（旧データ互換のためのエイリアス）")]
		asssetbundle = assetbundle
	}
}
