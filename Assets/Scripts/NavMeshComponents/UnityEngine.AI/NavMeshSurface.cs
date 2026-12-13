using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

namespace UnityEngine.AI
{
	[global::UnityEngine.AddComponentMenu("Navigation/NavMeshSurface", 30)]
	[global::UnityEngine.ExecuteAlways]
	[global::UnityEngine.HelpURLAttribute("https://github.com/Unity-Technologies/NavMeshComponents#documentation-draft")]
	[global::UnityEngine.DefaultExecutionOrder(-102)]
	public class NavMeshSurface : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private int m_AgentTypeID;

		[global::UnityEngine.SerializeField]
		private CollectObjects m_CollectObjects;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_Size;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_Center;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.LayerMask m_LayerMask;

		[global::UnityEngine.SerializeField]
		private NavMeshCollectGeometry m_UseGeometry;

		[global::UnityEngine.SerializeField]
		private int m_DefaultArea;

		[global::UnityEngine.SerializeField]
		private bool m_IgnoreNavMeshAgent;

		[global::UnityEngine.SerializeField]
		private bool m_IgnoreNavMeshObstacle;

		[global::UnityEngine.SerializeField]
		private bool m_OverrideTileSize;

		[global::UnityEngine.SerializeField]
		private int m_TileSize;

		[global::UnityEngine.SerializeField]
		private bool m_OverrideVoxelSize;

		[global::UnityEngine.SerializeField]
		private float m_VoxelSize;

		[global::UnityEngine.SerializeField]
		private bool m_BuildHeightMesh;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_BakedNavMeshData")]
		[global::UnityEngine.SerializeField]
		private NavMeshData m_NavMeshData;

		private NavMeshDataInstance m_NavMeshDataInstance;

		private global::UnityEngine.Vector3 m_LastPosition;

		private global::UnityEngine.Quaternion m_LastRotation;

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshSurface> s_NavMeshSurfaces = new global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshSurface>();

		public int agentTypeID
		{
			get
			{
				return m_AgentTypeID;
			}
			set
			{
				m_AgentTypeID = value;
			}
		}

		public CollectObjects collectObjects
		{
			get
			{
				return m_CollectObjects;
			}
			set
			{
				m_CollectObjects = value;
			}
		}

		public global::UnityEngine.Vector3 size
		{
			get
			{
				return m_Size;
			}
			set
			{
				m_Size = value;
			}
		}

		public global::UnityEngine.Vector3 center
		{
			get
			{
				return m_Center;
			}
			set
			{
				m_Center = value;
			}
		}

		public global::UnityEngine.LayerMask layerMask
		{
			get
			{
				return m_LayerMask;
			}
			set
			{
				m_LayerMask = value;
			}
		}

		public NavMeshCollectGeometry useGeometry
		{
			get
			{
				return m_UseGeometry;
			}
			set
			{
				m_UseGeometry = value;
			}
		}

		public int defaultArea
		{
			get
			{
				return m_DefaultArea;
			}
			set
			{
				m_DefaultArea = value;
			}
		}

		public bool ignoreNavMeshAgent
		{
			get
			{
				return m_IgnoreNavMeshAgent;
			}
			set
			{
				m_IgnoreNavMeshAgent = value;
			}
		}

		public bool ignoreNavMeshObstacle
		{
			get
			{
				return m_IgnoreNavMeshObstacle;
			}
			set
			{
				m_IgnoreNavMeshObstacle = value;
			}
		}

		public bool overrideTileSize
		{
			get
			{
				return m_OverrideTileSize;
			}
			set
			{
				m_OverrideTileSize = value;
			}
		}

		public int tileSize
		{
			get
			{
				return m_TileSize;
			}
			set
			{
				m_TileSize = value;
			}
		}

		public bool overrideVoxelSize
		{
			get
			{
				return m_OverrideVoxelSize;
			}
			set
			{
				m_OverrideVoxelSize = value;
			}
		}

		public float voxelSize
		{
			get
			{
				return m_VoxelSize;
			}
			set
			{
				m_VoxelSize = value;
			}
		}

		public bool buildHeightMesh
		{
			get
			{
				return m_BuildHeightMesh;
			}
			set
			{
				m_BuildHeightMesh = value;
			}
		}

