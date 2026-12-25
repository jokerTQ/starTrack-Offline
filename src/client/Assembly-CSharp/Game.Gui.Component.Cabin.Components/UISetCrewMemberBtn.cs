using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Design;
using Game.Player.Role;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Components
{
	public class UISetCrewMemberBtn : MonoBehaviour
	{
		public enum Mode
		{
			None,
			Add,
			Modify
		}

		public delegate void OnEditCrewButtonClick();

		private OnEditCrewButtonClick onEditCrewButtonClick;

		[SerializeField]
		private UILabel chaNameLabel;

		[SerializeField]
		private UIButton editCrewButton;

		[SerializeField]
		private Transform addCrewSpriteParent;

		[SerializeField]
		private Transform modifyCrewSpriteParent;

		[SerializeField]
		private UISprite charIconSprite;

		private Transform objParent;

		private Mode curEditMode;

		private bool isHiding;

		public void Init()
		{
			objParent = base.transform;
			curEditMode = Mode.None;
			EventDelegate.Add(editCrewButton.onClick, CbOnClickEditCrewButton);
			isHiding = false;
		}

		public void AddOnClickEditCrewButtonCB(OnEditCrewButtonClick callback)
		{
			onEditCrewButtonClick = (OnEditCrewButtonClick)Delegate.Combine(onEditCrewButtonClick, callback);
		}

		public void SetContent(CabinDataInfo cabinDataInfo, R_DesignTextForm designTextForm)
		{
			if (isHiding)
			{
				objParent.localScale = Vector3.one;
				isHiding = false;
			}
			Dictionary<string, bool> crewList = cabinDataInfo.CrewList;
			if (crewList == null)
			{
				Log.Warn("crewList == null");
				chaNameLabel.text = designTextForm.GetText(800041);
				SwitchMode(Mode.Add);
				return;
			}
			if (crewList.Count == 0)
			{
				chaNameLabel.text = designTextForm.GetText(800041);
				SwitchMode(Mode.Add);
				return;
			}
			SwitchMode(Mode.Modify);
			string text = string.Empty;
			if (crewList.Count > 0)
			{
				string[] array = new string[crewList.Count];
				crewList.Keys.CopyTo(array, 0);
				text = array[0];
			}
			RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(text);
			if (role == null)
			{
				Log.Warn("roleData == null firstRoleUID " + text);
				return;
			}
			chaNameLabel.text = role.Name;
			AtlasUtil.LoadAtlas(role.Portrait110, charIconSprite);
		}

		public void SwitchMode(Mode mode)
		{
			if (curEditMode != mode)
			{
				curEditMode = mode;
				switch (mode)
				{
				case Mode.Add:
					addCrewSpriteParent.localScale = Vector3.one;
					modifyCrewSpriteParent.localScale = Vector3.zero;
					break;
				case Mode.Modify:
					addCrewSpriteParent.localScale = Vector3.zero;
					modifyCrewSpriteParent.localScale = Vector3.one;
					break;
				}
			}
		}

		public void Hide()
		{
			if (!isHiding)
			{
				objParent.localScale = Vector3.zero;
				isHiding = true;
			}
		}

		private void CbOnClickEditCrewButton()
		{
			if (onEditCrewButtonClick != null)
			{
				onEditCrewButtonClick();
			}
		}
	}
}
