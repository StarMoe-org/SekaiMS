using System;
using System.Collections.Generic;
using System.Linq;
using FUnit.StringQueueExtensions;
using UnityEngine;

namespace FUnit
{
	public class DynamicsSetup
	{
		public static class Version
		{
			public const int Unknown = -1;

			public const int SpringBonesOnly = 3;

			public const int BonesAndColliders = 4;

			public const int SpringBoneNewDamping = 10;

			public const int TailMarkerField = 11;

			public const int RotationBoostAndBounce = 12;

			public const int RootBoneInManager = 13;

			public const int CollideWithOtherCharacters = 14;

			public const int NewestVersion = 14;
		}

		public class ImportSettings
		{
			public bool ImportSpringManager { get; set; }

			public bool ImportSpringBones { get; set; }

			public bool ImportCollision { get; set; }

			public bool UpdateExistingOnly { get; set; }

			public ImportSettings()
			{
				ImportSpringManager = true;
				ImportSpringBones = true;
				ImportCollision = true;
				UpdateExistingOnly = false;
			}

			public ImportSettings(ImportSettings sourceSettings)
			{
				ImportSpringManager = sourceSettings.ImportSpringManager;
				ImportSpringBones = sourceSettings.ImportSpringBones;
				ImportCollision = sourceSettings.ImportCollision;
				UpdateExistingOnly = sourceSettings.UpdateExistingOnly;
			}
		}

		public class ParseMessage
		{
			public string Message { get; }

			public string SourceLine { get; }

			public string Exception { get; }

			public UnityEngine.Object Context { get; }

			public ParseMessage(string message, string sourceLine = "", string exception = "", UnityEngine.Object context = null)
			{
				Message = message;
				SourceLine = sourceLine;
				Exception = exception;
				Context = context;
			}

			public ParseMessage(string message, global::System.Collections.Generic.IList<string> sourceLineItems, string exception = "", UnityEngine.Object context = null)
			{
				Message = message;
				SourceLine = ((sourceLineItems == null) ? "" : (string.Join(", ", sourceLineItems.ToArray()) + "\n"));
				Exception = exception;
				Context = context;
			}

			public string ToLogMessage()
			{
				string text = Message;
				if (!string.IsNullOrEmpty(SourceLine))
				{
					text = text + "\n" + SourceLine;
				}
				if (string.IsNullOrEmpty(Exception))
				{
					return text;
				}
				return text + "\n\n" + Exception;
			}
		}

		public class ParseResults
		{
			public DynamicsSetup Setup { get; }

			public global::System.Collections.Generic.List<global::FUnit.DynamicsSetup.ParseMessage> Errors { get; }

			public bool HasErrors => Errors.Count > 0;

			public ParseResults()
			{
				Setup = null;
				Errors = new global::System.Collections.Generic.List<global::FUnit.DynamicsSetup.ParseMessage>(0);
			}

			public ParseResults(DynamicsSetup setup, global::System.Collections.Generic.IList<global::FUnit.DynamicsSetup.ParseMessage> errors)
			{
				Setup = setup;
				Errors = errors.ToList();
			}

			public static ParseResults Failure(string error)
			{
				global::System.Collections.Generic.List<global::FUnit.DynamicsSetup.ParseMessage> list = new global::System.Collections.Generic.List<global::FUnit.DynamicsSetup.ParseMessage>();
				list.Add(new ParseMessage(error));
				return new ParseResults(null, list);
			}

			public static ParseResults Failure(global::System.Collections.Generic.IList<global::FUnit.DynamicsSetup.ParseMessage> errors)
			{
				return new ParseResults(null, errors);
			}

			public void LogErrors()
			{
				foreach (ParseMessage item in Errors)
				{
					global::UnityEngine.Debug.LogError(item.ToLogMessage(), item.Context);
				}
			}
		}

		private const int UnknownVersion = -1;

		private ImportSettings importSettings;

		private global::UnityEngine.GameObject springBoneRoot;

		private global::UnityEngine.GameObject colliderRoot;

		private SpringManagerImporting.ParsedSpringManagerSetup springManagerSetup;

		private SpringBoneSerialization.ParsedSpringBoneSetup springBoneSetup;

		private SpringColliderSerialization.ParsedColliderSetup colliderSetup;

		public static bool BuildFromRecordText(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot, string recordText, ImportSettings importSettings = null, global::System.Collections.Generic.IList<string> requiredBones = null, SpringBoneSetup.JsonSerializer boneJsonInfo = null)
		{
			DynamicsSetup setup = ParseFromRecordText(springBoneRoot, colliderRoot, recordText, importSettings).Setup;
			setup?.Build(requiredBones, boneJsonInfo);
			return setup != null;
		}

