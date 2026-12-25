using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.BraceInput;
using Game.Player.Raid;
using Game.Raid;
using UnityEngine;

namespace Game.Gui.Panel.Raid
{
	public class UIRaidRoomCreate : MonoBehaviour
	{
		[SerializeField]
		[Header("Create")]
		private BRInput _descInput;

		[SerializeField]
		private UIStageList _stageList;

		[SerializeField]
		private UIButton _createBtn;

		[SerializeField]
		private UILabel _apCost;

		[SerializeField]
		private List<UIToggle> _inculdeToggleList = new List<UIToggle>();

		[SerializeField]
		private List<UIToggle> _filterToggleList = new List<UIToggle>();

		private bool IsModify { get; set; }

		private void Awake()
		{
			EventDelegate.Add(_descInput.onChange, OnDescChanged);
			EventDelegate.Add(_createBtn.onClick, OnCreateClick);
			for (int i = 0; i < _filterToggleList.Count; i++)
			{
				_filterToggleList[i].Set(state: true);
			}
		}

		private void Start()
		{
		}

		private void Update()
		{
			if (_apCost == null || _stageList == null)
			{
				return;
			}
			R_DesignRaidFormRow row = BR.GRTDesignMgr.GetBinForm<R_DesignRaidForm>().GetRow(_stageList.nowSelectStageID);
			if (!row.IsAvailable() || row.Ap == null)
			{
				return;
			}
			int index = 0;
			for (int i = 0; i < _inculdeToggleList.Count && i < 3; i++)
			{
				if (_inculdeToggleList[i].value)
				{
					index = i;
				}
			}
			if (index < row.Ap.Length)
			{
				_apCost.text = row.Ap[index].ToString();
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
			EventDelegate.Remove(_descInput.onChange, OnDescChanged);
			EventDelegate.Remove(_createBtn.onClick, OnCreateClick);
		}

		public void OpenPanel()
		{
			IsModify = false;
			base.gameObject.SetGoActive(bActive: true);
			EnsureDifficultySelected(-1);
		}

		public void OpenModify(int stage, int difficulty, int condition, string desc)
		{
			IsModify = true;
			base.gameObject.SetGoActive(bActive: true);
			if (_stageList != null)
			{
				_stageList.SelectStage(stage);
			}
			int difficultyIndex = difficulty == 2 ? 1 : (difficulty == 4 ? 2 : 0);
			for (int i = 0; i < _inculdeToggleList.Count; i++)
			{
				_inculdeToggleList[i].Set(i == difficultyIndex);
			}
			for (int j = 0; j < _filterToggleList.Count && j < RaidDefine.raidCondition.Length; j++)
			{
				_filterToggleList[j].Set((condition & RaidDefine.raidCondition[j]) != 0);
			}
			if (_descInput != null)
			{
				_descInput.value = desc ?? "";
			}
		}

		private void EnsureDifficultySelected(int fallback)
		{
			if (_inculdeToggleList == null || _inculdeToggleList.Count == 0)
			{
				return;
			}
			for (int i = 0; i < _inculdeToggleList.Count; i++)
			{
				if (_inculdeToggleList[i].value)
				{
					return;
				}
			}
			_inculdeToggleList[fallback >= 0 ? fallback : 0].Set(true);
		}

		public void ClosePanel()
		{
			base.gameObject.SetGoActive(bActive: false);
		}

		private void OnCreateClick()
		{
			_descInput.Submit();
			EnsureDifficultySelected(-1);
			int num = 0;
			for (int i = 0; i < _inculdeToggleList.Count; i++)
			{
				if (_inculdeToggleList[i].value)
				{
					num = RaidDefine.raidDifficulty[i];
					break;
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
			if (IsModify)
			{
				SingletonBase<PlayerRaid>.Instance.RequestServerModifyRoom(_stageList.nowSelectStageID, num, num2, _descInput.value);
			}
			else
			{
				SingletonBase<PlayerRaid>.Instance.RequestServerCreateRoom(_stageList.nowSelectStageID, num, num2, _descInput.value);
			}
			Debug.Log($"<color=#00ec00>MarkTest, nowSelectStageID = {_stageList.nowSelectStageID}, enterDifficulty = {num}, enterCondition = {num2}, _descInput.value = {_descInput.value} </color> ");
		}

		private void OnDescChanged()
		{
			Debug.Log($"<color=#00ec00>MarkTest,  _descInput.value = {_descInput.value}</color> ");
		}

		private bool CheckDescPass()
		{
			if (_descInput.hasResidue)
			{
				return false;
			}
			return true;
		}
	}
}
