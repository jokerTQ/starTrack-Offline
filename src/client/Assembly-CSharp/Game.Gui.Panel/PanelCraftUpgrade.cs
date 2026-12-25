using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelCraftUpgrade : PanelBase
	{
		[SerializeField]
		private UIPlayTween _tweenIn;

		[SerializeField]
		private UIPlaySound _soundIn;

		[SerializeField]
		private UILabel _lbUpperSub;

		[SerializeField]
		private UILabel _lbLowerSub;

		private bool _isPlaying;

		private Action _onFinishedAction;

		private Queue<int> _upgradedCraftIDs = new Queue<int>();

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		public void ShowUpgradedCrafts(RoleData oldRole, RoleData newRole, Action onFinishedAction, List<int> oriCraftIDs)
		{
			_onFinishedAction = onFinishedAction;
			if (oldRole == null)
			{
				Log.Warn("Get null old role data");
				PlayFinished();
				return;
			}
			if (newRole == null)
			{
				Log.Warn("Get null new role data");
				PlayFinished();
				return;
			}
			List<int> roleCraftIDs = GetRoleCraftIDs(oldRole);
			List<int> roleCraftIDs2 = GetRoleCraftIDs(newRole);
			CompareAndSetNewCraftIDs(roleCraftIDs, roleCraftIDs2, oriCraftIDs);
			Play();
		}

		private void PlayFinished()
		{
			if (_onFinishedAction != null)
			{
				_onFinishedAction();
				_onFinishedAction = null;
			}
			BR.GCorePanelMgr.ClosePanel(base.name);
		}

		private List<int> GetRoleCraftIDs(RoleData role)
		{
			List<int> list = new List<int>();
			if (role == null)
			{
				return list;
			}
			for (int i = 0; i < role.crafts.Count; i++)
			{
				list.Add(role.crafts[i]);
			}
			return list;
		}

		private void CompareAndSetNewCraftIDs(List<int> oldCraftIDs, List<int> newCraftIDs, List<int> oriCraftIDs)
		{
			R_DesignSkillForm skillForm = RTDesignUtil.SkillForm;
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int i = 0; i < oriCraftIDs.Count; i++)
			{
				int num = oriCraftIDs[i];
				if (!skillForm.HasRow(num))
				{
					Log.Warn("Invalid craft ID {0}", num);
					continue;
				}
				R_DesignSkillRow row = skillForm.GetRow(num);
				if (dictionary.ContainsKey(row.SkillGroup))
				{
					Log.Warn("Repeatedly skill group {0}", row.SkillGroup);
				}
				else
				{
					dictionary.Add(row.SkillGroup, row.SkillLV);
				}
			}
			for (int j = 0; j < oldCraftIDs.Count; j++)
			{
				int num2 = oldCraftIDs[j];
				if (newCraftIDs.Contains(num2))
				{
					newCraftIDs.Remove(num2);
					continue;
				}
				int num3 = num2;
				R_DesignSkillRow row2 = skillForm.GetRow(num3);
				while (row2.IsAvailable() && !newCraftIDs.Contains(num3))
				{
					num3 = row2.NextLevel;
					row2 = skillForm.GetRow(num3);
					if (row2.IsAvailable() && dictionary.ContainsKey(row2.SkillGroup) && row2.SkillLV > dictionary[row2.SkillGroup])
					{
						_upgradedCraftIDs.Enqueue(num3);
					}
				}
				if (newCraftIDs.Contains(num3))
				{
					newCraftIDs.Remove(num3);
				}
			}
			for (int k = 0; k < newCraftIDs.Count; k++)
			{
				int num4 = newCraftIDs[k];
				int num5 = skillForm.GetMinimumLevelSkillIDInGroupBySkillID(num4);
				int num6 = num4 - num5 + 1;
				for (int l = 0; l < num6; l++)
				{
					if (num5 <= num4)
					{
						_upgradedCraftIDs.Enqueue(num5);
						num5++;
					}
				}
			}
		}

		private void Play()
		{
			if (!_isPlaying)
			{
				if (_upgradedCraftIDs.Count == 0)
				{
					PlayFinished();
					return;
				}
				_isPlaying = true;
				int label = _upgradedCraftIDs.Dequeue();
				SetLabel(label);
				PlayTween();
			}
		}

		private void SetLabel(int craftID)
		{
			if (!RTDesignUtil.SkillForm.HasRow(craftID))
			{
				_lbUpperSub.text = string.Empty;
				_lbLowerSub.text = string.Empty;
				Log.Error("Invalid craft ID {0}", craftID);
				return;
			}
			string empty = string.Empty;
			string text = string.Empty;
			R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(craftID);
			if (craftID == RTDesignUtil.SkillForm.GetMinimumLevelSkillIDInGroupBySkillID(craftID))
			{
				string arg = row.Name;
				empty = string.Format(CommonUtil.GetText(7641), arg);
			}
			else
			{
				string text2 = row.Name;
				int num = row.SkillLV - 1;
				int skillLV = row.SkillLV;
				int maximumLevelInGroupBySkillID = RTDesignUtil.SkillForm.GetMaximumLevelInGroupBySkillID(craftID);
				empty = string.Format(CommonUtil.GetText(7642), text2, num, skillLV, maximumLevelInGroupBySkillID);
				text = row.Note3Str;
			}
			_lbUpperSub.text = empty;
			_lbLowerSub.text = text;
		}

		private void OnPlayTweenFinshDo()
		{
			_isPlaying = false;
			Invoke("Play", 0.1f);
		}

		private void PlayTween()
		{
			EventDelegate.Add(_tweenIn.onFinished, OnPlayTweenFinshDo, oneShot: true);
			_tweenIn.Play(forward: true);
			_soundIn.Play();
		}
	}
}