		public static ParseResults ParseFromRecordText(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot, string recordText, ImportSettings importSettings = null)
		{
			string paramName;
			if (!(springBoneRoot == null))
			{
				if (!(colliderRoot == null))
				{
					if (recordText != null)
					{
						ParseResults parseResults = InternalParseFromRecordText(springBoneRoot, colliderRoot, recordText, importSettings);
						parseResults.LogErrors();
						return parseResults;
					}
					paramName = "recordText";
				}
				else
				{
					paramName = "colliderRoot";
				}
			}
			else
			{
				paramName = "springBoneRoot";
			}
			throw new global::System.ArgumentNullException(paramName);
		}

		public void Build(global::System.Collections.Generic.IList<string> requiredBones = null, SpringBoneSetup.JsonSerializer boneJsonInfo = null)
		{
			ImportSettings importSettings = this.importSettings;
			if (importSettings.ImportCollision)
			{
				SpringColliderSerialization.ParsedColliderSetup parsedColliderSetup = colliderSetup;
				if (parsedColliderSetup != null)
				{
					parsedColliderSetup.BuildObjects(colliderRoot);
					importSettings = this.importSettings;
				}
			}
			if (importSettings.ImportSpringBones)
			{
				SpringBoneSerialization.ParsedSpringBoneSetup parsedSpringBoneSetup = springBoneSetup;
				if (parsedSpringBoneSetup != null)
				{
					parsedSpringBoneSetup.BuildObjects(springBoneRoot, colliderRoot, requiredBones, boneJsonInfo);
					importSettings = this.importSettings;
				}
			}
			if (importSettings.ImportSpringManager)
			{
				springManagerSetup?.BuildObjects(springBoneRoot);
			}
		}

		public void UpdateExistingBones()
		{
			ImportSettings importSettings = this.importSettings;
			if (importSettings.ImportCollision)
			{
				SpringColliderSerialization.ParsedColliderSetup parsedColliderSetup = colliderSetup;
				if (parsedColliderSetup != null)
				{
					parsedColliderSetup.UpdateExistingObjects(colliderRoot);
					importSettings = this.importSettings;
				}
			}
			if (importSettings.ImportSpringBones)
			{
				springBoneSetup?.UpdateExistingObjects(springBoneRoot, colliderRoot);
			}
		}

		public static int GetVersionFromSetupRecords(global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> sourceRecords, out TextRecordParsing.Record versionRecord)
		{
			versionRecord = sourceRecords.FirstOrDefault((TextRecordParsing.Record item) => item.GetString(0).ToLowerInvariant() == "version");
			TextRecordParsing.Record record = versionRecord;
			int output;
			if (record != null)
			{
				output = -1;
				bool flag = record.TryGetInt(1, ref output);
			}
			else
			{
				output = -1;
			}
			return output;
		}

		public static object SerializeObjectFromStrings(global::System.Type type, global::System.Collections.Generic.IList<string> sourceItems, string firstOptionalField, ref ParseMessage error)
		{
			string[] array = sourceItems.ToArray();
			try
			{
				return new global::System.Collections.Generic.Queue<string>(array).DequeueObject(type, firstOptionalField);
			}
			catch (global::System.Exception ex)
			{
				error = new ParseMessage($"Error building {type}", array, ex.ToString());
				return null;
			}
		}

		public static T SerializeObjectFromStrings<T>(global::System.Collections.Generic.IList<string> sourceItems, string firstOptionalField, ref ParseMessage error) where T : class
		{
			T val2;
			if (SerializeObjectFromStrings(typeof(T), sourceItems, firstOptionalField, ref error) is T val)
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
			return val2;
		}

		private static int GetVersionFromSetupRecords(global::System.Collections.Generic.List<global::FUnit.TextRecordParsing.Record> sourceRecords)
		{
			TextRecordParsing.Record versionRecord;
			return GetVersionFromSetupRecords(sourceRecords, out versionRecord);
		}

