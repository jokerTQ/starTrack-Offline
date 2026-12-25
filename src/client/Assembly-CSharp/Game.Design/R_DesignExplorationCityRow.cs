using System.Collections.Generic;
using Defines;
using Game.Core.Design;
using TitanUtil;

namespace Game.Design
{
	public struct R_DesignExplorationCityRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__DISTRICT = 5;

		private int _map_id;

		private int _city_id;

		private int _city_name_id;

		private int _city_desc;

		private int _city_type;

		private BytesString _city_bg;

		private int _city_bgm;

		private int _dungeon_id;

		private int[] _district;

		private bool _camping_enable;

		private BytesString _camping_scene;

		private int _camping_bgm;

		private int _id;

		private Dictionary<int, string> _districtPrefabList;

		public string MapNameString;

		public string MapPrefabName;

		public string CityNameString;

		public string CityDescString;

		public string CityBgmString;

		private bool _mbIsAvailable;

		public int[] District => _district;

		public int Id => _id;

		public int MapID => _map_id;

		public int CityID => _city_id;

		public int CityNameID => _city_name_id;

		public int CityDesc => _city_desc;

		public int CityType => _city_type;

		public string CityBg => _city_bg.ToString();

		public int CityBgm => _city_bgm;

		public int DungeonID => _dungeon_id;

		public bool CampingEnable => _camping_enable;

		public string CampingScene => _camping_scene.ToString();

		public int CampingBGM => _camping_bgm;

		public Dictionary<int, string> DistrictPrefabList => _districtPrefabList;

		public R_DesignExplorationCityRow(byte[] aryBys, ref int iPos)
		{
			_map_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_city_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_city_name_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_city_desc = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_city_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_city_bg = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_city_bgm = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_dungeon_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_district = new int[5];
			for (int i = 0; i < _district.Length; i++)
			{
				_district[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_camping_enable = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_camping_scene = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_camping_bgm = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_districtPrefabList = null;
			MapNameString = string.Empty;
			MapPrefabName = string.Empty;
			CityNameString = string.Empty;
			CityDescString = string.Empty;
			CityBgmString = string.Empty;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 5; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (DungeonID == 0 && (CityType == 2 || CityType == 3))
			{
				Log.Error("this city type is city or hybrid, must to add dungeon id in row {0}", Id);
			}
			_districtPrefabList = new Dictionary<int, string>();
			for (int i = 0; i < _district.Length; i++)
			{
				if (_district[i] != 0)
				{
					R_DesignExplorationCommonRow row = RTDesignUtil.ExplorationCommonForm.GetRow(_district[i]);
					_districtPrefabList.Add(_district[i], row.PrefabName);
				}
			}
			if (MapID != 0)
			{
				MapNameString = RTDesignUtil.ExplorationCommonForm.GetRow(MapID).NameString;
			}
			if (CityBgm != 0)
			{
				CityBgmString = RTDesignUtil.BgmForm.GetRow(CityBgm).BgmName;
			}
			else
			{
				CityBgmString = string.Empty;
				Log.Warn("city bgm id = 0");
			}
			if (CityNameID != 0)
			{
				CityNameString = RTDesignUtil.TextForm.GetRow(CityNameID).Text;
			}
			else
			{
				CityNameString = string.Empty;
				Log.Warn("city name id = 0");
			}
			if (CityDesc != 0)
			{
				CityDescString = RTDesignUtil.TextForm.GetRow(CityDesc).Text;
			}
			else
			{
				CityDescString = string.Empty;
				Log.Warn("city name id = 0");
			}
			if (_camping_bgm != 0 && !RTDesignUtil.BgmForm.HasRow(_camping_bgm))
			{
				Log.Warn("Invalid camping BGM ID {0} detected", _camping_bgm);
			}
		}

		public void Dispose()
		{
			_city_bg.Dispose();
			_district = null;
			if (_districtPrefabList != null && _districtPrefabList.Count > 0)
			{
				_districtPrefabList.Clear();
			}
			_districtPrefabList = null;
		}
	}
}
