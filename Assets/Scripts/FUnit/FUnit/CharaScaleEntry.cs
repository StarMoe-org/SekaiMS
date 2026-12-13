using System;
using System.Collections.Generic;
using System.Text;
using FUnit.GameObjectExtensions;
using FUnit.PathUtilExtensions;
using FUnit.StringQueueExtensions;
using UnityEngine;

namespace FUnit
{
	public class CharaScaleEntry
	{
		private struct TransformWithScale
		{
			public global::UnityEngine.Transform transform;

			public global::UnityEngine.Vector3 scale;

			public TransformWithScale(global::UnityEngine.Transform transform, global::UnityEngine.Vector3 scale)
			{
				this.transform = transform;
				this.scale = scale;
			}

			public override string ToString()
			{
				return string.Format("{0} : scale: {1}", transform, scale);
			}
		}

		public global::UnityEngine.Vector3 RootScale { get; set; }

		public global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Vector3> ScaleEntries { get; private set; }

		public CharaScaleEntry()
		{
			RootScale = global::UnityEngine.Vector3.one;
			ScaleEntries = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Vector3>();
		}

		public CharaScaleEntry(global::UnityEngine.Vector3 rootScale, global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Vector3> scaleEntries)
		{
			RootScale = rootScale;
			ScaleEntries = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Vector3>(scaleEntries);
		}

		public static string GetCharaScaleDatabasePath()
		{
			return ProjectPaths.GetGameSystemDirectory().AppendPath("Model/Chara/CharaScale.csv");
		}

		public static global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Vector3> BuildCharacterScaleEntries(global::UnityEngine.GameObject rootObject)
		{
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Vector3> dictionary = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Vector3>();
			global::UnityEngine.Transform transform = rootObject.transform;
			global::UnityEngine.Transform[] componentsInChildren = rootObject.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true);
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Transform transform2 = componentsInChildren[(nint)num];
					global::UnityEngine.Vector3 localScale = transform2.localScale;
					if (!(transform2 == transform))
					{
						float x = global::UnityEngine.Vector3.one.x;
						if (global::System.Math.Abs(localScale.x - x) <= 0.0001f)
						{
							float y = global::UnityEngine.Vector3.one.y;
							if (global::System.Math.Abs(localScale.y - y) <= 0.0001f)
							{
								float z = global::UnityEngine.Vector3.one.z;
								if (global::System.Math.Abs(localScale.z - z) <= 0.0001f)
								{
									goto IL_0184;
								}
							}
						}
						dictionary[transform2.name] = localScale;
					}
					IL_0184:
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				return dictionary;
			}
			return dictionary;
		}

		public void ApplyTo(global::UnityEngine.GameObject rootObject)
		{
			ApplyScaleEntries(sourceEntries: ScaleEntries, rootObject: rootObject, rootScale: RootScale);
		}

		public static void ApplyScaleEntries(global::UnityEngine.GameObject rootObject, global::UnityEngine.Vector3 rootScale, global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Vector3> sourceEntries)
		{
			global::System.Collections.Generic.List<global::FUnit.CharaScaleEntry.TransformWithScale> list = new global::System.Collections.Generic.List<global::FUnit.CharaScaleEntry.TransformWithScale>();
			global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Transform> dictionary = rootObject.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true);
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::UnityEngine.Vector3> sourceEntry in sourceEntries)
			{
				if (dictionary.TryGetValue(sourceEntry.Key, out var value) && !value.TryGetComponent<global::UnityEngine.Renderer>(out var _))
				{
					list.Add(new TransformWithScale
					{
						transform = value,
						scale = 
						{
							x = sourceEntry.Value.x,
							y = sourceEntry.Value.y,
							z = sourceEntry.Value.z
						}
					});
				}
			}
			global::UnityEngine.Transform transform = rootObject.transform;
			list.Add(new TransformWithScale
			{
				transform = transform,
				scale = 
				{
					x = rootScale.x,
					y = rootScale.y,
					z = rootScale.z
				}
			});
			foreach (TransformWithScale item in list)
			{
				item.transform.localScale = item.scale;
			}
		}

		public static global::System.Collections.Generic.IDictionary<string, global::FUnit.CharaScaleEntry> ReadProjectDatabase()
		{
			return ReadCharaEntries(TextRecordParsing.ParseRecordsFromFile(GetCharaScaleDatabasePath(), global::System.Text.Encoding.UTF8));
		}

		public static bool WriteProjectDatabase(global::System.Collections.Generic.IDictionary<string, global::FUnit.CharaScaleEntry> charaEntries)
		{
			return FileUtil.WriteAllText(text: CharaEntriesToString(charaEntries), filePath: GetCharaScaleDatabasePath());
		}

		public static global::System.Collections.Generic.IDictionary<string, global::FUnit.CharaScaleEntry> ReadCharaEntries(global::System.Collections.Generic.IList<global::FUnit.TextRecordParsing.Record> sourceRecords)
		{
			global::System.Collections.Generic.Dictionary<string, global::FUnit.CharaScaleEntry> dictionary = new global::System.Collections.Generic.Dictionary<string, global::FUnit.CharaScaleEntry>();
			foreach (TextRecordParsing.Record sourceRecord in sourceRecords)
			{
				if (sourceRecord.Count == 0)
				{
					continue;
				}
				global::System.Collections.Generic.Queue<string> queue = sourceRecord.ToQueue();
				string text = queue.Dequeue();
				if (dictionary.ContainsKey(text))
				{
					global::UnityEngine.Debug.LogWarning("重複スケール情報: " + text);
				}
				try
				{
					global::UnityEngine.Vector3 rootScale = queue.DequeueVector3();
					global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Vector3> dictionary2 = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Vector3>();
					while (queue.Count > 0 && queue.Peek().Length != 0)
					{
						string text2 = queue.Dequeue();
						global::UnityEngine.Vector3 value = queue.DequeueVector3();
						if (dictionary2.ContainsKey(text2))
						{
							global::UnityEngine.Debug.LogWarning("重複スケール情報: " + text + " " + text2);
						}
						dictionary2[text2] = value;
					}
					dictionary[text] = new CharaScaleEntry(rootScale, dictionary2);
				}
				catch (global::System.Exception arg)
				{
					global::UnityEngine.Debug.LogError($"スケール情報を読み込めません\n{sourceRecord.GetString(0)}\n\n{arg}");
				}
			}
			return dictionary;
		}

		public static string CharaEntriesToString(global::System.Collections.Generic.IDictionary<string, global::FUnit.CharaScaleEntry> charaEntries)
		{
			CSVBuilder cSVBuilder = new CSVBuilder();
			cSVBuilder.Append(new string[13]
			{
				"// Chara ID", "Root Scale X", "Root Scale Y", "Root Scale Z", "Bone Name", "Scale X", "Scale Y", "Scale Z", "Bone Name", "Scale X",
				"Scale Y", "Scale Z", "..."
			});
			cSVBuilder.AppendLine();
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::FUnit.CharaScaleEntry> charaEntry in charaEntries)
			{
				cSVBuilder.Append(charaEntry.Key);
				cSVBuilder.Append(charaEntry.Value.RootScale);
				foreach (global::System.Collections.Generic.KeyValuePair<string, global::UnityEngine.Vector3> item in charaEntry.Value.ScaleEntries)
				{
					cSVBuilder.Append(item.Key);
					cSVBuilder.Append(item.Value);
				}
				cSVBuilder.AppendLine();
			}
			return cSVBuilder.ToString();
		}
	}
}