		private static bool VerifyVersionAndDetectContents(string recordText, ImportSettings importSettings, out string errorMessage)
		{
			errorMessage = "";
			int versionFromSetupRecords;
			object arg;
			string format;
			try
			{
				versionFromSetupRecords = GetVersionFromSetupRecords(TextRecordParsing.ParseRecordsFromText(recordText).ToList(), out var _);
			}
			catch (global::System.Exception ex)
			{
				arg = ex;
				format = "SpringBoneSetup: 元のテキストデータを読み込めませんでした！\n\n{0}";
				errorMessage = string.Format(format, arg);
				return false;
			}
			int[] source = new int[7] { 3, 4, 10, 11, 12, 13, 14 };
			if (versionFromSetupRecords != -1)
			{
				if (source.Contains(versionFromSetupRecords))
				{
					if (versionFromSetupRecords <= 3)
					{
						importSettings.ImportCollision = false;
						return true;
					}
					return true;
				}
				arg = versionFromSetupRecords;
				format = "SpringBoneSetup: データのバージョンは対応していません！\nVersion: {0}";
				errorMessage = string.Format(format, arg);
				return false;
			}
			if (recordText.Contains("[springbones]", global::System.StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			importSettings.ImportSpringBones = false;
			return true;
		}

		private static ParseResults InternalParseFromRecordText(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot, string recordText, ImportSettings importSettings)
		{
			if (recordText.Length == 0)
			{
				return new ParseResults();
			}
			ImportSettings importSettings2 = ((importSettings == null) ? new ImportSettings() : new ImportSettings(importSettings));
			global::System.Collections.Generic.List<global::FUnit.DynamicsSetup.ParseMessage> list;
			SpringColliderSerialization.ParsedColliderSetup parsedColliderSetup;
			global::System.Collections.Generic.IList<string> inputValidColliderNames;
			SpringBoneSerialization.ParsedSpringBoneSetup parsedSpringBoneSetup;
			if (VerifyVersionAndDetectContents(recordText, importSettings2, out var errorMessage))
			{
				list = new global::System.Collections.Generic.List<global::FUnit.DynamicsSetup.ParseMessage>();
				if (importSettings2.ImportCollision)
				{
					parsedColliderSetup = SpringColliderSerialization.ParsedColliderSetup.ReadColliderSetupFromText(colliderRoot, recordText, importSettings2.UpdateExistingOnly);
					if (parsedColliderSetup == null)
					{
						list.Add(new ParseMessage("ダイナミクスセットアップが失敗しました：元データにエラーがあります"));
						return ParseResults.Failure(list);
					}
					list.AddRange(parsedColliderSetup.Errors);
					if (importSettings2.ImportSpringBones)
					{
						inputValidColliderNames = parsedColliderSetup.GetColliderNames();
						goto IL_019c;
					}
					parsedSpringBoneSetup = null;
				}
				else
				{
					if (importSettings2.ImportSpringBones)
					{
						inputValidColliderNames = null;
						parsedColliderSetup = null;
						goto IL_019c;
					}
					parsedColliderSetup = null;
					parsedSpringBoneSetup = null;
				}
			}
			else
			{
				return ParseResults.Failure(errorMessage);
			}
			IL_024d:
			SpringManagerImporting.ParsedSpringManagerSetup parsedSpringManagerSetup;
			if (importSettings2.ImportSpringManager)
			{
				parsedSpringManagerSetup = SpringManagerImporting.ParsedSpringManagerSetup.ReadSpringManagerSetupFromText(recordText);
				if (parsedSpringManagerSetup == null)
				{
					list.Add(new ParseMessage("ダイナミクスセットアップが失敗しました：元データにエラーがあります"));
					return ParseResults.Failure(list);
				}
				list.AddRange(parsedSpringManagerSetup.Errors);
			}
			else
			{
				parsedSpringManagerSetup = null;
			}
			DynamicsSetup dynamicsSetup = new DynamicsSetup();
			dynamicsSetup.importSettings = importSettings2;
			dynamicsSetup.springBoneRoot = springBoneRoot;
			dynamicsSetup.colliderRoot = colliderRoot;
			dynamicsSetup.springManagerSetup = parsedSpringManagerSetup;
			dynamicsSetup.springBoneSetup = parsedSpringBoneSetup;
			dynamicsSetup.colliderSetup = parsedColliderSetup;
			return new ParseResults(dynamicsSetup, list);
			IL_019c:
			parsedSpringBoneSetup = SpringBoneSerialization.ParsedSpringBoneSetup.ReadSpringBoneSetupFromText(springBoneRoot, colliderRoot, recordText, inputValidColliderNames, importSettings2.UpdateExistingOnly);
			if (parsedSpringBoneSetup == null)
			{
				list.Add(new ParseMessage("ダイナミクスセットアップが失敗しました：元データにエラーがあります"));
				return ParseResults.Failure(list);
			}
			list.AddRange(parsedSpringBoneSetup.Errors);
			goto IL_024d;
		}
	}
}
