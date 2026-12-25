using System.Collections.Generic;
using Dungeon2;
using Game.Core.Common;
using Game.Gui.Panel.Dungeon.Handler;
using Game.Gui.Panel.Dungeon.Layer;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon.Request
{
	public class MapInfoCollector
	{
		private MapRequest _request;

		private IGridNode[][] _tileDatas;

		public int DungeonFloorSize { get; private set; }

		public int MapSize { get; set; }

		public MapUnit Target { get; set; }

		public MapInfoCollector(int mapSize)
		{
			MapSize = mapSize;
			_request = new MapRequest();
		}

		public void SetData()
		{
			Target = new MapUnit(SingletonBase<DungeonManager>.Instance.GetCaptain());
		}

		public MapRequest GetRequest()
		{
			return _request;
		}

		public List<int> OnDraw(int startx, int starty, int mapsize, MapDrawType layer, BaseDrawer drawer, List<int> unitIndexs)
		{
			List<int> list = new List<int>();
			int num = 0;
			PointType pointType = PointType.None;
			int num2 = 0;
			int num3 = 0;
			if (layer == MapDrawType.Map || layer == MapDrawType.Default)
			{
				for (int i = 0; i < mapsize; i++)
				{
					for (int j = 0; j < mapsize; j++)
					{
						num2 = startx + i;
						num3 = starty + j;
						num = i + mapsize * j;
						IGridNode mapGrid = SingletonBase<DungeonManager>.Instance.GetMapGrid(num2, num3);
						pointType = ((mapGrid != null) ? ((!mapGrid.IsMovable) ? PointType.Wall : PointType.Tile) : (CheckNeighborHasNode(num2, num3, checkMoveable: false) ? PointType.Wall : PointType.None));
						drawer.MapTexture.SetPixelColor(num, drawer.GetColor(pointType));
					}
				}
			}
			if (layer == MapDrawType.Map || layer == MapDrawType.Default)
			{
				Dictionary<int, Dictionary<string, DungeonInteract>> interactMap = SingletonBase<DungeonManager>.Instance.GetInteractMap();
				using (Dictionary<int, Dictionary<string, DungeonInteract>>.Enumerator enumerator = interactMap.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						switch (enumerator.Current.Key)
						{
						case 4:
							pointType = PointType.Entrance;
							break;
						case 3:
							pointType = PointType.Gate;
							break;
						case 2:
							pointType = PointType.Salvage;
							break;
						case 6:
							pointType = PointType.DefalutInteract;
							break;
						default:
							continue;
						}
						foreach (KeyValuePair<string, DungeonInteract> item in enumerator.Current.Value)
						{
							DungeonInteract value = item.Value;
							if (value != null && value.IsUnlock())
							{
								num2 = Mathf.FloorToInt(value.GetPosition().x) - startx;
								num3 = Mathf.FloorToInt(value.GetPosition().z) - starty;
								if (num2 >= 0 && num3 >= 0 && num2 < mapsize && num3 < mapsize)
								{
									num = num2 + mapsize * num3;
									drawer.MapTexture.SetPixelColor(num, drawer.GetColor(pointType));
								}
							}
						}
					}
				}
			}
			if (layer == MapDrawType.Unit || layer == MapDrawType.Default)
			{
				if (unitIndexs != null && unitIndexs.Count > 0)
				{
					drawer.MapTexture.ClearColor(unitIndexs);
				}
				MapUnit mapUnit = null;
				IDollContainer[] enemyDolls = SingletonBase<DungeonManager>.Instance.GetEnemyDolls();
				for (int k = 0; k < enemyDolls.Length; k++)
				{
					if (enemyDolls[k] != null && enemyDolls[k].GetDoll() != null && enemyDolls[k].GetDoll().IsActive())
					{
						mapUnit = new MapUnit(enemyDolls[k].GetDoll());
						num2 = mapUnit.x - startx;
						num3 = mapUnit.y - starty;
						if (num2 >= 0 && num3 >= 0 && num2 < mapsize && num3 < mapsize)
						{
							num = num2 + mapsize * num3;
							drawer.MapTexture.SetPixelColor(num, drawer.GetColor(PointType.Monster));
							list.Add(num);
						}
					}
				}
				num2 = Target.x - startx;
				num3 = Target.y - starty;
				if (num2 >= 0 && num2 >= 0 && num2 < mapsize && num3 < mapsize)
				{
					num = num2 + mapsize * num3;
					drawer.MapTexture.SetPixelColor(num, drawer.GetColor(PointType.Role));
					list.Add(num);
				}
			}
			drawer.MapTexture.Apply();
			return list;
		}

		private bool CheckNeighborHasNode(int x, int y, bool checkMoveable)
		{
			IGridNode gridNode = null;
			for (int i = x - 1; i <= x + 1; i++)
			{
				for (int j = y - 1; j <= y + 1; j++)
				{
					gridNode = SingletonBase<DungeonManager>.Instance.GetMapGrid(i, j);
					if (gridNode != null && (!checkMoveable || gridNode.IsMovable))
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool HasDataSetting()
		{
			return Target != null;
		}

		public void Clear()
		{
			_tileDatas = null;
			_request = null;
			Target = null;
		}
	}
}
