using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Mysekai.ActionButton;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiTutorialProcessor
	{
		public enum Character
		{
			HoshinoIchika = 1,
			TenmaSaki = 2,
			MochizukiHonami = 3,
			HinomoriShiho = 4,
			HanasatoMinori = 5,
			KiritaniHaruka = 6,
			MomoiAiri = 7,
			HinomoriShizuku = 8,
			AzusawaKohane = 9,
			ShiraishiAn = 10,
			ShinonomeAkito = 11,
			AoyagiToya = 12,
			TenmaTsukasa = 13,
			OtoriEmu = 14,
			KusanagiNene = 15,
			KamisiroRui = 16,
			YoisakiKanade = 17,
			AsahinaMafuyu = 18,
			ShinonomeEna = 19,
			AkiyamaMizuki = 20,
			Miku_VS = 21,
			Miku_LN = 27,
			Miku_MMJ = 28,
			Miku_VBS = 29,
			Miku_WNS = 30,
			Miku_25 = 31,
			Rin_MMJ = 33,
			Len_VBS = 39,
			Luka_LN = 42,
			Meiko_VBS = 49,
			Kaito_WNS = 55
		}

		private delegate global::Cysharp.Threading.Tasks.UniTask TutorialAction(object arg, global::System.Threading.CancellationToken ct);

		private readonly global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> _func;

		private MysekaiMissionService _missionService = new MysekaiMissionService();

		private MysekaiNavigateHeadUpDisplay _cachedIcon;

		private readonly string SLIDE_CRAFT = "tutorial_craft";

		private readonly string SLIDE_HARVEST = "tutorial_harvest";

		private readonly string SLIDE_LAYOUT = "tutorial_layout";

		private readonly string SLIDE_LAYOUT_WALL = "tutorial_layout_wall";

		private readonly string SLIDE_MUSIC_PLAYER = "tutorial_music_player";

		private readonly string SLIDE_ROAD = "tutorial_road";

		private readonly string SLIDE_SITE_MATERIAL = "tutorial_sitematerial";

		public bool IsDisableActionButtonSwitch { get; private set; }

		public MysekaiTutorialProcessor()
		{
			_func = new global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction>();
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair = default;
			func.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(1, 1), Execute1_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func2 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair2 = default;
			func2.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(1, 2), Execute1_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func3 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair3 = default;
			func3.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(1, 3), Execute1_3);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func4 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair4 = default;
			func4.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(1, 4), Execute1_4);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func5 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair5 = default;
			func5.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(1, 5), Execute1_5);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func6 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair6 = default;
			func6.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(2, 1), Execute2_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func7 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair7 = default;
			func7.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(2, 2), Execute2_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func8 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair8 = default;
			func8.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(2, 3), Execute2_3);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func9 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair9 = default;
			func9.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(3, 1), Execute3_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func10 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair10 = default;
			func10.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(4, 1), Execute4_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func11 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair11 = default;
			func11.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(4, 2), Execute4_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func12 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair12 = default;
			func12.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(5, 1), Execute5_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func13 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair13 = default;
			func13.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(5, 2), Execute5_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func14 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair14 = default;
			func14.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(5, 3), Execute5_3);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func15 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair15 = default;
			func15.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(5, 4), Execute5_4);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func16 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair16 = default;
			func16.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(6, 1), Execute6_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func17 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair17 = default;
			func17.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(6, 2), Execute6_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func18 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair18 = default;
			func18.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(7, 1), Execute7_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func19 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair19 = default;
			func19.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(8, 1), Execute8_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func20 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair20 = default;
			func20.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(8, 2), Execute8_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func21 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair21 = default;
			func21.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(8, 3), Execute8_3);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func22 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair22 = default;
			func22.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(9, 1), Execute9_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func23 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair23 = default;
			func23.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(10, 1), Execute10_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func24 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair24 = default;
			func24.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(10, 2), Execute10_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func25 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair25 = default;
			func25.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(11, 1), Execute11_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func26 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair26 = default;
			func26.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(11, 2), Execute11_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func27 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair27 = default;
			func27.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(12, 1), Execute12_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func28 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair28 = default;
			func28.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(12, 2), Execute12_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func29 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair29 = default;
			func29.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(12, 3), Execute12_3);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func30 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair30 = default;
			func30.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(13, 1), Execute13_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func31 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair31 = default;
			func31.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(14, 1), Execute14_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func32 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair32 = default;
			func32.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(15, 1), Execute15_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func33 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair33 = default;
			func33.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(15, 2), Execute15_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func34 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair34 = default;
			func34.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(15, 3), Execute15_3);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func35 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair35 = default;
			func35.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(15, 4), Execute15_4);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func36 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair36 = default;
			func36.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(16, 1), Execute16_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func37 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair37 = default;
			func37.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(16, 2), Execute16_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func38 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair38 = default;
			func38.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(16, 3), Execute16_3);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func39 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair39 = default;
			func39.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(17, 1), Execute17_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func40 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair40 = default;
			func40.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(18, 1), Execute18_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func41 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair41 = default;
			func41.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(19, 1), Execute19_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func42 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair42 = default;
			func42.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(20, 1), Execute20_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func43 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair43 = default;
			func43.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(20, 2), Execute20_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func44 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair44 = default;
			func44.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(20, 3), Execute20_3);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func45 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair45 = default;
			func45.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(21, 1), Execute21_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func46 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair46 = default;
			func46.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(22, 1), Execute22_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func47 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair47 = default;
			func47.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(23, 1), Execute23_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func48 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair48 = default;
			func48.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(24, 1), Execute24_1);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func49 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair49 = default;
			func49.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(24, 2), Execute24_2);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func50 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair50 = default;
			func50.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(24, 3), Execute24_3);
			global::System.Collections.Generic.Dictionary<global::System.Collections.Generic.KeyValuePair<int, int>, global::Sekai.Mysekai.MysekaiTutorialProcessor.TutorialAction> func51 = _func;
			global::System.Collections.Generic.KeyValuePair<int, int> keyValuePair51 = default;
			func51.Add(new global::System.Collections.Generic.KeyValuePair<int, int>(24, 4), Execute24_4);
		}

		public void Setup()
		{
		}

		public void Destroy()
		{
		}

		public async global::Cysharp.Threading.Tasks.UniTask Execute(int sectionId, int seq, object argObject = null, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::System.Collections.Generic.KeyValuePair<int, int> key = new global::System.Collections.Generic.KeyValuePair<int, int>(sectionId, seq);
			if (_func.ContainsKey(key))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData());
				await _func[key](argObject, ct);
			}
			else
			{
				global::CP.LogUtility.LogError($"チュートリアル用の実行メソッドが登録されていません sectionId:{sectionId} seq:{seq}");
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute1_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.ScreenManager.Instance.FadeOut(new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			}, 0f, 0f);
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			NPCAvatarPresenter npc = await FindOrCreateNPC(21, ct);
			npc.ForceSetPosition(new global::UnityEngine.Vector3
			{
				x = 1000f,
				y = 1000f,
				z = 1000f
			});
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player != null)
			{
				SetPlayerPosition(new global::UnityEngine.Vector3
				{
					x = -1.89f,
					z = -2.7f
				});
				SetPlayerRotation(global::UnityEngine.Quaternion.Euler(0f, 82f, 0f));
				player.Hide();
			}
			EnableJoyStick(isEnable: false);
			ForceStopPlayer();
			await CutSceneExecutor.PlayTutorialCutSceneAsync(new int[1] { 21 }, 20, null, useAlreadyExistCharacter: true, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, showUI: true, async () =>
			{
				npc.ForceSetPosition(new global::UnityEngine.Vector3
				{
					x = 0.18f,
					z = -2.14f
				});
				npc.SetLocalRotation(global::UnityEngine.Quaternion.Euler(0f, -90f, 0f));
				LockInputToTalk(2f, ct).Forget();
			}, async () =>
			{
				global::Sekai.ScreenManager.Instance.FadeIn(0f, 1f);
			}, hidePlayer: false, 0f);
			RefreshBGM();
			npc.Show();
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			await MysekaiPlayerTalkAction.ForcePlayTutorialTalk(npc, 1);
			SetPlayerRotation(global::UnityEngine.Quaternion.Euler(default(global::UnityEngine.Vector3)));
			MysekaiNavigateHeadUpDisplay icon = CreateFixtureNavigateIcon(global::Sekai.MysekaiSystemFixtureType.home, new global::UnityEngine.Vector3
			{
				x = 0.5f,
				y = 1f,
				z = -1.5f
			}, isNewGuid: true);
			WaitToWaitingTalk(npc, 2, ct).Forget();
			await WaitReadyScreenLayer<ScreenLayerMysekaiSiteMove>(global::Sekai.MenuScreenType.MysekaiSiteMove, ct);
			DestroyNavigateIcon(icon);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute1_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(21);
			nPCAvatarPresenter.Show();
			ChangeSiteNPC(nPCAvatarPresenter, global::Sekai.MysekaiSiteType.first_floor);
			AttachCharacterPlacement("tutorial_1_2");
			await WaitReadyScreenLayer<ScreenLayerMysekaiMyRoom>(global::Sekai.MenuScreenType.MysekaiMyRoom, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(1, 3).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute1_3(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitToWaitingTalkAndShowNavigation(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(21), 3, isNavi: false, default, ct, null, restoreRotate: false);
			IsDisableActionButtonSwitch = true;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(1, 4).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute1_4(object argObject, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter npc = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(21);
			global::Sekai.ScreenManager.Instance.DisableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance, global::Sekai.DisplayLayerType.Layer_UI);
			EnableVirtualPad(isEnable: false);
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance, global::Sekai.DisplayLayerType.Layer_UI);
			EnableVirtualPad(isEnable: true);
			await MysekaiPlayerTalkAction.ForcePlayTutorialTalk(npc, 4);
			await MysekaiMissionUtility.ShowMissionStart(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId, ct);
			IsDisableActionButtonSwitch = false;
			await ShowMissionButtonNavigate(ct);
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiMission>(global::Sekai.MenuScreenType.MysekaiMission, ct);
			await WaitReadyScreenLayer<ScreenLayerMysekaiMyRoom>(global::Sekai.MenuScreenType.MysekaiMyRoom, ct);
			WaitToWaitingTalk(npc, 5, ct).Forget();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(1, 5).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute1_5(object argObject, global::System.Threading.CancellationToken ct)
		{
			MysekaiNavigateHeadUpDisplay icon = CreateMyRoomDoorNavigateIcon();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.ForceUpdate();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ForceSetSeq(1);
			await WaitReadyScreenLayer<ScreenLayerMysekaiSiteMove>(global::Sekai.MenuScreenType.MysekaiSiteMove, ct);
			DestroyNavigateIcon(icon);
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute2_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
			await ShowMapButtonNavigate(ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute2_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			SiteMapIconBase siteObject = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiSiteMap>(global::Sekai.MenuScreenType.MysekaiSiteMap).GetSiteObject(global::Sekai.MysekaiSiteType.grassland);
			SiteMapIcon siteMapIcon = ((siteObject is null || !(siteObject is SiteMapIcon)) ? null : (siteObject as SiteMapIcon));
			if (siteMapIcon == null)
			{
				global::CP.LogUtility.LogError("SiteMapIconに変換ができませんでした 2-2");
			}
			await ShowUITapNavigate(siteMapIcon.gameObject, global::UnityEngine.Vector2.zero, siteMapIcon.ButtonObject, global::Sekai.UIPartsTutorialCursor.CursorType.None, ct);
			await WaitReadyScreenLayer<ScreenLayerMysekaiSiteMove>(global::Sekai.MenuScreenType.MysekaiSiteMove, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute2_3(object argObject, global::System.Threading.CancellationToken ct)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext().Forget();
			await Wait(1000, ct);
			await ShowTutorialSlide(SLIDE_HARVEST, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(3, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask SpawinToHomesite(int validateSectionId, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId == validateSectionId)
			{
				NPCAvatarPresenter nPCAvatarPresenter = await FindOrCreateNPC(21, ct);
				nPCAvatarPresenter.Show();
				nPCAvatarPresenter.SetChangeSiteData(global::Sekai.MysekaiSiteType.home_site);
				nPCAvatarPresenter.ForceSetPosition(new global::UnityEngine.Vector3
				{
					z = -3f
				});
				nPCAvatarPresenter.SetLocalRotation(global::UnityEngine.Quaternion.Euler(default(global::UnityEngine.Vector3)));
				WaitToWaitingTalk(nPCAvatarPresenter, 7, ct).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute3_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			SpawinToHomesite(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionId, ct).Forget();
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(MysekaiMissionUtility.IsChildMissionAllAchieved, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			await Wait(500, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: true, enableMap: true));
			if (!(await ReceiveMission()))
			{
				return;
			}
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			if (global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiSiteMap))
			{
				await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiSiteMap>(global::Sekai.MenuScreenType.MysekaiSiteMap, ct);
			}
			else
			{
				if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == global::Sekai.MysekaiSiteType.home_site)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(4, 1).Forget();
					return;
				}
				await ShowMapButtonNavigate(ct);
				await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiSiteMap>(global::Sekai.MenuScreenType.MysekaiSiteMap, ct);
			}
			SiteMapIconBase siteObject = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiSiteMap>(global::Sekai.MenuScreenType.MysekaiSiteMap).GetSiteObject(global::Sekai.MysekaiSiteType.home_site);
			HomeSiteMapIcon homeSiteMapIcon = ((siteObject is null || !(siteObject is HomeSiteMapIcon)) ? null : (siteObject as HomeSiteMapIcon));
			if (homeSiteMapIcon == null)
			{
				global::CP.LogUtility.LogError("SiteMapIconに変換ができませんでした 3-1");
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(4, 1).Forget();
			}
			else
			{
				await ShowUITapNavigate(homeSiteMapIcon.gameObject, global::UnityEngine.Vector2.zero, homeSiteMapIcon.ButtonObject, global::Sekai.UIPartsTutorialCursor.CursorType.None, ct);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(4, 1).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute4_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			await PutFixture(global::Sekai.MysekaiSiteType.home_site, 91, new GridPosition(-4, 0, -8), Direction.Front, MysekaiLayoutType.floor, ct);
			NPCAvatarPresenter npc = await FindOrCreateNPC(21, ct);
			npc.Show();
			npc.ForceSetPosition(new global::UnityEngine.Vector3
			{
				z = -3f
			});
			await Wait(500, ct);
			await MysekaiPlayerTalkAction.ForcePlayTutorialTalk(npc, 8);
			await MysekaiMissionUtility.ShowMissionStart(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: true, enableMenu: true, visibleEdit: false, enableMap: false));
			await ShowTutorialSlide(SLIDE_CRAFT, ct);
			WaitToWaitingTalk(npc, 8, ct).Forget();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(4, 2).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute4_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			MysekaiNavigateHeadUpDisplay icon = CreateFixtureNavigateIcon(global::Sekai.MysekaiSystemFixtureType.craft_tool, new global::UnityEngine.Vector3
			{
				y = 0.5f
			});
			global::Cysharp.Threading.Tasks.UniTask uniTask = WaitCreateFixture(140, ct);
			global::Cysharp.Threading.Tasks.UniTask uniTask2 = WaitCreateFixture(141, ct);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(uniTask, uniTask2).AttachExternalCancellation(ct);
			DestroyNavigateIcon(icon);
			await WaitSiteExpansion(global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.home_site).SiteModel.SiteId, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext().Forget();
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(5, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute5_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			LockInputToTalk(2f, ct).Forget();
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			NPCAvatarPresenter npc = await FindOrCreateNPC(21, ct);
			npc.Show();
			npc.ForceSetPosition(new global::UnityEngine.Vector3
			{
				z = -3f
			});
			await MysekaiPlayerTalkAction.ForcePlayTutorialTalk(npc, 9);
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			WaitToWaitingTalk(npc, 10, ct).Forget();
			MysekaiNavigateHeadUpDisplay icon = CreateFixtureNavigateIcon(global::Sekai.MysekaiSystemFixtureType.home, new global::UnityEngine.Vector3
			{
				x = 0.5f,
				y = 1f,
				z = -1.5f
			}, isNewGuid: true);
			await WaitReadyScreenLayer<ScreenLayerMysekaiSiteMove>(global::Sekai.MenuScreenType.MysekaiSiteMove, ct);
			DestroyNavigateIcon(icon);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute5_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadySite(global::Sekai.MysekaiSiteType.first_floor, ct);
			NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(21);
			nPCAvatarPresenter.Show();
			ChangeSiteNPC(nPCAvatarPresenter, global::Sekai.MysekaiSiteType.first_floor);
			global::UnityEngine.Vector3 position = nPCAvatarPresenter.Position;
			nPCAvatarPresenter.ForceSetPosition(new global::UnityEngine.Vector3
			{
				x = position.x + -1f,
				y = position.y + 0f,
				z = position.z + 1.85f
			});
			nPCAvatarPresenter.SetLocalRotation(global::UnityEngine.Quaternion.Euler(0f, 180f, 0f));
			WaitToWaitingTalk(nPCAvatarPresenter, 10, ct).Forget();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: true, enableMenu: true, visibleEdit: true, enableMap: false));
			await ShowTutorialSlide(SLIDE_LAYOUT, ct);
			await ShowEditButtonNavigate(ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(5, 3).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute5_3(object argObject, global::System.Threading.CancellationToken ct)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(MysekaiMissionUtility.IsChildMissionAllAchieved, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			if (await ReceiveMission())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(5, 4).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute5_4(object argObject, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter npc = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(21);
			await MysekaiPlayerTalkAction.ForcePlayTutorialTalk(npc, 11);
			global::Sekai.ScreenManager.Instance.DisableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
			await HideNPC(npc, 500);
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: true, enableMap: false));
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			global::Sekai.ScreenManager.Instance.DisableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
			await SiteLayoutLoader.ReloadPlayerLayoutDataAsyncBy(global::Sekai.MysekaiSiteType.home_site);
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
			FixtureController gateFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
			if (gateFixture == null)
			{
				gateFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
			}
			ChangeSiteNPC(npc, global::Sekai.MysekaiSiteType.home_site);
			npc.Show();
			NPCAvatarPresenter nPCAvatarPresenter = npc;
			global::UnityEngine.Vector3 globalPosition = gateFixture.GlobalPosition;
			global::UnityEngine.Vector3 globalPosition2 = gateFixture.GlobalPosition;
			nPCAvatarPresenter.ForceSetPosition(new global::UnityEngine.Vector3
			{
				x = globalPosition.x,
				z = globalPosition2.z + -1.5f
			});
			npc.SetLocalRotation(global::UnityEngine.Quaternion.Euler(default(global::UnityEngine.Vector3)));
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(6, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute6_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: false, enableMap: false));
			NPCAvatarPresenter npc = await FindOrCreateNPC(21, ct);
			FixtureController gate = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
			if (gate == null)
			{
				gate = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
			}
			ChangeSiteNPC(npc, global::Sekai.MysekaiSiteType.home_site);
			npc.Show();
			FixtureController fixtureController = gate;
			NPCAvatarPresenter nPCAvatarPresenter = npc;
			global::UnityEngine.Vector3 globalPosition = fixtureController.GlobalPosition;
			global::UnityEngine.Vector3 globalPosition2 = gate.GlobalPosition;
			nPCAvatarPresenter.ForceSetPosition(new global::UnityEngine.Vector3
			{
				x = globalPosition.x,
				z = globalPosition2.z + -1.5f
			});
			npc.SetLocalRotation(global::UnityEngine.Quaternion.Euler(default(global::UnityEngine.Vector3)));
			SetEnableTalkIcon(npc, enable: true);
			await WaitToWaitingTalk(npc, 12, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc.SetEnableTutorialTalkIcon(enable: false);
			});
			global::Sekai.ScreenManager.Instance.DisableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
			await HideNPC(npc, 500);
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
			NPCAvatarPresenter npc13 = null;
			NPCAvatarPresenter npc14 = null;
			NPCAvatarPresenter npc15 = null;
			NPCAvatarPresenter npc16 = null;
			NPCAvatarPresenter npc30 = null;
			NPCAvatarPresenter npc55 = null;
			await CutSceneExecutor.PlayTutorialCutSceneAsync(new int[6] { 13, 14, 15, 16, 30, 55 }, 1, gate.ViewObject.transform, useAlreadyExistCharacter: true, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, showUI: true, async () =>
			{
				AttachCharacterPlacement("tutorial_6_2");
			}, async () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc13 = await mysekaiTutorialProcessor.FindOrCreateNPC(13, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor2 = this;
				if (mysekaiTutorialProcessor2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc14 = await mysekaiTutorialProcessor2.FindOrCreateNPC(14, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor3 = this;
				if (mysekaiTutorialProcessor3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc15 = await mysekaiTutorialProcessor3.FindOrCreateNPC(15, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor4 = this;
				if (mysekaiTutorialProcessor4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc16 = await mysekaiTutorialProcessor4.FindOrCreateNPC(16, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor5 = this;
				if (mysekaiTutorialProcessor5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc30 = await mysekaiTutorialProcessor5.FindOrCreateNPC(30, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor6 = this;
				if (mysekaiTutorialProcessor6 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc55 = await mysekaiTutorialProcessor6.FindOrCreateNPC(55, default);
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(6, 2).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute6_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter npc13 = await FindOrCreateNPC(13, ct);
			NPCAvatarPresenter npc14 = await FindOrCreateNPC(14, ct);
			NPCAvatarPresenter npc15 = await FindOrCreateNPC(15, ct);
			NPCAvatarPresenter npc16 = await FindOrCreateNPC(16, ct);
			NPCAvatarPresenter npc30 = await FindOrCreateNPC(30, ct);
			NPCAvatarPresenter npc55 = await FindOrCreateNPC(55, ct);
			ResetHUDFollowTarget();
			SetEnableTalkIcon(npc13, enable: true);
			SetEnableTalkIcon(npc14, enable: true);
			SetEnableTalkIcon(npc15, enable: true);
			SetEnableTalkIcon(npc16, enable: true);
			SetEnableTalkIcon(npc30, enable: true);
			SetEnableTalkIcon(npc55, enable: true);
			npc15.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc16.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc30.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc55.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			global::Cysharp.Threading.Tasks.UniTask uniTask = WaitToWaitingTalk(npc13, 13, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc13.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 47);
			global::Cysharp.Threading.Tasks.UniTask uniTask2 = WaitToWaitingTalk(npc14, 14, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc14.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 48);
			global::Cysharp.Threading.Tasks.UniTask uniTask3 = WaitToWaitingTalk(npc15, 15, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc15.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 49);
			global::Cysharp.Threading.Tasks.UniTask uniTask4 = WaitToWaitingTalk(npc16, 16, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc16.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 50);
			global::Cysharp.Threading.Tasks.UniTask uniTask5 = WaitToWaitingTalk(npc30, 17, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc30.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 55);
			global::Cysharp.Threading.Tasks.UniTask uniTask6 = WaitToWaitingTalk(npc55, 18, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc55.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 60);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(uniTask, uniTask2, uniTask3, uniTask4, uniTask5, uniTask6).AttachExternalCancellation(ct);
			await CutSceneExecutor.PlayTutorialCutSceneAsync(new int[6] { 13, 14, 15, 16, 30, 55 }, 2, null, useAlreadyExistCharacter: true, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, showUI: true, async () =>
			{
				AttachCharacterPlacement("tutorial_6_2");
			});
			await MysekaiMissionUtility.ShowMissionStart(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: true, enableMenu: true, visibleEdit: true, enableMap: true));
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(7, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute7_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			NPCAvatarPresenter npc13 = await FindOrCreateNPC(13, ct);
			NPCAvatarPresenter npc14 = await FindOrCreateNPC(14, ct);
			NPCAvatarPresenter npc15 = await FindOrCreateNPC(15, ct);
			NPCAvatarPresenter npc16 = await FindOrCreateNPC(16, ct);
			NPCAvatarPresenter npc30 = await FindOrCreateNPC(30, ct);
			NPCAvatarPresenter npc31 = await FindOrCreateNPC(55, ct);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsRecoveryPoint)
			{
				AttachCharacterPlacement("tutorial_7_1");
			}
			WaitToWaitingTalk(npc13, 19, ct, null, 2f).Forget();
			WaitToWaitingTalk(npc14, 20, ct, null, 1f).Forget();
			WaitToWaitingTalk(npc15, 21, ct, null, 3f).Forget();
			WaitToWaitingTalk(npc16, 22, ct, null, 3f).Forget();
			WaitToWaitingTalk(npc30, 23, ct, null, 3f).Forget();
			WaitToWaitingTalk(npc31, 24, ct, null, 3f).Forget();
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(MysekaiMissionUtility.IsChildMissionAllAchieved, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			if (await ReceiveMission())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: true, enableMap: true));
				await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(8, 1).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute8_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			_cachedIcon = CreateGateNavigateIcon();
			NPCAvatarPresenter npc13 = await FindOrCreateNPC(13, ct);
			NPCAvatarPresenter npc14 = await FindOrCreateNPC(14, ct);
			NPCAvatarPresenter npc15 = await FindOrCreateNPC(15, ct);
			NPCAvatarPresenter npc16 = await FindOrCreateNPC(16, ct);
			NPCAvatarPresenter npc30 = await FindOrCreateNPC(30, ct);
			NPCAvatarPresenter nPCAvatarPresenter = await FindOrCreateNPC(55, ct);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsRecoveryPoint)
			{
				AttachCharacterPlacement("tutorial_7_1");
			}
			npc13.SetTutorialForceOccurRandomMove(state: true);
			npc14.SetTutorialForceOccurRandomMove(state: true);
			npc15.SetTutorialForceOccurRandomMove(state: true);
			npc16.SetTutorialForceOccurRandomMove(state: true);
			npc30.SetTutorialForceOccurRandomMove(state: true);
			nPCAvatarPresenter.SetTutorialForceOccurRandomMove(state: true);
			npc13.ForceUpdateFreeWalkTutorialObjective(25);
			npc14.ForceUpdateFreeWalkTutorialObjective(26);
			npc15.ForceUpdateFreeWalkTutorialObjective(27);
			npc16.ForceUpdateFreeWalkTutorialObjective(28);
			npc30.ForceUpdateFreeWalkTutorialObjective(29);
			nPCAvatarPresenter.ForceUpdateFreeWalkTutorialObjective(30);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute8_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			if (await ConfirmUnitFinish(ct))
			{
				DestroyNavigateIcon(_cachedIcon);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(8, 3).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute8_3(object argObject, global::System.Threading.CancellationToken ct)
		{
			await CutSceneExecutor.PlayTutorialCutSceneAsync(startTransform: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture().ViewObject.transform, camera: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, tutorialcutSceneId: 3, useAlreadyExistCharacter: true, onEndFadeOutCallback: async () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
			}, showUI: true, onStartFadeInCallBack: async () =>
			{
			}, characterUnitIds: new int[6] { 13, 14, 15, 16, 30, 55 });
			await MysekaiMissionUtility.ShowMissionStart(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId, ct);
			await Wait(200, ct);
			MysekaiNavigateHeadUpDisplay gateIcon = CreateGateNavigateIcon();
			gateIcon?.SetVisible(visible: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: true, enableMenu: true, visibleEdit: true, enableMap: false));
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(MysekaiMissionUtility.IsChildMissionAllAchieved, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			DestroyNavigateIcon(gateIcon);
			if (await ReceiveMission())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: true, enableMap: false));
				await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(9, 1).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute9_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(10, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute10_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			NPCAvatarPresenter npc17 = null;
			NPCAvatarPresenter npc18 = null;
			NPCAvatarPresenter npc19 = null;
			NPCAvatarPresenter npc20 = null;
			NPCAvatarPresenter npc31 = null;
			await CutSceneExecutor.PlayTutorialCutSceneAsync(startTransform: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture().ViewObject.transform, camera: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, tutorialcutSceneId: 4, useAlreadyExistCharacter: true, onEndFadeOutCallback: async () =>
			{
				AttachCharacterPlacement("tutorial_10_1");
			}, showUI: true, characterUnitIds: new int[5] { 17, 18, 19, 20, 31 }, onStartFadeInCallBack: async () =>
			{
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc17 = await mysekaiTutorialProcessor.FindOrCreateNPC(17, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor2 = this;
				if (mysekaiTutorialProcessor2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc18 = await mysekaiTutorialProcessor2.FindOrCreateNPC(18, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor3 = this;
				if (mysekaiTutorialProcessor3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc19 = await mysekaiTutorialProcessor3.FindOrCreateNPC(19, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor4 = this;
				if (mysekaiTutorialProcessor4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc20 = await mysekaiTutorialProcessor4.FindOrCreateNPC(20, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor5 = this;
				if (mysekaiTutorialProcessor5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc31 = await mysekaiTutorialProcessor5.FindOrCreateNPC(31, default);
			});
			ResetHUDFollowTarget();
			npc17.SetEnableTutorialTalkIcon(enable: true);
			npc18.SetEnableTutorialTalkIcon(enable: true);
			npc19.SetEnableTutorialTalkIcon(enable: true);
			npc20.SetEnableTutorialTalkIcon(enable: true);
			npc31.SetEnableTutorialTalkIcon(enable: true);
			npc19.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc20.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			global::Cysharp.Threading.Tasks.UniTask uniTask = WaitToWaitingTalk(npc17, 31, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc17.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 51);
			global::Cysharp.Threading.Tasks.UniTask uniTask2 = WaitToWaitingTalk(npc18, 32, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc18.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 52);
			global::Cysharp.Threading.Tasks.UniTask uniTask3 = WaitToWaitingTalk(npc19, 33, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc19.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 53);
			global::Cysharp.Threading.Tasks.UniTask uniTask4 = WaitToWaitingTalk(npc20, 34, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc20.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 54);
			global::Cysharp.Threading.Tasks.UniTask uniTask5 = WaitToWaitingTalk(npc31, 35, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc31.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 55);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(uniTask, uniTask2, uniTask3, uniTask4, uniTask5).AttachExternalCancellation(ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: true, enableMap: false));
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			MysekaiNavigateHeadUpDisplay icon = CreateFixtureNavigateIcon(global::Sekai.MysekaiSystemFixtureType.home, new global::UnityEngine.Vector3
			{
				x = 0.5f,
				y = 1f,
				z = -1.5f
			}, isNewGuid: true);
			await WaitReadyScreenLayer<ScreenLayerMysekaiSiteMove>(global::Sekai.MenuScreenType.MysekaiSiteMove, ct);
			DestroyNavigateIcon(icon);
			MysekaiTutorialManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance;
			instance.ForceSetSeq(instance.Seq + 1);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(10, 2).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute10_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == global::Sekai.MysekaiSiteType.first_floor, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			global::Sekai.ScreenManager.Instance.FadeOut(0f, 0.2f);
			await WaitReadyScreenLayer<ScreenLayerMysekaiMyRoom>(global::Sekai.MenuScreenType.MysekaiMyRoom, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: false, enableMap: false));
			NPCAvatarPresenter npc19 = null;
			await CutSceneExecutor.PlayTutorialCutSceneAsync(new int[1] { 19 }, 19, null, useAlreadyExistCharacter: true, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, showUI: true, async () =>
			{
				global::Sekai.ScreenManager.Instance.FadeOut(0f, 0f);
				npc19.SetLocalRotation(global::UnityEngine.Quaternion.Euler(default(global::UnityEngine.Vector3)));
			}, async () =>
			{
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc19 = await mysekaiTutorialProcessor.FindOrCreateNPC(19, default);
				ChangeSiteNPC(npc19, global::Sekai.MysekaiSiteType.first_floor);
				MysekaiTutorialProcessor mysekaiTutorialProcessor2 = this;
				if (mysekaiTutorialProcessor2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector3 siteEntryPosition = mysekaiTutorialProcessor2.GetSiteEntryPosition(global::Sekai.MysekaiSiteType.first_floor);
				mysekaiTutorialProcessor2.SetPlayerPosition(new global::UnityEngine.Vector3
				{
					x = siteEntryPosition.x + -1f,
					y = siteEntryPosition.y + 0f,
					z = siteEntryPosition.z + 1.25f
				});
				MysekaiTutorialProcessor mysekaiTutorialProcessor3 = this;
				global::UnityEngine.Quaternion playerRotation = global::UnityEngine.Quaternion.Euler(0f, 180f, 0f);
				if (mysekaiTutorialProcessor3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				mysekaiTutorialProcessor3.SetPlayerRotation(playerRotation);
				global::Sekai.ScreenManager.Instance.FadeIn(0f, 0.5f);
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::Sekai.ScreenManager.Instance.IsUILayerWorking);
			global::Sekai.ScreenManager.Instance.FadeIn(0f, 0.5f);
			await MysekaiPlayerTalkAction.ForcePlayTutorialTalk(npc19, 36);
			npc19.SetTutorialForceOccurRandomMove(state: true);
			await WaitToWaitingTalk(npc19, 36, ct, null, 0.1f);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(3000, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			if (ct.IsCancellationRequested)
			{
				return;
			}
			NPCAvatarPresenter npc20 = await FindOrCreateNPC(20, ct);
			npc20.SetTalkEnabled(state: false);
			npc20.SetLocalRotation(global::UnityEngine.Quaternion.Euler(default(global::UnityEngine.Vector3)));
			ChangeSiteNPC(npc20, global::Sekai.MysekaiSiteType.first_floor);
			RoomController room = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(npc20.CurrentSiteType).SiteView.Room;
			npc20.SetTransparencyEnabled(isShow: false);
			global::UnityEngine.Vector3 position = npc20.Position;
			global::UnityEngine.Vector3 forward = room.DoorActionPoint.forward;
			await npc20.DoLookAtAsync(token: ct, towards: new global::UnityEngine.Vector3
			{
				x = position.x + forward.x * 0.01f,
				y = position.y + forward.y * 0.01f,
				z = position.z + forward.z * 0.01f
			}, duration: 0f);
			await PlayKnockDoorSE(ct);
			await room.OpenDoorAsync(ct);
			npc20.ChangeBrightnessAsync(0f, 1f, 1f, ct).Forget();
			npc20.SetTransparencyEnabled(isShow: true);
			await npc20.PlayAnimation("mov_cw_all_house_in_outside_O", 1f, 0f);
			room.CloseDoorAsync().Forget();
			npc20.SetTalkEnabled(state: true);
			SetEnableTalkIcon(npc20, enable: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: true, enableMap: false));
			await WaitToWaitingTalk(npc20, 37, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc20.SetEnableTutorialTalkIcon(enable: false);
			});
			WaitToWaitingTalk(npc20, 37, ct, null, 0.1f).Forget();
			await MysekaiMissionUtility.ShowMissionStart(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: true, enableMenu: true, visibleEdit: true, enableMap: true));
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			await ShowTutorialSlide(SLIDE_LAYOUT_WALL, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(11, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute11_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter npc17 = await FindOrCreateNPC(17, ct);
			NPCAvatarPresenter npc18 = await FindOrCreateNPC(18, ct);
			NPCAvatarPresenter npc19 = await FindOrCreateNPC(19, ct);
			NPCAvatarPresenter npc20 = await FindOrCreateNPC(20, ct);
			NPCAvatarPresenter nPCAvatarPresenter = await FindOrCreateNPC(31, ct);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsRecoveryPoint)
			{
				AttachCharacterPlacement("tutorial_10_1");
			}
			npc17.ForceUpdateFreeWalkTutorialObjective(38);
			npc18.ForceUpdateFreeWalkTutorialObjective(39);
			npc19.ForceUpdateFreeWalkTutorialObjective(40);
			npc20.ForceUpdateFreeWalkTutorialObjective(41);
			nPCAvatarPresenter.ForceUpdateFreeWalkTutorialObjective(42);
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(MysekaiMissionUtility.IsChildMissionAllAchieved, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			if (!(await ReceiveMission()))
			{
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
			if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				if (global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == global::Sekai.MysekaiSiteType.first_floor)
				{
					global::Sekai.ScreenManager.Instance.DisableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
					global::Sekai.ScreenManager.Instance.FadeOut(0f, 0.25f, async () =>
					{
						await ForceMyRoomToHome(ct);
						ChangeSiteNPC(npc19, global::Sekai.MysekaiSiteType.home_site);
						ChangeSiteNPC(npc20, global::Sekai.MysekaiSiteType.home_site);
						NPCAvatarPresenter nPCAvatarPresenter2 = npc19;
						global::UnityEngine.Vector3 position = nPCAvatarPresenter2.Position;
						nPCAvatarPresenter2.ForceSetPosition(new global::UnityEngine.Vector3
						{
							x = position.x + -1f,
							y = position.y + 0f,
							z = position.z + -3.5f
						});
						NPCAvatarPresenter nPCAvatarPresenter3 = npc20;
						global::UnityEngine.Vector3 position2 = nPCAvatarPresenter3.Position;
						nPCAvatarPresenter3.ForceSetPosition(new global::UnityEngine.Vector3
						{
							x = position2.x + 0f,
							y = position2.y + 0f,
							z = position2.z + -3.5f
						});
						global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(11, 2).Forget();
					});
				}
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(11, 2).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute11_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter npc17;
			NPCAvatarPresenter npc18;
			NPCAvatarPresenter npc19;
			NPCAvatarPresenter npc20;
			NPCAvatarPresenter npc31;
			await CutSceneExecutor.PlayTutorialCutSceneAsync(new int[5] { 17, 18, 19, 20, 31 }, 5, null, useAlreadyExistCharacter: true, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, showUI: true, async () =>
			{
				AttachCharacterPlacement("tutorial_12_1");
			}, async () =>
			{
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc17 = await mysekaiTutorialProcessor.FindOrCreateNPC(17, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor2 = this;
				if (mysekaiTutorialProcessor2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc18 = await mysekaiTutorialProcessor2.FindOrCreateNPC(18, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor3 = this;
				if (mysekaiTutorialProcessor3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc19 = await mysekaiTutorialProcessor3.FindOrCreateNPC(19, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor4 = this;
				if (mysekaiTutorialProcessor4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc20 = await mysekaiTutorialProcessor4.FindOrCreateNPC(20, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor5 = this;
				if (mysekaiTutorialProcessor5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc31 = await mysekaiTutorialProcessor5.FindOrCreateNPC(31, default);
				global::Sekai.ScreenManager.Instance.FadeIn(0f, 0.5f);
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: true, enableMap: true));
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(12, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute12_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter npc17 = await FindOrCreateNPC(17, ct);
			NPCAvatarPresenter npc18 = await FindOrCreateNPC(18, ct);
			NPCAvatarPresenter npc19 = await FindOrCreateNPC(19, ct);
			NPCAvatarPresenter npc20 = await FindOrCreateNPC(20, ct);
			NPCAvatarPresenter npc31 = await FindOrCreateNPC(31, ct);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsRecoveryPoint)
			{
				AttachCharacterPlacement("tutorial_12_1");
			}
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			WaitToWaitingTalk(npc17, 43, ct, null, 6f).Forget();
			WaitToWaitingTalk(npc18, 44, ct, null, 8f).Forget();
			WaitToWaitingTalk(npc19, 45, ct, null, 3f).Forget();
			WaitToWaitingTalk(npc20, 46, ct, null, 2f).Forget();
			WaitToWaitingTalk(npc31, 47, ct, null, 10f).Forget();
			_cachedIcon = CreateGateNavigateIcon();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute12_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			if (await ConfirmUnitFinish(ct))
			{
				DestroyNavigateIcon(_cachedIcon);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(12, 3).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute12_3(object argObject, global::System.Threading.CancellationToken ct)
		{
			await CutSceneExecutor.PlayTutorialCutSceneAsync(startTransform: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture().ViewObject.transform, camera: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, tutorialcutSceneId: 6, useAlreadyExistCharacter: true, onEndFadeOutCallback: async () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
				this.ChangeSiteEnvironment(2, false);
			}, showUI: true, onStartFadeInCallBack: async () =>
			{
			}, characterUnitIds: new int[5] { 17, 18, 19, 20, 31 });
			ForcePlayBGM(2);
			await MysekaiMissionUtility.ShowMissionStart(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId, ct);
			await Wait(200, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: true, enableMenu: true, visibleEdit: true, enableMap: false));
			MysekaiNavigateHeadUpDisplay gateIcon = CreateGateNavigateIcon();
			gateIcon.SetVisible(visible: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(MysekaiMissionUtility.IsChildMissionAllAchieved, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			DestroyNavigateIcon(gateIcon);
			if (await ReceiveMission())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: true, enableMap: false));
				await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(13, 1).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute13_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(14, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute14_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			NPCAvatarPresenter npc5 = null;
			NPCAvatarPresenter npc6 = null;
			NPCAvatarPresenter npc7 = null;
			NPCAvatarPresenter npc8 = null;
			NPCAvatarPresenter npc28 = null;
			NPCAvatarPresenter npc33 = null;
			ChangeSiteEnvironment(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId);
			await CutSceneExecutor.PlayTutorialCutSceneAsync(startTransform: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture().ViewObject.transform, camera: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, tutorialcutSceneId: 7, useAlreadyExistCharacter: true, onEndFadeOutCallback: async () =>
			{
				AttachCharacterPlacement("tutorial_14_1");
			}, showUI: true, characterUnitIds: new int[6] { 5, 6, 7, 8, 28, 33 }, onStartFadeInCallBack: async () =>
			{
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc5 = await mysekaiTutorialProcessor.FindOrCreateNPC(5, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor2 = this;
				if (mysekaiTutorialProcessor2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc6 = await mysekaiTutorialProcessor2.FindOrCreateNPC(6, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor3 = this;
				if (mysekaiTutorialProcessor3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc7 = await mysekaiTutorialProcessor3.FindOrCreateNPC(7, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor4 = this;
				if (mysekaiTutorialProcessor4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc8 = await mysekaiTutorialProcessor4.FindOrCreateNPC(8, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor5 = this;
				if (mysekaiTutorialProcessor5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc28 = await mysekaiTutorialProcessor5.FindOrCreateNPC(28, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor6 = this;
				if (mysekaiTutorialProcessor6 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc33 = await mysekaiTutorialProcessor6.FindOrCreateNPC(33, default);
			});
			ResetHUDFollowTarget();
			SetEnableTalkIcon(npc5, enable: true);
			SetEnableTalkIcon(npc6, enable: true);
			SetEnableTalkIcon(npc7, enable: true);
			SetEnableTalkIcon(npc8, enable: true);
			SetEnableTalkIcon(npc28, enable: true);
			SetEnableTalkIcon(npc33, enable: true);
			npc5.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc6.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc7.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc8.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc28.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc33.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			global::Cysharp.Threading.Tasks.UniTask uniTask = WaitToWaitingTalk(npc5, 48, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc5.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 39);
			global::Cysharp.Threading.Tasks.UniTask uniTask2 = WaitToWaitingTalk(npc6, 49, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc6.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 40);
			global::Cysharp.Threading.Tasks.UniTask uniTask3 = WaitToWaitingTalk(npc7, 50, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc7.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 41);
			global::Cysharp.Threading.Tasks.UniTask uniTask4 = WaitToWaitingTalk(npc8, 51, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc8.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 42);
			global::Cysharp.Threading.Tasks.UniTask uniTask5 = WaitToWaitingTalk(npc28, 52, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc28.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 55);
			global::Cysharp.Threading.Tasks.UniTask uniTask6 = WaitToWaitingTalk(npc33, 53, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc33.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 56);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(uniTask, uniTask2, uniTask3, uniTask4, uniTask5, uniTask6).AttachExternalCancellation(ct);
			await CutSceneExecutor.PlayTutorialCutSceneAsync(new int[6] { 5, 6, 7, 8, 28, 33 }, 8, null, useAlreadyExistCharacter: true, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, showUI: true, async () =>
			{
				AttachCharacterPlacement("tutorial_14_1");
			}, async () =>
			{
			});
			await MysekaiMissionUtility.ShowMissionStart(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: true, enableMenu: true, visibleEdit: true, enableMap: true));
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(15, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute15_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			NPCAvatarPresenter npc5 = await FindOrCreateNPC(5, ct);
			NPCAvatarPresenter npc6 = await FindOrCreateNPC(6, ct);
			NPCAvatarPresenter npc7 = await FindOrCreateNPC(7, ct);
			NPCAvatarPresenter npc8 = await FindOrCreateNPC(8, ct);
			NPCAvatarPresenter npc28 = await FindOrCreateNPC(28, ct);
			NPCAvatarPresenter npc29 = await FindOrCreateNPC(33, ct);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsRecoveryPoint)
			{
				AttachCharacterPlacement("tutorial_14_1");
			}
			WaitToWaitingTalk(npc5, 54, ct, null, 6f).Forget();
			WaitToWaitingTalk(npc6, 55, ct, null, 6f).Forget();
			WaitToWaitingTalk(npc7, 56, ct, null, 2f).Forget();
			WaitToWaitingTalk(npc8, 57, ct, null, 2f).Forget();
			WaitToWaitingTalk(npc28, 58, ct, null, 5f).Forget();
			WaitToWaitingTalk(npc29, 59, ct, null, 5f).Forget();
			if (MysekaiMissionUtility.IsChildMissionAllAchieved())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(15, 4).Forget();
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
			await ShowMapButtonNavigate(ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute15_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			SiteMapIconBase siteObject = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiSiteMap>(global::Sekai.MenuScreenType.MysekaiSiteMap).GetSiteObject(global::Sekai.MysekaiSiteType.flower_garden);
			SiteMapIcon siteMapIcon = ((siteObject is null || !(siteObject is SiteMapIcon)) ? null : (siteObject as SiteMapIcon));
			if (siteMapIcon == null)
			{
				global::CP.LogUtility.LogError("SiteMapIconに変換ができませんでした 15-2");
			}
			await ShowUITapNavigate(siteMapIcon.gameObject, global::UnityEngine.Vector2.zero, siteMapIcon.ButtonObject, global::Sekai.UIPartsTutorialCursor.CursorType.None, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(15, 3).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute15_3(object argObject, global::System.Threading.CancellationToken ct)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType == global::Sekai.MysekaiSiteType.flower_garden, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(1000, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			await ShowTutorialSlide(SLIDE_SITE_MATERIAL, ct);
			if (!IsCraftMissionCompleted())
			{
				await WaitReadyScreenLayer<ScreenLayerMysekaiCraft>(global::Sekai.MenuScreenType.MysekaiCraft, ct);
				await ShowTutorialSlide(SLIDE_ROAD, ct);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: true, enableMenu: true, visibleEdit: true, enableMap: true));
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(15, 4).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute15_4(object argObject, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter npc5 = await FindOrCreateNPC(5, ct);
			NPCAvatarPresenter npc6 = await FindOrCreateNPC(6, ct);
			NPCAvatarPresenter npc7 = await FindOrCreateNPC(7, ct);
			NPCAvatarPresenter npc8 = await FindOrCreateNPC(8, ct);
			NPCAvatarPresenter npc28 = await FindOrCreateNPC(28, ct);
			NPCAvatarPresenter nPCAvatarPresenter = await FindOrCreateNPC(33, ct);
			npc5.ForceUpdateFreeWalkTutorialObjective(54);
			npc6.ForceUpdateFreeWalkTutorialObjective(55);
			npc7.ForceUpdateFreeWalkTutorialObjective(56);
			npc8.ForceUpdateFreeWalkTutorialObjective(57);
			npc28.ForceUpdateFreeWalkTutorialObjective(58);
			nPCAvatarPresenter.ForceUpdateFreeWalkTutorialObjective(59);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(MysekaiMissionUtility.IsChildMissionAllAchieved, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			if (await ReceiveMission())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: true, enableMap: true));
				await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(16, 1).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute16_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			NPCAvatarPresenter npc5 = await FindOrCreateNPC(5, ct);
			NPCAvatarPresenter npc6 = await FindOrCreateNPC(6, ct);
			NPCAvatarPresenter npc7 = await FindOrCreateNPC(7, ct);
			NPCAvatarPresenter npc8 = await FindOrCreateNPC(8, ct);
			NPCAvatarPresenter npc28 = await FindOrCreateNPC(28, ct);
			NPCAvatarPresenter nPCAvatarPresenter = await FindOrCreateNPC(33, ct);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsRecoveryPoint)
			{
				AttachCharacterPlacement("tutorial_14_1");
			}
			npc5.ForceUpdateFreeWalkTutorialObjective(60);
			npc6.ForceUpdateFreeWalkTutorialObjective(61);
			npc7.ForceUpdateFreeWalkTutorialObjective(62);
			npc8.ForceUpdateFreeWalkTutorialObjective(63);
			npc28.ForceUpdateFreeWalkTutorialObjective(64);
			nPCAvatarPresenter.ForceUpdateFreeWalkTutorialObjective(65);
			_cachedIcon = CreateGateNavigateIcon();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute16_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			if (await ConfirmUnitFinish(ct))
			{
				DestroyNavigateIcon(_cachedIcon);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(16, 3).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute16_3(object argObject, global::System.Threading.CancellationToken ct)
		{
			await CutSceneExecutor.PlayTutorialCutSceneAsync(startTransform: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture().ViewObject.transform, camera: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, tutorialcutSceneId: 9, useAlreadyExistCharacter: true, onEndFadeOutCallback: async () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
				this.ChangeSiteEnvironment(3, false);
			}, showUI: true, onStartFadeInCallBack: async () =>
			{
			}, characterUnitIds: new int[6] { 5, 6, 7, 8, 28, 33 });
			ForcePlayBGM(3);
			await MysekaiMissionUtility.ShowMissionStart(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId, ct);
			await Wait(200, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: true, enableMenu: true, visibleEdit: true, enableMap: false));
			MysekaiNavigateHeadUpDisplay gateIcon = CreateGateNavigateIcon();
			gateIcon.SetVisible(visible: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(MysekaiMissionUtility.IsChildMissionAllAchieved, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			DestroyNavigateIcon(gateIcon);
			if (await ReceiveMission())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: true, enableMap: true));
				await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(17, 1).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute17_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(18, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute18_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			NPCAvatarPresenter npc9 = null;
			NPCAvatarPresenter npc10 = null;
			NPCAvatarPresenter npc11 = null;
			NPCAvatarPresenter npc12 = null;
			NPCAvatarPresenter npc29 = null;
			NPCAvatarPresenter npc39 = null;
			NPCAvatarPresenter npc49 = null;
			ChangeSiteEnvironment(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TodayMysekaiPhenomenaId);
			await CutSceneExecutor.PlayTutorialCutSceneAsync(startTransform: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture().ViewObject.transform, camera: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, tutorialcutSceneId: 10, useAlreadyExistCharacter: true, onEndFadeOutCallback: async () =>
			{
				AttachCharacterPlacement("tutorial_18_1");
			}, showUI: true, characterUnitIds: new int[7] { 9, 10, 11, 12, 29, 39, 49 }, onStartFadeInCallBack: async () =>
			{
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc9 = await mysekaiTutorialProcessor.FindOrCreateNPC(9, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor2 = this;
				if (mysekaiTutorialProcessor2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc10 = await mysekaiTutorialProcessor2.FindOrCreateNPC(10, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor3 = this;
				if (mysekaiTutorialProcessor3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc11 = await mysekaiTutorialProcessor3.FindOrCreateNPC(11, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor4 = this;
				if (mysekaiTutorialProcessor4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc12 = await mysekaiTutorialProcessor4.FindOrCreateNPC(12, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor5 = this;
				if (mysekaiTutorialProcessor5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc29 = await mysekaiTutorialProcessor5.FindOrCreateNPC(29, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor6 = this;
				if (mysekaiTutorialProcessor6 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc39 = await mysekaiTutorialProcessor6.FindOrCreateNPC(39, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor7 = this;
				if (mysekaiTutorialProcessor7 == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc49 = await mysekaiTutorialProcessor7.FindOrCreateNPC(49, default);
			});
			ResetHUDFollowTarget();
			SetEnableTalkIcon(npc9, enable: true);
			SetEnableTalkIcon(npc10, enable: true);
			SetEnableTalkIcon(npc11, enable: true);
			SetEnableTalkIcon(npc12, enable: true);
			SetEnableTalkIcon(npc29, enable: true);
			SetEnableTalkIcon(npc39, enable: true);
			SetEnableTalkIcon(npc49, enable: true);
			npc9.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc10.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc11.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc12.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc29.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc39.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc49.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			global::Cysharp.Threading.Tasks.UniTask uniTask = WaitToWaitingTalk(npc9, 66, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc9.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 43);
			global::Cysharp.Threading.Tasks.UniTask uniTask2 = WaitToWaitingTalk(npc10, 67, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc10.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 44);
			global::Cysharp.Threading.Tasks.UniTask uniTask3 = WaitToWaitingTalk(npc11, 68, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc11.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 45);
			global::Cysharp.Threading.Tasks.UniTask uniTask4 = WaitToWaitingTalk(npc12, 69, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc12.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 46);
			global::Cysharp.Threading.Tasks.UniTask uniTask5 = WaitToWaitingTalk(npc29, 70, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc29.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 55);
			global::Cysharp.Threading.Tasks.UniTask uniTask6 = WaitToWaitingTalk(npc39, 71, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc39.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 57);
			global::Cysharp.Threading.Tasks.UniTask uniTask7 = WaitToWaitingTalk(npc49, 72, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc49.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 59);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(uniTask, uniTask2, uniTask3, uniTask4, uniTask5, uniTask6, uniTask7).AttachExternalCancellation(ct);
			await CutSceneExecutor.PlayTutorialCutSceneAsync(new int[7] { 9, 10, 11, 12, 29, 39, 49 }, 11, null, useAlreadyExistCharacter: true, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, showUI: true, async () =>
			{
				AttachCharacterPlacement("tutorial_18_1");
			});
			await MysekaiMissionUtility.ShowMissionStart(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: true, enableMenu: true, visibleEdit: true, enableMap: true));
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			await ShowTutorialSlide(SLIDE_MUSIC_PLAYER, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(19, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute19_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter npc9 = await FindOrCreateNPC(9, ct);
			NPCAvatarPresenter npc10 = await FindOrCreateNPC(10, ct);
			NPCAvatarPresenter npc11 = await FindOrCreateNPC(11, ct);
			NPCAvatarPresenter npc12 = await FindOrCreateNPC(12, ct);
			NPCAvatarPresenter npc29 = await FindOrCreateNPC(29, ct);
			NPCAvatarPresenter npc39 = await FindOrCreateNPC(39, ct);
			NPCAvatarPresenter npc40 = await FindOrCreateNPC(49, ct);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsRecoveryPoint)
			{
				AttachCharacterPlacement("tutorial_18_1");
			}
			WaitToWaitingTalk(npc9, 73, ct, null, 3f).Forget();
			WaitToWaitingTalk(npc10, 74, ct, null, 3f).Forget();
			WaitToWaitingTalk(npc11, 75, ct, null, 2f).Forget();
			WaitToWaitingTalk(npc12, 76, ct, null, 2f).Forget();
			WaitToWaitingTalk(npc29, 77, ct, null, 6f).Forget();
			WaitToWaitingTalk(npc39, 78, ct, null, 6f).Forget();
			WaitToWaitingTalk(npc40, 79, ct, null, 6f).Forget();
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(MysekaiMissionUtility.IsChildMissionAllAchieved, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			await Wait(200, ct);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> musicPlayerList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetSystemFixtureList(global::Sekai.MysekaiSystemFixtureType.music_play).ToList();
			await CutSceneExecutor.PlayTutorialCutSceneAsync(new int[7] { 9, 10, 11, 12, 29, 39, 49 }, 12, null, useAlreadyExistCharacter: true, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, showUI: true, async () =>
			{
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				mysekaiTutorialProcessor.VisibleFixtureList(musicPlayerList, isVisible: true);
				AttachCharacterPlacement("tutorial_20_1");
			}, async () =>
			{
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				mysekaiTutorialProcessor.VisibleFixtureList(musicPlayerList, isVisible: false);
			});
			if (await ReceiveMission())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: true, enableMap: true));
				await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
				StopMusicPlayBGM(ct).Forget();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(20, 1).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute20_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter npc9 = await FindOrCreateNPC(9, ct);
			NPCAvatarPresenter npc10 = await FindOrCreateNPC(10, ct);
			NPCAvatarPresenter npc11 = await FindOrCreateNPC(11, ct);
			NPCAvatarPresenter npc12 = await FindOrCreateNPC(12, ct);
			NPCAvatarPresenter npc29 = await FindOrCreateNPC(29, ct);
			NPCAvatarPresenter npc39 = await FindOrCreateNPC(39, ct);
			NPCAvatarPresenter npc49 = await FindOrCreateNPC(49, ct);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsRecoveryPoint)
			{
				AttachCharacterPlacement("tutorial_20_1");
			}
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			npc9.ForceUpdateFreeWalkTutorialObjective(80);
			npc10.ForceUpdateFreeWalkTutorialObjective(81);
			npc11.ForceUpdateFreeWalkTutorialObjective(82);
			npc12.ForceUpdateFreeWalkTutorialObjective(83);
			npc29.ForceUpdateFreeWalkTutorialObjective(84);
			npc39.ForceUpdateFreeWalkTutorialObjective(85);
			npc49.ForceUpdateFreeWalkTutorialObjective(86);
			_cachedIcon = CreateGateNavigateIcon();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute20_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			if (await ConfirmUnitFinish(ct))
			{
				DestroyNavigateIcon(_cachedIcon);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(20, 3).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute20_3(object argObject, global::System.Threading.CancellationToken ct)
		{
			await CutSceneExecutor.PlayTutorialCutSceneAsync(startTransform: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture().ViewObject.transform, camera: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, tutorialcutSceneId: 13, useAlreadyExistCharacter: true, onEndFadeOutCallback: async () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
				this.ChangeSiteEnvironment(9, false);
			}, showUI: true, onStartFadeInCallBack: async () =>
			{
			}, characterUnitIds: new int[7] { 9, 10, 11, 12, 29, 39, 49 });
			ForcePlayBGM(9);
			await MysekaiMissionUtility.ShowMissionStart(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId, ct);
			await Wait(200, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: true, enableMenu: true, visibleEdit: true, enableMap: false));
			MysekaiNavigateHeadUpDisplay gateIcon = CreateGateNavigateIcon();
			gateIcon?.SetVisible(visible: false);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(MysekaiMissionUtility.IsChildMissionAllAchieved, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			DestroyNavigateIcon(gateIcon);
			if (await ReceiveMission())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: true, enableMap: false));
				await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(21, 1).Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute21_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			ChangeSiteEnvironment(9, isForceBgm: true);
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			await CutSceneExecutor.PlayTutorialCutSceneAsync(startTransform: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture().ViewObject.transform, camera: global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, tutorialcutSceneId: 14, useAlreadyExistCharacter: true, onEndFadeOutCallback: async () =>
			{
				AttachCharacterPlacement("tutorial_22_1");
			}, showUI: true, characterUnitIds: new int[6] { 1, 2, 3, 4, 27, 42 }, onStartFadeInCallBack: async () =>
			{
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				await mysekaiTutorialProcessor.FindOrCreateNPC(1, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor2 = this;
				if (mysekaiTutorialProcessor2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				await mysekaiTutorialProcessor2.FindOrCreateNPC(2, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor3 = this;
				if (mysekaiTutorialProcessor3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				await mysekaiTutorialProcessor3.FindOrCreateNPC(3, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor4 = this;
				if (mysekaiTutorialProcessor4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				await mysekaiTutorialProcessor4.FindOrCreateNPC(4, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor5 = this;
				if (mysekaiTutorialProcessor5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				await mysekaiTutorialProcessor5.FindOrCreateNPC(27, default);
				MysekaiTutorialProcessor mysekaiTutorialProcessor6 = this;
				if (mysekaiTutorialProcessor6 == null)
				{
					throw new global::System.NullReferenceException();
				}
				await mysekaiTutorialProcessor6.FindOrCreateNPC(42, default);
			});
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(22, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute22_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			NPCAvatarPresenter npc1 = await FindOrCreateNPC(1, ct);
			NPCAvatarPresenter npc2 = await FindOrCreateNPC(2, ct);
			NPCAvatarPresenter npc3 = await FindOrCreateNPC(3, ct);
			NPCAvatarPresenter npc4 = await FindOrCreateNPC(4, ct);
			NPCAvatarPresenter npc27 = await FindOrCreateNPC(27, ct);
			NPCAvatarPresenter npc42 = await FindOrCreateNPC(42, ct);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsRecoveryPoint)
			{
				AttachCharacterPlacement("tutorial_22_1");
			}
			ResetHUDFollowTarget();
			SetEnableTalkIcon(npc1, enable: true);
			SetEnableTalkIcon(npc2, enable: true);
			SetEnableTalkIcon(npc3, enable: true);
			SetEnableTalkIcon(npc4, enable: true);
			SetEnableTalkIcon(npc27, enable: true);
			SetEnableTalkIcon(npc42, enable: true);
			npc1.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc2.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc3.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc4.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc27.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			npc42.ChangeState(NPCActionStateType.SomeCharacterCommunication);
			global::Cysharp.Threading.Tasks.UniTask uniTask = WaitToWaitingTalk(npc1, 87, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc1.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 35);
			global::Cysharp.Threading.Tasks.UniTask uniTask2 = WaitToWaitingTalk(npc2, 88, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc2.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 36);
			global::Cysharp.Threading.Tasks.UniTask uniTask3 = WaitToWaitingTalk(npc3, 89, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc3.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 37);
			global::Cysharp.Threading.Tasks.UniTask uniTask4 = WaitToWaitingTalk(npc4, 90, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc4.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 38);
			global::Cysharp.Threading.Tasks.UniTask uniTask5 = WaitToWaitingTalk(npc27, 91, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc27.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 55);
			global::Cysharp.Threading.Tasks.UniTask uniTask6 = WaitToWaitingTalk(npc42, 92, ct, () =>
			{
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc42.SetEnableTutorialTalkIcon(enable: false);
			}, 0f, 58);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(uniTask, uniTask2, uniTask3, uniTask4, uniTask5, uniTask6).AttachExternalCancellation(ct);
			await CutSceneExecutor.PlayTutorialCutSceneAsync(new int[6] { 1, 2, 3, 4, 27, 42 }, 15, null, useAlreadyExistCharacter: true, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, showUI: true, async () =>
			{
				AttachCharacterPlacement("tutorial_22_1");
			});
			await MysekaiMissionUtility.ShowMissionStart(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId, ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: true, enableMenu: true, visibleEdit: true, enableMap: true));
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(23, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute23_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			ChangeSiteEnvironment(9, isForceBgm: true);
			NPCAvatarPresenter npc1 = await FindOrCreateNPC(1, ct);
			NPCAvatarPresenter npc2 = await FindOrCreateNPC(2, ct);
			NPCAvatarPresenter npc3 = await FindOrCreateNPC(3, ct);
			NPCAvatarPresenter npc4 = await FindOrCreateNPC(4, ct);
			NPCAvatarPresenter npc27 = await FindOrCreateNPC(27, ct);
			NPCAvatarPresenter npc28 = await FindOrCreateNPC(42, ct);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsRecoveryPoint)
			{
				AttachCharacterPlacement("tutorial_22_1");
			}
			WaitToWaitingTalk(npc1, 93, ct, null, 6f).Forget();
			WaitToWaitingTalk(npc2, 94, ct, null, 6f).Forget();
			WaitToWaitingTalk(npc3, 95, ct, null, 6f).Forget();
			WaitToWaitingTalk(npc4, 96, ct, null, 6f).Forget();
			WaitToWaitingTalk(npc27, 97, ct, null, 3f).Forget();
			WaitToWaitingTalk(npc28, 98, ct, null, 3f).Forget();
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(MysekaiMissionUtility.IsChildMissionAllAchieved, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			if (!(await ReceiveMission()))
			{
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupHomeButton, new TutorialSetupHomeButtonEventData(visibleMission: false, enableMenu: true, visibleEdit: false, enableMap: false));
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SectionNext();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixtures = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetFixturesBy(333);
			await CutSceneExecutor.PlayTutorialCutSceneAsync(new int[6] { 1, 2, 3, 4, 27, 42 }, 16, null, useAlreadyExistCharacter: true, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, showUI: true, async () =>
			{
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				mysekaiTutorialProcessor.VisibleFixtureList(fixtures, isVisible: true);
				AttachCharacterPlacement("tutorial_24_1");
				this.ChangeSiteEnvironment(3, true);
			}, async () =>
			{
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				mysekaiTutorialProcessor.VisibleFixtureList(fixtures, isVisible: false);
			});
			ForcePlayBGM(3);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ForceSetSectionId(24);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(24, 1).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute24_1(object argObject, global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome, ct);
			NPCAvatarPresenter npc1 = await FindOrCreateNPC(1, ct);
			NPCAvatarPresenter npc2 = await FindOrCreateNPC(2, ct);
			NPCAvatarPresenter npc3 = await FindOrCreateNPC(3, ct);
			NPCAvatarPresenter npc4 = await FindOrCreateNPC(4, ct);
			NPCAvatarPresenter npc27 = await FindOrCreateNPC(27, ct);
			NPCAvatarPresenter npc28 = await FindOrCreateNPC(42, ct);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.IsRecoveryPoint)
			{
				AttachCharacterPlacement("tutorial_24_1");
			}
			WaitToWaitingTalk(npc1, 99, ct, null, 5f).Forget();
			WaitToWaitingTalk(npc2, 100, ct, null, 6f).Forget();
			WaitToWaitingTalk(npc3, 101, ct, null, 7f).Forget();
			WaitToWaitingTalk(npc4, 102, ct, null, 5f).Forget();
			WaitToWaitingTalk(npc27, 103, ct, null, 3f).Forget();
			WaitToWaitingTalk(npc28, 104, ct, null, 4f).Forget();
			_cachedIcon = CreateGateNavigateIcon();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute24_2(object argObject, global::System.Threading.CancellationToken ct)
		{
			if (!(await ConfirmUnitFinish(ct)))
			{
				return;
			}
			DestroyNavigateIcon(_cachedIcon);
			FixtureController gateFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
			NPCAvatarPresenter npc21 = null;
			await CutSceneExecutor.PlayTutorialCutSceneAsync(new int[6] { 1, 2, 3, 4, 27, 42 }, 17, gateFixture.ViewObject.transform, useAlreadyExistCharacter: true, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, showUI: true, async () =>
			{
				this.ChangeSiteEnvironment(1, true);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc21 = await mysekaiTutorialProcessor.FindOrCreateNPC(21, default);
				AttachCharacterPlacement("tutorial_24_2");
			}, async () =>
			{
			}, hidePlayer: true, 0.5f, restoreBgm: false);
			ForcePlayBGM(1);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.SeqNext();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(24, 3).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute24_3(object argObject, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter npc21 = await FindOrCreateNPC(21, ct);
			RemoveTalkIcon(npc21);
			SetEnableTalkIcon(npc21, enable: true);
			WaitToWaitingOverwriteTalk(npc21, 99, () =>
			{
				MysekaiTutorialManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance;
				instance.ForceSetSeq(instance.Seq + 1);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance.ExecuteProcess(24, 4).Forget();
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				npc21.SetEnableTutorialTalkIcon(enable: false);
			}, ct).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Execute24_4(object argObject, global::System.Threading.CancellationToken ct)
		{
			await CutSceneExecutor.PlayTutorialCutSceneAsync(new int[1] { 21 }, 18, null, useAlreadyExistCharacter: true, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera, showUI: true, async () =>
			{
				global::Sekai.ScreenManager.Instance.FadeOut(new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				}, 0f, 0f);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.DisposeNPCAll();
			}, async () =>
			{
				MysekaiTutorialProcessor mysekaiTutorialProcessor = this;
				if (mysekaiTutorialProcessor == null)
				{
					throw new global::System.NullReferenceException();
				}
				await mysekaiTutorialProcessor.FindOrCreateNPC(21, default);
			}, hidePlayer: true, 0.5f, restoreBgm: false);
			await RecommendVoiceDownload(ct);
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AddTemporaryCache(global::Sekai.TemporaryCacheKey.MYSEKAI_TUTORIAL_END_FORCE_REFRESH_FLAG, true);
			MysekaiUtility.JoinSelectMysekai(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.UserId, null, () =>
			{
				global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
			}, global::Sekai.Mysekai.Multi.MultiRoomMatchingOrganizer.Mode.Multi, global::Sekai.MysekaiVisitType.id_search).Forget();
		}

		private void OnErrorDownload(global::Sekai.AssetBundleManager.DownloadInfo info)
		{
			global::Sekai.UIUtility.ShowDownloadErrorDialog(info, () =>
			{
				info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Cancel;
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StopDownloadCoroutine();
				global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.Title);
			});
		}

		private MysekaiTutorialCharacterPlacementData LoadCharacterPlacement(string name)
		{
			return global::UnityEngine.Resources.Load<MysekaiTutorialCharacterPlacementData>($"Mysekai/Tutorial/Placement/{name}");
		}

		private void AttachCharacterPlacement(string name)
		{
			MysekaiTutorialCharacterPlacementData mysekaiTutorialCharacterPlacementData = LoadCharacterPlacement(name);
			if (mysekaiTutorialCharacterPlacementData == null)
			{
				global::CP.LogUtility.LogError(name + "が読み込めませんでした");
				return;
			}
			try
			{
				foreach (MysekaiTutorialCharacterPlacement data in mysekaiTutorialCharacterPlacementData.datas)
				{
					NPCAvatarPresenter nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(data.unitCharacterId);
					if (nPCAvatarPresenter != null)
					{
						SetCharacterPlacement(nPCAvatarPresenter, data);
						nPCAvatarPresenter.Show();
						nPCAvatarPresenter.ResetFacial();
						nPCAvatarPresenter.GetViewTransform().gameObject.SetActive(value: true);
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void SetCharacterPlacement(NPCAvatarPresenter npc, MysekaiTutorialCharacterPlacement placement)
		{
			npc.ForceSetPosition(placement.position);
			npc.SetLocalRotation(placement.rotation);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowUITapNavigate(global::UnityEngine.GameObject targetObj, global::UnityEngine.Vector2 positionOffset, global::Sekai.UI.CustomButton targetButton = null, global::Sekai.UIPartsTutorialCursor.CursorType cursorType = global::Sekai.UIPartsTutorialCursor.CursorType.None, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken), global::System.Action onFinish = null)
		{
			UnityEngine.Object obj = global::UnityEngine.Resources.Load("Tutorial/TutorialGuide");
			global::Sekai.TutorialGuide guide = global::CP.GameObjectUtility.Instantiate<global::Sekai.TutorialGuide>((obj is null) ? null : (obj as global::UnityEngine.GameObject), global::Sekai.ScreenManager.Instance.GetLayerObject(global::Sekai.DisplayLayerType.Layer_Loading).transform);
			bool isFinished = false;
			guide.SetupTapNavigate(targetObj, positionOffset, () =>
			{
				global::Sekai.TutorialGuide tutorialGuide = guide;
				isFinished = true;
				tutorialGuide.RestoreTargetButton();
				guide.Kill();
				onFinish?.Invoke();
			}, targetButton, cursorType);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinished, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			if (!isFinished)
			{
				guide.RestoreTargetButton();
				guide.Kill();
				onFinish?.Invoke();
			}
		}

		private void SetPlayerPosition(global::UnityEngine.Vector3 pos)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player?.PlayerAvatarView.ForceSetPosition(pos);
		}

		private void SetPlayerRotation(global::UnityEngine.Quaternion rot)
		{
			PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
			if (player != null)
			{
				player.PlayerAvatarView.transform.rotation = rot;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ForceMyRoomToHome(global::System.Threading.CancellationToken ct)
		{
			await global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().CleanupCurrentSite(ct);
			ISiteController next = await global::Sekai.Mysekai.Site.SiteManager.Instance.ChangeSite(global::Sekai.MysekaiSiteType.home_site);
			next.ShowSite();
			ChangeEnvironment(new global::Sekai.Mysekai.Event.ChangeSiteEventData(next.SiteModel.SiteId));
			global::UnityEngine.Vector3 siteEntryPosition = GetSiteEntryPosition(global::Sekai.MysekaiSiteType.home_site);
			SetPlayerPosition(new global::UnityEngine.Vector3
			{
				x = siteEntryPosition.x + 0.5f,
				y = siteEntryPosition.y + 0f,
				z = siteEntryPosition.z + -2.5f
			});
			await next.PrepareForNextSite(ct);
			ISiteController siteController = next;
			HomeSiteController homeSiteController;
			if (siteController != null)
			{
				homeSiteController = siteController as HomeSiteController;
				if (siteController is HomeSiteController)
				{
				}
			}
			else
			{
				homeSiteController = null;
			}
			if (homeSiteController != null)
			{
				await homeSiteController.OnFinishEnterAsync();
				homeSiteController.SetupLockAtCameraBounds();
			}
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			fieldCamera.Model.Yaw = 0f;
			fieldCamera.ResetCameraSetting();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.Show();
			SetPlayerRotation(global::UnityEngine.Quaternion.Euler(0f, 180f, 0f));
		}

		private void ChangeEnvironment(global::Sekai.Mysekai.Event.ChangeSiteEventData eventData)
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(eventData.NextType);
			object[] args;
			string formatMessage;
			if (masterMysekaiSite != null)
			{
				if (masterMysekaiSite2 != null)
				{
					int id = masterMysekaiSite2.id;
					int nextPhenomenaId = eventData.NextPhenomenaId;
					int id2 = masterMysekaiSite.id;
					int currentPhenomenaId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CurrentPhenomenaId;
					SiteEnvironmentManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance;
					if (instance is null)
					{
						throw new global::System.NullReferenceException();
					}
					instance.CrossFade(new EnvironmentCrossFieldParam
					{
						PrevSiteId = id2,
						PrevPhenomenaId = currentPhenomenaId,
						NextSiteId = id,
						NextPhenomenaId = nextPhenomenaId
					}).Forget();
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "nextSiteのサイトが存在しません";
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "currentSiteのサイトが存在しません";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		private MysekaiNavigateHeadUpDisplay CreateFixtureNavigateIcon(global::Sekai.MysekaiSystemFixtureType type, global::UnityEngine.Vector3 offset, bool isNewGuid = false)
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.FixtureController> systemFixtureList = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetSystemFixtureList(type);
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			global::System.Collections.Generic.IEnumerator<global::Sekai.Mysekai.FixtureController> enumerator = systemFixtureList.GetEnumerator();
			MysekaiNavigateHeadUpDisplay result;
			global::System.Exception ex2;
			try
			{
				if (enumerator.MoveNext())
				{
					FixtureController current = enumerator.Current;
					result = layerComponent.CreateTutorialNavigateIcon((!isNewGuid) ? current.UId : new MysekaiUniqueID(), current.ViewObject.transform, offset, current.LocatedSiteType);
					goto IL_0108;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_0135;
			}
			ex2 = null;
			IL_0135:
			if (enumerator != null)
			{
				result = null;
				goto IL_0160;
			}
			result = null;
			goto IL_016f;
			IL_0108:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_0160;
			}
			ex2 = null;
			IL_016f:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_0160:
			enumerator.Dispose();
			goto IL_016f;
		}

		private MysekaiNavigateHeadUpDisplay CreateGateNavigateIcon()
		{
			FixtureController gateFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetGateFixture();
			if (gateFixture != null)
			{
				return global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).CreateTutorialNavigateIcon(gateFixture.UId, gateFixture.ViewObject.transform, new global::UnityEngine.Vector3
				{
					y = 1.5f
				}, global::Sekai.MysekaiSiteType.home_site);
			}
			global::CP.LogUtility.LogError("ゲートが取得できず、マイルームのドア上にナビゲートアイコンを出せません。");
			return null;
		}

		private MysekaiNavigateHeadUpDisplay CreateMyRoomDoorNavigateIcon()
		{
			global::UnityEngine.Transform doorActionPoint = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.first_floor).SiteView.Room.DoorActionPoint;
			return global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD).CreateTutorialNavigateIcon(new MysekaiUniqueID(), doorActionPoint, new global::UnityEngine.Vector3
			{
				y = 1f
			}, global::Sekai.MysekaiSiteType.first_floor);
		}

		private void DestroyNavigateIcon(MysekaiNavigateHeadUpDisplay icon)
		{
			ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
			if (!(layerComponent == null))
			{
				layerComponent.DestroyTutorialNavigateIcon(icon);
			}
		}

		private void SetEnableTalkIcon(NPCAvatarPresenter npc, bool enable)
		{
			npc.SetEnableTutorialTalkIcon(enable);
		}

		private void RemoveTalkIcon(NPCAvatarPresenter npc)
		{
			npc.RemoveTalkIcon();
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitToWaitingTalk(NPCAvatarPresenter npc, int tutorialTalkId, global::System.Threading.CancellationToken ct, global::System.Action onTalk = null, float limitTime = 0f, int materialId = 0)
		{
			npc.ForceUpdateWaitingTutorialObjective(tutorialTalkId);
			if (ct.IsCancellationRequested)
			{
				return;
			}
			if (limitTime > 0f)
			{
				global::System.Threading.CancellationToken cancellationToken = ct;
				int millisecondsDelay;
				if (limitTime == float.PositiveInfinity)
				{
					millisecondsDelay = 0;
				}
				else
				{
					float num = limitTime;
					millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0) * 1000;
				}
				global::Cysharp.Threading.Tasks.UniTask uniTask = global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				global::Cysharp.Threading.Tasks.UniTask uniTask2 = global::Cysharp.Threading.Tasks.UniTask.WhenAll(global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => npc.CurrentStateType == NPCActionStateType.Talk, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct), global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => npc.CurrentStateType == NPCActionStateType.Talk, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct));
				await global::Cysharp.Threading.Tasks.UniTask.WhenAny(uniTask, uniTask2);
				npc.ForceUpdateFreeWalkTutorialObjective(tutorialTalkId);
				return;
			}
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => npc.CurrentStateType == NPCActionStateType.Talk, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => npc.CurrentStateType == NPCActionStateType.Talk, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			if (npc.TalkData != null && npc.TalkData.MasterMysekaiTutorialTalk != null && npc.TalkData.MasterMysekaiTutorialTalk.id == tutorialTalkId)
			{
				if (materialId >= 1)
				{
					MysekaiResourceUtility.NoticeCollectItem("mysekai_material", materialId, 1);
				}
				onTalk?.Invoke();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitToWaitingOverwriteTalk(NPCAvatarPresenter npc, int tutorialTalkId, global::System.Action onOverwiteTalk, global::System.Threading.CancellationToken ct)
		{
			npc.ForceUpdateWaitingTutorialObjective(tutorialTalkId, onOverwiteTalk);
			_ = ct.IsCancellationRequested;
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitToWaitingTalkAndShowNavigation(NPCAvatarPresenter npc, int tutorialTalkId, bool isNavi, global::UnityEngine.Vector3 offset, global::System.Threading.CancellationToken ct, global::System.Action onTalk = null, bool restoreRotate = true)
		{
			if (isNavi)
			{
				npc.SetEnableTutorialTalkIcon(enable: true);
			}
			npc.ForceUpdateWaitingTutorialObjective(tutorialTalkId, null, restoreRotate);
			while (!ct.IsCancellationRequested)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => npc.CurrentStateType == NPCActionStateType.Talk, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				if (isNavi)
				{
					npc.SetEnableTutorialTalkIcon(enable: false);
				}
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => npc.CurrentStateType == NPCActionStateType.Talk, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				if (npc.TalkData.MasterMysekaiTutorialTalk.id != tutorialTalkId)
				{
					continue;
				}
				onTalk?.Invoke();
				return;
			}
			npc.SetEnableTutorialTalkIcon(enable: false);
		}

		private async global::Cysharp.Threading.Tasks.UniTask HideNPC(NPCAvatarPresenter npc, int delayMs)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Delay(delayMs);
			global::UnityEngine.Transform viewTransform = npc.GetViewTransform();
			if (!(viewTransform == null))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EffectManager>.Instance.Emit(EffectType.JoinOtherMysekai, viewTransform.position);
				await global::Cysharp.Threading.Tasks.UniTask.Delay(200);
				npc.Hide();
				npc.ForceSetPosition(new global::UnityEngine.Vector3
				{
					x = 1000f,
					y = 1000f,
					z = 1000f
				});
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdateTalkList()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTalkDataStore>.Instance.UpdateForTutorialTalkList();
		}

		private void ChangeSiteNPC(NPCAvatarPresenter targetNPC, global::Sekai.MysekaiSiteType targetSiteType)
		{
			targetNPC.UpdateCurrentSiteType(targetSiteType);
			targetNPC.ForceSetPosition(GetSiteEntryPosition(targetSiteType));
		}

		private global::UnityEngine.Vector3 GetSiteEntryPosition(global::Sekai.MysekaiSiteType targetSiteType)
		{
			float z;
			float y2;
			float x2;
			if (targetSiteType != global::Sekai.MysekaiSiteType.home_site)
			{
				if ((uint)(targetSiteType + -1) <= 2u)
				{
					global::UnityEngine.Vector3 position = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(targetSiteType).SiteView.Room.DoorActionPoint.position;
					float x = position.x;
					float y = position.y;
					z = position.z;
					y2 = y;
					x2 = x;
				}
				else
				{
					global::CP.LogUtility.LogError("ホームサイトと家以外のサイト移動に対応していません");
					x2 = 0f;
					y2 = 0f;
					z = 0f;
				}
			}
			else
			{
				FixtureController homeFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture();
				FixtureAttachPoint fixtureAttachPoint = homeFixture.ActionPoints.FirstOrDefault();
				if (global::CP.GameObjectUtility.IsNull(fixtureAttachPoint))
				{
					global::UnityEngine.Vector3 globalPosition = homeFixture.GlobalPosition;
					float x3 = globalPosition.x;
					float y3 = globalPosition.y;
					z = globalPosition.z;
					y2 = y3;
					x2 = x3;
				}
				else
				{
					global::UnityEngine.Vector3 position = fixtureAttachPoint.StartLoc.transform.position;
					float x4 = position.x;
					float y4 = position.y;
					z = position.z;
					y2 = y4;
					x2 = x4;
				}
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.NPCAvatarPresenter> FindOrCreateNPC(int gameCharacterUnitId, global::System.Threading.CancellationToken ct)
		{
			NPCAvatarPresenter nPCAvatarPresenter;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance)
			{
				nPCAvatarPresenter = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.FindNPC(gameCharacterUnitId);
				if (nPCAvatarPresenter == null)
				{
					nPCAvatarPresenter = AvatarFactory.CreateNPCAvatarForMulti(gameCharacterUnitId, global::Sekai.Utility.AvatarUtility.CreateAndSetupNPCAvatarView(gameCharacterUnitId, 1, null), 1);
					nPCAvatarPresenter.Show();
				}
			}
			else
			{
				nPCAvatarPresenter = null;
			}
			return nPCAvatarPresenter;
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitReadyScreenLayer<T>(global::Sekai.MenuScreenType screenType, global::System.Threading.CancellationToken ct) where T : global::Sekai.ScreenLayer
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() =>
			{
				T layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<T>(screenType);
				return !global::CP.GameObjectUtility.IsNull(layerComponent) && layerComponent.ScreenLayerState == global::Sekai.ScreenLayer.State.Playing;
			}, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitReadySite(global::Sekai.MysekaiSiteType siteType, global::System.Threading.CancellationToken ct)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() =>
			{
				ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
				return !global::CP.GameObjectUtility.IsNull(currentSite) && currentSite.SiteModel.SiteType == siteType;
			}, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitCreateFixture(int fixtureId, global::System.Threading.CancellationToken ct)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => !global::CP.GameObjectUtility.IsNull(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(fixtureId)), global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitSiteExpansion(int siteId, global::System.Threading.CancellationToken ct)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.CurrentType switch
			{
				GameStateType.CutScene => false, 
				GameStateType.LevelUpMyRoomSite => false, 
				_ => !global::Sekai.Mysekai.Site.SiteActionExecutor.IsNeedSiteExpansionAction(siteId), 
			}, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> ReceiveMission()
		{
			int currentMissionSheetId = MysekaiMissionUtility.GetCurrentMissionSheetId();
			global::System.Collections.Generic.List<int> childMissionAchivedList = MysekaiMissionUtility.GetChildMissionAchivedList(currentMissionSheetId);
			bool result2;
			if (MysekaiMissionUtility.IsChildMissionAllAchieved())
			{
				if (childMissionAchivedList != null && childMissionAchivedList.Count >= 1)
				{
					bool result = false;
					_missionService.BulkReceive(currentMissionSheetId, childMissionAchivedList, (bool isSusccess, global::Sekai.ApiData.UserMysekaiNormalMissionRewardResponse response) =>
					{
						if (isSusccess)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AddTemporaryCache(global::Sekai.TemporaryCacheKey.MYSEKAI_TUTORIAL_INNER_REWAREDS, response.obtainedRewards);
							result = true;
						}
					});
					await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => result);
					if (_missionService.IsSekaiRankUp)
					{
						await MysekaiRankUtility.OpenMysekaiRankUpDialogAsync(_missionService.CachedGameData.mysekaiRank, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiGamedata.mysekaiRank);
						await MysekaiUtility.PlaySiteMapOpenDirectionIfNeeded();
					}
				}
				result2 = true;
			}
			else
			{
				global::Sekai.DialogUtility.ShowApiError1ButtonDialog("", "WORD_OK", () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.OutGame);
				}).SetMessageBodyText(global::Sekai.WordingManager.Get("MSG_ERROR_TO_HOME"));
				result2 = false;
			}
			return result2;
		}

		private async global::Cysharp.Threading.Tasks.UniTask PutFixture(global::Sekai.MysekaiSiteType siteType, int fixtureId, GridPosition position, Direction dir, MysekaiLayoutType layoutType, global::System.Threading.CancellationToken ct)
		{
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(siteType);
			if (siteType != global::Sekai.MysekaiSiteType.home_site)
			{
				MyRoomSiteController myRoomSiteController = ((site == null || !(site is MyRoomSiteController)) ? null : (site as MyRoomSiteController));
				if (myRoomSiteController == null)
				{
					global::CP.LogUtility.LogError("サイトが取得できませんでした");
				}
				else
				{
					await myRoomSiteController.TutorialDeployFixture(position, layoutType, fixtureId, 1, dir, ct);
				}
			}
			else
			{
				HomeSiteController homeSiteController = ((site == null || !(site is HomeSiteController)) ? null : (site as HomeSiteController));
				if (homeSiteController == null)
				{
					global::CP.LogUtility.LogError("サイトが取得できませんでした");
				}
				else
				{
					await homeSiteController.TutorialDeployFixture(position, layoutType, fixtureId, 1, dir, ct);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask TestPutFixture(global::System.Threading.CancellationToken ct)
		{
			ISiteController site = global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(global::Sekai.MysekaiSiteType.first_floor);
			MyRoomSiteController myRoomSiteController = ((site == null || !(site is MyRoomSiteController)) ? null : (site as MyRoomSiteController));
			if (myRoomSiteController == null)
			{
				global::CP.LogUtility.LogError("マイルームサイトコントローラーが取得できませんでした");
			}
			else
			{
				await myRoomSiteController.TutorialDeployFixture(position: new GridPosition(0, 5, 0), fixtureId: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(77).id, layoutType: MysekaiLayoutType.wall_back, colorId: 1, direction: Direction.Front, ct: ct);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask TestMoveFixture(global::System.Threading.CancellationToken ct)
		{
			await MysekaiGateUtility.TutorialExecutePostUserMysekaiGateChangeApi(1, ct);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(3.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			await MysekaiGateUtility.TutorialExecutePostUserMysekaiGateChangeApi(2, ct);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(3.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			await MysekaiGateUtility.TutorialExecutePostUserMysekaiGateChangeApi(3, ct);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(3.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			await MysekaiGateUtility.TutorialExecutePostUserMysekaiGateChangeApi(4, ct);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(3.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			await MysekaiGateUtility.TutorialExecutePostUserMysekaiGateChangeApi(5, ct);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(3.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			await MysekaiGateUtility.TutorialExecutePostUserMysekaiGateChangeApi(6, ct);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(3.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask TestSetupEditButton(global::System.Threading.CancellationToken ct)
		{
			await WaitReadyScreenLayer<ScreenLayerSiteEditMode>(global::Sekai.MenuScreenType.SiteEditMode, ct);
			TutorialSetupEditSelectorEventData eventData = new TutorialSetupEditSelectorEventData(canUseDeleteButton: false, canUseRotateButton: true, canUseDecideButton: true, canUseCancelButton: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.TutorialSetupEditSelector, eventData);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowTutorialSlide(string tutorialSlideName, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			bool isFinish = false;
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinish, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowMapButtonNavigate(global::System.Threading.CancellationToken ct)
		{
			global::Sekai.UI.CustomButton button = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome).MapButton.Button;
			global::UnityEngine.Transform transform = button.transform;
			global::UnityEngine.RectTransform rt = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			MysekaiMenuDialog menuDialog = null;
			global::Sekai.ScreenManager.Instance.TryGetActiveDialog<MysekaiMenuDialog>(global::Sekai.DisplayLayerType.Layer_Dialog, out menuDialog);
			if (menuDialog != null && (uint)menuDialog.CurrentState >> 1 << 1 == 2)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => menuDialog.CurrentState == global::Sekai.DialogState.Show, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
				menuDialog.Close();
			}
			global::UnityEngine.GameObject gameObject = button.gameObject;
			global::UnityEngine.Vector2 sizeDelta = rt.sizeDelta;
			await ShowUITapNavigate(ct: ct, targetObj: gameObject, positionOffset: new global::UnityEngine.Vector2
			{
				y = sizeDelta.y * -0.5f
			});
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowMissionButtonNavigate(global::System.Threading.CancellationToken ct)
		{
			global::UnityEngine.GameObject button = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiMyRoom>(global::Sekai.MenuScreenType.MysekaiMyRoom).MissionPanel.gameObject;
			_ = button.transform;
			await ShowUITapNavigate(button.gameObject, ct: ct, onFinish: () =>
			{
				button.transform.SetSiblingIndex(0);
			}, positionOffset: new global::UnityEngine.Vector2
			{
				y = -56f
			});
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitHomeEntryNavigate(global::System.Threading.CancellationToken ct)
		{
			global::Sekai.Mysekai.ActionButton.MysekaiActionButtonBase actionButton = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome).GetButtonView(PlayerActionButtonType.HouseEntry);
			if (actionButton != null)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => actionButton.gameObject.activeSelf);
				global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
				EnableVirtualPad(isEnable: false);
				ForceStopPlayer();
				IsDisableActionButtonSwitch = true;
				actionButton.ShowObject(flag: true);
				await ShowUITapNavigate(actionButton.gameObject, global::UnityEngine.Vector2.zero, null, global::Sekai.UIPartsTutorialCursor.CursorType.Arrow, ct);
				IsDisableActionButtonSwitch = false;
				EnableVirtualPad(isEnable: true);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask LockInputToTalk(float timeout, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.ScreenManager.Instance.DisableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
			float time = 0f;
			while (time < timeout)
			{
				EnableJoyStick(isEnable: false);
				ScreenLayerMysekaiTalk layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiTalk>(global::Sekai.MenuScreenType.MysekaiTalk);
				if (layerComponent != null && layerComponent.ScreenLayerState > global::Sekai.ScreenLayer.State.Starting)
				{
					break;
				}
				time += global::UnityEngine.Time.deltaTime;
				await global::Cysharp.Threading.Tasks.UniTask.Yield(ct);
			}
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
		}

		private void EnableVirtualPad(bool isEnable)
		{
			ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
			if (!(layerComponent == null))
			{
				layerComponent.EnableGestureLayer(isEnable);
				layerComponent.EnableJoyStick(isEnable);
			}
		}

		private void EnableJoyStick(bool isEnable)
		{
			ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
			if (!(layerComponent == null))
			{
				layerComponent.EnableJoyStick(isEnable);
			}
		}

		private void ForceStopPlayer()
		{
			JoyStickEventData joyStickEventData = new JoyStickEventData();
			joyStickEventData.ChangeState(InputState.END);
			joyStickEventData.Position = global::UnityEngine.Vector2.zero;
			joyStickEventData.Direction = global::UnityEngine.Vector2.zero;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.JoyStick, joyStickEventData);
		}

		private void ForceWaitPlayer()
		{
			if (global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome).GetButtonView(PlayerActionButtonType.HouseEntry) != null)
			{
				ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
				layerComponent.EnableGestureLayer(isActive: false);
				layerComponent.EnableJoyStick(isEnable: false);
				JoyStickEventData joyStickEventData = new JoyStickEventData();
				joyStickEventData.ChangeState(InputState.END);
				joyStickEventData.Position = global::UnityEngine.Vector2.zero;
				joyStickEventData.Direction = global::UnityEngine.Vector2.zero;
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.JoyStick, joyStickEventData);
			}
		}

		private void ReleaseWaitPlayer()
		{
			if (global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome).GetButtonView(PlayerActionButtonType.HouseEntry) != null)
			{
				ScreenLayerMysekaiCommon layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiCommon>(global::Sekai.MenuScreenType.MysekaiCommon);
				layerComponent.EnableGestureLayer(isActive: true);
				layerComponent.EnableJoyStick(isEnable: true);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ShowEditButtonNavigate(global::System.Threading.CancellationToken ct)
		{
			try
			{
				global::Sekai.UI.CustomButton customButton;
				global::UnityEngine.Transform transform;
				global::UnityEngine.RectTransform rectTransform;
				if (global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel.SiteType != global::Sekai.MysekaiSiteType.home_site)
				{
					customButton = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiMyRoom>(global::Sekai.MenuScreenType.MysekaiMyRoom).EditButton;
					transform = customButton.transform;
					if (transform is null)
					{
						rectTransform = null;
						goto IL_014a;
					}
				}
				else
				{
					customButton = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome).EditButton.Button;
					transform = customButton.transform;
					if (transform is null)
					{
						rectTransform = null;
						goto IL_014a;
					}
				}
				rectTransform = transform as global::UnityEngine.RectTransform;
				IL_014a:
				global::UnityEngine.GameObject gameObject = customButton.gameObject;
				global::UnityEngine.Vector2 sizeDelta = rectTransform.sizeDelta;
				global::UnityEngine.Vector2 sizeDelta2 = rectTransform.sizeDelta;
				await ShowUITapNavigate(gameObject, new global::UnityEngine.Vector2
				{
					x = sizeDelta.x * 0.5f,
					y = sizeDelta2.y * -0.5f
				});
				return;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask ShowRewardPopup(global::Sekai.UserResource[] userResources)
		{
			bool popupFinished = false;
			global::Sekai.UIUtility.SetDisableUnLockType(global::Sekai.DisableUnLockType.UnlockEventStory);
			global::Sekai.UIUtility.ShowRewardDialog(userResources, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnreadTopics(), () =>
			{
				popupFinished = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => popupFinished);
			global::Sekai.UIUtility.ClearDisableUnLockType();
		}

		private async global::Cysharp.Threading.Tasks.UniTask RecommendVoiceDownload(global::System.Threading.CancellationToken ct)
		{
			
			LoadTitieBgm();
			global::System.Collections.Generic.List<string> categories = new global::System.Collections.Generic.List<string>();
			categories.Add(global::Sekai.AssetBundleCategory.MysekaiVoice.ToString());
			int requireDownloadCount = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitCategoryDownloadInfo(categories);
			double num = global::System.Math.Round(global::System.Math.Ceiling((double)global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.TotalDownloadFileSize * 10.0 * (1.0 / 1024.0) * (1.0 / 1024.0)) / 10.0, 1, global::System.MidpointRounding.AwayFromZero);
			bool isFinish = false;
			global::System.Action<global::Sekai.AssetBundleManager.DownloadInfo> action2 = default;
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonMediumDialog, null, "WORD_OK", "WORD_CANCEL", () =>
			{
				if (requireDownloadCount >= 1)
				{
					global::Sekai.ScreenManager.Instance.FadeIn(0f, 0.5f);
					global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
					applicationLocalSettings.IsMysekaiVoice = true;
					global::Sekai.ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
					global::System.Action<global::Sekai.AssetBundleManager.DownloadInfo> action = action2;
					
					global::System.Collections.Generic.List<string> categories2 = categories;
					if (action == null)
					{
						action = (action2 = (global::Sekai.AssetBundleManager.DownloadInfo x) =>
						{
							isFinish = true;
							global::Sekai.ScreenManager.Instance.FadeOut(new global::UnityEngine.Color
							{
								r = 1f,
								g = 1f,
								b = 1f,
								a = 1f
							}, 0f, 0.5f);
						});
					}
					
					
				}
				else
				{
					isFinish = true;
				}
			}, () =>
			{
				isFinish = true;
			}, global::Sekai.DisplayLayerType.Layer_Overlay).SetMessageBodyText(string.Format(global::Sekai.WordingManager.Get("MSG_DL_MYSEKAI_VOICE"), num));
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinish, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			global::Sekai.ScreenManager.Instance.ReleaseLoadingScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
		}

		private void LoadTitieBgm()
		{
			try
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Load("BGM_TITLE_2026", "BGM_TITLE_2026.acb");
				uint num = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM("BGM_TITLE_2026");
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void RefreshBGM()
		{
			ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.PlayBGMAsync(currentSite.SiteModel.SiteId, SiteEnvironmentUtility.GetSiteEnvironmentId(currentSite.SiteModel.SiteId)).Forget();
		}

		private void ForcePlayBGM(int phenomenaId)
		{
			ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiBGMManager>.Instance.PlayBGMAsync(currentSite.SiteModel.SiteId, phenomenaId).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask StopMusicPlayBGM(global::System.Threading.CancellationToken ct)
		{
			foreach (FixtureController systemFixture in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetSystemFixtureList(global::Sekai.MysekaiSystemFixtureType.music_play))
			{
				await MysekaiBGMSelectUtility.ExecuteMysekaiMusicPlayEjectApiIfNeeded(global::Sekai.Mysekai.Site.SiteManager.Instance.GetSite(systemFixture.LocatedSiteType).SiteModel.SiteId, systemFixture.FixtureId, systemFixture.ColorId);
			}
			RefreshBGM();
		}

		private void ChangeSiteEnvironment(int phenomenaId, bool isForceBgm = false)
		{
			EventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance;
			int? num = null;
			instance.Publish(MysekaiEventType.ChangeSiteEnvironment, new global::Sekai.Mysekai.Event.ChangeSiteEnvironmentEventData(phenomenaId));
			if (isForceBgm)
			{
				ForcePlayBGM(phenomenaId);
			}
			else
			{
				RefreshBGM();
			}
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
		}

		private async global::Cysharp.Threading.Tasks.UniTask Wait(int ms, global::System.Threading.CancellationToken ct)
		{
			global::Sekai.ScreenManager.Instance.DisableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(ms, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			global::Sekai.ScreenManager.Instance.EnableTapScreen(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.Instance);
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> ConfirmUnitFinish(global::System.Threading.CancellationToken ct)
		{
			bool answer = false;
			bool isFinish = false;
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "MSG_TUTORIAL_NEXT_CONFIRM", "WORD_YES", "WORD_NO", () =>
			{
				answer = true;
				isFinish = true;
			}, () =>
			{
				isFinish = true;
			});
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => isFinish, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			return answer;
		}

		private void ShowGateUI()
		{
			global::Sekai.ScreenLayerMysekaiGateBootData bootArg = new global::Sekai.ScreenLayerMysekaiGateBootData(() =>
			{
				global::Sekai.ScreenManager.Instance.BackUIScreen();
				MysekaiUtility.OnUpdateGateModel();
			});
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiGate, bootArg);
		}

		private void ResetHUDFollowTarget()
		{
			global::Sekai.ScreenLayerMysekaiHome layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiHome>(global::Sekai.MenuScreenType.MysekaiHome);
			if (!(layerComponent == null))
			{
				layerComponent.ResetHUDFollowTarget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayKnockDoorSE(global::System.Threading.CancellationToken ct)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSE("se_knock_door");
			await global::Cysharp.Threading.Tasks.UniTask.Delay(1000, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
		}

		public bool IsCraftMissionCompleted()
		{
			int num;
			using (global::System.Collections.Generic.List<global::Sekai.ApiData.MasterMysekaiNormalMission>.Enumerator enumerator = MysekaiMissionUtility.GetChildMissions(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId).GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						num = 6;
						break;
					}
					global::Sekai.ApiData.MasterMysekaiNormalMission current = enumerator.Current;
					if (MysekaiMissionUtility.GetMissionUserData(current.mysekaiNormalMissionSheetId, current.id).MissionStatus == global::Sekai.MysekaiMissionStatus.not_achieved)
					{
						global::Sekai.MysekaiNormalMissionType normalMissionType = current.NormalMissionType;
						if ((uint)normalMissionType <= 16u && (((((uint)(1 << (int)normalMissionType) >> 1) & 7) << 1) | ((((uint)(1 << (int)normalMissionType) >> 5) & 1) << 5) | ((((uint)(1 << (int)normalMissionType) >> 16) & 1) << 16)) != 0)
						{
							num = 5;
							break;
						}
					}
				}
			}
			return num != 5;
		}

		private void VisibleFixtureList(global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixtures, bool isVisible)
		{
			foreach (FixtureController fixture in fixtures)
			{
				if (fixture != null && fixture.ViewObject != null)
				{
					fixture.ViewObject.SetActive(isVisible);
				}
			}
		}
	}
}
