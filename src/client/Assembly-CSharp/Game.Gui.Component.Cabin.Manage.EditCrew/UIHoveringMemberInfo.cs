using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.AirshipSimulation.Bonus;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Cabin.Components;
using Game.Gui.Component.Common.ProcessBar;
using Game.Player.Airship;
using Game.Player.Role;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.EditCrew
{
	public class UIHoveringMemberInfo : MonoBehaviour
	{
		[SerializeField]
		protected Transform objParent;

		[SerializeField]
		protected UILabel cabinNameLabel;

		[SerializeField]
		protected UISprite headIconSprite;

		[SerializeField]
		protected UILabel roleNameLabel;

		[SerializeField]
		protected UILabel roleTypeLabel;

		[SerializeField]
		protected UILabel jobLabel;

		[SerializeField]
		protected UIProcessBar productProcessBar;

		[SerializeField]
		protected UILabel[] bonusLabels;

		private bool isProducting;

		private bool isBacking;

		private GameObject myGameObj;

		private RoleData curRoleData;

		private CabinDataInfo curCabinDataInfo;

		private Transform processBarParentObj;

		private List<string> oriCrewList = new List<string>();

		private CabinFinalBonusCalculator caculator00 = new CabinFinalBonusCalculator();

		private CabinFinalBonusCalculator caculator01 = new CabinFinalBonusCalculator();

		protected bool isHiding;

		public GameObject MyGameObj
		{
			get
			{
				if (myGameObj == null)
				{
					myGameObj = objParent.gameObject;
				}
				return myGameObj;
			}
		}

		public void Init()
		{
			processBarParentObj = productProcessBar.transform;
			for (int i = 0; i < bonusLabels.Length; i++)
			{
				bonusLabels[i].gameObject.SetGoActive(bActive: true);
			}
		}

		public void SetValue(RoleData roleData, CabinDataInfo cabinDataInfo)
		{
			if (SetRoleData(roleData, cabinDataInfo))
			{
				Show();
				for (int i = 0; i < bonusLabels.Length; i++)
				{
					bonusLabels[i].enabled = false;
				}
			}
		}

		public void SetValueWithBonus(RoleData newRole, UIMemberSlotCtrl uiMemberSlotCtrl, CabinDataInfo cabinDataInfo)
		{
			if (!SetRoleData(newRole, cabinDataInfo))
			{
				return;
			}
			Show();
			int crewLocation = SingletonBase<PlayerAirship>.Instance.GetCrewLocation(newRole.uid);
			if (crewLocation != 0)
			{
				if (!SingletonBase<PlayerAirship>.Instance.CabinList.ContainsKey(crewLocation))
				{
					Log.Warn("PlayerAirship.Instance.CabinList.ContainsKey(cabinSlotID) = false. key : " + crewLocation);
					return;
				}
				CabinDataInfo cabinInfo = SingletonBase<PlayerAirship>.Instance.CabinList[crewLocation];
				if (UICabinUtil.IsCabinProducting(cabinInfo) || UICabinUtil.IsCabinBacking(cabinInfo) || UICabinUtil.IsWaitingHarvest(cabinInfo))
				{
					for (int i = 0; i < bonusLabels.Length; i++)
					{
						bonusLabels[i].enabled = false;
					}
					return;
				}
			}
			oriCrewList.Clear();
			using (Dictionary<string, bool>.KeyCollection.Enumerator enumerator = cabinDataInfo.CrewList.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					oriCrewList.Add(enumerator.Current);
				}
			}
			cabinDataInfo.CrewList.Clear();
			List<string> memberUIDsInSlot = uiMemberSlotCtrl.GetMemberUIDsInSlot();
			for (int j = 0; j < memberUIDsInSlot.Count; j++)
			{
				cabinDataInfo.CrewList.Add(memberUIDsInSlot[j], value: false);
			}
			caculator00.Reset();
			caculator00.Calculate(cabinDataInfo);
			Dictionary<BonusType, int> bonusList = caculator00.GetBonusList();
			Dictionary<BonusType, int> dictionary = null;
			if (!cabinDataInfo.CrewList.ContainsKey(newRole.uid))
			{
				caculator01.Reset();
				caculator01.PreCalculateAddCrewBonus(cabinDataInfo, newRole.uid, string.Empty);
				dictionary = caculator01.GetBonusList();
			}
			R_DesignCabinRow row = cabinDataInfo.Row;
			float num = 0f;
			string empty = string.Empty;
			int num2 = 0;
			int num3 = 0;
			foreach (CabinAdditionDataValue value in row.AdditionValueMap.Values)
			{
				if (value.AdditionType <= 0)
				{
					continue;
				}
				BonusType additionType = (BonusType)value.AdditionType;
				if (bonusList.ContainsKey(additionType))
				{
					num3 = ((dictionary != null && dictionary.ContainsKey(additionType)) ? dictionary[additionType] : bonusList[additionType]);
					if (additionType == BonusType.Repice)
					{
						int num4 = bonusList[additionType] - value.Values[1];
						int num5 = num3 - value.Values[1];
						num = num5 - num4;
						empty = ((!(num > 0f)) ? string.Empty : string.Format(value.DescText, num));
					}
					else
					{
						num = num3 - bonusList[additionType];
						empty = ((!(num > 0f)) ? string.Empty : string.Format(value.DescText, num));
					}
					if (num2 < bonusLabels.Length)
					{
						bonusLabels[num2].enabled = true;
						bonusLabels[num2].text = empty;
						num2++;
					}
				}
			}
			cabinDataInfo.CrewList.Clear();
			for (int k = 0; k < oriCrewList.Count; k++)
			{
				cabinDataInfo.CrewList.Add(oriCrewList[k], value: false);
			}
		}

		public void UpdateProcessBar()
		{
			if (isProducting || isBacking)
			{
				productProcessBar.UpdateValue();
			}
		}

		public void Show()
		{
			if (isHiding)
			{
				objParent.localScale = Vector3.one;
				isHiding = false;
			}
		}

		public void Hide()
		{
			if (!isHiding)
			{
				curRoleData = null;
				objParent.localScale = Vector3.zero;
				isHiding = true;
			}
		}

		private bool SetRoleData(RoleData roleData, CabinDataInfo curCabinData)
		{
			curRoleData = roleData;
			CabinDataInfo cabinDataInfoByRoleUID = UICabinUtil.GetCabinDataInfoByRoleUID(roleData.uid);
			if (cabinDataInfoByRoleUID != null)
			{
				cabinNameLabel.text = cabinDataInfoByRoleUID.Row.CabinNameString;
			}
			else if (roleData.behavior.Id == RoleBehavior.IdleCabin)
			{
				cabinNameLabel.text = curCabinData.Row.CabinNameString;
				if (!roleData.behavior.IsReal)
				{
					cabinNameLabel.text = CommonUtil.GetText(800006);
				}
			}
			else
			{
				cabinNameLabel.text = RTDesignUtil.TextForm.GetText(800067);
			}
			roleNameLabel.text = curRoleData.Name;
			roleTypeLabel.text = CommonUtil.GetRoleClassTextString(curRoleData.Class);
			AtlasUtil.LoadAtlas(roleData.Portrait110, headIconSprite);
			List<int> list = null;
			float num = -1f;
			isProducting = false;
			isBacking = false;
			if (cabinDataInfoByRoleUID != null)
			{
				int num2 = 0;
				for (int i = 0; i < cabinDataInfoByRoleUID.ProduceLine.Count; i++)
				{
					num2 = i + 1;
					if (cabinDataInfoByRoleUID.ProduceLine.ContainsKey(num2))
					{
						List<int> list2 = cabinDataInfoByRoleUID.ProduceLine[num2];
						if (list2.Count > 0 && (float)list2[2] > num)
						{
							list = list2;
							num = list2[2];
							isProducting = true;
						}
					}
				}
				if (isProducting)
				{
					EnableBusyMode(enableState: true);
					UICabinUtil.SetRecipeItemTitle(list[0], jobLabel, null);
					productProcessBar.SetValue(list[2], list[1]);
				}
				else
				{
					if (cabinDataInfoByRoleUID.BackingLine.ContainsKey(1) && cabinDataInfoByRoleUID.BackingLine[1].Count > 1)
					{
						num = cabinDataInfoByRoleUID.BackingLine[1][2];
						if (num > 0f)
						{
							isBacking = true;
						}
					}
					if (isBacking)
					{
						int num3 = 0;
						CabinFinalBonusCalculator cabinFinalBonusCalculator = new CabinFinalBonusCalculator();
						cabinFinalBonusCalculator.Calculate(cabinDataInfoByRoleUID);
						Dictionary<BonusType, int[]> explorationSkillList = cabinFinalBonusCalculator.GetExplorationSkillList();
						if (explorationSkillList.ContainsKey(BonusType.Exploration))
						{
							num3 = explorationSkillList[BonusType.Exploration][0];
						}
						else
						{
							Log.Warn("skillDataList.ContainsKey(BonusType.Exploration) = false");
						}
						if (RTDesignUtil.CabinRecipeForm.HasRow(num3))
						{
							EnableBusyMode(enableState: true);
							R_DesignCabinRecipeRow row = RTDesignUtil.CabinRecipeForm.GetRow(num3);
							R_DesignExploratorySkillRow exploreSkillRow = UICabinUtil.GetExploreSkillRow(num3);
							jobLabel.text = RTDesignUtil.TextForm.GetText(exploreSkillRow.Name);
							productProcessBar.SetValue(num, row.RecipeTime * 60);
						}
						else
						{
							Log.Warn("designCabinRecipeForm.HasRow(recipeRowID) = false. ID " + num3);
							EnableBusyMode(enableState: false);
						}
					}
					else
					{
						EnableBusyMode(enableState: false);
					}
				}
			}
			else
			{
				EnableBusyMode(enableState: false);
			}
			return true;
		}

		private void EnableBusyMode(bool enableState)
		{
			if (enableState)
			{
				processBarParentObj.localScale = Vector3.one;
			}
			else
			{
				processBarParentObj.localScale = Vector3.zero;
			}
			jobLabel.enabled = enableState;
		}
	}
}
