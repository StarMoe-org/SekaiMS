using Sekai.CustomProfile;

namespace Sekai.Mysekai
{
	public class CustomFurnitureSelectorEventData : MysekaiEventDataBase
	{
		public global::Sekai.CustomProfile.MasterResource resource { get; }

		public CustomFurnitureSelectorEventData(global::Sekai.CustomProfile.MasterResource resource)
			: base(MysekaiEventType.FixtureSelector)
		{
			this.resource = resource;
		}
	}
}
