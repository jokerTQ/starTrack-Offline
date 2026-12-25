using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Core.Event;
using Game.Design;
using Game.Player.Airship;
using Game.Player.Role;
using Game.Res;
using Game.Res.Character;
using Game.Res.Item;
using Game.Res.Scene;
using TitanUtil;
using UnityEngine;

namespace Game.Exploration
{
	public class ExplorationContent : MonoBehaviour
	{
		private EventDispatcher<ExplorationContentEvent> _event;

		private bool _init;

		private ResAgent _resAgent;

		public EventDispatcher<ExplorationContentEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<ExplorationContentEvent>();
				}
				return _event;
			}
		}

		public bool Init
		{
			get
			{
				return _init;
			}
			set
			{
				_init = value;
			}
		}

		public ResAgent ResAgent
		{
			get
			{
				return _resAgent;
			}
			set
			{
				_resAgent = value;
			}
		}

		public static string GetWorldMapAirshipName(int shipModel)
		{
			return string.Format("{0}{1:00}", "airship", shipModel);
		}

		private void Awake()
		{
			_resAgent = base.gameObject.AddComponent<ResAgent>();
			int nowShipModelType = RTDesignUtil.AirshipUpgradeForm.GetNowShipModelType();
			string arg = string.Format("{0}{1:00}", "scene_a", nowShipModelType);
			_resAgent.AddCommand(ResType.Scene, "scene_a", new SceneResCmd(string.Format("{0}/{0}", arg)));
			foreach (CabinDataInfo value in SingletonBase<PlayerAirship>.Instance.CabinList.Values)
			{
				if (!RTDesignUtil.CabinForm.HasRow(value.CabinID))
				{
					Log.Warn("RTDesignUtil.CabinForm.HasRow = false. ID : " + value.CabinID);
					continue;
				}
				R_DesignCabinRow row = RTDesignUtil.CabinForm.GetRow(value.CabinID);
				string path = string.Format("{0}/{0}", row.CabinModel);
				_resAgent.AddCommand(ResType.Item, row.CabinModel, new ItemResCmd(path));
			}
			foreach (CabinDataInfo value2 in SingletonBase<PlayerAirship>.Instance.CabinStorage.Values)
			{
				if (!RTDesignUtil.CabinForm.HasRow(value2.CabinID))
				{
					Log.Warn("this._cabinForm.HasRow = false. ID : " + value2.CabinID);
					continue;
				}
				R_DesignCabinRow row2 = RTDesignUtil.CabinForm.GetRow(value2.CabinID);
				string path2 = string.Format("{0}/{0}", row2.CabinModel);
				_resAgent.AddCommand(ResType.Item, row2.CabinModel, new ItemResCmd(path2));
				using (Dictionary<string, bool>.KeyCollection.Enumerator enumerator3 = value2.CrewList.Keys.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(enumerator3.Current);
						CharResCmd cmd = new CharResCmd(role.BattleModel, role.BattleAct, string.Empty);
						_resAgent.AddCommand(ResType.Char, role.BattleModel, cmd);
					}
				}
			}
			string path3 = string.Format("{0}/{0}", "obj202_01");
			_resAgent.AddCommand(ResType.Item, "obj202_01", new ItemResCmd(path3));
			path3 = string.Format("{0}/{1}", "obj202_01", "obj202_02");
			_resAgent.AddCommand(ResType.Item, "obj202_02", new ItemResCmd(path3));
			path3 = string.Format("{0}/{0}", "obj203_01");
			_resAgent.AddCommand(ResType.Item, "obj203_01", new ItemResCmd(path3));
			_resAgent.ExecuteAllCmd(0f);
		}

		private void Update()
		{
			if (!_init && !_resAgent.IsAgentExecuting)
			{
				_init = true;
				Event.Dispatch(1, new ExplorationContentEvent());
				base.enabled = false;
			}
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}
	}
}
