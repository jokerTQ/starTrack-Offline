using System;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	[Serializable]
	public class UIGuildLevelUpgrade
	{
		[SerializeField]
		private UILabel m_Level;

		[SerializeField]
		private UILabel m_ExpValue;

		[SerializeField]
		private UILabel m_Progress;

		[SerializeField]
		private UISprite m_Bar;

		[SerializeField]
		private GameObject m_TipLVMax;

		[SerializeField]
		private GameObject m_BtnUpgrade;

		[SerializeField]
		private UIPlayTween _updateTween;

		private long expNow;

		private long expNeed;

		private Action upgradeFunc;

		public Action UpgradeFunc
		{
			get
			{
				return upgradeFunc;
			}
			set
			{
				upgradeFunc = value;
			}
		}

		public void Init(Action func)
		{
			upgradeFunc = func;
			if (m_BtnUpgrade != null)
			{
				UIEventListener.Get(m_BtnUpgrade).onClick = OnUpgradeClick;
			}
		}

		public void Update(int level, int nowExp, int nextExp)
		{
			expNow = nowExp;
			expNeed = nextExp;
			if (level == 0)
			{
				m_Level.text = "-";
				m_ExpValue.text = "-/-";
			}
			else
			{
				m_Level.text = level.ToString();
				m_ExpValue.text = $"{nowExp}/{nextExp}";
			}
			bool flag = nextExp == 0;
			m_TipLVMax.SetGoActive(flag);
			m_BtnUpgrade.SetGoActive(!flag);
			SetProgress();
		}

		private float SetProgress()
		{
			float num = Mathf.Min((float)expNow / (float)expNeed, 1f) * 10000f;
			string arg = ((float)(int)num / 100f).ToString("F2");
			m_Progress.text = $"{arg}%";
			m_Bar.transform.localScale = new Vector2(Mathf.Min(num / 10000f, 1f), 1f);
			return num;
		}

		private void OnUpgradeClick(GameObject go)
		{
			BR.GPanelMgr.PushReturnEvent(UpgradeReturnEvent, go);
			_updateTween.Play(forward: true);
			if (upgradeFunc != null)
			{
				upgradeFunc();
			}
		}

		private void UpgradeReturnEvent()
		{
			_updateTween.Play(forward: false);
		}
	}
}
