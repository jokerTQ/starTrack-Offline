using Game.Common;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.EquipmentUpgrade
{
	public class UIEquipmentCharInfo : MonoBehaviour
	{
		[SerializeField]
		private UISprite _spRole;

		[SerializeField]
		private UILabel _roleName;

		[SerializeField]
		private UILabel _lv;

		[SerializeField]
		private UILabel _hp;

		[SerializeField]
		private UILabel _ep;

		[SerializeField]
		private UILabel _cp;

		[SerializeField]
		private UISprite _spLv;

		[SerializeField]
		private UISprite _spHp;

		[SerializeField]
		private UISprite _spEp;

		[SerializeField]
		private UISprite _spCp1;

		[SerializeField]
		private UISprite _spCp2;

		[SerializeField]
		private UILabel _masterEquipment;

		[SerializeField]
		private UILabel[] _attackAttr;

		[SerializeField]
		private UILabel[] _eqAttr;

		private RoleData _role;

		private EquipmentType _eqType;

		private EquipmentItemType _eqItemType;

		private bool _isUpdate;

		private int _compareEqId;

		private EquipmentItem _compareEq;

		private int _compareEqLv;

		public void SetRole(RoleData role, EquipmentType eqType)
		{
			_isUpdate = true;
			_role = role;
			_eqType = eqType;
			UpdateInfo();
			ResetEqAttr();
		}

		public void SetRole(RoleData role, EquipmentItemType eqType)
		{
			_isUpdate = false;
			_role = role;
			_eqItemType = eqType;
			UpdateInfo();
			ResetEqAttr();
		}

		public void SetItem(int newitemID, int lv = 0)
		{
			_compareEqId = newitemID;
			_compareEqLv = lv;
			if (_compareEqId == 0)
			{
				ResetEqAttr();
			}
			else
			{
				SetEqAttr();
			}
		}

		public void SetItem(EquipmentItem eq)
		{
			_compareEq = eq;
			if (_compareEq == null)
			{
				ResetEqAttr();
				_compareEqLv = 0;
			}
			else
			{
				_compareEqLv = eq.Lv;
			}
			SetEqAttr();
		}

		public void UpdateInfo()
		{
			UpdateCharInfo();
			UpdateAttackInfo();
		}

		private void UpdateCharInfo()
		{
			SetText();
			SetSp();
			SetMasterEquipment();
		}

		private void SetText()
		{
			if ((bool)_roleName)
			{
				_roleName.text = _role.Name;
			}
			if ((bool)_lv)
			{
				_lv.text = _role.level.ToString();
			}
			if ((bool)_hp)
			{
				_hp.text = _role.Hp.ToString();
			}
			if ((bool)_ep)
			{
				_ep.text = _role.Ep.ToString();
			}
			if ((bool)_cp)
			{
				_cp.text = _role.Cp.ToString();
			}
		}

		private void SetSp()
		{
			if ((bool)_spRole)
			{
				int charAvgHead = _role.CharAvgHead;
				AtlasUtil.LoadAtlas(charAvgHead, _spRole, LoadAtlasOptions.None, CBLoadCharSp);
			}
		}

		private void CBLoadCharSp(UISprite sprite)
		{
			sprite.MakePixelPerfect();
			sprite.transform.localScale = new Vector3(0.667f, 0.667f, 1f);
			sprite.gameObject.SetGoActive(bActive: true);
		}

		private void UpdateAttackInfo()
		{
			_attackAttr[0].text = $"{_role.GetRoleOriginScore()}";
			_attackAttr[1].text = $"{_role.Str}";
			_attackAttr[2].text = $"{_role.Def}";
			_attackAttr[3].text = $"{_role.Ats}";
			_attackAttr[4].text = $"{_role.Adf}";
			_attackAttr[5].text = $"{_role.Spd}";
			_attackAttr[6].text = $"{_role.Dex}";
			_attackAttr[7].text = $"{_role.Agl}";
			_attackAttr[8].text = $"{_role.Mov}";
			_attackAttr[9].text = $"{_role.Rng}";
			_attackAttr[10].text = $"{_role.Hp}";
			_attackAttr[11].text = $"{_role.Ep}";
		}

		private void SetMasterEquipment()
		{
			if (_masterEquipment != null)
			{
				int masterWeapon = _role.MasterWeapon;
				int masterArmor = _role.MasterArmor;
				_masterEquipment.text = $"{CommonUtil.GetText(2001100 + masterWeapon)}/{CommonUtil.GetText(2001100 + masterArmor)}";
			}
		}

		private void SetEqAttr()
		{
			if (_role == null)
			{
				return;
			}
			float[] roleAttr = GetRoleAttr();
			float[] array = (_isUpdate ? GetVirtualAttr(_compareEqId, _compareEqLv) : ((_compareEq != null) ? GetVirtualAttr(_compareEq, _compareEq.Lv) : GetVirtualAttr(_compareEq, 0)));
			float num = 0f;
			for (int i = 0; i < roleAttr.Length; i++)
			{
				num = array[i] - roleAttr[i];
				_eqAttr[i].gameObject.SetGoActive(bActive: true);
				if (num < 0f)
				{
					_eqAttr[i].text = $"({(int)num})";
					_eqAttr[i].color = new Color(1f, 0.2f, 0.4f, 1f);
				}
				else if (num > 0f)
				{
					_eqAttr[i].text = $"(+{(int)num})";
					_eqAttr[i].color = new Color(0.2f, 1f, 0.2f, 1f);
				}
				else
				{
					_eqAttr[i].gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private float[] GetVirtualAttr(int itemId, int lv)
		{
			if (itemId == 0)
			{
				return GetRoleAttr();
			}
			float[] roleAttr = GetRoleAttr();
			RoleData virtualRoleByEquipment = _role.GetVirtualRoleByEquipment(_eqType, itemId, lv);
			if (virtualRoleByEquipment != null)
			{
				roleAttr[0] = virtualRoleByEquipment.GetRoleScore();
				roleAttr[1] = virtualRoleByEquipment.Str;
				roleAttr[2] = virtualRoleByEquipment.Def;
				roleAttr[3] = virtualRoleByEquipment.Ats;
				roleAttr[4] = virtualRoleByEquipment.Adf;
				roleAttr[5] = virtualRoleByEquipment.Spd;
				roleAttr[6] = virtualRoleByEquipment.Dex;
				roleAttr[7] = virtualRoleByEquipment.Agl;
				roleAttr[8] = virtualRoleByEquipment.Mov;
				roleAttr[9] = virtualRoleByEquipment.Rng;
				roleAttr[10] = virtualRoleByEquipment.Hp;
				roleAttr[11] = virtualRoleByEquipment.Ep;
			}
			return roleAttr;
		}

		private float[] GetVirtualAttr(EquipmentItem item, int lv)
		{
			if (item == null)
			{
				return GetRoleAttr();
			}
			float[] roleAttr = GetRoleAttr();
			RoleData virtualRoleByEquipmentItem = _role.GetVirtualRoleByEquipmentItem(_eqItemType, item);
			if (virtualRoleByEquipmentItem != null)
			{
				roleAttr[0] = virtualRoleByEquipmentItem.GetRoleScore();
				roleAttr[1] = virtualRoleByEquipmentItem.Str;
				roleAttr[2] = virtualRoleByEquipmentItem.Def;
				roleAttr[3] = virtualRoleByEquipmentItem.Ats;
				roleAttr[4] = virtualRoleByEquipmentItem.Adf;
				roleAttr[5] = virtualRoleByEquipmentItem.Spd;
				roleAttr[6] = virtualRoleByEquipmentItem.Dex;
				roleAttr[7] = virtualRoleByEquipmentItem.Agl;
				roleAttr[8] = virtualRoleByEquipmentItem.Mov;
				roleAttr[9] = virtualRoleByEquipmentItem.Rng;
				roleAttr[10] = virtualRoleByEquipmentItem.Hp;
				roleAttr[11] = virtualRoleByEquipmentItem.Ep;
			}
			return roleAttr;
		}

		private float[] GetRoleAttr()
		{
			return new float[12]
			{
				_role.GetRoleOriginScore(),
				_role.Str,
				_role.Def,
				_role.Ats,
				_role.Adf,
				_role.Spd,
				_role.Dex,
				_role.Agl,
				_role.Mov,
				_role.Rng,
				_role.Hp,
				_role.Ep
			};
		}

		private void ResetEqAttr()
		{
			for (int i = 0; i < _eqAttr.Length; i++)
			{
				_eqAttr[i].text = "0";
				_eqAttr[i].gameObject.SetGoActive(bActive: false);
			}
		}
	}
}
