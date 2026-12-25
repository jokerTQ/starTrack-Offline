using Game.Core.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class CampingPanel : PanelBase
	{
		[SerializeField]
		private GameObject _uiTeamMember;

		[SerializeField]
		private GameObject _uiTrade;

		[SerializeField]
		private GameObject _uiCapua;

		[SerializeField]
		private GameObject _uiTent;

		[SerializeField]
		private GameObject _uiFire;

		[SerializeField]
		private GameObject _uiConn;

		[SerializeField]
		private GameObject _uiFish;

		[SerializeField]
		private GameObject _uiFakeHalo;

		public GameObject UITeamMember => _uiTeamMember;

		public GameObject UITrade => _uiTrade;

		public GameObject UICapua => _uiCapua;

		public GameObject UITent => _uiTent;

		public GameObject UIFire => _uiFire;

		public GameObject UIConn => _uiConn;

		public GameObject UIFish => _uiFish;

		public GameObject UIFakeHalo => _uiFakeHalo;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		protected override void Awake()
		{
			base.Awake();
			TurnOff(_uiTeamMember);
			TurnOff(_uiTrade);
			TurnOff(_uiCapua);
			TurnOff(_uiTent);
			TurnOff(_uiFire);
			TurnOff(_uiConn);
			TurnOff(_uiFish);
			TurnOff(_uiFakeHalo);
		}

		private void TurnOff(GameObject go)
		{
			if (!(go == null))
			{
				go.SetGoActive(bActive: false);
			}
		}
	}
}
