using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Dungeon;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon.Select
{
	public class SectionInfo : MonoBehaviour
	{
		[SerializeField]
		private List<SectionTypeSetting> _sectionTypeSettings;

		[SerializeField]
		private string _new_state_sprite_name = "ui_dungeon_select_text_new";

		[SerializeField]
		private string _clear_state_sprite_name = "ui_dungeon_select_text_clear";

		[SerializeField]
		private UILabel _labelName;

		[SerializeField]
		private UILabel _labelApCost;

		[SerializeField]
		private UILabel _labelLv;

		[SerializeField]
		private UILabel _rank;

		[SerializeField]
		private StarCounter _rating;

		[SerializeField]
		private UIPlayTween _playTween;

		[SerializeField]
		private UIToggle _toggle;

		[SerializeField]
		private UISprite _typeBG;

		[SerializeField]
		private UISprite _typeIcon;

		[SerializeField]
		private GameObject _uiLimit;

		[SerializeField]
		private GameObject _uiLock;

		[SerializeField]
		private GameObject _uiClose;

		[SerializeField]
		private GameObject _purchaseLabel;

		[SerializeField]
		private GameObject _lockLabel;

		[SerializeField]
		private UILabel _passLimit;

		[SerializeField]
		private UILabel _eventAPCost;

		[SerializeField]
		private UILabel _restTime;

		[SerializeField]
		private UIButton _button;

		[SerializeField]
		private DungeonSectionInfo _dungeonSectionInfo;

		private Dictionary<int, int> _secTypeLookup;

		private InstanceListData _data;

		private R_DesignDgnSectionRow _designRow;

		private SectionInfoPopPanel _sectionInfoPopPanel;

		private UIClick _uiClick;

		public void CloseSection()
		{
			_uiLock.SetActive(value: false);
			_uiLimit.SetActive(value: false);
			_uiClose.SetActive(value: true);
		}

		public void DisplayInfo()
		{
			_toggle.value = true;
			SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.SelectSection = _designRow.Id;
			if (_dungeonSectionInfo != null)
			{
				_dungeonSectionInfo.setText(_designRow);
			}
		}

		public void SetPopInfoPanel(SectionInfoPopPanel sectionInfoPopPanel)
		{
			_sectionInfoPopPanel = sectionInfoPopPanel;
			_playTween.tweenTarget = _sectionInfoPopPanel.gameObject;
		}

		public void Reset()
		{
			_labelName.text = string.Empty;
			_labelLv.text = string.Empty;
			_labelApCost.text = string.Empty;
			base.gameObject.SetActive(value: false);
		}

		public void SetData(InstanceListData data)
		{
			_data = data;
			R_DesignDgnSectionForm dungeonSectionForm = RTDesignUtil.DungeonSectionForm;
			R_DesignDgnSectionRow r_DesignDgnSectionRow = (_designRow = dungeonSectionForm.GetRow(data.SectionId));
			_labelName.text = r_DesignDgnSectionRow.SecName;
			_labelLv.text = r_DesignDgnSectionRow.SuggestPower.ToString();
			_labelApCost.text = r_DesignDgnSectionRow.ApTicket.ToString();
			_rating.Display(r_DesignDgnSectionRow.Difficulty);
			SetRank(data);
			InitSectTypeLookUp();
			SetSectionPerformance(r_DesignDgnSectionRow.SectionType);
		}

		public void SetEventAPCost(int cost)
		{
			if (cost == 0)
			{
				_uiLock.SetActive(value: false);
				_uiLimit.SetActive(value: false);
			}
			else if (cost < 0)
			{
				_uiLimit.SetActive(value: false);
				_lockLabel.SetActive(value: true);
				_purchaseLabel.SetActive(value: false);
				_uiLock.SetActive(value: true);
				_eventAPCost.text = "x0";
			}
			else
			{
				_uiLimit.SetActive(value: false);
				_lockLabel.SetActive(value: true);
				_purchaseLabel.SetActive(value: false);
				_uiLock.SetActive(value: true);
				_eventAPCost.text = $"x{cost}";
			}
		}

		public void ShowPurchaseLabel(int cost)
		{
			_lockLabel.SetActive(value: false);
			_purchaseLabel.SetActive(value: true);
			_uiLock.SetActive(value: true);
			_uiLimit.SetActive(value: false);
			_uiClose.SetActive(value: false);
			_eventAPCost.text = $"x{cost}";
		}

		public void ShowOverLimit()
		{
			_uiLock.SetActive(value: false);
			_uiLimit.SetActive(value: true);
			_uiClose.SetActive(value: false);
		}

		public void SetPassLimit(int now, int max)
		{
			string arg = now.ToString();
			string arg2 = max.ToString();
			if (now == -1)
			{
				arg = "-";
				arg2 = "-";
			}
			_passLimit.text = $"{arg}/{arg2}";
		}

		public void SetRestTime(string str)
		{
			if (_restTime != null)
			{
				_restTime.text = str;
			}
		}

		public UIButton GetButton()
		{
			return _button;
		}

		private void SetRank(InstanceListData data)
		{
			_rank.text = data.Score;
		}

		private void SetSectionPerformance(int secType)
		{
			SectionTypeSetting sectionTypeSetting = GetSectionTypeSetting(secType);
			if (sectionTypeSetting != null)
			{
				_typeBG.color = sectionTypeSetting.typeColor;
				_typeIcon.spriteName = sectionTypeSetting.typeSpriteName;
			}
			else
			{
				_typeBG.color = Color.white;
				_typeIcon.spriteName = string.Empty;
			}
		}

		private SectionTypeSetting GetSectionTypeSetting(int secType)
		{
			int value = -1;
			if (_secTypeLookup.TryGetValue(secType, out value))
			{
				return _sectionTypeSettings[value];
			}
			return null;
		}

		private void Awake()
		{
			_uiClick = base.gameObject.GetComponentInChildren<UIClick>();
			_uiClick.Event.AddListener(1, OnLeftClick);
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
			_toggle.value = false;
		}

		private void OnDestroy()
		{
			_sectionInfoPopPanel = null;
			_playTween.tweenTarget = null;
			_uiClick.Event.RemoveListener(1, OnLeftClick);
		}

		private void InitSectTypeLookUp()
		{
			if (_secTypeLookup != null)
			{
				return;
			}
			_secTypeLookup = new Dictionary<int, int>();
			for (int i = 0; i < _sectionTypeSettings.Count; i++)
			{
				SectionTypeSetting sectionTypeSetting = _sectionTypeSettings[i];
				if (!_secTypeLookup.ContainsKey(sectionTypeSetting.secType))
				{
					_secTypeLookup.Add(sectionTypeSetting.secType, i);
				}
			}
		}

		public void OnLeftClick(UIClickEvent evt)
		{
			DisplayInfo();
			PlayerDungeon.Dispatch(4097, new PlayerDungeonEvent());
		}
	}
}
