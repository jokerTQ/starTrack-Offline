using System;
using System.Collections.Generic;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public abstract class UIGuildInvestMaterialBase : MonoBehaviour
	{
		[SerializeField]
		private UIPlayTween _inputTween;

		protected UIGuildInvestMaterialItem[] m_MaterialItems;

		private Action setPanelInputValue;

		private Action onPanelInputCancel;

		private UIGuildInvestMaterialItem nowCurrItem;

		public Action SetPanelInputValue
		{
			set
			{
				setPanelInputValue = value;
			}
		}

		public Action OnPanelInputCancel
		{
			set
			{
				onPanelInputCancel = value;
			}
		}

		public long GetAddExp => (!(nowCurrItem == null)) ? nowCurrItem.GetExp : 0;

		public UIGuildInvestMaterialItem NowMaterial => nowCurrItem;

		private void Awake()
		{
			m_MaterialItems = GetComponentsInChildren<UIGuildInvestMaterialItem>();
		}

		public void SetActive(bool active)
		{
			base.gameObject.SetGoActive(active);
			for (int i = 0; i < m_MaterialItems.Length; i++)
			{
				UIEventListener.Get(m_MaterialItems[i].gameObject).onClick = OnMaterialItemClick;
			}
		}

		public void SetPayAmount(int amount)
		{
			nowCurrItem.SetPayAmount(amount);
		}

		public void SetPayAmount(long totalExp, long nextExp, ref int amount)
		{
			nowCurrItem.SetPayAmount(amount);
			if (totalExp + nowCurrItem.GetExp > nextExp)
			{
				amount = ((nextExp > totalExp) ? Mathf.CeilToInt((float)(nextExp - totalExp) / (float)nowCurrItem.XPRate) : 0);
				nowCurrItem.SetPayAmount(amount);
			}
		}

		public void SetDefaultValue()
		{
			nowCurrItem = null;
		}

		public void GetDonate(ref List<uint> donate)
		{
			donate.Clear();
			for (int i = 0; i < m_MaterialItems.Length; i++)
			{
				if (m_MaterialItems[i].PayAmount != 0)
				{
					donate.Add(m_MaterialItems[i].ItemID);
					donate.Add(m_MaterialItems[i].PayAmount);
				}
			}
		}

		public void OnMaterialItemClick(GameObject go)
		{
			nowCurrItem = go.GetComponent<UIGuildInvestMaterialItem>();
			if (nowCurrItem == null)
			{
				Log.Error("Component UIGuildInvestMaterialItem is missing !!!");
				return;
			}
			if (setPanelInputValue != null)
			{
				setPanelInputValue();
			}
			if (_inputTween != null)
			{
				_inputTween.Play(forward: true);
				BR.GPanelMgr.PushReturnEvent(InputReturnEvent);
			}
		}

		private void InputReturnEvent()
		{
			_inputTween.Play(forward: false);
			onPanelInputCancel();
		}

		public UIGuildInvestMaterialItem[] GetItems()
		{
			return m_MaterialItems;
		}

		public abstract void Refresh();

		public abstract void SetSepith(Dictionary<int, int[]> xps);
	}
}
