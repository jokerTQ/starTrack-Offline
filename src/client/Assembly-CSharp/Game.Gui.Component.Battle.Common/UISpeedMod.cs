using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Gui.Component.Battle.Common
{
	public class UISpeedMod : MonoBehaviour
	{
		private const float _speed_defalut = 1.15f;

		private const float _speed_add_value = 1f;

		[SerializeField]
		private List<UIButton> _speedBtnList;

		private SpeedModType _type;

		private int _index;

		private void Awake()
		{
			ResetSpeedButton();
		}

		public void Show()
		{
			base.gameObject.SetGoActive(bActive: true);
		}

		public void Hide()
		{
			base.gameObject.SetGoActive(bActive: false);
		}

		public void ResetSpeed()
		{
			Time.timeScale = 1f;
		}

		public void RefreshBattleSpeed()
		{
			Time.timeScale = ((_index != 0) ? ((float)_index + 1f) : 1.15f);
		}

		private void ResetSpeedButton()
		{
			_index = (int)SingletonBase<PlayerBattle>.Instance.SpeedMod;
			for (int i = 0; i < _speedBtnList.Count; i++)
			{
				EventDelegate.Add(_speedBtnList[i].onClick, OnSpeedBtnClick);
				_speedBtnList[i].gameObject.SetGoActive(i == _index);
			}
			RefreshBattleSpeed();
		}

		private void OnSpeedBtnClick()
		{
			_speedBtnList[_index].gameObject.SetGoActive(bActive: false);
			_index++;
			if (_index >= _speedBtnList.Count)
			{
				_index = 0;
			}
			SingletonBase<PlayerBattle>.Instance.SpeedMod = (SpeedModType)_index;
			_speedBtnList[_index].gameObject.SetGoActive(bActive: true);
			RefreshBattleSpeed();
		}
	}
}
