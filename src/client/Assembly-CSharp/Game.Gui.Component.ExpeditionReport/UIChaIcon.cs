using Game.Core.Common;
using Game.Player.Expedition;
using Game.Player.Level;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.ExpeditionReport
{
	public class UIChaIcon : MonoBehaviour
	{
		[SerializeField]
		private UISprite chaSprite;

		[SerializeField]
		private UILabel lvLabel;

		[SerializeField]
		private TweenWidth expBarTweener;

		[SerializeField]
		private UITweener[] expTweeners;

		[SerializeField]
		private UITweener[] lvUpTweeners;

		[SerializeField]
		private UITweener[] newSkillTweeners;

		private float expBarOriWidth;

		public void Init()
		{
			expBarOriWidth = expBarTweener.to;
		}

		public void SetValue(RoleData roleData, ExpeditionGetEventArgs expeditionArgs)
		{
			AtlasUtil.LoadAtlas(roleData.Portrait110, chaSprite);
			lvLabel.text = roleData.level.ToString();
			Level level = SingletonBase<PlayerLevel>.Instance.GetLevel(roleData.uid);
			SetExpUIActive(roleData.IsRoleCanAddExp);
			SetExpBarTarget(level);
			ShowExp();
			if (roleData.level > 1 && level.Xp < expeditionArgs.EXP)
			{
				ShowLevelUp();
			}
			base.gameObject.SetGoActive(bActive: true);
		}

		public void Hide()
		{
			base.gameObject.SetGoActive(bActive: false);
		}

		public void SetExpUIActive(bool uiActive)
		{
			if (expBarTweener.gameObject != null)
			{
				expBarTweener.gameObject.SetActive(uiActive);
			}
		}

		private void SetExpBarTarget(Level lvData)
		{
			float num = (float)lvData.Xp / (float)lvData.XpCap;
			float num2 = expBarOriWidth * num;
			expBarTweener.to = (int)num2;
		}

		private void ShowExp()
		{
			for (int i = 0; i < expTweeners.Length; i++)
			{
				expTweeners[i].ResetToBeginning();
				expTweeners[i].PlayForward();
			}
		}

		private void ShowLevelUp()
		{
			for (int i = 0; i < lvUpTweeners.Length; i++)
			{
				lvUpTweeners[i].ResetToBeginning();
				lvUpTweeners[i].PlayForward();
			}
		}

		private void ShowNewSkill()
		{
			for (int i = 0; i < newSkillTweeners.Length; i++)
			{
				newSkillTweeners[i].ResetToBeginning();
				newSkillTweeners[i].PlayForward();
			}
		}
	}
}
