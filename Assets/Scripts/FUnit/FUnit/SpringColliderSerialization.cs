using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FUnit.GameObjectExtensions;
using FUnit.StringQueueExtensions;
using UnityEngine;

namespace FUnit
{
	public static class SpringColliderSerialization
	{
		public class ParsedColliderSetup
		{
			private global::System.Collections.Generic.IList<global::FUnit.SpringColliderSerialization.IColliderSerializer> colliderRecords;

			private global::System.Collections.Generic.IList<global::FUnit.SpringColliderSerialization.TransformSerializer> dynamicsNullRecords;

			private global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> componentRecords;

			public global::System.Collections.Generic.IList<global::FUnit.DynamicsSetup.ParseMessage> Errors { get; private set; }

			public static ParsedColliderSetup ReadColliderSetupFromText(global::UnityEngine.GameObject colliderRoot, string recordText, bool ignoreMissing)
			{
				int versionFromSetupRecords;
				global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> list;
				global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> sourceRecords2;
				global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> list2;
				ParsedColliderSetup parsedColliderSetup;
				try
				{
					global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> sourceRecords = TextRecordParsing.ParseRecordsFromText(recordText).ToList();
					versionFromSetupRecords = DynamicsSetup.GetVersionFromSetupRecords(sourceRecords, out var versionRecord);
					list = TextRecordParsing.GetSectionRecords(sourceRecords, "Colliders").ToList();
					if (versionRecord == null && list.Count == 0)
					{
						list = TextRecordParsing.GetSectionRecords(sourceRecords, null).ToList();
					}
					sourceRecords2 = TextRecordParsing.GetSectionRecords(sourceRecords, "DynamicsNulls").ToList();
					list2 = TextRecordParsing.GetSectionRecords(sourceRecords, "Components").ToList();
				}
				catch (global::System.Exception arg)
				{
					global::UnityEngine.Debug.LogError($"SpringColliderSetup: 元のテキストデータを読み込めませんでした！\n\n{arg}");
					parsedColliderSetup = null;
					return parsedColliderSetup;
				}
				global::System.Collections.Generic.List<global::FUnit.DynamicsSetup.ParseMessage> list3 = new global::System.Collections.Generic.List<global::FUnit.DynamicsSetup.ParseMessage>();
				global::System.Collections.Generic.IList<global::FUnit.SpringColliderSerialization.IColliderSerializer> list4 = SerializeColliderRecords(list, list3, versionFromSetupRecords);
				global::System.Collections.Generic.IList<global::FUnit.SpringColliderSerialization.TransformSerializer> sourceRecords3 = SerializeTransformRecords(sourceRecords2, list3);
				global::System.Collections.Generic.List<string> list5 = (from item in colliderRoot.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true)
					select item.name).ToList();
				global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.TransformSerializer> list6 = new global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.TransformSerializer>();
				VerifyTransformRecords(sourceRecords3, list5, list6, ignoreMissing, list3);
				list5.AddRange(list6.Select((TransformSerializer item) => item.name));
				global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.IColliderSerializer> validRecords = new global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.IColliderSerializer>();
				VerifyColliderRecords(list4, colliderRoot, list5, validRecords, ignoreMissing, list3);
				parsedColliderSetup = new ParsedColliderSetup();
				parsedColliderSetup.colliderRecords = validRecords;
				parsedColliderSetup.dynamicsNullRecords = list6;
				parsedColliderSetup.componentRecords = list2;
				parsedColliderSetup.Errors = list3;
				return parsedColliderSetup;
			}

