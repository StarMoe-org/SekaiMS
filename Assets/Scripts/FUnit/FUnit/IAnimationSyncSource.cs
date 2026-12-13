using UnityEngine;

namespace FUnit
{
	public interface IAnimationSyncSource
	{
		string Name { get; }

		bool Enabled { get; }

		float Time { get; set; }

		float NormalizedTime { get; set; }

		float Length { get; }

		float Speed { get; set; }

		global::UnityEngine.WrapMode WrapMode { get; set; }

		IAnimationSyncSource SyncSource { get; set; }

		void Update(float deltaTime);
	}
}
