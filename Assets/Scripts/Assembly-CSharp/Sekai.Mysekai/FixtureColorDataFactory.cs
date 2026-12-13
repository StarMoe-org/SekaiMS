using CP;
using JetBrains.Annotations;
using Sekai.ApiData;

namespace Sekai.Mysekai
{
	public static class FixtureColorDataFactory
	{
		public static FixtureColorData Create(global::Sekai.ApiData.MasterMysekaiFixture masterFixture, [global::JetBrains.Annotations.CanBeNullAttribute] global::Sekai.ApiData.MasterMysekaiFixtureAnotherColor masterFixtureAnotherColor, int fixtureColorId)
		{
			if (masterFixtureAnotherColor != null)
			{
				string colorCode = masterFixtureAnotherColor.colorCode;
				if (string.IsNullOrEmpty(colorCode))
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"AnotherColorMasterにカラーコードが設定されていません : fixtureId = {masterFixture.id}, textureId = {masterFixtureAnotherColor.textureId}");
					return new FixtureColorData(null, null, colorCode, fixtureColorId);
				}
				return new FixtureColorData(null, null, colorCode, fixtureColorId);
			}
			if (masterFixture != null)
			{
				return new FixtureColorData(null, null, masterFixture.colorCode, fixtureColorId);
			}
			global::CP.LogUtility.LogError("FixtureMasterがnullです");
			return new FixtureColorData(null, null, null, fixtureColorId);
		}
	}
}
