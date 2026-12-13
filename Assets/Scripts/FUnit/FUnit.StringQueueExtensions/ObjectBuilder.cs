using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FUnit.GameObjectExtensions;
using UnityEngine;

namespace FUnit.StringQueueExtensions
{
	public static class ObjectBuilder
	{
		public static float DequeueFloat(this global::System.Collections.Generic.Queue<string> queue)
		{
			return float.Parse(queue.Dequeue());
		}

		public static int DequeueInt(this global::System.Collections.Generic.Queue<string> queue)
		{
			return int.Parse(queue.Dequeue());
		}

		public static bool DequeueBool(this global::System.Collections.Generic.Queue<string> queue)
		{
			return bool.Parse(queue.Dequeue());
		}

		public static global::UnityEngine.Vector3 DequeueVector3(this global::System.Collections.Generic.Queue<string> queue)
		{
			float x = float.Parse(queue.Dequeue());
			float y = float.Parse(queue.Dequeue());
			float z = float.Parse(queue.Dequeue());
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public static global::UnityEngine.Quaternion DequeueQuaternion(this global::System.Collections.Generic.Queue<string> queue)
		{
			float x = float.Parse(queue.Dequeue());
			float y = float.Parse(queue.Dequeue());
			float z = float.Parse(queue.Dequeue());
			float w = float.Parse(queue.Dequeue());
			return new global::UnityEngine.Quaternion
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
		}

		public static object[] DequeueArray(this global::System.Collections.Generic.Queue<string> queue, global::System.Type elementType, int itemCount)
		{
			object[] array = new object[itemCount];
			if (itemCount >= 1)
			{
				long num = 0L;
				while (true)
				{
					object obj = queue.DequeueObject(elementType);
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (obj != null && !(obj is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[(nint)num] = obj;
					if ((uint)itemCount == num + 1L)
					{
						break;
					}
					num++;
				}
				return array;
			}
			return array;
		}

		private static global::UnityEngine.Transform DequeueTransform(this global::System.Collections.Generic.Queue<string> queue, global::UnityEngine.GameObject gameObject)
		{
			string parentName = queue.Dequeue();
			global::UnityEngine.Transform transform;
			if (parentName.Length >= 1)
			{
				global::UnityEngine.Transform[] children = gameObject.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true);
				transform = global::FUnit.GameObjectExtensions.GameObjectUtil.FindComponentsOfType<global::UnityEngine.Transform>().FirstOrDefault((global::UnityEngine.Transform item) => item.name == parentName && !children.Contains(item));
				if (transform == null)
				{
					global::UnityEngine.Debug.LogError("Valid parent not found: " + parentName);
				}
			}
			else
			{
				transform = null;
			}
			gameObject.transform.parent = transform;
			global::UnityEngine.Vector3 localPosition = queue.DequeueVector3();
			global::UnityEngine.Vector3 vector = queue.DequeueVector3();
			global::UnityEngine.Vector3 localScale = queue.DequeueVector3();
			gameObject.transform.localRotation = global::UnityEngine.Quaternion.Euler(vector.x, vector.y, vector.z);
			gameObject.transform.localScale = localScale;
			gameObject.transform.localPosition = localPosition;
			return gameObject.transform;
		}

		public static global::UnityEngine.Component DequeueComponent(this global::System.Collections.Generic.Queue<string> queue, global::System.Type type, global::UnityEngine.GameObject rootObject, global::System.Collections.Generic.IList<global::FUnit.TypedStringToValueMap> valueMaps = null)
		{
			if (type == typeof(global::UnityEngine.Transform))
			{
				return queue.DequeueTransform(rootObject);
			}
			global::UnityEngine.Component component = rootObject.AddComponent(type);
			try
			{
				queue.DequeueFields(type, component, rootObject, valueMaps);
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError(string.Format((!(ex is global::System.InvalidOperationException)) ? "Error dequeuing fields for {0}\n\n{1}" : "Error dequeuing fields for {0}:\nInsufficient data in source fields\n\n{1}", type, ex));
				UnityEngine.Object.DestroyImmediate(component);
				component = null;
			}
			return component;
		}

		private static void DequeueFields(this global::System.Collections.Generic.Queue<string> queue, global::System.Type classType, object item, string firstOptionalField = null)
		{
			global::System.Reflection.FieldInfo[] fields = classType.GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
			int num = fields.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int count = queue.Count;
				global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num3];
				if (count == 0 && !string.IsNullOrEmpty(firstOptionalField) && fieldInfo.Name == firstOptionalField)
				{
					break;
				}
				fieldInfo.SetValue(item, queue.GetValueByType(fieldInfo.FieldType, null, null));
				num = fields.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public static T DequeueObject<T>(this global::System.Collections.Generic.Queue<string> queue, string firstOptionalField = null) where T : class, new()
		{
			T val2;
			if (typeof(T) == typeof(string))
			{
				if (queue.Dequeue() is T val)
				{
					val2 = val;
					if (val2 == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val2 = null;
				}
			}
			else
			{
				val2 = new T();
				queue.DequeueFields(typeof(T), val2, firstOptionalField);
			}
			return val2;
		}

		public static object DequeueObject(this global::System.Collections.Generic.Queue<string> queue, global::System.Type type, string firstOptionalField = null)
		{
			if (type.IsPrimitive)
			{
				return ParsePrimitiveType(type, queue.Dequeue());
			}
			if (type.IsEnum)
			{
				return ParseEnum(type, queue.Dequeue());
			}
			if (type == typeof(string))
			{
				return queue.Dequeue();
			}
			object obj = global::System.Activator.CreateInstance(type);
			queue.DequeueFields(type, obj, firstOptionalField);
			return obj;
		}

		private static void DequeueFields(this global::System.Collections.Generic.Queue<string> queue, global::System.Type classType, object item, global::UnityEngine.GameObject rootObject = null, global::System.Collections.Generic.IList<global::FUnit.TypedStringToValueMap> valueMaps = null)
		{
			global::System.Reflection.FieldInfo[] fields = classType.GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
			global::FUnit.TypedStringToValueMap[] array = valueMaps?.ToArray();
			if (array == null)
			{
				array = global::System.Array.Empty<global::FUnit.TypedStringToValueMap>();
			}
			if (fields.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num];
				fieldInfo.SetValue(item, queue.GetValueByType(fieldInfo.FieldType, rootObject, array));
				if (num2 + 1 >= fields.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private static object ParsePrimitiveType(global::System.Type type, string valueSource)
		{
			global::System.Reflection.MethodInfo methodInfo = type.GetMethods().FirstOrDefault((global::System.Reflection.MethodInfo method) => method.Name == "Parse" && method.IsStatic && method.GetParameters().Length == 1);
			if (methodInfo != null)
			{
				object[] array = new object[1];
				if (valueSource != null)
				{
					array[0] = valueSource;
					return methodInfo.Invoke(null, array);
				}
				array[0] = valueSource;
				return methodInfo.Invoke(null, array);
			}
			global::UnityEngine.Debug.LogError($"Parse not found: {type}");
			return null;
		}

		private static object ParseEnum(global::System.Type type, string valueSource)
		{
			object obj;
			try
			{
				obj = global::System.Enum.Parse(type, valueSource, ignoreCase: true);
			}
			catch (global::System.Exception arg)
			{
				global::UnityEngine.Debug.LogError($"Enum value not found: {type} : {valueSource}\n\n{arg}");
				return global::System.Enum.GetValues(type).GetValue(0);
			}
			if (obj == null)
			{
				return global::System.Enum.GetValues(type).GetValue(0);
			}
			return obj;
		}

		private static object GetValueByType(this global::System.Collections.Generic.Queue<string> queue, global::System.Type type, global::UnityEngine.GameObject rootObject, global::System.Collections.Generic.IList<global::FUnit.TypedStringToValueMap> valueMaps)
		{
			global::FUnit.TypedStringToValueMap[] array = valueMaps?.ToArray();
			if (array == null)
			{
				array = global::System.Array.Empty<global::FUnit.TypedStringToValueMap>();
			}
			global::FUnit.TypedStringToValueMap[] valueMapCache = array;
			global::FUnit.TypedStringToValueMap typedStringToValueMap = valueMapCache.FirstOrDefault((global::FUnit.TypedStringToValueMap map) => map.Type == type);
			if (typedStringToValueMap != null)
			{
				return typedStringToValueMap[queue.Dequeue()];
			}
			bool isPrimitive = type.IsPrimitive;
			global::System.Type type2 = type;
			if (isPrimitive)
			{
				return ParsePrimitiveType(type2, queue.Dequeue());
			}
			bool isEnum = type2.IsEnum;
			global::System.Type type3 = type;
			if (isEnum)
			{
				return ParseEnum(type3, queue.Dequeue());
			}
			if (type3.IsArray)
			{
				return BuildArray();
			}
			if (type == typeof(string))
			{
				return queue.Dequeue();
			}
			if (type == typeof(global::UnityEngine.GameObject))
			{
				global::UnityEngine.Component component = FindComponent(typeof(global::UnityEngine.Transform), rootObject, queue.Dequeue());
				if (!(component != null))
				{
					return null;
				}
				return component.gameObject;
			}
			bool flag = type.IsSubclassOf(typeof(global::UnityEngine.Component));
			global::System.Type type4 = type;
			if (flag)
			{
				return FindComponent(type4, rootObject, queue.Dequeue());
			}
			object obj = global::System.Activator.CreateInstance(type4);
			DequeueFields(queue, type, obj, rootObject, valueMapCache);
			return obj;
			global::System.Array BuildArray()
			{
				int num = int.Parse(queue.Dequeue());
				global::System.Type elementType = type.GetElementType();
				if (elementType is not null)
				{
					global::System.Array array2 = global::System.Array.CreateInstance(elementType, num);
					if (num >= 1)
					{
						int num2 = 0;
						while (true)
						{
							array2.SetValue(queue.GetValueByType(elementType, rootObject, valueMapCache), num2);
							if (num == num2 + 1)
							{
								break;
							}
							num2++;
						}
						return array2;
					}
					return array2;
				}
				throw new global::System.InvalidOperationException();
			}
		}

		private static global::UnityEngine.Component FindComponent(global::System.Type type, global::UnityEngine.GameObject root, string objectName)
		{
			global::UnityEngine.Component component = ((!(root == null)) ? root.GetComponentsInChildren(type, includeInactive: true) : (from item in global::FUnit.GameObjectExtensions.GameObjectUtil.FindComponentsOfType(type)
				select (item is not null) ? ((!(item is global::UnityEngine.Component)) ? null : (item as global::UnityEngine.Component)) : null into item
				where item != null
				select item)).FirstOrDefault((global::UnityEngine.Component child) => child.name == objectName);
			if (component == null)
			{
				global::UnityEngine.Debug.LogError($"Component not found: {objectName}  Type: {type}");
			}
			return component;
		}
	}
}
