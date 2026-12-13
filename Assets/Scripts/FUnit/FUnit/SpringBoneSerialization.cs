using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using FUnit.GameObjectExtensions;
using FUnit.StringQueueExtensions;
using ReSekai.Decompiler;
using UnityEngine;

namespace FUnit
{
	public static class SpringBoneSerialization
	{
		public class ExportSettings
		{
			public bool ExportSpringManager { get; set; }

			public bool ExportSpringBones { get; set; }

			public bool ExportCollision { get; set; }

			public ExportSettings()
			{
				ExportSpringManager = true;
				ExportSpringBones = true;
				ExportCollision = true;
			}
		}

		public class ParsedSpringBoneSetup
		{
			private global::System.Collections.Generic.IList<global::FUnit.SpringBoneSerialization.PivotSerializer> pivotRecords;

			private global::System.Collections.Generic.IList<global::FUnit.SpringBoneSerialization.SpringBoneSerializer> springBoneRecords;

			public global::System.Collections.Generic.IList<global::FUnit.DynamicsSetup.ParseMessage> Errors { get; private set; }

			public static global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> ParseRecordsFromText(string recordText)
			{
				return (from record in TextRecordParsing.ParseRecordsFromText(recordText)
					where ((string[])record.Items).Any((string item) => !string.IsNullOrWhiteSpace(item))
					select record).ToList();
			}

			public static ParsedSpringBoneSetup ReadSpringBoneSetupFromText(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot, string recordText, global::System.Collections.Generic.IList<string> inputValidColliderNames, bool ignoreMissingBones)
			{
				int versionFromSetupRecords;
				global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> list;
				global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> sourceRecords2;
				ParsedSpringBoneSetup parsedSpringBoneSetup;
				try
				{
					global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> sourceRecords = ParseRecordsFromText(recordText);
					versionFromSetupRecords = DynamicsSetup.GetVersionFromSetupRecords(sourceRecords, out var _);
					list = TextRecordParsing.GetSectionRecords(sourceRecords, "SpringBones").ToList();
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (versionFromSetupRecords <= 3 && list.Count <= 0)
					{
						list = (from item in TextRecordParsing.GetSectionRecords(sourceRecords, null)
							where item != null
							select item).ToList();
					}
					sourceRecords2 = TextRecordParsing.GetSectionRecords(sourceRecords, "Pivots").ToList();
				}
				catch (global::System.Exception arg)
				{
					global::UnityEngine.Debug.LogError($"SpringBoneSetup: 元のテキストデータを読み込めませんでした！\n\n{arg}");
					parsedSpringBoneSetup = null;
					return parsedSpringBoneSetup;
				}
				global::System.Collections.Generic.List<global::FUnit.DynamicsSetup.ParseMessage> list2 = new global::System.Collections.Generic.List<global::FUnit.DynamicsSetup.ParseMessage>();
				global::System.Collections.Generic.IList<global::FUnit.SpringBoneSerialization.PivotSerializer> sourceRecords3 = SerializePivotRecords(sourceRecords2, list2);
				global::System.Collections.Generic.IList<global::FUnit.SpringBoneSerialization.SpringBoneSerializer> sourceRecords4 = SerializeSpringBoneRecords(versionFromSetupRecords, list, list2);
				global::System.Collections.Generic.List<string> list3 = (from item in springBoneRoot.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true)
					select item.name).Distinct().ToList();
				global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.PivotSerializer> list4 = new global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.PivotSerializer>();
				VerifyPivotRecords(sourceRecords3, list3, list4, ignoreMissingBones, list2);
				global::System.Collections.Generic.List<string> list5 = new global::System.Collections.Generic.List<string>(list3);
				list5.AddRange(list4.Select((PivotSerializer record) => record.name));
				global::System.Collections.Generic.List<string> list6 = new global::System.Collections.Generic.List<string>();
				list6.AddRange(from item in SpringColliderSetup.GetColliderTypes().SelectMany((global::System.Type type) => colliderRoot.GetComponentsInChildren(type, includeInactive: true))
					select item.name);
				if (inputValidColliderNames != null)
				{
					list6.AddRange(inputValidColliderNames);
				}
				global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.SpringBoneSerializer> validRecords = new global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.SpringBoneSerializer>();
				VerifySpringBoneRecords(sourceRecords4, list3, list5, list6, validRecords, out var hasMissingColliders, ignoreMissingBones, list2);
				if (hasMissingColliders)
				{
					global::UnityEngine.Debug.LogWarning("スプリングボーンセットアップ：一部のコライダーが見つかりません");
				}
				parsedSpringBoneSetup = new ParsedSpringBoneSetup();
				parsedSpringBoneSetup.pivotRecords = list4;
				parsedSpringBoneSetup.springBoneRecords = validRecords;
				parsedSpringBoneSetup.Errors = list2;
				return parsedSpringBoneSetup;
			}

