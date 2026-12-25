using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Player.Common;
using Game.Player.EndlessTower;
using Game.Player.Energy;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class UITowerSelectItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _labelTitle;

		[SerializeField]
		private UILabel _labelOpenDay;

		[SerializeField]
		private UILabel _labelInfo;

		[SerializeField]
		private UISprite _spriteBg;

		[SerializeField]
		private UIButton _btnEnter;

		[SerializeField]
		private GameObject[] _limitMainObj;

		[SerializeField]
		private UIGrid _spriteLimitElementGrid;

		[SerializeField]
		private UISprite _spriteLimitElement;

		[SerializeField]
		private UILabel _labelLimitLV;

		[SerializeField]
		private UIGrid _spriteLimitJobGrid;

		[SerializeField]
		private UITowerelectClassIcon _spriteLimitJob;

		private EndlessTowerData _data;

		private List<GameObject> _createObjs = new List<GameObject>();

		private PanelEndlessTowerList _parent;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void SetData(EndlessTowerData data, PanelEndlessTowerList par)
		{
			if (data != null)
			{
				_data = data;
				_parent = par;
				SetView();
			}
		}

		public void OnEnable()
		{
			EventDelegate.Add(_btnEnter.onClick, CheckOpenBySync);
			SingletonBase<PlayerEnergy>.Instance.Event.AddNotExistListener(2, OnEnergyUpdate);
		}

		public void OnDisable()
		{
			if (BR.IsShuttingdown)
			{
				return;
			}
			EventDelegate.Remove(_btnEnter.onClick, CheckOpenBySync);
			SingletonBase<PlayerEnergy>.Instance.Event.RemoveExistListener(2, OnEnergyUpdate);
			if (_createObjs != null)
			{
				for (int i = 0; i < _createObjs.Count; i++)
				{
					_createObjs[i].SetGoActive(bActive: false);
					_createObjs[i].transform.parent = null;
					Object.Destroy(_createObjs[i]);
				}
				_createObjs.Clear();
			}
		}

		public void SetView()
		{
			_labelTitle.text = _data.titleName;
			_labelOpenDay.text = _data.openTimeStr;
			_labelOpenDay.gameObject.SetActive(_data.openTimeStr.Length > 0);
			UpdateEnergy();
			if (_data.bgID > 0)
			{
				AtlasUtil.LoadAtlas(_data.bgID, _spriteBg);
			}
			for (int i = 0; i < _limitMainObj.Length; i++)
			{
				if (_limitMainObj[i] != null)
				{
					_limitMainObj[i].SetActive(value: false);
				}
			}
			if (_data.limitType <= 0 || !(_limitMainObj[_data.limitType - 1] != null) || _data.limitParams == null || _data.limitParams.Count <= 0)
			{
				return;
			}
			_limitMainObj[_data.limitType - 1].SetActive(value: true);
			switch (_data.limitType)
			{
			case 1:
				_labelLimitLV.text = string.Format(CommonUtil.GetText(200011705), _data.limitParams[0]);
				break;
			case 2:
			{
				_spriteLimitJob.SetClassIcon((ClassType)_data.limitParams[0]);
				bool flag2 = false;
				for (int k = 1; k < _data.limitParams.Count; k++)
				{
					flag2 = true;
					GameObject gameObject2 = Object.Instantiate(_spriteLimitJob.gameObject) as GameObject;
					gameObject2.transform.parent = _spriteLimitJobGrid.transform;
					gameObject2.transform.localScale = Vector3.one;
					gameObject2.GetComponent<UITowerelectClassIcon>().SetClassIcon((ClassType)_data.limitParams[k]);
					gameObject2.SetGoActive(bActive: true);
					_createObjs.Add(gameObject2);
				}
				if (flag2)
				{
					_spriteLimitJobGrid.Reposition();
				}
				break;
			}
			case 3:
			{
				CommonUtil.SetElementSprite(_spriteLimitElement, (ElementType)_data.limitParams[0]);
				bool flag = false;
				for (int j = 1; j < _data.limitParams.Count; j++)
				{
					flag = true;
					GameObject gameObject = Object.Instantiate(_spriteLimitElement.gameObject) as GameObject;
					gameObject.transform.parent = _spriteLimitElementGrid.transform;
					gameObject.transform.localScale = Vector3.one;
					CommonUtil.SetElementSprite(gameObject.GetComponent<UISprite>(), (ElementType)_data.limitParams[j]);
					gameObject.SetGoActive(bActive: true);
					_createObjs.Add(gameObject);
				}
				if (flag)
				{
					_spriteLimitElementGrid.Reposition();
				}
				break;
			}
			}
		}

		public void UpdateEnergy()
		{
			if (_data.openTimeStr.Length <= 0)
			{
				_labelInfo.text = string.Format(CommonUtil.GetText(200011704), SingletonBase<PlayerEnergy>.Instance.GetEnergy(_data.energyType), SingletonBase<PlayerEnergy>.Instance.GetEnergyCap(_data.energyType));
				UILabel labelInfo = _labelInfo;
				labelInfo.text = labelInfo.text + "\n" + string.Format(CommonUtil.GetText(200011706), _data.lastClearStage, _data.maxStage);
			}
			else
			{
				_labelInfo.text = string.Empty;
			}
		}

		private void OnEnergyUpdate(EnergyEvent evt)
		{
			UpdateEnergy();
		}

		public void CheckOpenBySync()
		{
			if (_data != null && _data.openTimeStr.Length <= 0)
			{
				BR.GPanelMgr.RegPureNeedShow("EndlessTower");
				SingletonBase<PlayerEndlessTower>.Instance.Event.AddNotExistListener(1, OnSyncComplete);
				SingletonBase<PlayerEndlessTower>.Instance.SendSyncInGameReq();
			}
		}

		private void OnSyncComplete(PlayerEndlessTowerEvent obj)
		{
			SingletonBase<PlayerEndlessTower>.Instance.Event.RemoveExistListener(1, OnSyncComplete);
			BR.GPanelMgr.UnRegPureNeedShow("EndlessTower");
			if (SingletonBase<PlayerEndlessTower>.Instance.IsGroupOpend(_data.groupID))
			{
				OnClickEnter();
				return;
			}
			BR.GSceneMgr.ShowConfirmMsg(200011717, null);
			if (_parent != null)
			{
				_parent.SetView();
			}
		}

		public void OnClickEnter()
		{
			List<object> list = new List<object>();
			list.Add(_data.groupID);
			list.Add(_data.energyType);
			list.Add(_data.progressiveDesignID);
			list.Add(_data.limitType);
			for (int i = 0; i < _data.limitParams.Count; i++)
			{
				list.Add(_data.limitParams[i]);
			}
			BR.GCorePanelMgr.LaunchPanel("panel_tower", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, list.ToArray());
			BR.GPanelMgr.DelPanelAliveRef(BR.GPanelMgr);
			BR.GCorePanelMgr.ClosePanel("panel_tower_selectlist");
		}
	}
}
