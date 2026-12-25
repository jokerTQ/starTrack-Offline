#define LOG_DEBUG
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.Player.Exploration;
using Game.Res;
using Game.Res.Item;
using Game.Scene;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Exploration.WorldMapV2
{
	public class WorldMapInfo : MonoBehaviour
	{
		[SerializeField]
		private string mapModelName;

		[SerializeField]
		private CityInfo[] cityInfos;

		private CityInfo curArrivedCity;

		private Dictionary<int, CityInfo> cityInfoIDDic = new Dictionary<int, CityInfo>();

		private CityInfo shipLocateCity;

		private GameObject mapModelObj;

		private bool isFinishLoadCitys;

		private AirshipCtr airshipControl;

		private AirshipFlyTarget flyTarget;

		private ShipFollowCamera followCam;

		private int targetFlyCityID;

		private IEnumerator<float> waitFlyToTargetCoroutine;

		private SceneExploration sceneExploration;

		private SubSceneWorld subSceneWorld;

		public string MapModelName => mapModelName;

		public CityInfo[] CityInfos
		{
			get
			{
				return cityInfos;
			}
			set
			{
				cityInfos = value;
			}
		}

		public CityInfo CurArrivedCity => curArrivedCity;

		public Dictionary<int, CityInfo> CityInfoIDDic
		{
			get
			{
				if (cityInfoIDDic.Count == 0)
				{
					for (int i = 0; i < cityInfos.Length; i++)
					{
						cityInfoIDDic.Add(cityInfos[i].ID, cityInfos[i]);
					}
				}
				return cityInfoIDDic;
			}
		}

		public GameObject MapModelObj
		{
			get
			{
				return mapModelObj;
			}
			set
			{
				mapModelObj = value;
			}
		}

		public AirshipCtr AirshipControl
		{
			get
			{
				return airshipControl;
			}
			set
			{
				airshipControl = value;
			}
		}

		public AirshipFlyTarget FlyTarget
		{
			get
			{
				return flyTarget;
			}
			set
			{
				flyTarget = value;
			}
		}

		public ShipFollowCamera FollowCam
		{
			get
			{
				return followCam;
			}
			set
			{
				followCam = value;
			}
		}

		public SubSceneWorld SubSceneWorld
		{
			get
			{
				return subSceneWorld;
			}
			set
			{
				subSceneWorld = value;
				sceneExploration = subSceneWorld.Parent as SceneExploration;
			}
		}

		public void SetShipLocatCity(Transform shipTransf)
		{
			PanelUtil.CheckToLaunchPanel("panel_world_info", PanelAnchor.Center, delegate
			{
				PanelWorldInfo panel = BR.GCorePanelMgr.GetPanel<PanelWorldInfo>();
				panel.NowCityID = SingletonBase<PlayerExploration>.Instance.LastCityID;
				for (int i = 0; i < cityInfos.Length; i++)
				{
					if (cityInfos[i].ID == SingletonBase<PlayerExploration>.Instance.LastCityID)
					{
						shipLocateCity = cityInfos[i];
						shipTransf.position = shipLocateCity.transform.position + Vector3.right * -5f;
						break;
					}
				}
			}, PanelControlOption.ActivePanel, -1);
		}

		public void LoadAllCityModel()
		{
			if (!isFinishLoadCitys)
			{
				for (int i = 0; i < cityInfos.Length; i++)
				{
					sceneExploration.explorationResPool.ResAgent.AddCommand(ResType.Item, cityInfos[i].ModelName, new ItemResCmd(string.Format("{0}/{0}", cityInfos[i].ModelName)));
				}
				sceneExploration.explorationResPool.ResAgent.ResetProgress();
				sceneExploration.explorationResPool.ResAgent.ExecuteAllCmd(0f);
				Timing.RunCoroutine(WaitForCityModelsLoadFinish());
			}
		}

		public void ClearWorldEventOfAllCity()
		{
			foreach (CityInfo value in CityInfoIDDic.Values)
			{
				value.WorldEventIDs.Clear();
			}
		}

		public void OpenCity(int id, int eventID)
		{
			CityInfo value = null;
			if (CityInfoIDDic.TryGetValue(id, out value))
			{
				value.gameObject.SetGoActive(bActive: true);
				value.WorldEventIDs.Add(eventID);
			}
		}

		public void CloseCity(int id, int eventID)
		{
			CityInfo value = null;
			if (CityInfoIDDic.TryGetValue(id, out value))
			{
				value.WorldEventIDs.Remove(eventID);
				if (value.WorldEventIDs.Count <= 0)
				{
					value.gameObject.SetGoActive(bActive: false);
				}
			}
		}

		public void OpenCity(int id)
		{
			CityInfo value = null;
			if (CityInfoIDDic.TryGetValue(id, out value))
			{
				value.gameObject.SetGoActive(bActive: true);
			}
		}

		public void CloseCity(int id)
		{
			CityInfo value = null;
			if (CityInfoIDDic.TryGetValue(id, out value))
			{
				value.gameObject.SetGoActive(bActive: false);
				value.WorldEventIDs.Clear();
			}
		}

		public void CbOnAirshipArrived(int cityID)
		{
			if (cityID == -1)
			{
				if (waitFlyToTargetCoroutine != null)
				{
					Timing.KillCoroutines(GetInstanceID(), "waitFlyToTargetCoroutine");
				}
				targetFlyCityID = -1;
			}
		}

		public void CbOnShowCityInfo(int cityID)
		{
			CityInfo value = null;
			if (!CityInfoIDDic.TryGetValue(cityID, out value))
			{
				Log.Warn("cityInfoIDDic.ContainsKey = false. ID " + cityID);
				return;
			}
			if (waitFlyToTargetCoroutine != null)
			{
				Timing.KillCoroutines(GetInstanceID(), "waitFlyToTargetCoroutine");
			}
			followCam.MainTransf = value.transform;
			followCam.AirshipCam.enabled = false;
			flyTarget.MyTransf.position = airshipControl.MyTrans.position;
			PanelWorldInfo panel = BR.GCorePanelMgr.GetPanel<PanelWorldInfo>();
			panel.OpenInfoWindow(value);
		}

		public void CbOnHoverCity(int cityID, bool state)
		{
			if (state)
			{
				CityInfo value = null;
				if (CityInfoIDDic.TryGetValue(cityID, out value))
				{
					followCam.BackToAirShip(value.transform);
				}
			}
		}

		public void OnCloseCityInfo()
		{
			followCam.AirshipCam.enabled = true;
			followCam.BackToAirShip(airshipControl.MyTrans);
		}

		public void SetAirshipTargetCity(int cityID)
		{
			if (!CityInfoIDDic.ContainsKey(cityID))
			{
				Log.Warn("cityInfoIDDic.ContainsKey = false. ID " + cityID);
				return;
			}
			targetFlyCityID = cityID;
			OnCloseCityInfo();
			waitFlyToTargetCoroutine = WaitFlyToTargetCity();
			Timing.RunCoroutine(waitFlyToTargetCoroutine, GetInstanceID(), "waitFlyToTargetCoroutine");
		}

		private IEnumerator<float> WaitFlyToTargetCity()
		{
			yield return Timing.WaitForSeconds(0.1f);
			while (followCam.IsLerpingToNewTarget)
			{
				yield return Timing.WaitForOneFrame;
			}
			flyTarget.MyTransf.position = CityInfoIDDic[targetFlyCityID].transform.position;
			yield return Timing.WaitForSeconds(0.1f);
			while (!airshipControl.IsArrivedTarget)
			{
				yield return Timing.WaitForOneFrame;
			}
			curArrivedCity = CityInfoIDDic[targetFlyCityID];
			if (!(curArrivedCity.transform.position != flyTarget.MyTransf.position))
			{
				if (BR.GDeveLog)
				{
					Log.Debug("IsArrivedTarget");
				}
				sceneExploration.ChangeToLocation();
			}
		}

		private IEnumerator<float> WaitForCityModelsLoadFinish()
		{
			ResAgent explorationResAgent = sceneExploration.explorationResPool.ResAgent;
			while (explorationResAgent.IsAgentExecuting)
			{
				yield return Timing.WaitForOneFrame;
			}
			ExplorationContent resContent = sceneExploration.explorationResPool;
			for (int i = 0; i < cityInfos.Length; i++)
			{
				GameObject model = resContent.ResAgent.GetClone<GameObject>(ResType.Item, cityInfos[i].ModelName);
				Transform modelTransf = model.transform;
				modelTransf.SetParent(cityInfos[i].transform, worldPositionStays: false);
				model.SetGoActive(bActive: true);
				model.layer = cityInfos[i].gameObject.layer;
				for (int j = 0; j < modelTransf.childCount; j++)
				{
					modelTransf.GetChild(j).gameObject.layer = model.layer;
				}
			}
			isFinishLoadCitys = true;
		}
	}
}
