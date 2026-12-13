using System;
using FUnit.Costumes;
using FUnit.GameAssetLoading;
using UnityEngine;

namespace FUnit
{
	public static class ViewerCostumeLoader
	{
		public static global::UnityEngine.GameObject LoadCharacterBase(string characterName)
		{
			string text = "Prefab/Chara/" + characterName + "/Base/" + characterName;
			global::UnityEngine.GameObject gameObject = global::FUnit.GameAssetLoading.GameAssets.Load<global::UnityEngine.GameObject>(text);
			global::UnityEngine.GameObject gameObject2;
			if (gameObject == null)
			{
				global::UnityEngine.Debug.LogError("キャラプレハブの読み込みに失敗: <b>" + text + "</b>");
				gameObject2 = null;
			}
			else
			{
				gameObject2 = UnityEngine.Object.Instantiate(gameObject);
				gameObject2.name = gameObject.name;
			}
			return gameObject2;
		}

		public static global::UnityEngine.GameObject LoadCharacter(string characterName, string costumeName, string colorVariantName = null)
		{
			global::UnityEngine.GameObject gameObject = LoadCharacterBase(characterName);
			global::UnityEngine.GameObject gameObject2;
			if (gameObject == null)
			{
				gameObject2 = null;
			}
			else
			{
				global::FUnit.Costumes.CostumeSet costumeSet = LoadCostume(global::FUnit.Costumes.CostumeLocationDatabase.LoadDefaultDatabase(), characterName, costumeName);
				if (costumeSet != null)
				{
					gameObject2 = global::FUnit.Costumes.Costuming.ApplyCostume(gameObject, costumeSet.costume, costumeSet.hairstyle);
					if (costumeSet.accessory != null)
					{
						global::FUnit.Costumes.Accessorizing.ApplyAccessory(gameObject2, costumeSet.accessory);
					}
					if (costumeSet.textureSet != null)
					{
						costumeSet.textureSet.ApplyTo(gameObject2);
					}
					bool flag = string.IsNullOrWhiteSpace(colorVariantName);
					string text;
					if (string.IsNullOrWhiteSpace((!flag) ? colorVariantName : "Default"))
					{
						text = ((!flag) ? colorVariantName : "Default");
					}
					else if (((!flag) ? colorVariantName : "Default").Equals("Default", global::System.StringComparison.OrdinalIgnoreCase))
					{
						text = ((!flag) ? colorVariantName : "Default");
					}
					else
					{
						TextureSet textureSet = global::FUnit.GameAssetLoading.GameAssets.Load<TextureSet>(GamePathUtil.GetTextureSetResourcePath(characterName, costumeName, (!flag) ? colorVariantName : "Default"));
						if (textureSet != null)
						{
							textureSet.ApplyTo(gameObject2);
							text = ((!flag) ? colorVariantName : "Default");
						}
						else
						{
							global::UnityEngine.Debug.LogWarning("カラバリの読み込みに失敗: <b>" + characterName + " " + costumeName + " " + ((!flag) ? colorVariantName : "Default") + "</b>\nデフォルト色を使用します");
							text = "Default";
						}
					}
					global::UnityEngine.Debug.Log("読み込みました: <b>" + characterName + " ・ " + costumeName + " ・ " + text + "</b>", gameObject2);
				}
				else
				{
					global::UnityEngine.Debug.LogError("衣装の読み込みに失敗: <b>" + characterName + "</b> / <b>" + costumeName + "</b>");
					if (global::UnityEngine.Application.isPlaying)
					{
						UnityEngine.Object.Destroy(gameObject);
					}
					else
					{
						UnityEngine.Object.DestroyImmediate(gameObject);
					}
					gameObject2 = null;
				}
			}
			return gameObject2;
		}

		public static string GetTextureSetResourcePath(string characterName, string costumeName, string textureSetName)
		{
			return "TextureSets/Chara/" + characterName + "/Costume/" + costumeName + "/" + textureSetName;
		}

		public static global::FUnit.Costumes.CostumeLocationEntry FindEntry(string characterName, string costumeName)
		{
			return FindEntry(global::FUnit.Costumes.CostumeLocationDatabase.LoadDefaultDatabase(), characterName, costumeName);
		}