			public void BuildObjects(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot, global::System.Collections.Generic.IList<string> requiredBones, SpringBoneSetup.JsonSerializer boneJsonInfo)
			{
				SpringManagerImporting.SpringManagerProperties springManagerProperties = SpringManagerImporting.SpringManagerProperties.FromSpringManager(springBoneRoot.GetComponent<SpringManager>());
				SpringBoneSetup.DestroySpringManagersAndBones(springBoneRoot);
				if (requiredBones != null)
				{
					FilterBoneRecordsByRequiredBonesAndCreateUnrecordedBones(springBoneRoot, requiredBones);
				}
				global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> transforms = springBoneRoot.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true);
				foreach (PivotSerializer pivotRecord in pivotRecords)
				{
					BuildPivotFromSerializer(transforms, pivotRecord);
				}
				global::System.Collections.Generic.Dictionary<string, string> oldBoneJsonInfos = boneJsonInfo?.ToDictionary();
				SpringBoneSetupMaps setupMaps = SpringBoneSetupMaps.Build(springBoneRoot, colliderRoot);
				foreach (SpringBoneSerializer springBoneRecord in springBoneRecords)
				{
					bool flag = springBoneRecord.BuildSpringBone(setupMaps, springBoneRoot.transform, oldBoneJsonInfos);
				}
				SpringManager springManager = springBoneRoot.AddComponent<SpringManager>();
				springManagerProperties?.ApplyToSpringManager(springManager);
				SpringBoneSetup.FindAndAssignSpringBones(springManager);
			}

			public void UpdateExistingObjects(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot, bool addNewObjects = true)
			{
				foreach (PivotSerializer pivotRecord in pivotRecords)
				{
					global::UnityEngine.Transform transform = FindTransformByNameAndParent(springBoneRoot, pivotRecord.name, pivotRecord.parentName);
					if (transform != null)
					{
						transform.localEulerAngles = transform.eulerAngles;
					}
				}
				SpringBone[] componentsInChildren = springBoneRoot.GetComponentsInChildren<SpringBone>();
				SpringBoneSetupMaps setupMaps = SpringBoneSetupMaps.Build(springBoneRoot, colliderRoot);
				foreach (SpringBoneSerializer record in springBoneRecords)
				{
					SpringBone springBone = componentsInChildren.FirstOrDefault((SpringBone bone) => bone.name == record.GetBoneName());
					if (springBone != null)
					{
						bool flag = record.UpdateExistingSpringBone(springBone, setupMaps, springBoneRoot.transform);
					}
					else if (addNewObjects)
					{
						bool flag2 = record.BuildSpringBone(setupMaps, springBoneRoot.transform);
					}
				}
				if (springBoneRoot.TryGetComponent<SpringManager>(out var component))
				{
					SpringBoneSetup.FindAndAssignSpringBones(component);
				}
			}

			private static global::UnityEngine.Transform FindTransformByNameAndParent(global::UnityEngine.GameObject rootObject, string name, string parentName)
			{
				global::System.Collections.Generic.IEnumerator<global::UnityEngine.Transform> enumerator = rootObject.FindChildrenByName(new string[1] { parentName }).GetEnumerator();
				global::UnityEngine.Transform transform;
				global::System.Exception ex2;
				try
				{
					while (enumerator.MoveNext())
					{
						global::UnityEngine.Transform parent = enumerator.Current;
						transform = (from index in global::System.Linq.Enumerable.Range(0, parent.childCount)
							select parent.GetChild(index)).FirstOrDefault((global::UnityEngine.Transform child) => child.name == name);
						if (transform != null)
						{
							goto IL_018c;
						}
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_01c2;
				}
				ex2 = null;
				IL_01c2:
				if (enumerator != null)
				{
					transform = null;
					goto IL_01e4;
				}
				transform = null;
				goto IL_01f3;
				IL_018c:
				if (enumerator != null)
				{
					ex2 = null;
					goto IL_01e4;
				}
				ex2 = null;
				IL_01f3:
				if (ex2 == null)
				{
					return transform;
				}
				throw ex2;
				IL_01e4:
				enumerator.Dispose();
				goto IL_01f3;
			}

			private void FilterBoneRecordsByRequiredBonesAndCreateUnrecordedBones(global::UnityEngine.GameObject springBoneRoot, global::System.Collections.Generic.IList<string> requiredBones)
			{
				SpringBoneSerializer[] array = springBoneRecords.Where((SpringBoneSerializer record) => requiredBones.Contains(record.GetBoneName())).ToArray();
				foreach (global::UnityEngine.GameObject itemLocal2 in from boneName in global::System.Linq.Enumerable.Except(first: requiredBones, second: array.Select((SpringBoneSerializer record) => record.GetBoneName()))
					select springBoneRoot.FindChildByName(boneName) into item
					where item != null
					select item.gameObject)
				{
					global::UnityEngine.GameObject gameObject = SpringBoneSetup.CreateSpringPivotNode(itemLocal2.AddComponent<SpringBone>());
				}
				foreach (SpringBoneSerializer item2 in springBoneRecords.Except(array))
				{
					global::UnityEngine.Debug.LogWarning(item2.GetBoneName() + "\nボーンリストにないので作成しません");
				}
				springBoneRecords = array;
			}
		}

		public class SpringBoneSetupMaps
		{
			public global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> allChildren;

			public global::System.Collections.Generic.IDictionary<string, global::FUnit.SpringSphereCollider> sphereColliders;

			public global::System.Collections.Generic.IDictionary<string, global::FUnit.SpringCapsuleCollider> capsuleColliders;

			public global::System.Collections.Generic.IDictionary<string, global::FUnit.SpringPanelCollider> panelColliders;

