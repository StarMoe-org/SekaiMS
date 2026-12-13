using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class PlayerActionUtility
	{
		public static ICollisionObject[] GetNearCollisionObjects()
		{
			global::UnityEngine.Vector3 playerPos = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.transform.position;
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.GetCollideObjectList().OrderBy((ICollisionObject obj) =>
			{
				global::UnityEngine.Vector3 position = obj.Position;
				float x = playerPos.x;
				float y = playerPos.y;
				float z = playerPos.z;
				return (float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y)));
			}).ToArray();
		}

		public static (MysekaiUniqueID, ICollisionObject) ChangeCollidedNextTarget(MysekaiUniqueID currentId)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject> collideObjectList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.GetCollideObjectList(MysekaiCollisionType.Fixture);
			ICollisionObject item2;
			MysekaiUniqueID item3;
			if (collideObjectList.Count >= 2)
			{
				global::System.Collections.Generic.List<(global::Sekai.Mysekai.MysekaiUniqueID, global::Sekai.Mysekai.ICollisionObject)> list = new global::System.Collections.Generic.List<(global::Sekai.Mysekai.MysekaiUniqueID, global::Sekai.Mysekai.ICollisionObject)>();
				foreach (ICollisionObject item4 in collideObjectList)
				{
					if (item4 != null)
					{
						if (item4 is FixtureView)
						{
							FixtureView fixtureView = item4 as FixtureView;
							MysekaiUniqueID uniqueId = fixtureView.UniqueId;
							(MysekaiUniqueID, ICollisionObject) tuple = default;
							list.Add((uniqueId, fixtureView));
						}
						if (item4 is PlayerActionSensor)
						{
							MysekaiUniqueID uniqueId2 = ((PlayerActionSensor)item4).UniqueId;
							(MysekaiUniqueID, ICollisionObject) tuple2 = default;
							list.Add((uniqueId2, item4));
						}
					}
				}
				int num = ((currentId == null) ? 1 : (list.FindIndex(((MysekaiUniqueID, ICollisionObject) data) =>
				{
					MysekaiUniqueID mysekaiUniqueID = currentId;
					return data.Item1 == mysekaiUniqueID;
				}) + 1));
				int count = list.Count;
				int num2 = num;
				int num3 = num;
				int num4 = count;
				int num5 = num3;
				(MysekaiUniqueID, ICollisionObject) tuple3 = list.ElementAt(num2 - num4 switch
				{
					0 => 0, 
					-1 => -num5, 
					_ => num5 / num4, 
				} * count);
				MysekaiUniqueID item = tuple3.Item1;
				item2 = tuple3.Item2;
				item3 = item;
			}
			else
			{
				item3 = null;
				item2 = null;
			}
			return new global::System.ValueTuple<MysekaiUniqueID, ICollisionObject>
			{
				Item1 = item3,
				Item2 = item2
			};
		}
	}
}
