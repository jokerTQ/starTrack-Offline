using System;
using System.Collections.Generic;
using Game.Gui.Component.Common;
using Game.Player.Role;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Team
{
	public class DungeonTeamTargetSelectItem : UIClickBase
	{
		private bool _isCd;

		private IEnumerator<float> _enumerator;

		[SerializeField]
		private DungeonRoleInfo _infoPanel;

		public DungeonRoleInfo InfoPanel => _infoPanel;

		public RoleData Data
		{
			get
			{
				return _infoPanel.Data;
			}
			set
			{
				_infoPanel.Data = value;
			}
		}

		public RoleData SubData
		{
			get
			{
				return _infoPanel.SubData;
			}
			set
			{
				_infoPanel.SubData = value;
			}
		}

		public Action<DungeonTeamTargetSelectItem> OnTargetClick { get; set; }

		public void OnBtnClick(GameObject go)
		{
			if (OnTargetClick != null)
			{
				OnTargetClick(this);
			}
		}

		public void UpdateData()
		{
			bool flag = Data != null;
			base.gameObject.SetActive(flag);
			_infoPanel.gameObject.SetActive(flag);
			_infoPanel.UpdateData();
		}

		private IEnumerator<float> WaitCdDelay()
		{
			_isCd = true;
			yield return Timing.WaitForSeconds(0.7f);
			_isCd = false;
			_enumerator = null;
		}
	}
}
