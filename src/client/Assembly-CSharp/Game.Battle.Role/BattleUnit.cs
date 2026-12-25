using Game.Battle.Res;
using Game.Battle.Res.CharUI;
using Game.Battle.Role.Doll;
using Game.Battle.Skill;
using Game.Common;
using Game.Common.Role;
using Game.Common.StatusFx;
using Game.Core.Common;
using Game.Item;
using Game.Player.Battle;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Role
{
	public class BattleUnit : UnitBase, IArea
	{
		private int _iID;

		public bool IsUseItem;

		private bool _bPropFromRef;

		private bool _hasCheerup;

		private ObjectFollow _spellFx;

		private BattleCharUIRes _charUI;

		private GameObject _bscCutIn;

		public Transform AreaTransform => (!Doll) ? null : Doll.transform;

		public Point AreaPoint => base.Deployment.Center;

		public int RoleID => _iID;

		public string Name => Property.Name;

		public EnTeam GameTeam => (Property != null) ? Property.GameTeam : EnTeam.None;

		public EnTeam UITeam => Property.UITeam;

		public bool IsDeath { get; set; }

		public bool IsRunaway { get; set; }

		public BattleRoleProperty Property { get; private set; }

		public new BattleDoll Doll => (BattleDoll)base.Doll;

		public BodyType BodyType => Doll.BodyType;

		public Vector3 DollPos
		{
			get
			{
				if (Doll == null)
				{
					return Vector3.zero;
				}
				return Doll.transform.position;
			}
		}

		public UIAtlas Atlas { get; set; }

		public BattleCharUIRes CharUI
		{
			get
			{
				return _charUI;
			}
			set
			{
				_charUI = value;
				if (!(value == null) && !(Doll == null))
				{
					_charUI.transform.SetParent(Doll.transform);
				}
			}
		}

		public GameObject BscCutIn
		{
			get
			{
				return _bscCutIn;
			}
			set
			{
				_bscCutIn = value;
				if (!(value == null) && !(Doll == null))
				{
					_bscCutIn.transform.SetParent(Doll.transform);
				}
			}
		}

		public SkillInfo CurrSelectSkill { get; set; }

		public ItemStruct CurrSelectItem { get; set; }

		public float CurrRng
		{
			get
			{
				if (CurrSelectSkill == null)
				{
					Log.Error("Current Select Skill is null");
					return 0f;
				}
				if (CurrSelectSkill.PlusRoleRng)
				{
					return CurrSelectSkill.Rng + Property.Rng;
				}
				return CurrSelectSkill.Rng;
			}
		}

		public bool IsSpell => _spellFx ? true : false;

		public bool IsSBreak { get; set; }

		public bool IsAreaSelect { get; private set; }

		public EnMask AreaMask { get; private set; }

		public bool Unactionable => HasStatusFlag(RoleStatusFlag.Unactionable);

		public bool IsInvisible => HasStatusFlag(RoleStatusFlag.Invisible);

		public bool LockSBreak => Unactionable || HasStatusFlag(RoleStatusFlag.BanCrafts);

		public bool IsFreeze => Doll.AnimatorSpeed == 0f;

		private BattleUnit(BattleDoll doll, BattleRoleProperty property, RoleDeployment deployment)
			: base(doll, deployment)
		{
			Property = property;
		}

		public static BattleUnit CreateRoles(BattleResManager resManager, int roleID, string weaponModel = "")
		{
			BattleRoleProperty roleProperty = SingletonBase<PlayerBattle>.Instance.RolesAttributeMng.GetRoleProperty(roleID);
			RoleDeployment deployment = new RoleDeployment(roleProperty.Size);
			BattleDoll battleDoll = resManager.GetBattleDoll(roleProperty.Model + weaponModel);
			if (roleProperty.GameTeam == EnTeam.Enemy)
			{
				battleDoll.gameObject.AddComponent<DollSizeCtrl>();
			}
			else if (roleProperty.GameTeam == EnTeam.Player)
			{
				battleDoll.gameObject.AddComponent<IgnoreInvisible>();
			}
			battleDoll.gameObject.AddComponent<RoleCpFxCtrl>().Init(roleProperty);
			battleDoll.VoiAwait = resManager.GetAudioRes(roleProperty.Data.VoiAwait);
			battleDoll.VoiSpell = resManager.GetAudioRes(roleProperty.Data.VoiSpell);
			battleDoll.VoiCast = resManager.GetAudioRes(roleProperty.Data.VoiCast);
			battleDoll.VoiItem = resManager.GetAudioRes(roleProperty.Data.VoiItem);
			battleDoll.VoiWound1 = resManager.GetAudioRes(roleProperty.Data.VoiWound1);
			battleDoll.VoiWound2 = resManager.GetAudioRes(roleProperty.Data.VoiWound2);
			battleDoll.VoiDown = resManager.GetAudioRes(roleProperty.Data.VoiDown);
			battleDoll.VoiVictory1 = resManager.GetAudioRes(roleProperty.Data.VoiVictory1);
			battleDoll.VoiVictory2 = resManager.GetAudioRes(roleProperty.Data.VoiVictory2);
			battleDoll.gameObject.SetGoActive(bActive: true);
			battleDoll.gameObject.SetGoActive(bActive: false);
			BattleUnit battleUnit = new BattleUnit(battleDoll, roleProperty, deployment);
			battleUnit._iID = roleID;
			battleUnit._bPropFromRef = true;
			battleUnit.Atlas = resManager.GetAtlas(roleProperty.Data.BattlePortrait);
			battleUnit.CharUI = resManager.GetCharUI(roleProperty.Data.BattlePortrait);
			battleUnit.BscCutIn = resManager.GetBscCutIn(roleProperty.Data.BattlePortrait);
			return battleUnit;
		}

		public static BattleUnit CreateObstacle()
		{
			BattleRoleProperty battleRoleProperty = new ObstacleProperty();
			RoleDeployment deployment = new RoleDeployment(battleRoleProperty.Size);
			return new BattleUnit(null, battleRoleProperty, deployment);
		}

		public override void Dispose()
		{
			if (!_bPropFromRef && Property != null)
			{
				Property.Dispose();
			}
			Property = null;
			RemoveSpellFx();
			Atlas = null;
			_charUI = null;
			if (_bscCutIn != null)
			{
				Object.Destroy(_bscCutIn);
			}
			_bscCutIn = null;
			base.Dispose();
		}

		public void AddSpellFx(ObjectFollow fx)
		{
			_spellFx = fx;
			_spellFx.Target = Doll.ShadowHP;
			Doll.StartSpell();
		}

		public void ArtCastRemoveSpellFx()
		{
			if ((bool)_spellFx)
			{
				Object.Destroy(_spellFx.gameObject);
				_spellFx = null;
				Doll.PlayCast();
			}
		}

		public void RemoveSpellFx()
		{
			if ((bool)_spellFx)
			{
				Object.Destroy(_spellFx.gameObject);
				_spellFx = null;
				Doll.StopSpell();
			}
		}

		public void PlayCheerUp()
		{
			if (!_hasCheerup)
			{
				_hasCheerup = true;
				Doll.PlayCheerUp();
			}
		}

		public void ResetCheerUp()
		{
			_hasCheerup = false;
		}

		public void AreaSelect(EnMask mask)
		{
			Doll.AddMask(mask);
			AreaMask = mask;
			IsAreaSelect = true;
		}

		public void UnAreaSelect(EnMask mask)
		{
			Doll.RemoveMask(mask);
			AreaMask = EnMask.None;
			IsAreaSelect = false;
		}

		public void HideAreaSelect(EnMask mask)
		{
			Doll.RemoveLastMask();
			AreaMask = EnMask.None;
			IsAreaSelect = false;
		}

		public bool HasStatusFlag(RoleStatusFlag roleStatusFlag)
		{
			return Property.Data.HasStatusFlag(roleStatusFlag);
		}
	}
}
