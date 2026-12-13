using System;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class UpdateEditActionSelectorEventData : MysekaiEventDataBase
	{
		public enum ContentListSetType
		{
			None,
			Hide,
			Show,
			ShowMax
		}

		private const float FLOOR_OFFSET_MIN = 0.75f;

		private const float FLOOR_OFFSET_MAX = 1.55f;

		private const float WALL_OFFSET_MIN = 0.4f;

		private const float WALL_OFFSET_MAX = 1f;

		public global::UnityEngine.Transform TargetTransform { get; }

		public global::UnityEngine.Vector3 Target { get; }

		public bool IsShowSelector { get; }

		public bool IsShowDeleteButton { get; }

		public bool IsEnableDeleteButton { get; }

		public bool IsEnableCancelButton { get; }

		public bool IsShowRotation { get; }

		public bool IsEnableRotation { get; }

		public bool IsEnableDecideButton { get; }

		public bool IsUpdatePosition { get; }

		public float Offset { get; }

		public ContentListSetType ContentListSetTypeValue { get; }

		public UpdateEditActionSelectorEventData(FixtureController target, ActionSelectorVisibility visibility, bool isUpdatePosition, ContentListSetType contentListSetType)
			: base(MysekaiEventType.UpdateEditActionSelector)
		{
			TargetTransform = target.ViewObject.transform;
			Target = TargetTransform.position;
			IsShowSelector = visibility.IsShowSelector;
			IsShowDeleteButton = (visibility.IsShowDeleteButton ? 1uL : 0uL) << 8 != 0L;
			IsShowRotation = (visibility.IsShowRotation ? 1uL : 0uL) << 16 != 0L;
			IsEnableDeleteButton = (visibility.IsEnableDeleteButton ? 1uL : 0uL) << 24 != 0L;
			IsEnableRotation = (visibility.IsEnableRotation ? 1uL : 0uL) << 32 != 0L;
			IsEnableDecideButton = (visibility.IsEnableDecideButton ? 1uL : 0uL) << 40 != 0L;
			ContentListSetTypeValue = contentListSetType;
			IsEnableCancelButton = (visibility.IsEnableCancelButton ? 1uL : 0uL) << 48 != 0L;
			IsUpdatePosition = isUpdatePosition;
			Offset = CreateFixtureOffset(target);
		}

		public UpdateEditActionSelectorEventData(global::UnityEngine.Vector3 position, ActionSelectorVisibility visibility, ContentListSetType contentListSetType)
			: base(MysekaiEventType.UpdateEditActionSelector)
		{
			TargetTransform = null;
			Target = position;
			IsUpdatePosition = true;
			IsShowSelector = visibility.IsShowSelector;
			IsShowDeleteButton = (visibility.IsShowDeleteButton ? 1uL : 0uL) << 8 != 0L;
			IsShowRotation = (visibility.IsShowRotation ? 1uL : 0uL) << 16 != 0L;
			IsEnableDeleteButton = (visibility.IsEnableDeleteButton ? 1uL : 0uL) << 24 != 0L;
			IsEnableRotation = (visibility.IsEnableRotation ? 1uL : 0uL) << 32 != 0L;
			IsEnableDecideButton = (visibility.IsEnableDecideButton ? 1uL : 0uL) << 40 != 0L;
			IsEnableCancelButton = (visibility.IsEnableCancelButton ? 1uL : 0uL) << 48 != 0L;
			Offset = 0.75f;
			ContentListSetTypeValue = contentListSetType;
		}

		private float CreateFixtureOffset(FixtureController target)
		{
			global::Sekai.MysekaiSettableLayoutType settableLayoutType = target.GetSettableLayoutType();
			global::UnityEngine.Vector3Int gridSizeOrigin = target.GridSizeOrigin;
			float num2;
			if (settableLayoutType != global::Sekai.MysekaiSettableLayoutType.wall)
			{
				global::UnityEngine.Vector3Int gridSizeOrigin2 = target.GridSizeOrigin;
				global::UnityEngine.Vector3Int gridSizeOrigin3 = target.GridSizeOrigin;
				if (((float)gridSizeOrigin3.z * 0.9f + ((float)gridSizeOrigin.x * 0.9f + (float)gridSizeOrigin2.y * 1.5f)) / 3f * 0.38f < 0.75f)
				{
					return 0.75f;
				}
				float num = ((float)gridSizeOrigin3.z * 0.9f + ((float)gridSizeOrigin.x * 0.9f + (float)gridSizeOrigin2.y * 1.5f)) / 3f * 0.38f;
				num2 = 1.55f;
				float num3 = num2;
				float num4 = num;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				return (num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))));
			}
			if ((float)gridSizeOrigin.y * 0.3f < 0.4f)
			{
				return 0.4f;
			}
			float num7 = (float)gridSizeOrigin.y * 0.3f;
			num2 = 1f;
			float num8 = num2;
			float num9 = num7;
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			return (num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9)))));
		}
	}
}
