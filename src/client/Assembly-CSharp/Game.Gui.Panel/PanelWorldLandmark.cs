using System.Collections.Generic;
using Game.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Exploration;
using Game.Exploration.WorldMapV2;
using Game.Gui.Component.Common;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelWorldLandmark : PanelBase
	{
		public GameObject LandMark;

		private WorldMapInfo mapInfo;

		private Camera MainCamera;

		private Dictionary<int, LandMark> _landMarkList;

		[SerializeField]
		private Transform _landMarkPanel;

		public WorldMapInfo MapInfo
		{
			set
			{
				mapInfo = value;
			}
		}

		protected override void OnPanelAwake()
		{
			_landMarkList = new Dictionary<int, LandMark>();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
			foreach (LandMark value in _landMarkList.Values)
			{
				Object.Destroy(value.gameObject);
			}
			_landMarkList.Clear();
			MainCamera = null;
		}

		protected override void OnPanelDestroy()
		{
		}

		public void InitLandMark(CityInfo cityInfo)
		{
			int iD = cityInfo.ID;
			if (!_landMarkList.ContainsKey(iD))
			{
				GameObject gameObject = Object.Instantiate(LandMark) as GameObject;
				gameObject.transform.SetParent(_landMarkPanel, worldPositionStays: false);
				LandMark component = gameObject.GetComponent<LandMark>();
				UIFollow uiFollow = component.uiFollow;
				if (uiFollow != null)
				{
					uiFollow.Target = cityInfo.transform;
					uiFollow.MainCamera = MainCamera;
				}
				else
				{
					Log.Warn("UIFollow = null");
				}
				gameObject.SetGoActive(bActive: true);
				_landMarkList.Add(iD, component);
				component.cityID = iD;
				component.Label.text = RTDesignUtil.ExplorationCityForm.CityLookup[iD].CityNameString;
				component.OnClick = mapInfo.CbOnShowCityInfo;
				if (PlatformDefine.Type != 0)
				{
					component.OnHover = mapInfo.CbOnHoverCity;
				}
				UpdateLandMarkIcon(component, mapInfo);
			}
			else
			{
				_landMarkList[iD].gameObject.SetGoActive(bActive: true);
				UpdateLandMarkIcon(_landMarkList[iD], mapInfo);
			}
		}

		private void UpdateLandMarkIcon(LandMark landMark, WorldMapInfo info)
		{
			if (info.CityInfoIDDic[landMark.cityID].WorldEventIDs.Count == 1)
			{
				AtlasUtil.LoadAtlas(RTDesignUtil.WorldEventForm.WorldStoryEventLookup[landMark.cityID][info.CityInfoIDDic[landMark.cityID].WorldEventIDs[0]].StoryIcon, landMark.Sprite);
				return;
			}
			if (info.CityInfoIDDic[landMark.cityID].WorldEventIDs.Count > 1)
			{
				AtlasUtil.LoadAtlas(501, landMark.Sprite);
				return;
			}
			switch (info.CityInfoIDDic[landMark.cityID].LocatType)
			{
			case LocationType.City:
				AtlasUtil.LoadAtlas(51, landMark.Sprite);
				break;
			case LocationType.Dungeon:
				AtlasUtil.LoadAtlas(52, landMark.Sprite);
				break;
			case LocationType.Hybrid:
				AtlasUtil.LoadAtlas(53, landMark.Sprite);
				break;
			case LocationType.StoryPoint:
				AtlasUtil.LoadAtlas(54, landMark.Sprite);
				break;
			}
		}

		public void ResetLandMark()
		{
			foreach (LandMark value in _landMarkList.Values)
			{
				value.gameObject.SetGoActive(bActive: false);
			}
		}

		public void SetWroldMapCamera(Camera camera)
		{
			MainCamera = camera;
		}

		public void CloseLandMarkIcon(CityInfo cityInfo)
		{
			int iD = cityInfo.ID;
			if (_landMarkList.ContainsKey(iD))
			{
				_landMarkList[iD].gameObject.SetGoActive(bActive: false);
				_landMarkList.Remove(iD);
			}
		}
	}
}
