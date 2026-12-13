using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class TripodManager : MysekaiSingletonMonoBehaviour<TripodManager>
	{
		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject> tripodList = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject>();

		public void AddTripod(string userId, global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 rotate)
		{
			if (tripodList.ContainsKey(userId))
			{
				global::UnityEngine.GameObject gameObject = tripodList[userId];
				gameObject.SetActive(value: true);
				gameObject.transform.position = position;
				gameObject.transform.eulerAngles = rotate;
				return;
			}
			global::UnityEngine.GameObject gameObject2 = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.GameObject>("mysekai/player_tool_model/cheki", "cheki");
			if (!(gameObject2 == null))
			{
				global::UnityEngine.GameObject gameObject3 = global::CP.GameObjectUtility.Instantiate(gameObject2);
				gameObject3.transform.position = position;
				gameObject3.transform.eulerAngles = rotate;
				tripodList.Add(userId, gameObject3);
			}
		}

		public void RemoveTripod(string userId)
		{
			if (tripodList.TryGetValue(userId, out var value))
			{
				value.SetActive(value: false);
			}
		}

		protected override void OnDestroy()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::UnityEngine.GameObject> tripod in tripodList)
			{
				global::UnityEngine.Object.Destroy(tripod.Value);
			}
			tripodList.Clear();
			base.OnDestroy();
		}
	}
}
