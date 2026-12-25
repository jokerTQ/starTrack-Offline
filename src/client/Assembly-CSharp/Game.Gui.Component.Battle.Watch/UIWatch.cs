using System;
using System.Collections;
using System.Collections.Generic;
using Game.Battle.Role;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using Game.Player.Battle;
using Game.Player.MonsterBook;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public class UIWatch : MonoBehaviour
	{
		[SerializeField]
		private UIClick _cancelBtn;

		[SerializeField]
		private GameObject _decoDisc;

		[SerializeField]
		private GameObject _mobInfo;

		[SerializeField]
		private GameObject _playerInfo;

		[SerializeField]
		private GameObject _bg;

		[SerializeField]
		private UINameCard _mobName;

		[SerializeField]
		private UISepithCard _mobSepith;

		[SerializeField]
		private UIItemCard _mobItem;

		[SerializeField]
		private UIArtAddCard _mobArt;

		[SerializeField]
		private UIResistanceCard _mobResistance;

		[SerializeField]
		private UIRoleInfoCard _arenaInfo;

		[SerializeField]
		private UIEquipmentCard _arenaEquipment;

		private bool _isShow;

		private Dictionary<BattleType, List<UICardBase>> _groupPool;

		public Action CallBack { get; set; }

		public bool WatchIsShow => _isShow;

		public void Show(BattleUnit unit, bool visible = false)
		{
			if (SingletonBase<PlayerBattle>.FInstanced.AiMode != 0)
			{
				CallBack.SafeInvoke();
				return;
			}
			_cancelBtn.Event.AddNotExistListener(1, OnCancel);
			base.gameObject.SetGoActive(bActive: true);
			if (SingletonBase<PlayerBattle>.Instance.UIType == BattleType.Normal)
			{
				_mobInfo.SetGoActive(bActive: true);
				_bg.SetGoActive(bActive: true);
			}
			else
			{
				_playerInfo.SetGoActive(bActive: true);
			}
			OnShow();
			UpdateData(unit, visible);
		}

		public void Hide()
		{
			_cancelBtn.Event.RemoveExistListener(1, OnCancel);
			if (SingletonBase<PlayerBattle>.Instance.UIType == BattleType.Normal)
			{
				_mobInfo.SetGoActive(bActive: false);
				_bg.SetGoActive(bActive: false);
			}
			else
			{
				_playerInfo.SetGoActive(bActive: false);
			}
			OnHide();
			base.gameObject.SetGoActive(bActive: false);
		}

		private void Awake()
		{
			_groupPool = new Dictionary<BattleType, List<UICardBase>>(BattleTypeComparer.CommInst);
			_groupPool.Add(BattleType.Normal, new List<UICardBase>());
			_groupPool.Add(BattleType.Arena, new List<UICardBase>());
			_groupPool[BattleType.Normal].Add(_mobName);
			_groupPool[BattleType.Normal].Add(_mobArt);
			_groupPool[BattleType.Normal].Add(_mobSepith);
			_groupPool[BattleType.Normal].Add(_mobItem);
			_groupPool[BattleType.Normal].Add(_mobResistance);
			_groupPool[BattleType.Arena].Add(_arenaInfo);
			_groupPool[BattleType.Arena].Add(_arenaEquipment);
		}

		private void Update()
		{
			if (Input.GetMouseButtonUp(1) && _isShow)
			{
				OnCancel(null);
			}
		}

		private void UpdateData(BattleUnit unit, bool visible)
		{
			List<UICardBase> list = _groupPool[SingletonBase<PlayerBattle>.Instance.UIType];
			for (int i = 0; i < list.Count; i++)
			{
				bool visible2 = visible;
				if (!visible)
				{
					visible2 = SingletonBase<PlayerBattle>.Instance.UIType != 0 || SingletonBase<PlayerMonsterBook>.Instance.IsWatched(unit.Property.Data.id);
				}
				list[i].SetData(unit.Property.Data, visible2);
			}
		}

		private void OnShow()
		{
			_isShow = true;
		}

		private void OnHide()
		{
			CallBack.SafeInvoke();
		}

		private void OnCancel(UIClickEvent e)
		{
			_isShow = false;
			Hide();
		}

		private void PlayTweens(GameObject target, int id, Action cb = null)
		{
			UITweener[] componentsInChildren = target.GetComponentsInChildren<UITweener>();
			if (componentsInChildren != null)
			{
				AddCallBack(componentsInChildren, id, cb);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (componentsInChildren[i].tweenGroup == id)
					{
						componentsInChildren[i].ResetToBeginning();
						componentsInChildren[i].Play(forward: true);
					}
				}
			}
			else
			{
				cb.SafeInvoke();
			}
		}

		private void AddCallBack(IList tweens, int id, Action cb)
		{
			if (cb == null)
			{
				return;
			}
			UITweener uITweener = null;
			float num = 0f;
			for (int i = 0; i < tweens.Count; i++)
			{
				UITweener uITweener2 = (UITweener)tweens[i];
				if (uITweener2.tweenGroup == id && uITweener2.delay + uITweener2.duration > num)
				{
					uITweener = uITweener2;
					num = uITweener2.delay + uITweener2.duration;
				}
			}
			if ((bool)uITweener)
			{
				EventDelegate eventDelegate = new EventDelegate(cb.Invoke);
				eventDelegate.oneShot = true;
				uITweener.AddOnFinished(eventDelegate);
			}
		}
	}
}