		public static global::FUnit.Costumes.CostumeLocationEntry FindEntry(global::FUnit.Costumes.CostumeLocationDatabase database, string characterName, string costumeName)
		{
			global::FUnit.Costumes.CostumeLocationEntry costumeLocationEntry = database.FindEntry(characterName, costumeName);
			if (costumeLocationEntry == null)
			{
				global::UnityEngine.Debug.LogWarning("衣装データベース情報が登録されていません: <b>" + characterName + "</b> / <b>" + costumeName + "</b>\nキャラアクセなどが読み込まれない場合があります。");
				costumeLocationEntry = new global::FUnit.Costumes.CostumeLocationEntry(characterName, costumeName, new global::FUnit.Costumes.CostumePartLocation(characterName, "Costume", costumeName), new global::FUnit.Costumes.CostumePartLocation(characterName, "Hair", costumeName));
			}
			return costumeLocationEntry;
		}

		public static global::FUnit.Costumes.CostumeSet LoadCostume(string characterName, string costumeName)
		{
			return LoadCostume(global::FUnit.Costumes.CostumeLocationDatabase.LoadDefaultDatabase(), characterName, costumeName);
		}

		public static global::FUnit.Costumes.CostumeSet LoadCostume(global::FUnit.Costumes.CostumeLocationDatabase database, string characterName, string costumeName)
		{
			global::FUnit.Costumes.CostumeLocationEntry costumeLocationEntry = FindEntry(database, characterName, costumeName);
			global::FUnit.Costumes.CostumeSet costumeSet;
			if (costumeLocationEntry != null)
			{
				costumeSet = new global::FUnit.Costumes.CostumeSet();
				costumeSet.costume = InstantiatePrefab(costumeLocationEntry.costumeLocation, "衣装");
				bool flag = costumeSet.costume == null;
				costumeSet.hairstyle = InstantiatePrefab(costumeLocationEntry.hairstyleLocation, "髪型");
				if (costumeLocationEntry.hasAccessory)
				{
					costumeSet.accessory = InstantiatePrefab(costumeLocationEntry.accessoryLocation, "アクセサリ");
					bool flag2 = costumeSet.accessory == null;
					flag = flag || flag2;
				}
				if (costumeLocationEntry.hasOverrideTextures)
				{
					string textureSetResourcePath = GetTextureSetResourcePath(characterName, costumeName, costumeName);
					costumeSet.textureSet = global::FUnit.GameAssetLoading.GameAssets.Load<TextureSet>(textureSetResourcePath);
					if (costumeSet.textureSet == null)
					{
						global::UnityEngine.Debug.LogError("テクスチャーセット読み込み失敗\n<b>" + textureSetResourcePath + "</b>");
						DestroyFailedCostumeSet(costumeSet);
						costumeSet = null;
						goto IL_02da;
					}
				}
				if (flag)
				{
					DestroyFailedCostumeSet(costumeSet);
					costumeSet = null;
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("衣装が見つかりません: <b>" + characterName + " " + costumeName + "</b>");
				costumeSet = null;
			}
			IL_02da:
			return costumeSet;
			static void DestroyFailedCostumeSet(global::FUnit.Costumes.CostumeSet costumeSet2)
			{
				DestroyItem(costumeSet2.costume);
				DestroyItem(costumeSet2.hairstyle);
				DestroyItem(costumeSet2.accessory);
			}
			static void DestroyItem(global::UnityEngine.GameObject item)
			{
				if (!(item == null))
				{
					if (global::UnityEngine.Application.isPlaying)
					{
						UnityEngine.Object.Destroy(item);
					}
					else
					{
						UnityEngine.Object.DestroyImmediate(item);
					}
				}
			}
			static global::UnityEngine.GameObject InstantiatePrefab(global::FUnit.Costumes.CostumePartLocation partLocation, string onFailMessage)
			{
				global::UnityEngine.GameObject gameObject2;
				if (partLocation != null)
				{
					string text = partLocation.ToViewerResourcePath();
					global::UnityEngine.GameObject gameObject = global::FUnit.GameAssetLoading.GameAssets.Load<global::UnityEngine.GameObject>(text);
					if (gameObject == null)
					{
						global::UnityEngine.Debug.LogError(onFailMessage + "読み込み失敗\n<b>" + text + "</b>");
						gameObject2 = null;
					}
					else
					{
						gameObject2 = UnityEngine.Object.Instantiate(gameObject);
						if (gameObject2 == null)
						{
							global::UnityEngine.Debug.LogError(onFailMessage + "インスタンス化失敗\n" + text);
							gameObject2 = null;
						}
						else
						{
							gameObject2.name = gameObject.name;
						}
					}
				}
				else
				{
					global::UnityEngine.Debug.LogError(onFailMessage + "パーツの場所が不明");
					gameObject2 = null;
				}
				return gameObject2;
			}
		}
	}
}
