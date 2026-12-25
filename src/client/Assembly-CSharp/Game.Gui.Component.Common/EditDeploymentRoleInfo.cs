using Game.Common;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class EditDeploymentRoleInfo : MonoBehaviour
	{
		private const string _plus_string = "+";

		private const string _EMPTY_TEXT = "-";

		[SerializeField]
		private UISprite _spElement;

		[SerializeField]
		private UILabel _lbName;

		[SerializeField]
		private UISprite _spRoleHead;

		[SerializeField]
		private RarityComponent _rarity;

		[SerializeField]
		private UIAttributeBar _attrBarLevel;

		[SerializeField]
		private UILabel _lbHp;

		[SerializeField]
		private UILabel _lbEp;

		[SerializeField]
		private UILabel _lbScore;

		[SerializeField]
		private UILabel _lbStr;

		[SerializeField]
		private UILabel _lbDef;

		[SerializeField]
		private UILabel _lbAts;

		[SerializeField]
		private UILabel _lbAdf;

		[SerializeField]
		private UILabel _lbSpd;

		[SerializeField]
		private UILabel _lbDex;

		[SerializeField]
		private UILabel _lbAgl;

		[SerializeField]
		private UILabel _lbMov;

		[SerializeField]
		private UILabel _lbRng;

		[SerializeField]
		private UILabel _lbSupAddHpNumber;

		[SerializeField]
		private UILabel _lbSupAddEpNumber;

		[SerializeField]
		private UILabel _lbSupAddStrNumber;

		[SerializeField]
		private UILabel _lbSupAddDefNumber;

		[SerializeField]
		private UILabel _lbSupAddAtsNumber;

		[SerializeField]
		private UILabel _lbSupAddAdfNumber;

		private RoleData _role;

		private void OnEnable()
		{
			_role = null;
			ClearInfo();
		}

		public void SetRole(RoleData role)
		{
			if (_role != role)
			{
				_role = role;
				if (_role == null)
				{
					ClearInfo();
				}
				else
				{
					SetInfo();
				}
			}
		}

		private void ClearInfo()
		{
			_spElement.spriteName = string.Empty;
			_lbName.text = "-";
			_spRoleHead.gameObject.SetGoActive(bActive: false);
			_rarity.gameObject.SetGoActive(bActive: false);
			_attrBarLevel.UpdateSetValue(0, 0);
			_lbHp.text = "-";
			_lbEp.text = "-";
			_lbScore.text = "-";
			_lbStr.text = "-";
			_lbDef.text = "-";
			_lbAts.text = "-";
			_lbAdf.text = "-";
			_lbSpd.text = "-";
			_lbDex.text = "-";
			_lbAgl.text = "-";
			_lbMov.text = "-";
			_lbRng.text = "-";
			_lbSupAddHpNumber.text = string.Empty;
			_lbSupAddEpNumber.text = string.Empty;
			_lbSupAddStrNumber.text = string.Empty;
			_lbSupAddDefNumber.text = string.Empty;
			_lbSupAddAtsNumber.text = string.Empty;
			_lbSupAddAdfNumber.text = string.Empty;
		}

		private void SetInfo()
		{
			_role.OnConstructRole();
			CommonUtil.SetElementSprite(_spElement, _role.Element);
			_lbName.text = $"{_role.Name}";
			_spRoleHead.gameObject.SetGoActive(bActive: true);
			AtlasUtil.LoadAtlas(_role.CharAvgHead, _spRoleHead, LoadAtlasOptions.None, SpriteNotifyFinish);
			_rarity.gameObject.SetGoActive(bActive: true);
			_rarity.SetRarity(_role);
			_attrBarLevel.UpdateSetValue(_role.level, _role.LevelMax);
			_lbHp.text = $"{_role.Hp}";
			_lbEp.text = $"{_role.Ep}";
			_lbScore.text = $"{_role.GetRoleScore()}";
			_lbStr.text = $"{_role.Str}";
			_lbDef.text = $"{_role.Def}";
			_lbAts.text = $"{_role.Ats}";
			_lbAdf.text = $"{_role.Adf}";
			_lbSpd.text = $"{_role.Spd}";
			_lbDex.text = $"{_role.Dex}";
			_lbAgl.text = $"{_role.Agl}";
			_lbMov.text = $"{_role.Mov}";
			_lbRng.text = $"{_role.Rng}";
			_lbSupAddHpNumber.text = ((_role.DummySupAddHp != 0) ? ("+" + _role.DummySupAddHp) : string.Empty);
			_lbSupAddEpNumber.text = ((_role.DummySupAddHp != 0) ? ("+" + _role.DummySupAddEp) : string.Empty);
			_lbSupAddStrNumber.text = ((_role.DummySupAddHp != 0) ? ("+" + _role.DummySupAddStr) : string.Empty);
			_lbSupAddDefNumber.text = ((_role.DummySupAddHp != 0) ? ("+" + _role.DummySupAddDef) : string.Empty);
			_lbSupAddAtsNumber.text = ((_role.DummySupAddHp != 0) ? ("+" + _role.DummySupAddAts) : string.Empty);
			_lbSupAddAdfNumber.text = ((_role.DummySupAddHp != 0) ? ("+" + _role.DummySupAddAdf) : string.Empty);
		}

		private void SpriteNotifyFinish(UISprite uiSprite)
		{
			uiSprite.MakePixelPerfect();
		}
	}
}
