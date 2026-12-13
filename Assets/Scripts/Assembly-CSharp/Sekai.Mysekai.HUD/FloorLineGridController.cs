using System;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public class FloorLineGridController : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private GridLine _line;

		private MaterialLibrary MaterialLibrary => MysekaiGridManager.Settings.FloorMaterialLibrary;

		public void RefreshView(global::Sekai.Mysekai.GridBound bound)
		{
			if (_line is null)
			{
				_line = GridFactory.CreateGridLine(transform);
			}
			MysekaiGridSettings settings = MysekaiGridManager.Settings;
			global::Sekai.Mysekai.LocationData location = bound.Min.GetLocation();
			global::Sekai.Mysekai.LocationData location2 = bound.Max.GetLocation();
			float verticleLineSize = settings.VerticleLineSize;
			float horizontalLineSize = settings.HorizontalLineSize;
			GridLine line = _line;
			global::UnityEngine.Material gridLine = MysekaiGridManager.Settings.FloorMaterialLibrary.GridLine;
			MaterialLibrary floorMaterialLibrary = MysekaiGridManager.Settings.FloorMaterialLibrary;
			if (line is null)
			{
				throw new global::System.NullReferenceException();
			}
			line.CreateMesh(gridLine, floorMaterialLibrary.DottedGridLine, new GridLineMeshSettings
			{
				HLineWidth = horizontalLineSize,
				VLineWidth = verticleLineSize,
				HLineCount = bound.TileCount.z + 1,
				VLineCount = bound.TileCount.x + 1,
				SolidHLineInterval = 4,
				SolidVLineInterval = 4,
				Min = 
				{
					x = location.Min.x,
					y = location.Min.z
				},
				Max = 
				{
					x = location2.Max.x,
					y = location2.Max.z
				},
				FaceRight = 
				{
					x = 1f
				},
				FaceUp = 
				{
					z = 1f
				},
				FaceNormal = 
				{
					y = 1f
				}
			});
		}

		public void SetShow()
		{
			gameObject.SetActive(value: true);
		}

		public void SetHide()
		{
			gameObject.SetActive(value: false);
		}

		public void Dispose()
		{
			_line?.Dispose();
		}
	}
}