		public NavMeshData navMeshData
		{
			get
			{
				return m_NavMeshData;
			}
			set
			{
				m_NavMeshData = value;
			}
		}

		public static global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshSurface> activeSurfaces => s_NavMeshSurfaces;

		private void OnEnable()
		{
			Register(this);
			AddData();
		}

		private void OnDisable()
		{
			m_NavMeshDataInstance.Remove();
			m_NavMeshDataInstance = default;
			Unregister(this);
		}

		public void AddData()
		{
			if (!m_NavMeshDataInstance.valid)
			{
				if (m_NavMeshData != null)
				{
					m_NavMeshDataInstance = NavMesh.AddNavMeshData(m_NavMeshData, transform.position, transform.rotation);
					m_NavMeshDataInstance.owner = this;
				}
				m_LastPosition = transform.position;
				m_LastRotation = transform.rotation;
			}
		}

		public void RemoveData()
		{
			m_NavMeshDataInstance.Remove();
			m_NavMeshDataInstance = default;
		}

		public NavMeshBuildSettings GetBuildSettings()
		{
			NavMeshBuildSettings settingsByID = NavMesh.GetSettingsByID(m_AgentTypeID);
			if (settingsByID.agentTypeID == -1)
			{
				global::UnityEngine.Debug.LogWarning("No build settings for agent type ID " + (int)m_AgentTypeID, this);
				settingsByID.agentTypeID = m_AgentTypeID;
			}
			if (m_OverrideTileSize)
			{
				settingsByID.overrideTileSize = true;
				settingsByID.tileSize = m_TileSize;
			}
			if (m_OverrideVoxelSize)
			{
				settingsByID.overrideVoxelSize = true;
				settingsByID.voxelSize = m_VoxelSize;
			}
			return settingsByID;
		}