			public void BuildObjects(global::UnityEngine.GameObject colliderRoot)
			{
				SpringColliderSetup.DestroySpringColliders(colliderRoot);
				BuildDynamicsNulls(colliderRoot.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true), dynamicsNullRecords);
				global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> objectMap = colliderRoot.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true);
				foreach (IColliderSerializer colliderRecord in colliderRecords)
				{
					BuildColliderFromRecord(objectMap, colliderRecord);
				}
				BuildComponents(colliderRoot.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true), componentRecords);
			}

			public void UpdateExistingObjects(global::UnityEngine.GameObject colliderRoot)
			{
				using global::System.Collections.Generic.IEnumerator<global::FUnit.SpringColliderSerialization.IColliderSerializer> enumerator = colliderRecords.GetEnumerator();
				while (enumerator.MoveNext())
				{
					UpdateColliderFromRecord(colliderSerializer: enumerator.Current, rootTransform: colliderRoot.transform);
				}
			}

			public global::System.Collections.Generic.IList<string> GetColliderNames()
			{
				return colliderRecords.Select((IColliderSerializer item) => item.GetBaseInfo().transform.name).ToArray();
			}
		}

		internal class TransformSerializer
		{
			public string name;

			public string parentName;

			public global::UnityEngine.Vector3 position;

			public global::UnityEngine.Vector3 eulerAngles;

			public global::UnityEngine.Vector3 scale;

			public void ApplyTo(global::UnityEngine.Transform transform)
			{
				transform.localScale = scale;
				transform.localEulerAngles = eulerAngles;
				transform.localPosition = position;
			}
		}

		internal class ColliderSerializerBaseInfo
		{
			public TransformSerializer transform;

			public bool collideWithOtherCharacters;

			public string colliderType;

			public static ColliderSerializerBaseInfo BuildFromStrings(global::System.Collections.Generic.Queue<string> sourceQueue, int version, ref DynamicsSetup.ParseMessage error)
			{
				ColliderSerializerBaseInfo colliderSerializerBaseInfo;
				try
				{
					colliderSerializerBaseInfo = new ColliderSerializerBaseInfo();
					colliderSerializerBaseInfo.transform = sourceQueue.DequeueObject<TransformSerializer>();
					colliderSerializerBaseInfo.collideWithOtherCharacters = version >= 14 && sourceQueue.DequeueBool();
					colliderSerializerBaseInfo.colliderType = sourceQueue.Dequeue();
				}
				catch (global::System.Exception ex)
				{
					error = new DynamicsSetup.ParseMessage("Error building ColliderSerializerBaseInfo", new string[0], ex.ToString());
					colliderSerializerBaseInfo = null;
				}
				return colliderSerializerBaseInfo;
			}
		}

		internal interface IColliderSerializer
		{
			ColliderSerializerBaseInfo GetBaseInfo();

			global::UnityEngine.Component BuildColliderComponent(global::UnityEngine.GameObject gameObject);

			string GetLinkedRendererName();
		}

		private class SphereColliderSerializer : IColliderSerializer
		{
			public class CustomData
			{
				public float radius;

				public string linkedRenderer;
			}

			public readonly ColliderSerializerBaseInfo baseInfo;

			public readonly CustomData data;

			public SphereColliderSerializer(ColliderSerializerBaseInfo baseInfo, CustomData data)
			{
				this.baseInfo = baseInfo;
				this.data = data;
			}

			public ColliderSerializerBaseInfo GetBaseInfo()
			{
				return baseInfo;
			}

			public global::UnityEngine.Component BuildColliderComponent(global::UnityEngine.GameObject gameObject)
			{
				SpringSphereCollider springSphereCollider = gameObject.AddComponent<SpringSphereCollider>();
				springSphereCollider.collideWithOtherCharacters = baseInfo.collideWithOtherCharacters;
				CustomData customData = data;
				springSphereCollider.radius = customData.radius;
				if (!string.IsNullOrEmpty(customData.linkedRenderer))
				{
					springSphereCollider.linkedRenderer = TryToFindComponent<global::UnityEngine.Renderer>(gameObject, data.linkedRenderer);
				}
				return springSphereCollider;
			}

			public string GetLinkedRendererName()
			{
				return data.linkedRenderer;
			}

			public static IColliderSerializer BuildFrom(ColliderSerializerBaseInfo baseInfo, global::System.Collections.Generic.Queue<string> fields)
			{
				return new SphereColliderSerializer(baseInfo, fields.DequeueObject<CustomData>("linkedRenderer"));
			}
		}

		private class CapsuleColliderSerializer : IColliderSerializer
		{
			public class CustomData
			{
				public float radius;

				public float height;

				public string linkedRenderer;
			}

			public readonly ColliderSerializerBaseInfo baseInfo;

			public readonly CustomData data;

			public CapsuleColliderSerializer(ColliderSerializerBaseInfo baseInfo, CustomData data)
			{
				this.baseInfo = baseInfo;
				this.data = data;
			}

			public ColliderSerializerBaseInfo GetBaseInfo()
			{
				return baseInfo;
			}

			public global::UnityEngine.Component BuildColliderComponent(global::UnityEngine.GameObject gameObject)
			{
				SpringCapsuleCollider springCapsuleCollider = gameObject.AddComponent<SpringCapsuleCollider>();
				springCapsuleCollider.collideWithOtherCharacters = baseInfo.collideWithOtherCharacters;
				CustomData customData = data;
				float radius = customData.radius;
				float height = customData.height;
				springCapsuleCollider.radius = radius;
				springCapsuleCollider.height = height;
				if (!string.IsNullOrEmpty(customData.linkedRenderer))
				{
					springCapsuleCollider.linkedRenderer = TryToFindComponent<global::UnityEngine.Renderer>(gameObject, data.linkedRenderer);
				}
				return springCapsuleCollider;
			}

			public string GetLinkedRendererName()
			{
				return data.linkedRenderer;
			}

			public static IColliderSerializer BuildFrom(ColliderSerializerBaseInfo baseInfo, global::System.Collections.Generic.Queue<string> fields)
			{
				return new CapsuleColliderSerializer(baseInfo, fields.DequeueObject<CustomData>("linkedRenderer"));
			}
		}

		private class PanelColliderSerializer : IColliderSerializer
		{
			public class CustomData
			{
				public float width;

				public float height;

				public string linkedRenderer;
			}

			public readonly ColliderSerializerBaseInfo baseInfo;

			public readonly CustomData data;

			public PanelColliderSerializer(ColliderSerializerBaseInfo baseInfo, CustomData data)
			{
				this.baseInfo = baseInfo;
				this.data = data;
			}

			public ColliderSerializerBaseInfo GetBaseInfo()
			{
				return baseInfo;
			}

			public global::UnityEngine.Component BuildColliderComponent(global::UnityEngine.GameObject gameObject)
			{
				SpringPanelCollider springPanelCollider = gameObject.AddComponent<SpringPanelCollider>();
				springPanelCollider.collideWithOtherCharacters = baseInfo.collideWithOtherCharacters;
				CustomData customData = data;
				float width = customData.width;
				float height = customData.height;
				springPanelCollider.width = width;
				springPanelCollider.height = height;
				if (!string.IsNullOrEmpty(customData.linkedRenderer))
				{
					springPanelCollider.linkedRenderer = TryToFindComponent<global::UnityEngine.Renderer>(gameObject, data.linkedRenderer);
				}
				return springPanelCollider;
			}

			public string GetLinkedRendererName()
			{
				return data.linkedRenderer;
			}

			public static IColliderSerializer BuildFrom(ColliderSerializerBaseInfo baseInfo, global::System.Collections.Generic.Queue<string> fields)
			{
				return new PanelColliderSerializer(baseInfo, fields.DequeueObject<CustomData>("linkedRenderer"));
			}
		}

		private const string SphereColliderToken = "sp";

		private const string CapsuleColliderToken = "cp";

		private const string PanelColliderToken = "pa";

		public static string BuildCollisionSetupString(global::UnityEngine.GameObject colliderRoot)
		{
			CSVBuilder cSVBuilder = new CSVBuilder();
			AppendColliders(cSVBuilder, colliderRoot);
			AppendDynamicsNulls(cSVBuilder, colliderRoot);
			return cSVBuilder.ToString() + BuildComponentDefinitionString(colliderRoot);
		}

		private static void AppendColliders(CSVBuilder builder, global::UnityEngine.GameObject colliderRoot)
		{
			SphereColliderSerializer[] array = colliderRoot.GetComponentsInChildren<SpringSphereCollider>(includeInactive: true).Select(SphereColliderToSerializer).ToArray();
			CapsuleColliderSerializer[] array2 = colliderRoot.GetComponentsInChildren<SpringCapsuleCollider>(includeInactive: true).Select(CapsuleColliderToSerializer).ToArray();
			PanelColliderSerializer[] array3 = colliderRoot.GetComponentsInChildren<SpringPanelCollider>(includeInactive: true).Select(PanelColliderToSerializer).ToArray();
			int num = array.Length;
			if (array2.Length + num + array3.Length == 0)
			{
				return;
			}
			string[][] array4 = new string[4][]
			{
				new string[14]
				{
					"// ColliderName", "ParentName", "pos x", "y", "z", "rot x", "y", "z", "scale x", "y",
					"z", "CollideWithOthers", "ColliderType", "Parameters"
				},
				new string[15]
				{
					"//", "", "", "", "", "", "", "", "", "",
					"", "", "Sp (Sphere)", "radius", "linkedRenderer"
				},
				new string[16]
				{
					"//", "", "", "", "", "", "", "", "", "",
					"", "", "Cp (Capsule)", "radius", "height", "linkedRenderer"
				},
				new string[16]
				{
					"//", "", "", "", "", "", "", "", "", "",
					"", "", "Pa (Panel)", "width", "height", "linkedRenderer"
				}
			};
			builder.AppendLine();
			builder.AppendLine("[Colliders]");
			if (array4.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					builder.AppendLine(array4[(nint)num2]);
					if (num2 + 1L >= array4.Length)
					{
						break;
					}
					num2++;
				}
			}
			if (array.Length >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					builder.Append(array[(nint)num3]);
					builder.AppendLine();
					if (num3 + 1L >= array.Length)
					{
						break;
					}
					num3++;
				}
			}
			if (array2.Length >= 1)
			{
				long num4 = 0L;
				while (true)
				{
					builder.Append(array2[(nint)num4]);
					builder.AppendLine();
					if (num4 + 1L >= array2.Length)
					{
						break;
					}
					num4++;
				}
			}
			if (array3.Length < 1)
			{
				return;
			}
			long num5 = 0L;
			while (true)
			{
				builder.Append(array3[(nint)num5]);
				builder.AppendLine();
				if (num5 + 1L >= array3.Length)
				{
					break;
				}
				num5++;
			}
		}

		private static string GetComponentName(UnityEngine.Object component)
		{
			if (component != null)
			{
				return component.name;
			}
			return "";
		}

		private static TransformSerializer TransformToSerializer(global::UnityEngine.Transform sourceTransform)
		{
			TransformSerializer transformSerializer = new TransformSerializer();
			transformSerializer.name = sourceTransform.name;
			transformSerializer.parentName = GetComponentName(sourceTransform.parent);
			transformSerializer.position = sourceTransform.localPosition;
			transformSerializer.eulerAngles = sourceTransform.localEulerAngles;
			transformSerializer.scale = sourceTransform.localScale;
			return transformSerializer;
		}

		private static ColliderSerializerBaseInfo TransformToColliderSerializerBaseInfo(global::UnityEngine.Transform sourceTransform, bool collideWithOtherCharacters, string colliderType)
		{
			ColliderSerializerBaseInfo colliderSerializerBaseInfo = new ColliderSerializerBaseInfo();
			colliderSerializerBaseInfo.transform = TransformToSerializer(sourceTransform);
			colliderSerializerBaseInfo.collideWithOtherCharacters = collideWithOtherCharacters;
			colliderSerializerBaseInfo.colliderType = colliderType;
			return colliderSerializerBaseInfo;
		}

		private static SphereColliderSerializer SphereColliderToSerializer(SpringSphereCollider sourceCollider)
		{
			ColliderSerializerBaseInfo baseInfo = TransformToColliderSerializerBaseInfo(sourceCollider.transform, sourceCollider.collideWithOtherCharacters, "sp");
			SphereColliderSerializer.CustomData customData = new SphereColliderSerializer.CustomData();
			customData.radius = sourceCollider.radius;
			customData.linkedRenderer = GetComponentName(sourceCollider.linkedRenderer);
			return new SphereColliderSerializer(baseInfo, customData);
		}

		private static CapsuleColliderSerializer CapsuleColliderToSerializer(SpringCapsuleCollider sourceCollider)
		{
			ColliderSerializerBaseInfo baseInfo = TransformToColliderSerializerBaseInfo(sourceCollider.transform, sourceCollider.collideWithOtherCharacters, "cp");
			CapsuleColliderSerializer.CustomData customData = new CapsuleColliderSerializer.CustomData();
			float radius = sourceCollider.radius;
			float height = sourceCollider.height;
			customData.radius = radius;
			customData.height = height;
			customData.linkedRenderer = GetComponentName(sourceCollider.linkedRenderer);
			return new CapsuleColliderSerializer(baseInfo, customData);
		}

		private static PanelColliderSerializer PanelColliderToSerializer(SpringPanelCollider sourceCollider)
		{
			ColliderSerializerBaseInfo baseInfo = TransformToColliderSerializerBaseInfo(sourceCollider.transform, sourceCollider.collideWithOtherCharacters, "pa");
			PanelColliderSerializer.CustomData customData = new PanelColliderSerializer.CustomData();
			float width = sourceCollider.width;
			float height = sourceCollider.height;
			customData.width = width;
			customData.height = height;
			customData.linkedRenderer = GetComponentName(sourceCollider.linkedRenderer);
			return new PanelColliderSerializer(baseInfo, customData);
		}

		private static void AppendDynamicsNulls(CSVBuilder builder, global::UnityEngine.GameObject rootObject)
		{
			TransformSerializer[] array = (from item in rootObject.GetComponentsInChildren<DynamicsNull>(includeInactive: true)
				select TransformToSerializer(item.transform)).ToArray();
			if (!array.Any())
			{
				return;
			}
			builder.AppendLine();
			builder.AppendLine("[DynamicsNulls]");
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				builder.Append(array[(nint)num]);
				builder.AppendLine();
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		private static string BuildComponentDefinitionString(global::UnityEngine.GameObject colliderRoot)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append("\n");
			global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append("[Components]");
			global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append("\n");
			SpringSetupComponentDefiners.ComponentDefiner[] array = SpringSetupComponentDefiners.GetComponentDefiners().ToArray();
			global::UnityEngine.Transform[] componentsInChildren = colliderRoot.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true);
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				bool flag = false;
				while (true)
				{
					global::UnityEngine.Transform transform = componentsInChildren[(nint)num];
					global::System.Text.StringBuilder stringBuilder5 = new global::System.Text.StringBuilder();
					int num2 = array.Length;
					if (num2 >= 1)
					{
						int num3 = 0;
						long num4 = 0L;
						bool flag2 = false;
						bool flag3;
						while (true)
						{
							if ((uint)num3 >= (uint)num2)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (transform is null)
							{
								throw new global::System.NullReferenceException();
							}
							flag3 = array[(nint)num4].TryToAppendDefinition(stringBuilder5, transform.gameObject);
							num2 = array.Length;
							if (num3 + 1 >= num2)
							{
								break;
							}
							int num5 = num3 + 1;
							ulong num6 = (uint)(num3 + 1);
							flag2 = flag2 || flag3;
							num4 = (long)num6;
							num3 = num5;
						}
						if (flag2 || flag3)
						{
							AppendRecordItem(stringBuilder, transform.name);
							AppendRecordItem(stringBuilder, stringBuilder5.ToString());
							global::System.Text.StringBuilder stringBuilder6 = stringBuilder.Append("\n");
							flag = true;
						}
					}
					if (num + 1L >= componentsInChildren.Length)
					{
						break;
					}
					num++;
				}
				if (!flag)
				{
					return "";
				}
				return stringBuilder.ToString();
			}
			return "";
		}

		private static void AppendRecordItem<T>(global::System.Text.StringBuilder builder, T item, char separator = ',')
		{
			global::System.Text.StringBuilder stringBuilder = builder.Append(item);
			builder.Append(separator);
		}

		private static global::UnityEngine.Transform CreateNewGameObject(global::UnityEngine.Transform parent, string name)
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject(name);
			if (gameObject == null)
			{
				global::UnityEngine.Debug.LogError("新しいオブジェクトを作成できませんでした: " + name);
				return null;
			}
			gameObject.transform.parent = parent;
			return gameObject.transform;
		}

		private static global::UnityEngine.Transform GetChildByName(global::UnityEngine.Transform parent, string name)
		{
			return global::System.Linq.Enumerable.Range(0, parent.childCount).Select(parent.GetChild).FirstOrDefault((global::UnityEngine.Transform child) => child.name == name);
		}

		private static global::System.Collections.Generic.IList<global::FUnit.SpringColliderSerialization.IColliderSerializer> SerializeColliderRecords(global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> sourceRecords, global::System.Collections.Generic.ICollection<global::FUnit.DynamicsSetup.ParseMessage> errorRecords, int version)
		{
			global::System.Collections.Generic.Dictionary<string, global::System.Func<global::FUnit.SpringColliderSerialization.ColliderSerializerBaseInfo, global::System.Collections.Generic.Queue<string>, global::FUnit.SpringColliderSerialization.IColliderSerializer>> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Func<global::FUnit.SpringColliderSerialization.ColliderSerializerBaseInfo, global::System.Collections.Generic.Queue<string>, global::FUnit.SpringColliderSerialization.IColliderSerializer>>();
			dictionary.Add("sp", SphereColliderSerializer.BuildFrom);
			dictionary.Add("cp", CapsuleColliderSerializer.BuildFrom);
			dictionary.Add("pa", PanelColliderSerializer.BuildFrom);
			TextRecordParsing.Record[] array = sourceRecords.ToArray();
			global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.IColliderSerializer> list = new global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.IColliderSerializer>(array.Length);
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					TextRecordParsing.Record record = array[(nint)num];
					global::System.Collections.Generic.Queue<string> queue = new global::System.Collections.Generic.Queue<string>((string[])record.Items);
					DynamicsSetup.ParseMessage error = null;
					ColliderSerializerBaseInfo colliderSerializerBaseInfo = ColliderSerializerBaseInfo.BuildFromStrings(queue, version, ref error);
					if (colliderSerializerBaseInfo != null)
					{
						string message;
						string[] sourceLineItems;
						string exception;
						if (!dictionary.TryGetValue(colliderSerializerBaseInfo.colliderType, out var value))
						{
							message = "Invalid collider type: " + colliderSerializerBaseInfo.colliderType;
							sourceLineItems = (string[])record.Items;
							exception = "";
							error = new DynamicsSetup.ParseMessage(message, sourceLineItems, exception);
							goto IL_026f;
						}
						IColliderSerializer colliderSerializer;
						try
						{
							colliderSerializer = value(colliderSerializerBaseInfo, queue);
						}
						catch (global::System.Exception ex)
						{
							message = "Error building " + colliderSerializerBaseInfo.colliderType;
							sourceLineItems = (string[])record.Items;
							exception = ex.ToString();
							error = new DynamicsSetup.ParseMessage(message, sourceLineItems, exception);
							goto IL_026f;
						}
						if (colliderSerializer != null)
						{
							list.Add(colliderSerializer);
							goto IL_0282;
						}
					}
					goto IL_026f;
					IL_0282:
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
					continue;
					IL_026f:
					errorRecords.Add(error);
					goto IL_0282;
				}
			}
			return list;
		}

		private static global::System.Collections.Generic.IList<global::FUnit.SpringColliderSerialization.TransformSerializer> SerializeTransformRecords(global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> sourceRecords, global::System.Collections.Generic.List<global::FUnit.DynamicsSetup.ParseMessage> errorRecords)
		{
			TextRecordParsing.Record[] array = sourceRecords.ToArray();
			global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.TransformSerializer> list = new global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.TransformSerializer>(array.Length);
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					string[] sourceItems = (string[])array[(nint)num].Items;
					DynamicsSetup.ParseMessage error = null;
					TransformSerializer transformSerializer = DynamicsSetup.SerializeObjectFromStrings<TransformSerializer>(sourceItems, null, ref error);
					if (transformSerializer != null)
					{
						list.Add(transformSerializer);
					}
					else
					{
						errorRecords.Add(error);
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return list;
			}
			return list;
		}

		private static bool VerifyTransformRecord(TransformSerializer transformSerializer, global::System.Collections.Generic.IList<string> validParentNames, bool ignoreMissing, out DynamicsSetup.ParseMessage error)
		{
			error = null;
			string name = transformSerializer.name;
			if (name.Length == 0)
			{
				error = new DynamicsSetup.ParseMessage("コライダー名が指定されていないものがあります");
			}
			string parentName = transformSerializer.parentName;
			if (parentName.Length != 0)
			{
				if (!ignoreMissing)
				{
					if (validParentNames.Contains(parentName))
					{
						return error == null;
					}
					error = new DynamicsSetup.ParseMessage(name + " : 親が見つかりません: " + parentName);
				}
			}
			else
			{
				error = new DynamicsSetup.ParseMessage(name + " : 親名が指定されていません");
			}
			return error == null;
		}

		private static void VerifyTransformRecords(global::System.Collections.Generic.IList<global::FUnit.SpringColliderSerialization.TransformSerializer> sourceRecords, global::System.Collections.Generic.IList<string> validParentNames, global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.TransformSerializer> validRecords, bool ignoreMissing, global::System.Collections.Generic.ICollection<global::FUnit.DynamicsSetup.ParseMessage> errors)
		{
			TransformSerializer[] array = sourceRecords.ToArray();
			string[] validParentNames2 = validParentNames.ToArray();
			global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.TransformSerializer> list = new global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.TransformSerializer>(array.Length);
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					if ((uint)num >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					TransformSerializer sourceRecord = array[(nint)num];
					DynamicsSetup.ParseMessage item;
					if (VerifyTransformRecord(sourceRecord, validParentNames2, ignoreMissing, out var error))
					{
						bool flag = list.Any((TransformSerializer transformSerializer3) =>
						{
							TransformSerializer transformSerializer2 = sourceRecord;
							return transformSerializer3.name == transformSerializer2.name;
						});
						TransformSerializer transformSerializer = sourceRecord;
						if (!flag)
						{
							list.Add(transformSerializer);
							goto IL_01c4;
						}
						item = new DynamicsSetup.ParseMessage(transformSerializer.name + " : 名前が重複します");
					}
					else
					{
						item = error;
					}
					errors.Add(item);
					IL_01c4:
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			validRecords.AddRange(list);
		}

		private static void VerifyColliderRecords(global::System.Collections.Generic.IList<global::FUnit.SpringColliderSerialization.IColliderSerializer> colliderRecords, global::UnityEngine.GameObject rootObject, global::System.Collections.Generic.IList<string> validParentNames, global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.IColliderSerializer> validRecords, bool ignoreMissing, global::System.Collections.Generic.ICollection<global::FUnit.DynamicsSetup.ParseMessage> errors)
		{
			IColliderSerializer[] array = colliderRecords.ToArray();
			string[] validParentNames2 = validParentNames.ToArray();
			global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.IColliderSerializer> list = new global::System.Collections.Generic.List<global::FUnit.SpringColliderSerialization.IColliderSerializer>(array.Length);
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					IColliderSerializer colliderSerializer = array[(nint)num];
					string objectName = colliderSerializer.GetBaseInfo().transform.name;
					bool flag = VerifyTransformRecord(colliderSerializer.GetBaseInfo().transform, validParentNames2, ignoreMissing, out var error);
					string linkedRendererName = colliderSerializer.GetLinkedRendererName();
					DynamicsSetup.ParseMessage item;
					if (string.IsNullOrEmpty(linkedRendererName))
					{
						item = error;
					}
					else if (!(rootObject.FindChildComponentByName<global::UnityEngine.Renderer>(linkedRendererName) == null))
					{
						item = error;
					}
					else
					{
						item = new DynamicsSetup.ParseMessage(objectName + " : linkedRendererが見つかりません: " + linkedRendererName);
						flag = false;
					}
					if (list.Any((IColliderSerializer colliderSerializer2) => colliderSerializer2.GetBaseInfo().transform.name == objectName))
					{
						item = new DynamicsSetup.ParseMessage(objectName + " : 名前が重複します");
					}
					else if (flag)
					{
						list.Add(colliderSerializer);
						goto IL_028a;
					}
					errors.Add(item);
					IL_028a:
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			validRecords.AddRange(list);
		}

		private static global::UnityEngine.GameObject BuildTransformFromRecord(global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> objectMap, TransformSerializer serializer)
		{
			if (objectMap.TryGetValue(serializer.parentName, out var value))
			{
				global::UnityEngine.Transform transform = GetChildByName(value, serializer.name);
				if (transform == null)
				{
					transform = CreateNewGameObject(value, serializer.name);
					if (transform == null)
					{
						return null;
					}
					serializer.ApplyTo(transform);
					return transform.gameObject;
				}
				serializer.ApplyTo(transform);
				return transform.gameObject;
			}
			global::UnityEngine.Debug.LogError("親が見つかりませんでした: " + serializer.parentName);
			return null;
		}

		private static void BuildColliderFromRecord(global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> objectMap, IColliderSerializer colliderSerializer)
		{
			global::UnityEngine.GameObject gameObject = BuildTransformFromRecord(objectMap, colliderSerializer.GetBaseInfo().transform);
			if (gameObject != null)
			{
				colliderSerializer.BuildColliderComponent(gameObject);
			}
		}

		private static global::System.Collections.Generic.IList<global::FUnit.SpringBone> GetBonesWithCollider(global::UnityEngine.GameObject rootObject, global::UnityEngine.GameObject colliderObject)
		{
			SpringBone[] componentsInChildren = rootObject.GetComponentsInChildren<SpringBone>(includeInactive: true);
			global::System.Collections.Generic.List<global::FUnit.SpringBone> list = new global::System.Collections.Generic.List<global::FUnit.SpringBone>();
			SpringSphereCollider[] sphereColliders = colliderObject.GetComponents<SpringSphereCollider>();
			SpringCapsuleCollider[] capsuleColliders = colliderObject.GetComponents<SpringCapsuleCollider>();
			SpringPanelCollider[] panelColliders = colliderObject.GetComponents<SpringPanelCollider>();
			list.AddRange(componentsInChildren.Where((SpringBone bone) => bone.sphereColliders.Any((SpringSphereCollider collider) => sphereColliders.Contains(collider))));
			list.AddRange(componentsInChildren.Where((SpringBone bone) => bone.capsuleColliders.Any((SpringCapsuleCollider collider) => capsuleColliders.Contains(collider))));
			list.AddRange(componentsInChildren.Where((SpringBone bone) => bone.panelColliders.Any((SpringPanelCollider collider) => panelColliders.Contains(collider))));
			return list;
		}

		private static T[] RemoveCollider<T>(SpringBone bone, T[] colliders, global::UnityEngine.GameObject colliderObject) where T : global::UnityEngine.Component
		{
			T[] collidersToRemove = colliderObject.GetComponents<T>();
			if (colliders.Any((T collider) => collidersToRemove.Contains(collider)))
			{
				return colliders.Where((T collider) => !collidersToRemove.Contains(collider)).ToArray();
			}
			return colliders;
		}

		private static void AddCollider(SpringBone bone, global::UnityEngine.GameObject colliderObject)
		{
			SpringSphereCollider[] components = colliderObject.GetComponents<SpringSphereCollider>();
			int num = components.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (bone is null)
					{
						throw new global::System.NullReferenceException();
					}
					bone.AddCollider(components[(nint)num2]);
					int num4 = components.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			SpringCapsuleCollider[] components2 = colliderObject.GetComponents<SpringCapsuleCollider>();
			int num5 = components2.Length;
			if (num5 >= 1)
			{
				long num6 = 0L;
				uint num7 = (uint)num5;
				while (true)
				{
					if ((uint)num6 >= num7)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (bone is null)
					{
						throw new global::System.NullReferenceException();
					}
					bone.AddCollider(components2[(nint)num6]);
					int num8 = components2.Length;
					if (num6 + 1L >= num8)
					{
						break;
					}
					num6++;
					num7 = (uint)num8;
				}
			}
			SpringPanelCollider[] components3 = colliderObject.GetComponents<SpringPanelCollider>();
			int num9 = components3.Length;
			if (num9 < 1)
			{
				return;
			}
			long num10 = 0L;
			uint num11 = (uint)num9;
			while (true)
			{
				if ((uint)num10 >= num11)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (bone is null)
				{
					throw new global::System.NullReferenceException();
				}
				bone.AddCollider(components3[(nint)num10]);
				int num12 = components3.Length;
				if (num10 + 1L >= num12)
				{
					break;
				}
				num10++;
				num11 = (uint)num12;
			}
		}

		private static void UpdateColliderFromRecord(global::UnityEngine.Component rootTransform, IColliderSerializer colliderSerializer)
		{
			TransformSerializer transform = colliderSerializer.GetBaseInfo().transform;
			global::UnityEngine.Transform transform2 = rootTransform.gameObject.FindChildByName(transform.parentName);
			if (transform2 == null)
			{
				return;
			}
			global::UnityEngine.Transform childByName = GetChildByName(transform2, transform.name);
			if (childByName == null)
			{
				return;
			}
			transform.ApplyTo(childByName);
			global::UnityEngine.GameObject colliderObject = childByName.gameObject;
			SpringBone[] array = GetBonesWithCollider(rootTransform.gameObject, colliderObject).ToArray();
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					SpringBone springBone = array[(nint)num];
					springBone.capsuleColliders = RemoveCollider(springBone, springBone.capsuleColliders, colliderObject);
					springBone.sphereColliders = RemoveCollider(springBone, springBone.sphereColliders, colliderObject);
					springBone.panelColliders = RemoveCollider(springBone, springBone.panelColliders, colliderObject);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::UnityEngine.Component[] array2 = SpringColliderSetup.GetColliderTypes().SelectMany((global::System.Type colliderType) => colliderObject.GetComponents(colliderType)).ToArray();
			if (array2.Length >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					SpringBoneSetup.DestroyUnityObject(array2[(nint)num3]);
					if (num3 + 1L >= array2.Length)
					{
						break;
					}
					num3++;
				}
			}
			if (!colliderSerializer.BuildColliderComponent(colliderObject) || array.Length < 1)
			{
				return;
			}
			long num4 = 0L;
			while (true)
			{
				AddCollider(array[(nint)num4], colliderObject);
				if (num4 + 1L >= array.Length)
				{
					break;
				}
				num4++;
			}
		}

		private static void BuildDynamicsNulls(global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> objectMap, global::System.Collections.Generic.IList<global::FUnit.SpringColliderSerialization.TransformSerializer> dynamicsNullRecords)
		{
			foreach (global::UnityEngine.Transform value in objectMap.Values)
			{
				DynamicsNull[] components = value.gameObject.GetComponents<DynamicsNull>();
				if (components.Length < 2)
				{
					continue;
				}
				long num = 5L;
				while (true)
				{
					UnityEngine.Object.DestroyImmediate(components[(nint)(num + -4L)]);
					if (num + -3L >= components.Length)
					{
						break;
					}
					num++;
				}
			}
			foreach (global::UnityEngine.GameObject item in from record in dynamicsNullRecords
				select BuildTransformFromRecord(objectMap, record) into gameObject
				where gameObject != null && gameObject.GetComponent<DynamicsNull>() == null
				select gameObject)
			{
				DynamicsNull dynamicsNull = item.AddComponent<DynamicsNull>();
			}
		}

		private static void BuildComponents(global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> objectMap, global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> records)
		{
			SpringSetupComponentDefiners.ComponentDefiner[] array = SpringSetupComponentDefiners.GetComponentDefiners().ToArray();
			foreach (TextRecordParsing.Record record in records)
			{
				if (!objectMap.TryGetValue(record.GetString(0), out var value))
				{
					continue;
				}
				global::UnityEngine.GameObject gameObject = value.gameObject;
				global::System.Collections.Generic.Queue<string> definitionItems = new global::System.Collections.Generic.Queue<string>(((string[])record.Items).Skip(1));
				if (array.Length < 1)
				{
					continue;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Component component = array[(nint)num].BuildFromDefinition(gameObject, definitionItems);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
		}

		private static T TryToFindComponent<T>(global::UnityEngine.GameObject gameObject, string name) where T : global::UnityEngine.Component
		{
			if (name.Length >= 1)
			{
				return gameObject.transform.root.gameObject.FindChildComponentByName<T>(name);
			}
			return null;
		}
	}
}
