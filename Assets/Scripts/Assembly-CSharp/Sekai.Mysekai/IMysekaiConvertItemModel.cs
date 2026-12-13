using System;
using System.Collections.Generic;

namespace Sekai.Mysekai
{
	public interface IMysekaiConvertItemModel : global::System.IEquatable<global::Sekai.Mysekai.IMysekaiConvertItemModel>, global::System.IComparable<global::Sekai.Mysekai.IMysekaiConvertItemModel>
	{
		int Id { get; }

		int ChoiceId { get; }

		int RequiredConvertFixtureLevel { get; }

		float ConvertMinutes { get; }

		long StartAt { get; }

		long EndAt { get; }

		bool IsResetItem { get; }

		bool HasConvertLimit { get; }

		bool IsReleased { get; }

		bool IsLimited { get; }

		int OnceConvertLimit { get; }

		string ObtainedItemName { get; }

		string ObtainedItemDescription { get; }

		int ObtainedItemQuantity { get; }

		bool HasMultipleObtainResources { get; }

		global::Sekai.UserResource SingleObtainResource { get; }

		global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.MysekaiConvertConsumedResourceModel> ConsumedUserResourceModelList { get; }

		bool EnoughConsumedResources { get; }

		bool IsAllowedToConvertStart { get; }

		int ConvertCount { get; }

		int ConvertibleCount { get; }

		bool HasConvertibleCount { get; }

		int OnceConvertibleCount { get; }

		int GetOnceConvertMinutes();

		void Setup(int convertCount);

		bool IsDisplayable();

		bool IsMatch(int tabId);

		global::System.DateTime GetResetAt();

		global::System.DateTime GetEndAt();

		void SetupObtainUserResources(global::Sekai.UserResource[] userResources);
	}
}
