using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Exploration
{
	public class DistrictMap : MonoBehaviour
	{
		public int id;

		public List<DistrictObjInfo> districtObjInfoList;

		private Dictionary<int, DistrictObjInfo> _districInfo;

		public HashSet<int> mapIDs = new HashSet<int>();

		public Dictionary<int, DistrictObjInfo> DistrictObjInfos
		{
			get
			{
				return _districInfo;
			}
			set
			{
				_districInfo = value;
			}
		}

		private void OnEnable()
		{
			if (_districInfo == null)
			{
				_districInfo = new Dictionary<int, DistrictObjInfo>();
			}
			for (int i = 0; i < districtObjInfoList.Count; i++)
			{
				_districInfo.Add(districtObjInfoList[i].id, districtObjInfoList[i]);
			}
			Init();
		}

		private void OnDisable()
		{
			_districInfo = new Dictionary<int, DistrictObjInfo>();
			mapIDs.Clear();
		}

		public void Clear()
		{
			using (Dictionary<int, DistrictObjInfo>.KeyCollection.Enumerator enumerator = _districInfo.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CloseNpc(enumerator.Current);
					CloseNpcHighlight(enumerator.Current);
				}
			}
		}

		public void CloseNpc(int id)
		{
			if (mapIDs.Contains(id))
			{
				mapIDs.Remove(id);
			}
			_districInfo[id].gameObject.SetGoActive(bActive: false);
		}

		public void CloseNpc(int id, int eventID)
		{
			DistrictObjInfo value = null;
			if (_districInfo.TryGetValue(id, out value))
			{
				CloseNpc(id);
				if (value.EventList.Contains((uint)eventID))
				{
					value.EventList.RemoveAt(value.EventList.IndexOf((uint)eventID));
				}
			}
		}

		public void OpenNpc(int id, int eventID)
		{
			DistrictObjInfo value = null;
			if (_districInfo.TryGetValue(id, out value))
			{
				OpenNpc(id);
				value.EventList.Add((uint)eventID);
				if (value.EventList.Count <= 1)
				{
				}
			}
		}

		public void OpenNpc(int id)
		{
			DistrictObjInfo value = null;
			if (_districInfo.TryGetValue(id, out value))
			{
				if (!mapIDs.Contains(id))
				{
					mapIDs.Add(id);
				}
				value.gameObject.SetGoActive(bActive: true);
			}
		}

		public void OpenNpcHighlight(int id)
		{
			DistrictObjInfo value = null;
			if (_districInfo.TryGetValue(id, out value))
			{
				value.Highlight.SetGoActive(bActive: true);
				if (value.LocationTween != null)
				{
					value.LocationTween.Play(forward: true);
				}
			}
		}

		public void CloseNpcHighlight(int id)
		{
			DistrictObjInfo value = null;
			if (_districInfo.TryGetValue(id, out value))
			{
				value.Highlight.SetGoActive(bActive: false);
				if (value.LocationTween != null)
				{
					value.LocationTween.Play(forward: false);
				}
			}
		}

		public void LoadAllNpc(PanelShowNpcInfo info)
		{
			info.npcInfoHolder.Clear();
			for (int i = 0; i < districtObjInfoList.Count; i++)
			{
				if (districtObjInfoList[i].gameObject.active)
				{
					for (int j = 0; j < districtObjInfoList[i].EventList.Count; j++)
					{
						NPCInfoHolder nPCInfoHolder = new NPCInfoHolder();
						nPCInfoHolder.npcID = districtObjInfoList[i].id;
						uint item = districtObjInfoList[i].EventList[j];
						nPCInfoHolder.eventID.Add(item);
						nPCInfoHolder.npcName = string.Empty;
						nPCInfoHolder.npcIcon = 0;
						info.npcInfoHolder.Add(nPCInfoHolder);
					}
				}
			}
			info.npcInfoHolder.Sort(EventComparison);
			info.SetNpcInfo();
		}

		private int EventComparison(NPCInfoHolder infoX, NPCInfoHolder infoY)
		{
			R_DesignDistrictEventRow row = RTDesignUtil.DistrictEventForm.GetRow((int)infoX.eventID[0]);
			R_DesignDistrictEventRow row2 = RTDesignUtil.DistrictEventForm.GetRow((int)infoY.eventID[0]);
			if (!row2.IsAvailable())
			{
				return 1;
			}
			if (!row.IsAvailable())
			{
				return -1;
			}
			if (row.Order > row2.Order)
			{
				return 1;
			}
			if (row.Order < row2.Order)
			{
				return -1;
			}
			return row.Id.CompareTo(row2.Id);
		}

		private void Init()
		{
			PanelUtil.CheckToLaunchPanel("panel_delegation", PanelAnchor.Center, OnLaunchDelegationDo, PanelControlOption.ActivePanel, -1);
		}

		private void OnLaunchDelegationDo()
		{
			PanelDelegation panel = BR.GCorePanelMgr.GetPanel<PanelDelegation>();
			panel.districtMap = this;
		}

		private void OnClick()
		{
		}
	}
}
