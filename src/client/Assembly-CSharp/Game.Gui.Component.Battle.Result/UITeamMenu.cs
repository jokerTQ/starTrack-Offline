using System.Collections.Generic;
using Game.Battle;
using Game.Battle.Role;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.LvExp;
using Game.Gui.Component.Role;
using Game.Player.Battle;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Battle.Result
{
	[RequireComponent(typeof(BoxCollider))]
	public class UITeamMenu : UISwitch
	{
		[SerializeField]
		private UIResultChar _charPrfab;

		[SerializeField]
		private List<Transform> _hotPoints;

		[SerializeField]
		private UICutInCtrl _cutInCtrl;

		[SerializeField]
		private UIRoleAttributeInfo _attributeInfo;

		[SerializeField]
		private UIDragScrollView _scrollView;

		private List<UIResultChar> _chars = new List<UIResultChar>();

		private UIResultChar _currChar;

		private int _curr;

		private bool _isFirst = true;

		[SerializeField]
		private UIScrollBar _scrollBar;

		private UISprite[] _scrollBarSprites;

		private float _barSpace;

		public ResultData ResultData { get; set; }

		private bool IsActiveScrollBar
		{
			get
			{
				return _scrollView.enabled;
			}
			set
			{
				_scrollView.enabled = value;
				for (int i = 0; i < _scrollBarSprites.Length; i++)
				{
					_scrollBarSprites[i].enabled = value;
				}
			}
		}

		public void Reset()
		{
			_currChar = null;
			for (int num = _chars.Count - 1; num >= 0; num--)
			{
				Object.Destroy(_chars[num].gameObject);
				_chars[num] = null;
			}
			_chars.Clear();
			IsActiveScrollBar = false;
			_isFirst = true;
		}

		public void AddUnit(BattleUnit unit)
		{
			Transform transform = _hotPoints[_chars.Count];
			transform.gameObject.SetGoActive(bActive: true);
			GameObject gameObject = (GameObject)Object.Instantiate(_charPrfab.gameObject);
			gameObject.transform.position = Vector3.zero;
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			UIResultChar component = gameObject.GetComponent<UIResultChar>();
			component.Set(unit);
			_chars.Add(component);
			gameObject.SetGoActive(bActive: true);
			if (_chars.Count > 5)
			{
				_barSpace = 1f / (float)(_chars.Count - 5);
			}
			_scrollBar.value = 0f;
		}

		public void Skip()
		{
			if (_currChar != null)
			{
				_currChar.Skip();
			}
		}

		protected override void OnEnter()
		{
			_scrollBar.value = 0f;
			if (_isFirst)
			{
				PlayExp();
				_isFirst = false;
			}
		}

		private void Awake()
		{
			base.NeedShow = true;
		}

		private void Start()
		{
			_scrollBarSprites = _scrollBar.GetComponentsInChildren<UISprite>();
			IsActiveScrollBar = false;
		}

		protected override void OnDestroy()
		{
			Reset();
			ResultData = null;
			_chars = null;
			_scrollBarSprites = null;
			base.OnDestroy();
		}

		private void PlayExp()
		{
			if (_curr < _chars.Count)
			{
				if (_curr > 0)
				{
					_scrollBar.value += _barSpace;
				}
				_currChar = _chars[_curr++];
				_currChar.OnFinish = OnCharExpFinish;
				int roleExp = ResultData.GetRoleExp(_currChar.Unit);
				int masterQuartzExp = ResultData.GetMasterQuartzExp(_currChar.Unit);
				_currChar.Play(roleExp, masterQuartzExp);
			}
			else
			{
				IsActiveScrollBar = true;
				InFinished();
			}
		}

		private void OnCharExpFinish()
		{
			bool flag = false;
			if (_currChar.RoleLvState == UILvState.LvUp || _currChar.MasterQuartzLvState == UILvState.ExpFull)
			{
				flag = true;
			}
			if (_currChar.RoleLvState == UILvState.LvUp)
			{
				_cutInCtrl.SetCutIn(_currChar.Unit.CharUI.CutIn, _currChar.Unit.CharUI.ResetCutIn);
				_cutInCtrl.SetNotes(ResultData.GetNotes(_currChar.Unit));
				_cutInCtrl.ShowLvUp = true;
			}
			else
			{
				_cutInCtrl.ShowLvUp = false;
			}
			if (flag && _currChar.Unit.Property.Data.ShowHalf)
			{
				SetAttributeInfo();
				_cutInCtrl.OnFinish = PlayExp;
				_cutInCtrl.Play();
			}
			else
			{
				PlayExp();
			}
		}

		private void SetAttributeInfo()
		{
			RoleData roleData = SingletonBase<PlayerBattle>.Instance.OriginalRoles[_currChar.Unit.Property.UId];
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(_currChar.Unit.Property.UId);
			Dictionary<RoleAttribute, int> dictionary = new Dictionary<RoleAttribute, int>(RoleAttributeComparer.CommInst);
			dictionary.Add(RoleAttribute.MaxHp, role.MaxHp - roleData.MaxHp);
			dictionary.Add(RoleAttribute.Str, role.Str - roleData.Str);
			dictionary.Add(RoleAttribute.Adf, role.Adf - roleData.Adf);
			dictionary.Add(RoleAttribute.Agl, role.Agl - roleData.Agl);
			dictionary.Add(RoleAttribute.Ats, role.Ats - roleData.Ats);
			dictionary.Add(RoleAttribute.Def, role.Def - roleData.Def);
			dictionary.Add(RoleAttribute.Dex, role.Dex - roleData.Dex);
			_attributeInfo.SetRole(role);
			_attributeInfo.SetModifyAndScore(dictionary, role.GetRoleScore() - roleData.GetRoleScore());
		}
	}
}
