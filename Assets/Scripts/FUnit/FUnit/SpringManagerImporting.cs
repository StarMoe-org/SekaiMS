using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace FUnit
{
	public static class SpringManagerImporting
	{
		public class SpringManagerProperties
		{
			private global::System.Collections.Generic.Dictionary<string, int> intValues;

			private global::System.Collections.Generic.Dictionary<string, float> floatValues;

			private global::System.Collections.Generic.Dictionary<string, bool> boolValues;

			private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Vector3> vectorValues;

			private global::System.Collections.Generic.Dictionary<string, string> transformNames;

			public static SpringManagerProperties FromSpringManager(SpringManager springManager)
			{
				SpringManagerProperties springManagerProperties;
				if (springManager == null)
				{
					springManagerProperties = null;
				}
				else
				{
					global::System.Reflection.FieldInfo[] fields = typeof(SpringManager).GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
					springManagerProperties = new SpringManagerProperties();
					springManagerProperties.intValues = GetValues<int>(springManager, fields);
					springManagerProperties.floatValues = GetValues<float>(springManager, fields);
					springManagerProperties.boolValues = GetValues<bool>(springManager, fields);
					springManagerProperties.vectorValues = GetValues<global::UnityEngine.Vector3>(springManager, fields);
					springManagerProperties.transformNames = GetTransformNames(springManager, fields);
				}
				return springManagerProperties;
			}

			public void ApplyToSpringManager(SpringManager springManager)
			{
				if (!(springManager == null))
				{
					global::System.Reflection.FieldInfo[] fields = typeof(SpringManager).GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
					SetValues(springManager, fields, intValues);
					SetValues(springManager, fields, floatValues);
					SetValues(springManager, fields, boolValues);
					SetValues(springManager, fields, vectorValues);
					SetTransforms(springManager, fields);
				}
			}

			private static global::System.Collections.Generic.Dictionary<string, T> GetValues<T>(SpringManager springManager, global::System.Collections.Generic.IList<global::System.Reflection.FieldInfo> members)
			{
				return members.Where((global::System.Reflection.FieldInfo member) => member.FieldType == typeof(T)).ToDictionary((global::System.Reflection.FieldInfo member) => member.Name, (global::System.Reflection.FieldInfo member) => (T)member.GetValue(springManager));
			}

			private static void SetValues<T>(SpringManager springManager, global::System.Collections.Generic.IList<global::System.Reflection.FieldInfo> members, global::System.Collections.Generic.IReadOnlyDictionary<string, T> map)
			{
				T value = default;
				foreach (global::System.Reflection.FieldInfo item in members.Where((global::System.Reflection.FieldInfo member) => member.FieldType == typeof(T)))
				{
					if (map.TryGetValue(item.Name, out value))
					{
						item.SetValue(springManager, value);
					}
				}
			}

			private void SetTransforms(global::UnityEngine.Component springManager, global::System.Collections.Generic.IList<global::System.Reflection.FieldInfo> members)
			{
				foreach (global::System.Reflection.FieldInfo item in members.Where((global::System.Reflection.FieldInfo member) => member.FieldType == typeof(global::UnityEngine.Transform)))
				{
					if (transformNames.TryGetValue(item.Name, out var targetName))
					{
						item.SetValue(springManager, springManager.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true).FirstOrDefault((global::UnityEngine.Transform transform) => transform.name == targetName));
					}
				}
			}

			private static global::System.Collections.Generic.Dictionary<string, string> GetTransformNames(SpringManager springManager, global::System.Collections.Generic.IList<global::System.Reflection.FieldInfo> members)
			{
				global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
				foreach (global::System.Reflection.FieldInfo item in members.Where((global::System.Reflection.FieldInfo member) => member.FieldType == typeof(global::UnityEngine.Transform)))
				{
					object value = item.GetValue(springManager);
					if (value != null)
					{
						bool flag = value is global::UnityEngine.Transform;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						global::UnityEngine.Transform transform = value as global::UnityEngine.Transform;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					global::UnityEngine.Transform transform2 = value as global::UnityEngine.Transform;
					dictionary[item.Name] = ((!(transform2 != null)) ? "" : transform2.name);
				}
				return dictionary;
			}
		}

		public class ParsedSpringManagerSetup
		{
			private delegate object GetterFunction(TextRecordParsing.Record record, int index);

			private global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> records;

			public global::System.Collections.Generic.IList<global::FUnit.DynamicsSetup.ParseMessage> Errors { get; private set; }

			public static ParsedSpringManagerSetup ReadSpringManagerSetupFromText(string recordText)
			{
				global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> managerRecords = GetManagerRecords(recordText);
				ParsedSpringManagerSetup parsedSpringManagerSetup;
				if (managerRecords != null)
				{
					parsedSpringManagerSetup = new ParsedSpringManagerSetup();
					parsedSpringManagerSetup.records = managerRecords;
					parsedSpringManagerSetup.Errors = new global::System.Collections.Generic.List<global::FUnit.DynamicsSetup.ParseMessage>();
				}
				else
				{
					parsedSpringManagerSetup = null;
				}
				return parsedSpringManagerSetup;
			}

			public void BuildObjects(global::UnityEngine.GameObject gameObject)
			{
				SpringManager[] componentsInChildren = gameObject.GetComponentsInChildren<SpringManager>(includeInactive: true);
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						SpringBoneSetup.DestroyUnityObject(componentsInChildren[(nint)num]);
						if (num + 1L >= componentsInChildren.Length)
						{
							break;
						}
						num++;
					}
				}
				SpringManager springManager = gameObject.AddComponent<SpringManager>();
				springManager.FindSpringBones();
				global::System.Collections.Generic.Dictionary<global::System.Type, global::FUnit.SpringManagerImporting.ParsedSpringManagerSetup.GetterFunction> typeToGetterMap = GetTypeToGetterMap();
				global::System.Reflection.FieldInfo[] fields = typeof(SpringManager).GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
				if (fields.Length < 1)
				{
					return;
				}
				long num2 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)fields.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Reflection.FieldInfo member = fields[(nint)num2];
					TextRecordParsing.Record record = records.FirstOrDefault((TextRecordParsing.Record item) => item.GetString(0) == member.Name);
					if (record != null)
					{
						global::System.Reflection.FieldInfo fieldInfo;
						object value;
						if (member.FieldType == typeof(global::UnityEngine.Transform))
						{
							string targetName = record.GetString(1);
							global::UnityEngine.Transform transform = ((!string.IsNullOrEmpty(targetName)) ? gameObject.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true).FirstOrDefault((global::UnityEngine.Transform transform2) => transform2.name == targetName) : null);
							fieldInfo = member;
							value = transform;
						}
						else
						{
							if (!typeToGetterMap.TryGetValue(member.FieldType, out var value2))
							{
								goto IL_034e;
							}
							fieldInfo = member;
							value = value2(record, 1);
						}
						fieldInfo.SetValue(springManager, value);
					}
					IL_034e:
					if (num2 + 1L >= fields.Length)
					{
						break;
					}
					num2++;
				}
			}

			private static global::System.Collections.Generic.Dictionary<global::System.Type, global::FUnit.SpringManagerImporting.ParsedSpringManagerSetup.GetterFunction> GetTypeToGetterMap()
			{
				global::System.Collections.Generic.Dictionary<global::System.Type, global::FUnit.SpringManagerImporting.ParsedSpringManagerSetup.GetterFunction> dictionary = new global::System.Collections.Generic.Dictionary<global::System.Type, global::FUnit.SpringManagerImporting.ParsedSpringManagerSetup.GetterFunction>();
				dictionary.Add(typeof(int), (TextRecordParsing.Record record, int index) => record.GetInt(index));
				dictionary.Add(typeof(float), (TextRecordParsing.Record record, int index) => record.GetFloat(index));
				dictionary.Add(typeof(bool), (TextRecordParsing.Record record, int index) => record.GetBool(index));
				dictionary.Add(typeof(global::UnityEngine.Vector3), (TextRecordParsing.Record record, int index) => record.GetVector3(index));
				return dictionary;
			}

			private static global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> GetManagerRecords(string recordText)
			{
				try
				{
					return TextRecordParsing.GetSectionRecords(TextRecordParsing.ParseRecordsFromText(recordText).ToList(), "SpringManager").ToList();
				}
				catch (global::System.Exception arg)
				{
					global::UnityEngine.Debug.LogError($"SpringBoneSetup: 元のテキストデータを読み込めませんでした！\n\n{arg}");
					return null;
				}
			}
		}

		public const string SectionTitle = "SpringManager";
	}
}