		public void BuildNavMesh()
		{
			global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildSource> sources = CollectSources();
			float x = m_Center.x;
			float y = m_Center.y;
			float z = m_Center.z;
			float x2 = m_Size.x;
			float y2 = m_Size.y;
			float z2 = m_Size.z;
			NavMeshData navMeshData = NavMeshBuilder.BuildNavMeshData(localBounds: ((m_CollectObjects | CollectObjects.Children) != CollectObjects.Children) ? new global::UnityEngine.Bounds
			{
				center = new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				},
				extents = new global::UnityEngine.Vector3
				{
					x = global::System.Math.Abs(x2) * 0.5f,
					y = global::System.Math.Abs(y2) * 0.5f,
					z = global::System.Math.Abs(z2) * 0.5f
				}
			} : CalculateWorldBounds(sources), buildSettings: GetBuildSettings(), sources: sources, position: transform.position, rotation: transform.rotation);
			if (navMeshData != null)
			{
				navMeshData.name = gameObject.name;
				m_NavMeshDataInstance.Remove();
				m_NavMeshDataInstance = default;
				m_NavMeshData = navMeshData;
				if (isActiveAndEnabled)
				{
					AddData();
				}
			}
		}

		public global::UnityEngine.AsyncOperation UpdateNavMesh(NavMeshData data)
		{
			global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildSource> sources = CollectSources();
			float x = m_Center.x;
			float y = m_Center.y;
			float z = m_Center.z;
			float x2 = m_Size.x;
			float y2 = m_Size.y;
			float z2 = m_Size.z;
			return NavMeshBuilder.UpdateNavMeshDataAsync(localBounds: ((m_CollectObjects | CollectObjects.Children) != CollectObjects.Children) ? new global::UnityEngine.Bounds
			{
				center = new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				},
				extents = new global::UnityEngine.Vector3
				{
					x = global::System.Math.Abs(x2) * 0.5f,
					y = global::System.Math.Abs(y2) * 0.5f,
					z = global::System.Math.Abs(z2) * 0.5f
				}
			} : CalculateWorldBounds(sources), data: data, buildSettings: GetBuildSettings(), sources: sources);
		}

		private static void Register(NavMeshSurface surface)
		{
			if (s_NavMeshSurfaces.Count == 0)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(NavMesh.onPreUpdate, new NavMesh.OnNavMeshPreUpdate(UpdateActive));
				if (obj is not null && !(obj is NavMesh.OnNavMeshPreUpdate))
				{
					throw new global::System.InvalidCastException();
				}
				if ((NavMesh.onPreUpdate = obj as NavMesh.OnNavMeshPreUpdate) != null && !(obj is NavMesh.OnNavMeshPreUpdate))
				{
					throw new global::System.InvalidCastException();
				}
			}
			if (!s_NavMeshSurfaces.Contains(surface))
			{
				s_NavMeshSurfaces.Add(surface);
			}
		}

		private static void Unregister(NavMeshSurface surface)
		{
			bool flag = s_NavMeshSurfaces.Remove(surface);
			if (s_NavMeshSurfaces.Count == 0)
			{
				global::System.Delegate obj = global::System.Delegate.Remove(NavMesh.onPreUpdate, new NavMesh.OnNavMeshPreUpdate(UpdateActive));
				if (obj is not null && !(obj is NavMesh.OnNavMeshPreUpdate))
				{
					throw new global::System.InvalidCastException();
				}
				if ((NavMesh.onPreUpdate = obj as NavMesh.OnNavMeshPreUpdate) != null && !(obj is NavMesh.OnNavMeshPreUpdate))
				{
					throw new global::System.InvalidCastException();
				}
			}
		}

		private static void UpdateActive()
		{
			for (int num = 0; num < s_NavMeshSurfaces.Count; num++)
			{
				s_NavMeshSurfaces[num].UpdateDataIfTransformChanged();
			}
		}

		private void AppendModifierVolumes(ref global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildSource> sources)
		{
			global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshModifierVolume> list;
			if (m_CollectObjects == CollectObjects.Children)
			{
				list = new global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshModifierVolume>(GetComponentsInChildren<NavMeshModifierVolume>());
				int num = list.RemoveAll((NavMeshModifierVolume navMeshModifierVolume) => !navMeshModifierVolume.isActiveAndEnabled);
			}
			else
			{
				list = NavMeshModifierVolume.activeModifiers;
			}
			foreach (NavMeshModifierVolume item2 in list)
			{
				if ((((uint)(int)m_LayerMask >> item2.gameObject.layer) & 1) != 0 && item2.AffectsAgentType(m_AgentTypeID))
				{
					global::UnityEngine.Vector3 pos = item2.transform.TransformPoint(item2.center);
					global::UnityEngine.Vector3 lossyScale = item2.transform.lossyScale;
					float x = item2.size.x;
					float y = item2.size.y;
					float z = item2.size.z;
					NavMeshBuildSource item = new NavMeshBuildSource
					{
						shape = NavMeshBuildSourceShape.ModifierBox,
						transform = global::UnityEngine.Matrix4x4.TRS(pos, item2.transform.rotation, global::UnityEngine.Vector3.one),
						size = new global::UnityEngine.Vector3
						{
							x = global::System.Math.Abs(lossyScale.x) * x,
							y = global::System.Math.Abs(lossyScale.y) * y,
							z = global::System.Math.Abs(lossyScale.z) * z
						},
						area = item2.area
					};
					sources.Add(item);
				}
			}
		}

		private global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildSource> CollectSources()
		{
			global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildSource> list = new global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildSource>();
			global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildMarkup> list2 = new global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildMarkup>();
			global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshModifier> list3;
			if (m_CollectObjects == CollectObjects.Children)
			{
				list3 = new global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshModifier>(GetComponentsInChildren<NavMeshModifier>());
				int num = list3.RemoveAll((NavMeshModifier navMeshModifier) => !navMeshModifier.isActiveAndEnabled);
			}
			else
			{
				list3 = NavMeshModifier.activeModifiers;
			}
			foreach (NavMeshModifier item in list3)
			{
				if ((((uint)(int)m_LayerMask >> item.gameObject.layer) & 1) != 0 && item.AffectsAgentType(m_AgentTypeID))
				{
					global::UnityEngine.Transform root = item.transform;
					list2.Add(new NavMeshBuildMarkup
					{
						root = root,
						overrideArea = item.overrideArea,
						area = item.area,
						ignoreFromBuild = item.ignoreFromBuild
					});
				}
			}
			switch (m_CollectObjects)
			{
			case CollectObjects.Children:
				NavMeshBuilder.CollectSources(transform, m_LayerMask, m_UseGeometry, m_DefaultArea, list2, list);
				break;
			case CollectObjects.Volume:
			{
				global::UnityEngine.Matrix4x4 mat = global::UnityEngine.Matrix4x4.TRS(transform.position, transform.rotation, global::UnityEngine.Vector3.one);
				float x = m_Size.x;
				float y = m_Size.y;
				float z = m_Size.z;
				global::UnityEngine.Vector3 vector = m_Center;
				NavMeshBuilder.CollectSources(GetWorldBounds(mat, new global::UnityEngine.Bounds
				{
					center = vector,
					extents = new global::UnityEngine.Vector3
					{
						x = x * 0.5f,
						y = y * 0.5f,
						z = z * 0.5f
					}
				}), m_LayerMask, m_UseGeometry, m_DefaultArea, list2, list);
				break;
			}
			case CollectObjects.All:
				NavMeshBuilder.CollectSources((UnityEngine.Transform)null, m_LayerMask, m_UseGeometry, m_DefaultArea, list2, list);
				break;
			}
			if (m_IgnoreNavMeshAgent)
			{
				int num2 = list.RemoveAll((NavMeshBuildSource navMeshBuildSource2) =>
				{
					NavMeshBuildSource navMeshBuildSource = navMeshBuildSource2;
					return navMeshBuildSource.component != null && navMeshBuildSource.component.gameObject.GetComponent<NavMeshAgent>() != null;
				});
			}
			if (m_IgnoreNavMeshObstacle)
			{
				int num3 = list.RemoveAll((NavMeshBuildSource navMeshBuildSource2) =>
				{
					NavMeshBuildSource navMeshBuildSource = navMeshBuildSource2;
					return navMeshBuildSource.component != null && navMeshBuildSource.component.gameObject.GetComponent<NavMeshObstacle>() != null;
				});
			}
			global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildSource> sources = list;
			AppendModifierVolumes(ref sources);
			return list;
		}

		private static global::UnityEngine.Vector3 Abs(global::UnityEngine.Vector3 v)
		{
			return new global::UnityEngine.Vector3
			{
				x = global::System.Math.Abs(v.x),
				y = global::System.Math.Abs(v.y),
				z = global::System.Math.Abs(v.z)
			};
		}

		private static global::UnityEngine.Bounds GetWorldBounds(global::UnityEngine.Matrix4x4 mat, global::UnityEngine.Bounds bounds)
		{
			global::UnityEngine.Vector3 right = global::UnityEngine.Vector3.right;
			global::UnityEngine.Matrix4x4 matrix4x = mat;
			global::UnityEngine.Vector3 vector = matrix4x.MultiplyVector(right);
			global::UnityEngine.Vector3 vector2 = matrix4x.MultiplyVector(global::UnityEngine.Vector3.up);
			global::UnityEngine.Vector3 vector3 = matrix4x.MultiplyVector(global::UnityEngine.Vector3.forward);
			global::UnityEngine.Vector3 vector4 = matrix4x.MultiplyPoint(bounds.center);
			return new global::UnityEngine.Bounds
			{
				center = vector4,
				extents = new global::UnityEngine.Vector3
				{
					x = (global::System.Math.Abs(vector.x) * (bounds.extents.x + bounds.extents.x) + global::System.Math.Abs(vector2.x) * (bounds.extents.y + bounds.extents.y) + global::System.Math.Abs(vector3.x) * (bounds.extents.z + bounds.extents.z)) * 0.5f,
					y = (global::System.Math.Abs(vector.y) * (bounds.extents.x + bounds.extents.x) + global::System.Math.Abs(vector2.y) * (bounds.extents.y + bounds.extents.y) + global::System.Math.Abs(vector3.y) * (bounds.extents.z + bounds.extents.z)) * 0.5f,
					z = (global::System.Math.Abs(vector.z) * (bounds.extents.x + bounds.extents.x) + global::System.Math.Abs(vector2.z) * (bounds.extents.y + bounds.extents.y) + global::System.Math.Abs(vector3.z) * (bounds.extents.z + bounds.extents.z)) * 0.5f
				}
			};
		}

		private global::UnityEngine.Bounds CalculateWorldBounds(global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildSource> sources)
		{
			global::UnityEngine.Matrix4x4 inverse = global::UnityEngine.Matrix4x4.TRS(transform.position, transform.rotation, global::UnityEngine.Vector3.one).inverse;
			global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshBuildSource>.Enumerator enumerator = sources.GetEnumerator();
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			global::UnityEngine.Bounds result = default;
			try
			{
				while (enumerator.MoveNext())
				{
					NavMeshBuildSource current = enumerator.Current;
					NavMeshBuildSourceShape shape = current.shape;
					float z2;
					float num7;
					float num8;
					float num9;
					float num10;
					float num11;
					if ((uint)(shape + -2) < 4u)
					{
						global::UnityEngine.Matrix4x4 mat = inverse * current.transform;
						global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
						global::UnityEngine.Vector3 vector = current.size;
						global::UnityEngine.Bounds worldBounds = GetWorldBounds(mat, new global::UnityEngine.Bounds
						{
							center = zero,
							extents = new global::UnityEngine.Vector3
							{
								x = vector.x * 0.5f,
								y = vector.y * 0.5f,
								z = vector.z * 0.5f
							}
						});
						float x = worldBounds.center.x;
						float x2 = worldBounds.extents.x;
						float y = worldBounds.center.y;
						float y2 = worldBounds.extents.y;
						float z = worldBounds.center.z;
						z2 = worldBounds.extents.z;
						num7 = z;
						num8 = y2;
						num9 = y;
						num10 = x2;
						num11 = x;
					}
					else
					{
						switch (shape)
						{
						default:
							continue;
						case NavMeshBuildSourceShape.Terrain:
						{
							global::UnityEngine.Object sourceObject2 = current.sourceObject;
							global::UnityEngine.TerrainData terrainData = ((sourceObject2 is null) ? null : (sourceObject2 as global::UnityEngine.TerrainData));
							global::UnityEngine.Matrix4x4 mat2 = inverse * current.transform;
							global::UnityEngine.Vector3 vector2 = terrainData.size;
							global::UnityEngine.Vector3 vector3 = terrainData.size;
							global::UnityEngine.Bounds worldBounds3 = GetWorldBounds(mat2, new global::UnityEngine.Bounds
							{
								center = new global::UnityEngine.Vector3
								{
									x = vector2.x * 0.5f,
									y = vector2.y * 0.5f,
									z = vector2.z * 0.5f
								},
								extents = new global::UnityEngine.Vector3
								{
									x = vector3.x * 0.5f,
									y = vector3.y * 0.5f,
									z = vector3.z * 0.5f
								}
							});
							float x5 = worldBounds3.center.x;
							float x6 = worldBounds3.extents.x;
							float y5 = worldBounds3.center.y;
							float y6 = worldBounds3.extents.y;
							float z4 = worldBounds3.center.z;
							z2 = worldBounds3.extents.z;
							num7 = z4;
							num8 = y6;
							num9 = y5;
							num10 = x6;
							num11 = x5;
							break;
						}
						case NavMeshBuildSourceShape.Mesh:
						{
							global::UnityEngine.Object sourceObject = current.sourceObject;
							global::UnityEngine.Bounds worldBounds2 = GetWorldBounds(inverse * current.transform, ((sourceObject is null) ? null : (sourceObject as global::UnityEngine.Mesh)).bounds);
							float x3 = worldBounds2.center.x;
							float x4 = worldBounds2.extents.x;
							float y3 = worldBounds2.center.y;
							float y4 = worldBounds2.extents.y;
							float z3 = worldBounds2.center.z;
							z2 = worldBounds2.extents.z;
							num7 = z3;
							num8 = y4;
							num9 = y3;
							num10 = x4;
							num11 = x3;
							break;
						}
						}
					}
					global::UnityEngine.Bounds bounds = new global::UnityEngine.Bounds
					{
						center = new global::UnityEngine.Vector3
						{
							x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(num11 + num10)) & ~((num11 + num10 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 + num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 + num10) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) > num11 + num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(num11 + num10)) & ~((num11 + num10 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
							y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(num9 + num8)) & ~((num9 + num8 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 + num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 + num8) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) > num9 + num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(num9 + num8)) & ~((num9 + num8 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
							z = ((!(((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f - (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f < num7 + z2)) ? (num7 + z2) : (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f - (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f)) + (((!((((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f + (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f) > num7 + z2)) ? (num7 + z2) : ((((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f + (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f))) - ((!(((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f - (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f < num7 + z2)) ? (num7 + z2) : (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f - (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f))) * 0.5f
						},
						extents = new global::UnityEngine.Vector3
						{
							x = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 + num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 + num10) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) > num11 + num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(num11 + num10)) & ~((num11 + num10 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
							y = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 + num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 + num8) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) > num9 + num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(num9 + num8)) & ~((num9 + num8 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f,
							z = (((!((((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f + (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f) > num7 + z2)) ? (num7 + z2) : ((((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f + (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f))) - ((!(((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f - (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f < num7 + z2)) ? (num7 + z2) : (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f - (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f))) * 0.5f
						}
					};
					float num12 = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(num11 + num10)) & ~((num11 + num10 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 + num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 + num10) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) > num11 + num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(num11 + num10)) & ~((num11 + num10 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f;
					float num13 = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 + num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 + num10) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) > num11 + num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(num11 + num10)) & ~((num11 + num10 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 + num5)) & ((num6 + num5 > num11 - num10) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ ((global::System.BitConverter.SingleToInt32Bits(num11 - num10) ^ global::System.BitConverter.SingleToInt32Bits(num6 - num5)) & ((num11 - num10 > num6 - num5) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f;
					float num14 = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(num9 + num8)) & ~((num9 + num8 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 + num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 + num8) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) > num9 + num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(num9 + num8)) & ~((num9 + num8 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f;
					float num15 = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 + num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 + num8) ^ global::System.BitConverter.SingleToInt32Bits((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f))) & (((global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) > num9 + num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ^ ((global::System.BitConverter.SingleToInt32Bits(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ^ global::System.BitConverter.SingleToInt32Bits(num9 + num8)) & ~((num9 + num8 > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f - (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num3)) & ((num4 + num3 > num9 - num8) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num8) ^ global::System.BitConverter.SingleToInt32Bits(num4 - num3)) & ((num9 - num8 > num4 - num3) ? (-1) : 0)))) * 0.5f) ? (-1) : 0)))) * 0.5f;
					float num16 = ((!(((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f - (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f < num7 + z2)) ? (num7 + z2) : (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f - (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f)) + (((!((((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f + (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f) > num7 + z2)) ? (num7 + z2) : ((((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f + (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f))) - ((!(((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f - (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f < num7 + z2)) ? (num7 + z2) : (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f - (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f))) * 0.5f;
					num = (((!((((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f + (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f) > num7 + z2)) ? (num7 + z2) : ((((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f + (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f))) - ((!(((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f - (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f < num7 + z2)) ? (num7 + z2) : (((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num)) + (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f - (((!(num2 + num > num7 - z2)) ? (num7 - z2) : (num2 + num)) - ((!(num2 - num < num7 - z2)) ? (num7 - z2) : (num2 - num))) * 0.5f))) * 0.5f;
					num2 = num16;
					num3 = num15;
					num4 = num14;
					num5 = num13;
					num6 = num12;
					result = bounds;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			result.Expand(0.1f);
			return result;
		}

		private bool HasTransformChanged()
		{
			float x = m_LastPosition.x;
			float y = m_LastPosition.y;
			float z = m_LastPosition.z;
			global::UnityEngine.Vector3 position = transform.position;
			if (!((z - position.z) * (z - position.z) + ((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y)) < 9.9999994E-11f))
			{
				return true;
			}
			float x2 = m_LastRotation.x;
			float y2 = m_LastRotation.y;
			float z2 = m_LastRotation.z;
			float w = m_LastRotation.w;
			global::UnityEngine.Quaternion rotation = transform.rotation;
			return !(w * rotation.w + (z2 * rotation.z + (x2 * rotation.x + y2 * rotation.y)) > 0.999999f);
		}

		private void UpdateDataIfTransformChanged()
		{
			if (HasTransformChanged())
			{
				m_NavMeshDataInstance.Remove();
				m_NavMeshDataInstance = default;
				AddData();
			}
		}

		public NavMeshSurface()
		{
			m_Size.x = 10f;
			m_Size.y = 10f;
			m_Size.z = 10f;
			m_Center.x = 0f;
			m_Center.y = 2f;
			m_Center.z = 0f;
			m_LayerMask = -1;
			m_IgnoreNavMeshAgent = true;
			m_IgnoreNavMeshObstacle = true;
			m_TileSize = 256;
			m_LastPosition = global::UnityEngine.Vector3.zero;
			m_LastRotation = global::UnityEngine.Quaternion.identity;
		}
	}
}
