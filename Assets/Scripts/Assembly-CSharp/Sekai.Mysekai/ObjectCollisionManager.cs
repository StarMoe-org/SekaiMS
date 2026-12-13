using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using ReSekai.Decompiler;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ObjectCollisionManager : MysekaiSingletonMonoBehaviour<ObjectCollisionManager>
	{
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject> objectList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject>();

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject> collideObjList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject>();

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject> removeTargetList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject> _temporaryRemoveList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject>();

		private ICollisionOwner collisionOwner;

		private const float ADDITIONAL_COLLISION_DISTANCE = 0.5f;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.ICollisionObject> ObjectList => objectList;

		public void Initialize()
		{
			objectList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject>();
			collideObjList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject>();
			removeTargetList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject>();
		}

		public void RegisterCollisionOwner(ICollisionOwner owner)
		{
			collisionOwner = owner;
		}

		public void UnregisterCollisionOwner()
		{
			collisionOwner = null;
		}

		public void RegisterTarget(ICollisionObject target)
		{
			AddObjectList(target);
			RemoveRemoveTargetList(target);
		}

		private void AddObjectList(ICollisionObject target)
		{
			if (!objectList.Any((ICollisionObject obj) => obj.Equals(target)))
			{
				objectList.Add(target);
			}
		}

		private void RemoveRemoveTargetList(ICollisionObject target)
		{
			if (removeTargetList.Any((ICollisionObject obj) => obj.Equals(target)))
			{
				removeTargetList.Remove(target);
			}
		}

		public void AddRemoveTarget(ICollisionObject target)
		{
			if (IsValidRemoveTarget(target))
			{
				removeTargetList.Add(target);
			}
		}

		private bool IsValidRemoveTarget(ICollisionObject target)
		{
			if (removeTargetList.Any((ICollisionObject obj) => target == obj))
			{
				return false;
			}
			bool flag = objectList.Any((ICollisionObject obj) => target == obj);
			bool flag2 = collideObjList.Any((ICollisionObject obj) => target == obj);
			return flag || flag2;
		}

		private void Update()
		{
			if (IsCanUpdate())
			{
				UpdateCore();
			}
		}

		private bool IsCanUpdate()
		{
			GameStateType currentType = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType;
			if (currentType == GameStateType.Normal)
			{
				return (byte)(currentType & (GameStateType)0xFF) != 0;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == GameStateType.Harvest)
			{
				return true;
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType == GameStateType.Sketch;
		}

		private void UpdateCore()
		{
			UpdateAdditionalCollisionBox();
			RemoveMissingReferences();
			CheckEnterCollide();
			CheckExitCollide();
			RemoveCollisionObject();
		}

		public void ForceUpdate()
		{
			objectList.AddRange(collideObjList);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject> list = collideObjList;
			int count = list.Count;
			list.Clear();
			UpdateCore();
		}

		private void UpdateAdditionalCollisionBox()
		{
			if (!global::CP.GameObjectUtility.IsNull(collisionOwner) && collisionOwner.AdditionalCollisionBox != null)
			{
				MysekaiCollisionBox2D additionalCollisionBox = collisionOwner.AdditionalCollisionBox;
				global::UnityEngine.Vector3 position = collisionOwner.Transform.position;
				global::UnityEngine.Vector3 forward = collisionOwner.Transform.forward;
				additionalCollisionBox.Center = new global::UnityEngine.Vector2
				{
					x = position.x + forward.x * 0.5f,
					y = position.z + forward.z * 0.5f
				};
				additionalCollisionBox.SetRotation(-collisionOwner.Transform.eulerAngles.y);
			}
		}

		private void CheckEnterCollide()
		{
			if (global::CP.GameObjectUtility.IsNull(collisionOwner) || objectList.IsNullOrEmpty())
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject> temporaryRemoveList = _temporaryRemoveList;
			int count = temporaryRemoveList.Count;
			temporaryRemoveList.Clear();
			foreach (ICollisionObject @object in objectList)
			{
				if (!removeTargetList.Contains(@object) && !global::CP.GameObjectUtility.IsNull(@object) && IsCollide(@object))
				{
					_temporaryRemoveList.Add(@object);
				}
			}
			foreach (ICollisionObject temporaryRemove in _temporaryRemoveList)
			{
				bool flag = TryAddObjToCollideList(temporaryRemove);
				bool flag2 = objectList.Remove(temporaryRemove);
				temporaryRemove.OnPlayerCollisionEnter();
				collisionOwner.OnEnterCollision(temporaryRemove);
			}
		}

		private bool TryAddObjToCollideList(ICollisionObject collisionObject)
		{
			foreach (ICollisionObject collideObj in collideObjList)
			{
				if (!collideObj.Equals(collisionObject))
				{
					continue;
				}
				return false;
			}
			collideObjList.Add(collisionObject);
			return true;
		}

		private void RemoveMissingReferences()
		{
			collideObjList.RemoveAll((ICollisionObject obj) => obj?.Equals(null) ?? true);
		}

		private void CheckExitCollide()
		{
			if (global::CP.GameObjectUtility.IsNull(collisionOwner))
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject>();
			foreach (ICollisionObject collideObj in collideObjList)
			{
				if (!IsRemoveTarget(collideObj) && !global::CP.GameObjectUtility.IsNull(collideObj) && !IsCollide(collideObj))
				{
					list.Add(collideObj);
				}
			}
			foreach (ICollisionObject item in list)
			{
				objectList.Add(item);
				bool flag = collideObjList.Remove(item);
				item.OnPlayerCollisionExit();
				collisionOwner.OnExitCollision(item);
			}
		}

		private bool IsRemoveTarget(ICollisionObject obj)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject>.Enumerator enumerator = removeTargetList.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					if (!enumerator.Current.Equals(obj))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		private void RemoveCollisionObject()
		{
			if (!removeTargetList.Any())
			{
				return;
			}
			foreach (ICollisionObject removeTarget in removeTargetList)
			{
				ICollisionObject target = removeTarget;
				int num = objectList.RemoveAll((ICollisionObject obj) => obj.Equals(target));
				int num2 = collideObjList.RemoveAll((ICollisionObject obj) => obj.Equals(target));
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject> list = removeTargetList;
			int count = list.Count;
			list.Clear();
		}

		public void RemoveCollisionObject(ICollisionObject target)
		{
			AddRemoveTarget(target);
			if (!removeTargetList.Any())
			{
				return;
			}
			int num = objectList.RemoveAll((ICollisionObject obj) => obj.Equals(target));
			if (collideObjList.Contains(target))
			{
				int num2 = collideObjList.RemoveAll((ICollisionObject obj) => obj.Equals(target));
				collisionOwner.OnExitCollision(target);
			}
			removeTargetList.Remove(target);
		}

		private bool IsCollide(ICollisionObject target)
		{
			if (collisionOwner != null)
			{
				return target.CollisionType switch
				{
					MysekaiCollisionType.Fixture => IsCollideCaseFixture(target), 
					MysekaiCollisionType.Character => IsCollideCaseCharacter(target), 
					_ => IsInSideCircle(target.Position, target.Radius), 
				};
			}
			return false;
		}

		private bool IsCollideCaseFixture(ICollisionObject target)
		{
			if (target != null)
			{
				if (!(target is FixtureView))
				{
					return false;
				}
				FixtureView fixtureView = target as FixtureView;
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixture(fixtureView.UniqueId) == null)
				{
					return false;
				}
				return IsOrientedRectangleCollide(fixtureView.CollisionBox2D);
			}
			return false;
		}

		private bool IsCollideCaseCharacter(ICollisionObject target)
		{
			if (target != null)
			{
				if (!(target is NPCAvatarView))
				{
					return false;
				}
				return IsOrientedRectangleCollide((target as NPCAvatarView).CollisionBox2D);
			}
			return false;
		}

		private bool IsInSideCircle(global::UnityEngine.Vector3 position, float radius)
		{
			global::UnityEngine.Vector3 position2 = collisionOwner.Transform.position;
			return (float)global::System.Math.Sqrt((position2.z - position.z) * (position2.z - position.z) + ((position2.x - position.x) * (position2.x - position.x) + (position2.y - position.y) * (position2.y - position.y))) <= radius;
		}

		private bool IsInSideSector(ISectorCollisionObject target)
		{
			if (IsInSideCircle(target.Position, target.Radius))
			{
				global::UnityEngine.Transform transform = collisionOwner.Transform;
				global::UnityEngine.Vector3 vector = target.Rotation * global::UnityEngine.Vector3.back;
				global::UnityEngine.Vector3 position = transform.position;
				global::UnityEngine.Vector3 position2 = target.Position;
				float num;
				if ((float)global::System.Math.Sqrt((vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * ((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)))) < 1E-15f)
				{
					num = 0f;
				}
				else
				{
					float num7;
					if (!((vector.z * (position.z - position2.z) + (vector.x * (position.x - position2.x) + vector.y * (position.y - position2.y))) / (float)global::System.Math.Sqrt((vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * ((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)))) < -1f))
					{
						float num2 = (vector.z * (position.z - position2.z) + (vector.x * (position.x - position2.x) + vector.y * (position.y - position2.y))) / (float)global::System.Math.Sqrt((vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * ((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))));
						float num3 = 1f;
						float num4 = num2;
						uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
						num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
					}
					else
					{
						num7 = -1f;
					}
					num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
				}
				return num <= target.Angle * 0.5f;
			}
			return false;
		}

		private bool IsOrientedRectangleCollide(MysekaiCollisionBox2D targetCollisionBox)
		{
			if (global::CP.GameObjectUtility.IsNull(targetCollisionBox))
			{
				return false;
			}
			return collisionOwner.AdditionalCollisionBox.IsOrientedRectangleCollide(targetCollisionBox);
		}

		public global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject> GetCollideObjectList(MysekaiCollisionType type)
		{
			return collideObjList.Where((ICollisionObject obj) => obj.CollisionType == type).ToList();
		}

		public global::System.Collections.Generic.IList<global::Sekai.Mysekai.ICollisionObject> GetCollideObjectList()
		{
			return collideObjList.ToList();
		}

		public void TriggerOnEnterCollisions()
		{
			foreach (ICollisionObject collideObj in collideObjList)
			{
				collideObj.OnPlayerCollisionEnter();
				collisionOwner.OnEnterCollision(collideObj);
			}
		}

		public override bool IsDontDestroy()
		{
			return false;
		}

		public bool IsCollisionObject(MysekaiUniqueID item2)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.Mysekai.ICollisionObject>.Enumerator enumerator = collideObjList.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					if (!(enumerator.Current.UniqueId == item2))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}
	}
}
