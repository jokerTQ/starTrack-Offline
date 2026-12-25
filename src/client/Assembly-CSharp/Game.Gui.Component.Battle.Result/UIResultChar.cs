using System;
using Game.Battle.Role;
using Game.Gui.Component.Battle.Common;
using Game.Gui.Component.Common.LvExp;
using UnityEngine;

namespace Game.Gui.Component.Battle.Result
{
	public class UIResultChar : MonoBehaviour
	{
		[SerializeField]
		private UILvExp _roleLvCtrl;

		[SerializeField]
		private UISprite _roleLvUp;

		[SerializeField]
		private UISprite _rolePortrait;

		[SerializeField]
		private string _spriteName = "face_01";

		[SerializeField]
		private UILabel _roleName;

		[SerializeField]
		private UIHelperTag _helper;

		[SerializeField]
		private GameObject _masterQuartz;

		[SerializeField]
		private UILvExp _masterQuartzLvCtrl;

		[SerializeField]
		private UISprite _masterQuartzLvUp;

		[SerializeField]
		private UISprite _masterQuartzIcon;

		[SerializeField]
		private UILabel _masterQuartzName;

		private int _count;

		private int MaxCount => HasMasterQuartz ? 1 : 0;

		private bool HasMasterQuartz => Unit.Property.Data.HasMasterQuartz();

		public BattleUnit Unit { get; private set; }

		public Action OnFinish { get; set; }

		public UILvState RoleLvState { get; private set; }

		public UILvState MasterQuartzLvState { get; private set; }

		public void Set(BattleUnit unit)
		{
			Unit = unit;
			_roleName.text = Unit.Name;
			_rolePortrait.atlas = Unit.Atlas;
			_rolePortrait.spriteName = _spriteName;
			_roleLvCtrl.SetData(new UILvExpData(isAutoLvUp: true, unit.Property.Level));
			if (HasMasterQuartz)
			{
				try
				{
					_masterQuartzLvCtrl.SetData(new UIQuartzLvExpData(unit.Property.Data.GetMasterQuartz()));
					_masterQuartzIcon.spriteName = unit.Property.MasterQuartzIcon;
					_masterQuartzName.text = unit.Property.Data.GetMasterQuartz().Name;
					return;
				}
				catch (Exception ex)
				{
					Debug.LogError(ex.Message + ex.StackTrace, this);
					return;
				}
			}
			_masterQuartz.SetGoActive(bActive: false);
		}

		public void Play(int roleExp, int masterQuartzExp)
		{
			RoleLvState = UILvState.None;
			MasterQuartzLvState = UILvState.None;
			_roleLvCtrl.Play(roleExp);
			if (HasMasterQuartz)
			{
				_masterQuartzLvCtrl.Play(masterQuartzExp);
			}
			if (Unit.Property.Data.isSupporter && (bool)_helper)
			{
				_helper.Show();
			}
		}

		public void Skip()
		{
			_roleLvCtrl.Skip();
			if (HasMasterQuartz)
			{
				_masterQuartzLvCtrl.Skip();
			}
		}

		public void OnUIPlayEnd()
		{
			OnPlayFinish();
		}

		private void Awake()
		{
			_roleLvCtrl.OnFinish = OnRoleFinish;
			if (_masterQuartzLvCtrl != null)
			{
				_masterQuartzLvCtrl.OnFinish = OnMasterQuartzFinish;
			}
		}

		private void OnDestroy()
		{
			Unit = null;
			OnFinish = null;
		}

		private void OnRoleFinish(UILvState state)
		{
			RoleLvState = state;
			if (RoleLvState == UILvState.LvUp)
			{
				UIPlayTween component = _roleLvUp.GetComponent<UIPlayTween>();
				component.Play(forward: true);
			}
			else
			{
				OnPlayFinish();
			}
		}

		private void OnMasterQuartzFinish(UILvState state)
		{
			MasterQuartzLvState = state;
			if (MasterQuartzLvState == UILvState.ExpFull)
			{
				UIPlayTween component = _masterQuartzLvUp.GetComponent<UIPlayTween>();
				component.Play(forward: true);
			}
			else
			{
				OnPlayFinish();
			}
		}

		private void OnPlayFinish()
		{
			_count++;
			if (_count > MaxCount && OnFinish != null)
			{
				OnFinish();
			}
		}
	}
}