			public static SpringBoneSetupMaps Build(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot)
			{
				SpringBoneSetupMaps springBoneSetupMaps = new SpringBoneSetupMaps();
				springBoneSetupMaps.allChildren = springBoneRoot.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true);
				springBoneSetupMaps.sphereColliders = colliderRoot.BuildNameToComponentMap<SpringSphereCollider>(includeInactive: true);
				springBoneSetupMaps.capsuleColliders = colliderRoot.BuildNameToComponentMap<SpringCapsuleCollider>(includeInactive: true);
				springBoneSetupMaps.panelColliders = colliderRoot.BuildNameToComponentMap<SpringPanelCollider>(includeInactive: true);
				return springBoneSetupMaps;
			}
		}

		internal class PivotSerializer
		{
			public readonly string name;

			public readonly string parentName;

			public readonly global::UnityEngine.Vector3 eulerAngles;

			public PivotSerializer()
			{
				name = "";
				parentName = "";
				eulerAngles = default;
			}

			public PivotSerializer(string name, string parentName, global::UnityEngine.Vector3 eulerAngles)
			{
				this.name = name;
				this.parentName = parentName;
				this.eulerAngles = eulerAngles;
			}
		}

		[global::System.Diagnostics.DebuggerDisplayAttribute("{GetBoneName()}")]
		public class SpringBoneSerializer
		{
			[global::System.Diagnostics.DebuggerDisplayAttribute("{Name} = {Value}")]
			public class Field
			{
				public enum ArrayType
				{
					None,
					LengthPrefixed,
					ReadToEnd
				}

				public string Name { get; set; }

				public global::System.Type FieldType { get; }

				public ArrayType ContainerType { get; }

				public object Value { get; set; }

				public object[] Array { get; set; }

				private static global::System.Reflection.FieldInfo GetFieldInfo<T>(string fieldName)
				{
					global::System.Reflection.FieldInfo[] fields = typeof(T).GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
					string actualFieldName = fieldName.Split(".".ToCharArray()).Last();
					return fields.FirstOrDefault((global::System.Reflection.FieldInfo member) => member.Name == actualFieldName);
				}

				public static Field FromValue<T>(string name, T value)
				{
					//IL_0026: Expected Obj, but got VT
					return new Field(name, typeof(T), ArrayType.None, value);
				}

				public static Field FromArray<T>(ArrayType arrayType, string name, global::System.Collections.Generic.IList<T> items)
				{
					return new Field(name, typeof(T), arrayType, null, items.Cast<object>().ToArray());
				}

				public static Field FromObjectField<T>(T sourceObject, string name)
				{
					global::System.Reflection.FieldInfo fieldInfo = GetFieldInfo<T>(name);
					if (!(fieldInfo == null))
					{
						return new Field(name, fieldInfo.FieldType, ArrayType.None, (sourceObject != null) ? fieldInfo.GetValue(sourceObject) : null);
					}
					global::UnityEngine.Debug.LogError(name);
					throw new global::System.ArgumentException($"オブジェクト情報を取得出来ませんでした: {sourceObject} {name}");
				}

				private Field(string name, global::System.Type fieldType, ArrayType containerType, object value, global::System.Collections.Generic.IList<object> arrayItems = null)
				{
					Name = name;
					FieldType = fieldType;
					Value = value;
					ContainerType = containerType;
					object[] array = arrayItems?.ToArray();
					if (array == null)
					{
						array = System.Array.Empty<object>();
					}
					Array = array;
				}
			}

			internal class VersionedField
			{
				internal readonly int minVersion;

				private readonly int maxVersion;

				public Field Field { get; }

				public VersionedField(Field field, int minVersion = 0, int maxVersion = 14)
				{
					Field = field;
					this.minVersion = minVersion;
					this.maxVersion = maxVersion;
				}

				public bool DoesVersionMatch(int version)
				{
					if (minVersion > version)
					{
						return false;
					}
					return maxVersion >= version;
				}
			}

			private int version;

			private global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.SpringBoneSerializer.Field> fields = new global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.SpringBoneSerializer.Field>();

			public static SpringBoneSerializer ParseFromQueue(int version, global::System.Collections.Generic.Queue<string> sourceItems)
			{
				string arg = ((sourceItems.Count < 1) ? "<No Name>" : sourceItems.Peek());
				global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.SpringBoneSerializer.Field> list = CreateFields(version);
				int count = list.Count;
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						Field field = list[num];
						try
						{
							switch (field.ContainerType)
							{
							case Field.ArrayType.ReadToEnd:
								field.Array = sourceItems.DequeueArray(field.FieldType, sourceItems.Count);
								break;
							case Field.ArrayType.LengthPrefixed:
								field.Array = global::FUnit.StringQueueExtensions.ObjectBuilder.DequeueArray(itemCount: sourceItems.DequeueInt(), queue: sourceItems, elementType: field.FieldType);
								break;
							case Field.ArrayType.None:
								field.Value = sourceItems.DequeueObject(field.FieldType);
								break;
							}
						}
						catch (global::System.Exception arg2)
						{
							global::UnityEngine.Debug.LogError($"ParseFromQueue failed : {arg} : {field.Name}\n\n{arg2}");
						}
						if (count == num + 1)
						{
							break;
						}
						num++;
					}
				}
				SpringBoneSerializer springBoneSerializer = new SpringBoneSerializer();
				springBoneSerializer.version = version;
				springBoneSerializer.fields = list;
				return springBoneSerializer;
			}

			public static SpringBoneSerializer BuildFromBone(int version, SpringBone bone)
			{
				global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.SpringBoneSerializer.Field> list = CreateFields(version, bone);
				SpringBoneSerializer springBoneSerializer = new SpringBoneSerializer();
				springBoneSerializer.version = version;
				springBoneSerializer.fields = list;
				return springBoneSerializer;
			}

			public void AppendToCSVBuilder(CSVBuilder builder)
			{
				foreach (Field field in fields)
				{
					switch (field.ContainerType)
					{
					case Field.ArrayType.ReadToEnd:
					{
						object[] array2 = field.Array;
						int num2 = array2.Length;
						if (num2 < 1)
						{
							break;
						}
						long num3 = 0L;
						uint num4 = (uint)num2;
						while (true)
						{
							if ((uint)num3 >= num4)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (builder == null)
							{
								throw new global::System.NullReferenceException();
							}
							builder.Append(array2[(nint)num3]);
							int num5 = array2.Length;
							if (num3 + 1L >= num5)
							{
								break;
							}
							num3++;
							num4 = (uint)num5;
						}
						break;
					}
					case Field.ArrayType.LengthPrefixed:
					{
						object[] array = field.Array;
						builder.Append(array.Length);
						if (array.Length < 1)
						{
							break;
						}
						long num = 0L;
						while (true)
						{
							builder.Append(array[(nint)num]);
							if (num + 1L >= array.Length)
							{
								break;
							}
							num++;
						}
						break;
					}
					case Field.ArrayType.None:
						builder.Append(field.Value);
						break;
					}
				}
			}

			public string GetBoneName()
			{
				return GetValue<string>("boneName");
			}

			public string GetPivotName()
			{
				return GetValue<string>("pivotName");
			}

			public string[] GetColliderNames()
			{
				return GetArray<string>("colliderNames");
			}

			public bool BuildSpringBone(SpringBoneSetupMaps setupMaps, global::UnityEngine.Transform rootTransform = null, global::System.Collections.Generic.Dictionary<string, string> oldBoneJsonInfos = null)
			{
				string boneName = GetBoneName();
				if (setupMaps.allChildren.TryGetValue(boneName, out var value))
				{
					return UpdateExistingSpringBone(value.gameObject.AddComponent<SpringBone>(), setupMaps, rootTransform, oldBoneJsonInfos);
				}
				global::UnityEngine.Debug.LogError("ボーンが見つかりません: " + boneName);
				return false;
			}

			public bool UpdateExistingSpringBone(SpringBone springBone, SpringBoneSetupMaps setupMaps, global::UnityEngine.Transform rootTransform = null, global::System.Collections.Generic.Dictionary<string, string> oldBoneJsonInfos = null)
			{
				bool flag = springBone == null;
				if (!flag)
				{
					if (oldBoneJsonInfos != null && oldBoneJsonInfos.TryGetValue(springBone.transform.GetPath(rootTransform), out var value))
					{
						global::UnityEngine.JsonUtility.FromJsonOverwrite(value, springBone);
					}
					int num = version;
					float value2 = GetValue<float>("strength");
					float damping;
					if (num < 10)
					{
						float value3 = GetValue<float>("damping");
						springBone.strength = value2 + GetValue<float>("angularStiffness");
						damping = value3 / ((float)global::System.Math.Sqrt(value2) * 0.01704188f + 0.0293538f);
					}
					else
					{
						springBone.strength = value2;
						damping = GetValue<float>("damping");
					}
					springBone.damping = damping;
					Field field = GetField("gravity");
					if (field.FieldType == typeof(global::UnityEngine.Vector3))
					{
						object value4 = field.Value;
						if (value4 == null)
						{
							throw new global::System.NullReferenceException();
						}
						float num2 = (springBone.gravity = ((global::UnityEngine.Vector3)value4).y);
						if (version <= 9)
						{
							springBone.gravity = -(num2 + -10f);
						}
					}
					else if (field.FieldType == typeof(float))
					{
						object value5 = field.Value;
						if (value5 == null)
						{
							throw new global::System.NullReferenceException();
						}
						springBone.gravity = (float)value5;
					}
					springBone.windInfluence = GetValue<float>("windInfluence");
					springBone.tailMarker = GetNode(setupMaps, "tailMarker");
					springBone.bounce = GetValue<float>("bounce");
					springBone.rootPositionBoost = GetValue<float>("rootPositionBoost");
					springBone.rootRotationBoost = GetValue<float>("rootRotationBoost");
					AngleLimits angleLimits = new AngleLimits();
					angleLimits.active = GetValue<bool>("yAngleLimits.active");
					angleLimits.min = GetValue<float>("yAngleLimits.min");
					angleLimits.max = GetValue<float>("yAngleLimits.max");
					springBone.yAngleLimits = angleLimits;
					AngleLimits yAngleLimits = springBone.yAngleLimits;
					float min = yAngleLimits.min;
					float num3 = global::ReSekai.Decompiler.NativeImports.cosf(min * ((float)3.141592653589793 / 180f));
					float max = yAngleLimits.max;
					float cosMin;
					if (!(num3 < -1f))
					{
						float num4 = 1f;
						float num5 = num3;
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						cosMin = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
					}
					else
					{
						cosMin = -1f;
					}
					yAngleLimits.cosMin = cosMin;
					float num8 = global::ReSekai.Decompiler.NativeImports.cosf(max * ((float)3.141592653589793 / 180f));
					float cosMax;
					if (!(num8 < -1f))
					{
						float num9 = 1f;
						float num10 = num8;
						uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
						cosMax = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
					}
					else
					{
						cosMax = -1f;
					}
					yAngleLimits.cosMax = cosMax;
					yAngleLimits.bothLimitsAreZero = min > -0.0001f && max < 0.0001f;
					AngleLimits angleLimits2 = new AngleLimits();
					angleLimits2.active = GetValue<bool>("zAngleLimits.active");
					angleLimits2.min = GetValue<float>("zAngleLimits.min");
					angleLimits2.max = GetValue<float>("zAngleLimits.max");
					springBone.zAngleLimits = angleLimits2;
					AngleLimits zAngleLimits = springBone.zAngleLimits;
					float min2 = zAngleLimits.min;
					float num13 = global::ReSekai.Decompiler.NativeImports.cosf(min2 * ((float)3.141592653589793 / 180f));
					float max2 = zAngleLimits.max;
					float cosMin2;
					if (!(num13 < -1f))
					{
						float num14 = 1f;
						float num15 = num13;
						uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
						uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
						cosMin2 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
					}
					else
					{
						cosMin2 = -1f;
					}
					zAngleLimits.cosMin = cosMin2;
					float num18 = global::ReSekai.Decompiler.NativeImports.cosf(max2 * ((float)3.141592653589793 / 180f));
					float cosMax2;
					if (!(num18 < -1f))
					{
						float num19 = 1f;
						float num20 = num18;
						uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
						uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
						cosMax2 = ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 < num19)) ? num19 : num20))))));
					}
					else
					{
						cosMax2 = -1f;
					}
					zAngleLimits.cosMax = cosMax2;
					zAngleLimits.bothLimitsAreZero = min2 > -0.0001f && max2 < 0.0001f;
					springBone.radius = GetValue<float>("radius");
					string pivotName = GetPivotName();
					global::UnityEngine.Transform transform;
					global::UnityEngine.Transform value6;
					if (pivotName.Length < 1)
					{
						transform = null;
					}
					else if (setupMaps.allChildren.TryGetValue(pivotName, out value6))
					{
						transform = value6;
					}
					else
					{
						global::UnityEngine.Debug.LogError("Pivotオブジェクトが見つかりません: " + pivotName);
						transform = value6;
					}
					bool flag2 = transform == null;
					global::UnityEngine.Transform transform2 = springBone.transform;
					if (flag2)
					{
						transform = transform2.parent;
						if (!(transform != null))
						{
							transform = springBone.transform;
						}
					}
					else
					{
						global::System.Collections.Generic.IList<global::UnityEngine.Transform> allBones = transform2.root.gameObject.GetAllBones();
						if ((bool)transform.GetComponent<SpringBonePivot>() && SpringBoneSetup.IsPivotProbablySafeToDestroy(transform, allBones))
						{
							transform.position = springBone.transform.position;
						}
					}
					springBone.pivotNode = transform;
					string[] colliderNames = GetColliderNames();
					springBone.sphereColliders = (from name in colliderNames
						where setupMaps.sphereColliders.ContainsKey(name)
						select setupMaps.sphereColliders[name]).ToArray();
					springBone.capsuleColliders = (from name in colliderNames
						where setupMaps.capsuleColliders.ContainsKey(name)
						select setupMaps.capsuleColliders[name]).ToArray();
					springBone.panelColliders = (from name in colliderNames
						where setupMaps.panelColliders.ContainsKey(name)
						select setupMaps.panelColliders[name]).ToArray();
				}
				return !flag;
			}

			private static float ComputeOldCriticalDampingDragForce(float stiffnessForce)
			{
				return (float)global::System.Math.Sqrt(stiffnessForce) * 0.01704188f + 0.0293538f;
			}

			private static float GetDamping(float stiffnessForce, float dragForce)
			{
				return dragForce / ((float)global::System.Math.Sqrt(stiffnessForce) * 0.01704188f + 0.0293538f);
			}

			private static global::System.Collections.Generic.IList<string> GetComponentNames<T>(global::System.Collections.Generic.IList<T> components) where T : global::UnityEngine.Component
			{
				if (components != null)
				{
					return (from component in components
						where component != null
						select component.name).ToArray();
				}
				return global::System.Array.Empty<string>();
			}

			private static global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.SpringBoneSerializer.Field> CreateFields(int version, SpringBone bone = null)
			{
				string value;
				float num;
				string value2;
				string value3;
				if (bone != null)
				{
					value = bone.name;
					num = bone.gravity;
					value2 = ((!(bone.tailMarker != null)) ? "" : bone.tailMarker.name);
					value3 = ((bone.pivotNode != null) ? bone.pivotNode.name : "");
				}
				else
				{
					value2 = "";
					num = 0f;
					value = "";
					value3 = "";
				}
				AngleLimits sourceObject = ((bone != null) ? bone.yAngleLimits : null);
				AngleLimits sourceObject2 = ((bone != null) ? bone.zAngleLimits : null);
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
				if (bone != null)
				{
					list.AddRange(GetComponentNames(bone.sphereColliders));
					list.AddRange(GetComponentNames(bone.capsuleColliders));
					list.AddRange(GetComponentNames(bone.panelColliders));
					list = list.Distinct().ToList();
				}
				return (from item in new VersionedField[22]
					{
						new VersionedField(Field.FromValue("boneName", value)),
						new VersionedField(Field.FromObjectField(bone, "radius")),
						new VersionedField(Field.FromObjectField(bone, "strength")),
						new VersionedField(Field.FromObjectField(bone, "damping")),
						new VersionedField(Field.FromValue("gravity", new global::UnityEngine.Vector3
						{
							y = -num
						}), 0, 9),
						new VersionedField(Field.FromValue("gravity", num), 10),
						new VersionedField(Field.FromObjectField(bone, "windInfluence")),
						new VersionedField(Field.FromValue("tailMarker", value2), 11),
						new VersionedField(Field.FromObjectField(bone, "bounce"), 12),
						new VersionedField(Field.FromValue("rootBone", ""), 12, 12),
						new VersionedField(Field.FromObjectField(bone, "rootPositionBoost"), 12),
						new VersionedField(Field.FromObjectField(bone, "rootRotationBoost"), 12),
						new VersionedField(Field.FromValue("pivotName", value3)),
						new VersionedField(Field.FromObjectField(sourceObject, "yAngleLimits.active")),
						new VersionedField(Field.FromObjectField(sourceObject, "yAngleLimits.min")),
						new VersionedField(Field.FromObjectField(sourceObject, "yAngleLimits.max")),
						new VersionedField(Field.FromObjectField(sourceObject2, "zAngleLimits.active")),
						new VersionedField(Field.FromObjectField(sourceObject2, "zAngleLimits.min")),
						new VersionedField(Field.FromObjectField(sourceObject2, "zAngleLimits.max")),
						new VersionedField(Field.FromValue("angularStiffness", 0f), 0, 9),
						new VersionedField(Field.FromArray(Field.ArrayType.LengthPrefixed, "lengthLimits", global::System.Array.Empty<string>()), 0, 9),
						new VersionedField(Field.FromArray(Field.ArrayType.ReadToEnd, "colliderNames", list))
					}.Where((VersionedField item) =>
					{
						int num2 = version;
						return item.minVersion <= num2 && item.DoesVersionMatch(num2);
					})
					select item.Field).ToList();
			}

			private T GetValue<T>(string fieldName)
			{
				Field field = fields.FirstOrDefault((Field item) => item.Name == fieldName && item.FieldType == typeof(T) && item.ContainerType == Field.ArrayType.None);
				T val;
				if (field == null)
				{
					val = default;
				}
				else
				{
					object value = field.Value;
					if (value != null)
					{
						val = (T)((value is T) ? value : null);
						if (val == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						val = default;
					}
				}
				return val;
			}

			private Field GetField(string fieldName)
			{
				return fields.FirstOrDefault((Field item) => item.Name == fieldName);
			}

			private T[] GetArray<T>(string fieldName)
			{
				Field field = fields.FirstOrDefault((Field item) => item.Name == fieldName && item.FieldType == typeof(T) && item.ContainerType != Field.ArrayType.None);
				if (field != null)
				{
					return field.Array.Cast<T>().ToArray();
				}
				return global::System.Array.Empty<T>();
			}

			private global::UnityEngine.Transform GetNode(SpringBoneSetupMaps setupMaps, string fieldName)
			{
				string value = GetValue<string>(fieldName);
				if (string.IsNullOrEmpty(value))
				{
					return null;
				}
				if (setupMaps.allChildren.TryGetValue(value, out var value2))
				{
					return value2;
				}
				global::UnityEngine.Debug.LogError("ノードが見つかりません: " + value);
				return value2;
			}
		}

		private const int CurrentVersion = 14;

		public static string BuildDynamicsSetupString(global::UnityEngine.GameObject rootObject, ExportSettings exportSettings = null)
		{
			ExportSettings exportSettings2 = ((exportSettings == null) ? new ExportSettings() : exportSettings);
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append("version,");
			global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append(14);
			global::System.Text.StringBuilder stringBuilder4 = stringBuilder.AppendLine();
			if (exportSettings2.ExportSpringManager)
			{
				global::System.Text.StringBuilder stringBuilder5 = stringBuilder.Append(SpringManagerExporting.BuildSpringManagerSetupString(rootObject.GetComponent<SpringManager>()));
			}
			if (exportSettings2.ExportSpringBones)
			{
				global::System.Text.StringBuilder stringBuilder6 = stringBuilder.Append(BuildSpringBoneSetupString(rootObject));
			}
			if (exportSettings2.ExportCollision)
			{
				global::System.Text.StringBuilder stringBuilder7 = stringBuilder.Append(SpringColliderSerialization.BuildCollisionSetupString(rootObject));
			}
			return stringBuilder.ToString();
		}

		private static string BuildSpringBoneSetupString(global::UnityEngine.GameObject rootObject)
		{
			CSVBuilder cSVBuilder = new CSVBuilder();
			SpringBone[] componentsInChildren = rootObject.GetComponentsInChildren<SpringBone>(includeInactive: true);
			AppendSpringBones(cSVBuilder, componentsInChildren);
			AppendPivots(cSVBuilder, componentsInChildren);
			return cSVBuilder.ToString();
			static void AppendPivots(CSVBuilder builder, global::System.Collections.Generic.IList<global::FUnit.SpringBone> springBones)
			{
				int count = springBones.Count;
				global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> hashSet = new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>();
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						SpringBone springBone = springBones[num];
						global::UnityEngine.Transform pivotNode = springBone.pivotNode;
						if (pivotNode != null && pivotNode != springBone.transform.parent && pivotNode.parent != null)
						{
							bool flag = hashSet.Add(pivotNode);
						}
						if (num + 1 == count)
						{
							break;
						}
						num++;
					}
				}
				if (hashSet.Count == 0)
				{
					return;
				}
				string[] list = new string[5] { "// PivotName", "ParentName", "local rotation x", "y", "z" };
				builder.AppendLine();
				builder.AppendLine("[Pivots]");
				builder.AppendLine(list);
				foreach (global::UnityEngine.Transform item in hashSet)
				{
					builder.Append(PivotToSerializer(item));
					builder.AppendLine();
				}
			}
			static void AppendSpringBones(CSVBuilder builder, global::System.Collections.Generic.ICollection<global::FUnit.SpringBone> springBones)
			{
				if (springBones.Count == 0)
				{
					return;
				}
				string[] list = new string[18]
				{
					"// bone", "radius", "strength", "damping", "gravity", "wind influence", "tail marker", "bounce", "position boost", "rotation boost",
					"pivot node", "use y angle limit", "y angle min", "y angle max", "use z angle limit", "z angle min", "z angle max", "collider x N"
				};
				builder.AppendLine();
				builder.AppendLine("[SpringBones]");
				builder.AppendLine(list);
				foreach (SpringBone springBone2 in springBones)
				{
					SpringBoneSerializer.BuildFromBone(14, springBone2).AppendToCSVBuilder(builder);
					builder.AppendLine();
				}
			}
			static PivotSerializer PivotToSerializer(global::UnityEngine.Transform sourcePivot)
			{
				global::UnityEngine.Transform parent = sourcePivot.parent;
				return new PivotSerializer(sourcePivot.name, (!(parent != null)) ? "" : parent.name, sourcePivot.localEulerAngles);
			}
		}

		private static global::System.Collections.Generic.IList<global::FUnit.SpringBoneSerialization.PivotSerializer> SerializePivotRecords(global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> sourceRecords, global::System.Collections.Generic.ICollection<global::FUnit.DynamicsSetup.ParseMessage> errorRecords)
		{
			TextRecordParsing.Record[] array = sourceRecords.ToArray();
			global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.PivotSerializer> list = new global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.PivotSerializer>(array.Length);
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					string[] sourceItems = (string[])array[(nint)num].Items;
					DynamicsSetup.ParseMessage error = null;
					PivotSerializer pivotSerializer = DynamicsSetup.SerializeObjectFromStrings<PivotSerializer>(sourceItems, null, ref error);
					if (pivotSerializer != null)
					{
						list.Add(pivotSerializer);
					}
					else
					{
						errorRecords.Add(error);
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return list;
			}
			return list;
		}

		private static global::System.Collections.Generic.IList<global::FUnit.SpringBoneSerialization.SpringBoneSerializer> SerializeSpringBoneRecords(int sourceVersion, global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> sourceRecords, global::System.Collections.Generic.ICollection<global::FUnit.DynamicsSetup.ParseMessage> errorRecords)
		{
			TextRecordParsing.Record[] array = sourceRecords.ToArray();
			global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.SpringBoneSerializer> list = new global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.SpringBoneSerializer>(array.Length);
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					TextRecordParsing.Record record = array[(nint)num];
					global::System.Collections.Generic.Queue<string> sourceItems = record.ToQueue();
					SpringBoneSerializer springBoneSerializer;
					DynamicsSetup.ParseMessage item;
					try
					{
						springBoneSerializer = SpringBoneSerializer.ParseFromQueue(sourceVersion, sourceItems);
					}
					catch (global::System.Exception ex)
					{
						item = new DynamicsSetup.ParseMessage("Error building SpringBoneSerializer", (string[])record.Items, ex.ToString());
						goto IL_012b;
					}
					if (springBoneSerializer != null)
					{
						list.Add(springBoneSerializer);
					}
					else
					{
						item = null;
						goto IL_012b;
					}
					IL_013e:
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
					continue;
					IL_012b:
					errorRecords.Add(item);
					goto IL_013e;
				}
			}
			return list;
		}

		private static void VerifyPivotRecords(global::System.Collections.Generic.IList<global::FUnit.SpringBoneSerialization.PivotSerializer> sourceRecords, global::System.Collections.Generic.IList<string> validParentNames, global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.PivotSerializer> validRecords, bool ignoreMissing, global::System.Collections.Generic.ICollection<global::FUnit.DynamicsSetup.ParseMessage> errors)
		{
			PivotSerializer[] array = sourceRecords.ToArray();
			string[] source = validParentNames.ToArray();
			global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.PivotSerializer> list = new global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.PivotSerializer>(array.Length);
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					PivotSerializer pivotSerializer = array[(nint)num];
					DynamicsSetup.ParseMessage parseMessage = ((pivotSerializer.name.Length == 0) ? new DynamicsSetup.ParseMessage("名前が指定されていない基点オブジェクトがあります") : null);
					string parentName = pivotSerializer.parentName;
					if (parentName.Length == 0)
					{
						parseMessage = new DynamicsSetup.ParseMessage(pivotSerializer.name + " : 親名が指定されていません");
					}
					bool flag = source.Contains(parentName);
					if (!flag && !ignoreMissing)
					{
						parseMessage = new DynamicsSetup.ParseMessage(pivotSerializer.name + " : 親が見つかりません: " + parentName);
					}
					if (parseMessage == null && flag)
					{
						list.Add(pivotSerializer);
						if (parseMessage != null)
						{
							goto IL_0263;
						}
					}
					else if (parseMessage != null)
					{
						goto IL_0263;
					}
					IL_0276:
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
					continue;
					IL_0263:
					errors.Add(parseMessage);
					goto IL_0276;
				}
				validRecords.AddRange(list);
			}
			else
			{
				validRecords.AddRange(list);
			}
		}

		private static void VerifySpringBoneRecords(global::System.Collections.Generic.IList<global::FUnit.SpringBoneSerialization.SpringBoneSerializer> sourceRecords, global::System.Collections.Generic.IList<string> validBoneNames, global::System.Collections.Generic.IList<string> validPivotNames, global::System.Collections.Generic.IList<string> validColliderNames, global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.SpringBoneSerializer> validRecords, out bool hasMissingColliders, bool ignoreMissingBones, global::System.Collections.Generic.ICollection<global::FUnit.DynamicsSetup.ParseMessage> errors)
		{
			hasMissingColliders = false;
			SpringBoneSerializer[] array = sourceRecords.ToArray();
			string[] source = validBoneNames.ToArray();
			string[] source2 = validPivotNames.ToArray();
			global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.SpringBoneSerializer> list = new global::System.Collections.Generic.List<global::FUnit.SpringBoneSerialization.SpringBoneSerializer>(array.Length);
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				bool flag = false;
				while (true)
				{
					SpringBoneSerializer springBoneSerializer = array[(nint)num];
					string boneName = springBoneSerializer.GetBoneName();
					DynamicsSetup.ParseMessage parseMessage = ((boneName.Length == 0) ? new DynamicsSetup.ParseMessage("名前が指定されていない基点オブジェクトがあります") : null);
					bool flag2 = source.Contains(boneName);
					if (flag2)
					{
						string pivotName = springBoneSerializer.GetPivotName();
						bool flag3;
						if (pivotName.Length != 0)
						{
							if (source2.Contains(pivotName))
							{
								flag3 = flag || flag2;
							}
							else
							{
								parseMessage = new DynamicsSetup.ParseMessage(boneName + " : 基点オブジェクトが見つかりません: " + pivotName);
								flag3 = flag || flag2;
							}
						}
						else
						{
							parseMessage = new DynamicsSetup.ParseMessage(boneName + " : 基点名が指定されていません");
							flag3 = true;
						}
						string[] array2 = (from name in springBoneSerializer.GetColliderNames()
							where !string.IsNullOrWhiteSpace(name) && !validColliderNames.Contains(name)
							select name).ToArray();
						if (array2.Length >= 1)
						{
							hasMissingColliders = true;
							global::UnityEngine.Debug.LogWarning(boneName + " : コライダーが見つかりません:\n" + string.Join(" ", array2.ToArray()));
						}
						if (parseMessage == null && flag3)
						{
							list.Add(springBoneSerializer);
						}
						else if (parseMessage != null)
						{
							errors.Add(parseMessage);
						}
					}
					else
					{
						if (!ignoreMissingBones)
						{
							parseMessage = new DynamicsSetup.ParseMessage(boneName + " : オブジェくトが見つかりません");
						}
						if (parseMessage != null)
						{
							errors.Add(parseMessage);
						}
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					ulong num3 = (uint)(num2 + 1);
					int num4 = num2 + 1;
					flag = flag || flag2;
					num2 = num4;
					num = (long)num3;
				}
				validRecords.AddRange(list);
			}
			else
			{
				validRecords.AddRange(list);
			}
		}

		private static global::UnityEngine.Transform FindChildByName(global::UnityEngine.Transform parent, string name)
		{
			global::UnityEngine.Transform transform;
			if (parent.childCount >= 1)
			{
				int num = 0;
				while (true)
				{
					transform = parent.GetChild(num);
					if (transform.name.Equals(name, global::System.StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
					if (num + 1 < parent.childCount)
					{
						num++;
						continue;
					}
					transform = null;
					break;
				}
			}
			else
			{
				transform = null;
			}
			return transform;
		}

		private static void BuildPivotFromSerializer(global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> transforms, PivotSerializer serializer)
		{
			if (transforms.TryGetValue(serializer.parentName, out var value))
			{
				global::UnityEngine.Transform transform = FindChildByName(value, serializer.name);
				if (transform == null)
				{
					transform = new global::UnityEngine.GameObject(serializer.name, typeof(SpringBonePivot)).transform;
					transform.parent = value;
				}
				transform.localScale = global::UnityEngine.Vector3.one;
				transform.localEulerAngles = serializer.eulerAngles;
				transform.localPosition = global::UnityEngine.Vector3.zero;
			}
		}
	}
}
