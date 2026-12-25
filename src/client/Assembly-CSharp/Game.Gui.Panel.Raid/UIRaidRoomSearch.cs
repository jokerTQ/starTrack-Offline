using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Raid;
using UnityEngine;

namespace Game.Gui.Panel.Raid
{
	public class UIRaidRoomSearch : MonoBehaviour
	{
		[SerializeField]
		[Header("Search")]
		private GameObject _searchPage;

		[SerializeField]
		private UIInput _joinInput;

		[SerializeField]
		private UIButton _joinBtn;

		[SerializeField]
		private UIStageList _stageList;

		[SerializeField]
		private UIButton _searchBtn;

		[Header("Search Result")]
		[SerializeField]
		private UIInput _resultJoinInput;

		[SerializeField]
		private UIButton _resultJoinBtn;

		[SerializeField]
		private UIButton _reflashBtn;

		[SerializeField]
		private List<UIToggle> _inculdeToggleList = new List<UIToggle>();

		[SerializeField]
		private List<UIToggle> _filterToggleList = new List<UIToggle>();

		private int _stageIndex;

		private int LastStage { get; set; }

		private int LastDifficulty { get; set; }

		private int LastCondition { get; set; }

		private void Awake()
		{
			EventDelegate.Add(_joinInput.onChange, OnJoinChanged);
			EventDelegate.Add(_joinBtn.onClick, OnJoinClick);
			EventDelegate.Add(_searchBtn.onClick, OnSearchClick);
			EventDelegate.Add(_resultJoinInput.onChange, OnJoinChanged);
			EventDelegate.Add(_resultJoinBtn.onClick, OnJoinClick);
			EventDelegate.Add(_reflashBtn.onClick, OnReflashClick);
			for (int i = 0; i < _filterToggleList.Count; i++)
			{
				_inculdeToggleList[i].Set(state: true);
			}
			for (int j = 0; j < _filterToggleList.Count; j++)
			{
				_filterToggleList[j].Set(state: true);
			}
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Destory()
		{
			EventDelegate.Remove(_joinInput.onChange, OnJoinChanged);
			EventDelegate.Remove(_joinBtn.onClick, OnJoinClick);
			EventDelegate.Remove(_searchBtn.onClick, OnSearchClick);
			EventDelegate.Remove(_resultJoinInput.onChange, OnJoinChanged);
			EventDelegate.Remove(_resultJoinBtn.onClick, OnJoinClick);
			EventDelegate.Remove(_reflashBtn.onClick, OnReflashClick);
		}

		public void OpenPanel()
		{
			base.gameObject.SetGoActive(bActive: true);
		}

		public void ClosePanel()
		{
			base.gameObject.SetGoActive(bActive: false);
		}

		private void OnJoinClick()
		{
			string key = null;
			if (_resultJoinInput != null && _resultJoinInput.gameObject.activeInHierarchy && !string.IsNullOrEmpty(_resultJoinInput.value))
			{
				key = _resultJoinInput.value;
			}
			else if (_joinInput != null && !string.IsNullOrEmpty(_joinInput.value))
			{
				key = _joinInput.value;
			}
			else if (_resultJoinInput != null)
			{
				key = _resultJoinInput.value;
			}
			if (string.IsNullOrEmpty(key))
			{
				return;
			}
			SingletonBase<PlayerRaid>.Instance.RequestServerJoinRoom(key.Trim());
		}

		private void OnSearchClick()
		{
			int num = 0;
			for (int i = 0; i < _inculdeToggleList.Count; i++)
			{
				if (_inculdeToggleList[i].value)
				{
					num += RaidDefine.raidDifficulty[i];
				}
			}
			int num2 = 0;
			for (int j = 0; j < _filterToggleList.Count; j++)
			{
				if (_filterToggleList[j].value)
				{
					num2 += RaidDefine.raidCondition[j];
				}
			}
			LastStage = _stageList.nowSelectStageID;
			LastDifficulty = num;
			LastCondition = num2;
			SingletonBase<PlayerRaid>.Instance.RequestServerSearchRoom(LastStage, LastDifficulty, LastCondition);
			ClosePanel();
			Debug.Log($"<color=#00ec00>MarkTest, Search, nowSelectStageID = {_stageList.nowSelectStageID}, enterDifficulty = {num}, enterCondition = {num2} </color> ");
		}

		private void OnReflashClick()
		{
			if (LastStage == 0)
			{
				return;
			}
			SingletonBase<PlayerRaid>.Instance.RequestServerSearchRoom(LastStage, LastDifficulty, LastCondition);
		}

		private void OnJoinChanged()
		{
		}
	}
}
