using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiConstants
	{
		public enum HarvestActionStackType
		{
			None,
			Harvest,
			Gather
		}

		public static readonly float PLAYER_HEIGHT = 1f;

		public static readonly global::UnityEngine.Vector2 CHARACTER_SIZE_XZ = new global::UnityEngine.Vector2
		{
			x = 1f,
			y = 1f
		};

		public static readonly float TILE_SCALE = 0.25f;

		public static readonly float NPC_GATHERING_ARRIVAL_DISTANCE = 0.25f;

		public const int COMMON_SOME_CHARACTER_TALK_MIN_MEMBER_COUNT = 2;

		public const int COMMON_SOME_CHARACTER_TALK_MAX_MEMBER_COUNT = 5;

		public static readonly float NAVMESH_DATA_AREA_HEIGHT = 2.5f;

		public const int NONE_ACTION_POINT_SEARCH_RANGE = 2;

		public static readonly float FIXTURE_TOUCH_SIZE_Y = 0.125f;

		public static readonly global::UnityEngine.Vector3 TILE_SIZE = new global::UnityEngine.Vector3
		{
			x = 0.25f,
			y = 0.25f,
			z = 0.25f
		};

		public const float UI_ANIMATION_TIME = 0.2f;

		public const int INVALID_FIXTURE_ID = -1;

		public const int FLOOR_EDIT_CAMERA_PITCH_BASE = 55;

		public const float CHANGE_SITE_ANIMATION_DELAY_TIME = 1.1f;

		public const string PLAYER_ASSET_PATH = "Mysekai/Player/Prefab/MysekaiPlayerView";

		public static readonly string[] PLAYER_PREFAB_SCENES = new string[1] { "Mysekai" };

		public const string PLAYER_GIMMICK_SWITCH_ANIMATION = "c_000_mov_fixture_action_01_01";

		public const string PLAYER_ENTER_HOUSE_ANIMATION_TRIGGER = "fixture_u000_hou_ext0001_house_house1_013_O";

		public const string PLAYER_EXIT_HOUSE_ANIMATION_TRIGGER = "fixture_u000_hou_ext0001_house_house1_011_O";

		public const string NPC_ENTER_HOUSE_ANIMATION_TRIGGER = "fixture_cw_all_ext0001_house_house1_011_O";

		public const string NPC_EXIT_HOUSE_ANIMATION_TRIGGER = "fixture_cw_all_ext0001_house_house1_013_O";

		public const string FIXTURE_ENTER_HOUSE_PLAYER_ANIMATION_TRIGGER = "PlayerOn";

		public const string FIXTURE_EXIT_HOUSE_PLAYER_ANIMATION_TRIGGER = "PlayerOff";

		public const string FIXTURE_ENTER_HOUSE_NPC_ANIMATION_TRIGGER = "NPCOn";

		public const string FIXTURE_EXIT_HOUSE_NPC_ANIMATION_TRIGGER = "NPCOff";

		public const string FIXTURE_EXIT_HOUSE_NPC_ANIMATION_STATE = "NPCOffState";

		public const string PLAYER_ENTER_HOUSE_ANIMATION = "act_u000_hou_house_open_013_o";

		public const string PLAYER_EXIT_HOUSE_ANIMATION = "act_u000_hou_house_open_011_o";

		public const string PLAYER_ENTER_MYROOM_ANIMATION = "c_000_mov_myroom_action_02";

		public const string PLAYER_EXIT_MYROOM_ANIMATION = "act_u000_hou_house_open_023_o";

		public const string PLAYER_CRAFT_ANIMATION = "mov_u000_site_craft01_o";

		public const string PLAYER_DRAW_ANIMATION = "mov_u000_site_canvas_o";

		public const string PLAYER_SKETCH_ANIMATION = "mov_u000_site_drawingboard01_o";

		public const string PLAYER_REFRESH_ANIMATION = "c_000_other_house1_003";

		public const string MYSEKAI_NAVMESH_LAYER = "MysekaiNavMeshBuildTarget";

		public const string MYSEKAI_3D_PREVIEW_LAYER = "Mysekai3DPreview";

		public const int NPC_MAX_TALK_COUNT = 4;

		public const float NPC_TWEET_TIME = 5f;

		public const string ANIMATION_SUFFIX_LOOP = "_L";

		public const string ANIMATION_SUFFIX_START = "_S";

		public const string ANIMATION_SUFFIX_END = "_E";

		public const string ANIMATION_SUFFIX_ONESHOT = "_O";

		public const string PLAYER_UNIQUE_MOTION_ASSETBUNDLE_SUFFIX_NAME = "unique";

		public const string CutSceneParentName = "CutSceneRoot";

		public const int MYSEKAI_FIXTURE_MAIN_GENRE_ALL = 1;

		public const int MAIN_GENRE_ID_DISPLAY = 5;

		public const int MAIN_GENRE_ID_CANVAS = 6;

		public const int MAIN_GENRE_ID_GOODS = 27;

		public const int SUB_GENRE_ID_PHOTO = 30;

		public const int CHARACTER_RANDOM_POSITION_SEARCH_COUNT = 5;

		public const int CHARACTER_NEAREST_TELEPORT_SEARCH_COUNT = 24;

		public static readonly float WARP_DELAY_TIME = 1f;

		public const float NPC_WALKABLE_DISTANCE = 3f;

		public const float NPC_AFTER_COME_CHARACTER_COMMUNICATION_MOVE_DISTANCE = 2f;

		public const string NPC_APPEAR_FROM_GATE_ASSET_BUNDLE_NAME = "mysekai/fixture_timeline/mdl_non0006_gate_lon1";

		public const string NPC_APPEAR_FROM_GATE_FIRST = "tl_visitgate_w_001";

		public const string NPC_APPEAR_FROM_GATE_MIDDLE = "tl_visitgate_w_002";

		public const string NPC_APPEAR_FROM_GATE_LAST = "tl_visitgate_w_003";

		public const string NPC_ROTATE_MOTION_NAME_45_R = "mov_cw_normal_turn45_r";

		public const string NPC_ROTATE_MOTION_NAME_90_R = "mov_cw_normal_turn90_r";

		public const string NPC_ROTATE_MOTION_NAME_180_R = "mov_cw_normal_turn180_r";

		public const string NPC_ROTATE_MOTION_NAME_45_L = "mov_cw_normal_turn45_l";

		public const string NPC_ROTATE_MOTION_NAME_90_L = "mov_cw_normal_turn90_l";

		public const string NPC_ROTATE_MOTION_NAME_180_L = "mov_cw_normal_turn180_l";

		public const string NPC_ROTATE_MOTION_NAME_45_R_MALE = "mov_cm_normal_turn45_r";

		public const string NPC_ROTATE_MOTION_NAME_90_R_MALE = "mov_cm_normal_turn90_r";

		public const string NPC_ROTATE_MOTION_NAME_180_R_MALE = "mov_cm_normal_turn180_r";

		public const string NPC_ROTATE_MOTION_NAME_45_L_MALE = "mov_cm_normal_turn45_l";

		public const string NPC_ROTATE_MOTION_NAME_90_L_MALE = "mov_cm_normal_turn90_l";

		public const string NPC_ROTATE_MOTION_NAME_180_L_MALE = "mov_cm_normal_turn180_l";

		public const string PLAYER_FOOT_EFFECT_POOL_KEY = "PlayerFootEffect";

		public const string DEFAULT_EFFECT_POOL_KEY = "DefaultEffect";

		public const string CHARACTER_NORMAL_IDLE_MOTION_NAME = "mov_cw_normal_idle001";

		public const float MOVE_IN_SITE_MAP_DURATION = 0.5f;

		public const int BOOST_STAMINA_STOCK_MAX = 9;

		public const float SITE_MOVE_CAMERA_ROTATION_TIME = 0.5f;

		public const float LEARN_SITE_CAMERA_ROTATION_TIME = 1.3f;

		public const float DROP_ITEM_MIN_DISTANCE = 0.6f;

		public const float DROP_ITEM_MAX_DISTANCE = 1f;

		public const float DROP_ITEM_WOOD_MINERAL_MIN_DISTANCE = 0.7f;

		public const float HARVEST_SITE_RAY_ORIGIN_ADJUST_Y = 50f;

		public const float DROP_ITEM_WOOD_MINERAL_MAX_DISTANCE = 1.2f;

		public const string SECRET_SITE_OPEN_ICON_COLOR = "#C5C5C5";

		public const string SECRET_SITE_HIDE_ICON_COLOR = "#D9D9D9";

		public const string SITE_MAP_HIDE_CLOUD_ASSET_NAME = "hide_cloud";

		public const string SITE_MAP_SEKAI_EFFECT_ASSET_NAME = "sekai_effect";

		public const string SITE_MAP_OPEN_SECRET_CLOUD_ASSET_NAME = "sitemap_secret_site";

		public const string SITE_MAP_HIDE_SECRET_CLOUD_ASSET_NAME = "sitemap_secret_site_hide";

		public const string SITE_MAP_OPEN_CLOUD_ASSET_NAME = "open_cloud";

		public const string MYSEKAI_HARVEST_TREASURE_BOX_ICON_ASSET_NAME = "icon_treasurebox_h72";

		public const string MYSEKAI_HARVEST_PAPER_AIRPLANE_ICON_ASSET_NAME = "icon_paperplane_h72";

		public const string MYSEKAI_EVENT_BREAK_TIME_ICON_ASSET_NAME = "icon_refresh_h72_wh";

		public const string PLAYER_SITE_MOVE_START_ANIMATION = "mov_u000_site_cannon01_s";

		public const string PLAYER_SITE_MOVE_START_ANIMATION_2 = "mov_u000_site_cannon01_s2";

		public const string PLAYER_SITE_MOVE_MIDDLE_ANIMATION = "mov_u000_site_cannon01_l";

		public const string PLAYER_SITE_MOVE_END_ANIMATION = "mov_u000_site_cannon01_e";

		public const string PLAYER_SITE_MOVE_END_ANIMATION_2 = "mov_u000_site_cannon02_e";

		public const string PLAYER_WOOD_ANIMATION2 = "mov_u000_site_ax";

		public const string PLAYER_MINERAL_ANIMATION2 = "mov_u000_site_pickax";

		public const string PLAYER_PLANT_ANIMATION = "mov_u000_site_pick001_o";

		public const string PLAYER_TREASURE_BOX_ANIMATION = "mov_u000_site_treasure01_o";

		public const string PLAYER_TONE_ANIMATION = "mov_u000_site_listen01_o";

		public const string PLAYER_OTHER_ANIMATION = "mov_u000_site_pick04_o";

		public const string PLAYER_IDLE_ANIMATION = "c_000_mov_idle_00";

		public const string PLAYER_TOOLBOX_ANIMATION = "mov_u000_site_toolbox01_o";

		public const string PLAYER_DRIFTAGE_ANIMATION = "mov_u000_site_barrel01_o";

		public const string PLAYER_BIRTHDAY_PLANT_ANIMATION = "mov_u000_site_birthday_plant01_o";

		public const string PLAYER_WALK_ANIMATION = "c_000_mov_walk_00";

		public const string KIRAKIRA_DROP_ITEM_ASSET_NAME = "mdl_site_glassball_common_glassballdrop01";

		public const string KIRAKIRA_DROP_ITEM_RARITY3_ASSET_NAME = "mdl_site_glassball_common_glassballdrop03";

		public const string MUSIC_RECORD_DROP_ITEM_ASSET_NAME = "mdl_site_record_common_recorddrop01";

		public const string BLUE_PRINT_DROP_ITEM_ASSET_NAME = "mdl_site_blueprint_common_blueprintdrop01";

		public const string BIRTHDAY_PLANT_DROP_ITEM_ASSET_FORMAT = "mdl_site_dewdrop_birthday_dew1{0:D2}";

		public const float LOOK_AT_HARVEST_TARGET_TIME = 0.2f;

		public const string PLAYER_DELIVERY_START_ANIMATION = "mov_u000_site_droplet01_s";

		public const string PLAYER_DELIVERY_LOOP_ANIMATION = "mov_u000_site_droplet01_l";

		public const string PLAYER_DELIVERY_END_ANIMATION = "mov_u000_site_droplet01_e";

		public static global::UnityEngine.Vector3 HALF_TILE_SIZE
		{
			get
			{
				float x = TILE_SIZE.x;
				float y = TILE_SIZE.y;
				float z = TILE_SIZE.z;
				return new global::UnityEngine.Vector3
				{
					x = x * 0.5f,
					y = y * 0.5f,
					z = z * 0.5f
				};
			}
		}
	}
}
