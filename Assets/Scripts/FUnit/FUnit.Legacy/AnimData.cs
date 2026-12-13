using System;

namespace FUnit.Legacy
{
	public class AnimData
	{
		public string MorphString { get; private set; }

		public string VisibleString { get; private set; }

		public string CameraString { get; private set; }

		public AnimData()
		{
			MorphString = "";
			VisibleString = "";
			CameraString = "";
		}

		public AnimData(string inText)
		{
			MorphString = "";
			VisibleString = "";
			CameraString = "";
			SplitAnimData(inText);
		}

		public bool SplitAnimData(string inText)
		{
			string[] array = inText.Split("\r\n".ToCharArray(), global::System.StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= 4)
			{
				if (" " == null)
				{
					throw new global::System.NullReferenceException();
				}
				string[] array2 = array[0].Split(" ".ToCharArray());
				if (array2.Length == 2 && !(array2[0] != "RTU_AnimData") && !(array2[1] != "1") && int.TryParse(array[1], out var result) && int.TryParse(array[2], out var result2) && int.TryParse(array[3], out var result3))
				{
					int num = inText.IndexOf('@');
					if (num != -1)
					{
						MorphString = inText.Substring(num + 1, result);
						VisibleString = inText.Substring(result + (num + 1), result2);
						CameraString = inText.Substring(result2 + (result + (num + 1)), result3);
						return true;
					}
				}
			}
			return false;
		}

		public void Clear()
		{
			MorphString = "";
			VisibleString = "";
			CameraString = "";
		}
	}
}
