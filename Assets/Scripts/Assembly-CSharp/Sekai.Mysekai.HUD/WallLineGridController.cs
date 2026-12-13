using System;
using UnityEngine;

namespace Sekai.Mysekai.HUD
{
	public class WallLineGridController : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		private GridLine[] _gridLines;

		private static readonly global::UnityEngine.Vector3 X = new global::UnityEngine.Vector3
		{
			x = 1f
		};

		private static readonly global::UnityEngine.Vector3 Y = new global::UnityEngine.Vector3
		{
			y = 1f
		};

		private static readonly global::UnityEngine.Vector3 Z = new global::UnityEngine.Vector3
		{
			z = 1f
		};

		private MaterialLibrary MaterialLibrary => MysekaiGridManager.Settings.WallMaterialLibrary;

		public void CreateLineMesh(global::Sekai.Mysekai.GridBound bound)
		{
			global::Sekai.Mysekai.LocationData location = bound.Min.GetLocation();
			global::Sekai.Mysekai.LocationData location2 = bound.Max.GetLocation();
			MysekaiGridSettings settings = MysekaiGridManager.Settings;
			float verticleLineSize = settings.VerticleLineSize;
			float horizontalLineSize = settings.HorizontalLineSize;
			float wallGridOffsetZ = settings.WallGridOffsetZ;
			float wallGridOffsetZ2 = settings.WallGridOffsetZ;
			global::UnityEngine.Vector3 y = Y;
			global::UnityEngine.Vector3 x = X;
			global::UnityEngine.Vector3 z = Z;
			global::UnityEngine.Vector3 z2 = Z;
			global::UnityEngine.Vector3 x2 = X;
			if (_gridLines == null)
			{
				_gridLines = new GridLine[4];
				GridLine[] gridLines = _gridLines;
				for (long num = 0L; num < gridLines.Length; num++)
				{
					GridLine gridLine = GridFactory.CreateGridLine(transform);
					if (gridLine is not null)
					{
						object obj = gridLine;
						if (((!gridLines.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					gridLines[(nint)num] = gridLine;
					gridLines = _gridLines;
				}
			}
			global::UnityEngine.Material gridLine2 = MysekaiGridManager.Settings.WallMaterialLibrary.GridLine;
			MaterialLibrary wallMaterialLibrary = MysekaiGridManager.Settings.WallMaterialLibrary;
			GridLine[] gridLines2 = _gridLines;
			global::UnityEngine.Material dottedGridLine = wallMaterialLibrary.DottedGridLine;
			GridLine gridLine3 = gridLines2[0];
			if (gridLine3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			gridLine3.CreateMesh(gridLine2, dottedGridLine, new GridLineMeshSettings
			{
				HLineWidth = horizontalLineSize,
				VLineWidth = verticleLineSize,
				HLineCount = bound.TileCount.y + 1,
				VLineCount = bound.TileCount.x + 1,
				SolidHLineInterval = 4,
				SolidVLineInterval = 4,
				Min = 
				{
					x = location.Min.x,
					y = location.Min.y
				},
				Max = 
				{
					x = location2.Max.x,
					y = location2.Max.y
				},
				Z = location2.Max.z - wallGridOffsetZ,
				FaceRight = x,
				FaceUp = y,
				FaceNormal = z
			});
			_gridLines[0].gameObject.name = "PlusZ";
			GridLine gridLine4 = _gridLines[1];
			if (gridLine4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			gridLine4.CreateMesh(gridLine2, dottedGridLine, new GridLineMeshSettings
			{
				HLineWidth = horizontalLineSize,
				VLineWidth = verticleLineSize,
				HLineCount = bound.TileCount.y + 1,
				VLineCount = bound.TileCount.x + 1,
				SolidHLineInterval = 4,
				SolidVLineInterval = 4,
				Min = 
				{
					x = location.Min.x,
					y = location.Min.y
				},
				Max = 
				{
					x = location2.Max.x,
					y = location2.Max.y
				},
				Z = location.Min.z + wallGridOffsetZ2,
				FaceRight = x,
				FaceUp = y,
				FaceNormal = z,
				IsReverse = true
			});
			_gridLines[1].gameObject.name = "MinusZ";
			GridLine gridLine5 = _gridLines[2];
			if (gridLine5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			gridLine5.CreateMesh(gridLine2, dottedGridLine, new GridLineMeshSettings
			{
				HLineWidth = horizontalLineSize,
				VLineWidth = verticleLineSize,
				HLineCount = bound.TileCount.y + 1,
				VLineCount = bound.TileCount.z + 1,
				SolidHLineInterval = 4,
				SolidVLineInterval = 4,
				Min = 
				{
					x = location.Min.z,
					y = location.Min.y
				},
				Max = 
				{
					x = location2.Max.z,
					y = location2.Max.y
				},
				Z = location2.Max.x - wallGridOffsetZ2,
				FaceRight = z2,
				FaceUp = y,
				FaceNormal = x2,
				IsReverse = true
			});
			_gridLines[2].gameObject.name = "PlusX";
			GridLine gridLine6 = _gridLines[3];
			if (gridLine6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			gridLine6.CreateMesh(gridLine2, dottedGridLine, new GridLineMeshSettings
			{
				HLineWidth = horizontalLineSize,
				VLineWidth = verticleLineSize,
				HLineCount = bound.TileCount.y + 1,
				VLineCount = bound.TileCount.z + 1,
				SolidHLineInterval = 4,
				SolidVLineInterval = 4,
				Min = 
				{
					x = location.Min.z,
					y = location.Min.y
				},
				Max = 
				{
					x = location2.Max.z,
					y = location2.Max.y
				},
				Z = location.Min.x + wallGridOffsetZ2,
				FaceRight = z2,
				FaceUp = y,
				FaceNormal = x2
			});
			_gridLines[3].gameObject.name = "MinusX";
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
			GridLine[] gridLines = _gridLines;
			if (gridLines == null)
			{
				return;
			}
			int num = gridLines.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				GridLine gridLine = gridLines[(nint)num2];
				if (gridLine is not null)
				{
					gridLine.Dispose();
					num3 = (uint)gridLines.Length;
				}
				if (num2 + 1L >= (int)num3)
				{
					break;
				}
				num2++;
			}
		}
	}
}
