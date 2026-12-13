namespace Sekai.Mysekai.Event
{
	public class ChangeSiteEnvironmentEventData : global::Sekai.Mysekai.MysekaiEventDataBase
	{
		public readonly int? PhenomenaId;

		public readonly bool ChangedByPreset;

		public ChangeSiteEnvironmentEventData(int? phenomenaId, bool changedByPreset = false)
			: base(global::Sekai.Mysekai.MysekaiEventType.ChangeSiteEnvironment)
		{
			PhenomenaId = phenomenaId;
			ChangedByPreset = changedByPreset;
		}
	}
}
