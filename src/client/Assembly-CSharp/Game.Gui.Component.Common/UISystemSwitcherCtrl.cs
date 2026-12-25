using System.Collections.Generic;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UISystemSwitcherCtrl : MonoBehaviour
	{
		[SerializeField]
		private string _systemName = string.Empty;

		[SerializeField]
		private List<GameObject> _systemObj = new List<GameObject>();

		private bool _isInit;

		private void OnEnable()
		{
			SetSystemEnable();
		}

		private void SetSystemEnable()
		{
			bool bActive = RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey(_systemName);
			for (int i = 0; i < _systemObj.Count; i++)
			{
				_systemObj[i].SetGoActive(bActive);
			}
		}
	}
}
