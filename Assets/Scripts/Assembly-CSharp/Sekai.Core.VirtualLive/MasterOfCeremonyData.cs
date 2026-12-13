using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class MasterOfCeremonyData : global::UnityEngine.ScriptableObject
	{
		public string Id;

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		

		public static MasterOfCeremonyData Create(string id)
		{
			MasterOfCeremonyData masterOfCeremonyData = global::UnityEngine.ScriptableObject.CreateInstance<MasterOfCeremonyData>();
			masterOfCeremonyData.Id = id;
			return masterOfCeremonyData;
		}

		

		
	}
}
