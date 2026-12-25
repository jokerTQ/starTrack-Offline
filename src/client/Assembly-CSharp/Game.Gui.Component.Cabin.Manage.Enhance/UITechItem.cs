using System;
using Game.Design;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Enhance
{
	public class UITechItem : MonoBehaviour
	{
		public delegate void OnClickImproveTechBtnCB(R_DesignCabinTechRow techRow);

		private OnClickImproveTechBtnCB onClickImproveTechBtnCB;

		[SerializeField]
		private GameObject btnObj;

		[SerializeField]
		private UIButton improveTechBtn;

		[SerializeField]
		private UISprite techSprite;

		[SerializeField]
		private UISprite lockSprite;

		private bool isHiding;

		private R_DesignCabinTechRow techRow;

		private UIEnhanceInfo _uiEnhanceInfo;

		private bool _isUnLocked;

		public GameObject BtnObj => btnObj;

		public bool IsHiding => isHiding;

		public R_DesignCabinTechRow TechRow => techRow;

		public void Init()
		{
			EventDelegate.Add(improveTechBtn.onClick, CbOnClickImproveBtn);
			isHiding = false;
		}

		public void AddOnClickImproveBtnCB(OnClickImproveTechBtnCB callback)
		{
			onClickImproveTechBtnCB = (OnClickImproveTechBtnCB)Delegate.Combine(onClickImproveTechBtnCB, callback);
		}

		public void SetValue(R_DesignCabinTechRow techRow)
		{
			this.techRow = techRow;
			AtlasUtil.LoadAtlas(techRow.TechIcon, techSprite, LoadAtlasOptions.MakePixelPerfect);
			improveTechBtn.normalSprite = techSprite.spriteName;
			if (isHiding)
			{
				btnObj.SetGoActive(bActive: true);
				isHiding = false;
			}
		}

		public void SetEnableUnlock(bool enableState, UIEnhanceInfo uiEnhanceInfo)
		{
			techSprite.color = Color.white;
			lockSprite.gameObject.SetGoActive(enableState);
			improveTechBtn.enabled = enableState;
			_isUnLocked = false;
			_uiEnhanceInfo = uiEnhanceInfo;
		}

		public void SetUnLocked(UIEnhanceInfo uiEnhanceInfo)
		{
			lockSprite.gameObject.SetGoActive(bActive: false);
			techSprite.color = Color.white;
			improveTechBtn.enabled = true;
			_isUnLocked = true;
			_uiEnhanceInfo = uiEnhanceInfo;
		}

		public void Hide()
		{
			if (!isHiding)
			{
				btnObj.SetGoActive(bActive: false);
				isHiding = true;
			}
		}

		private void CbOnClickImproveBtn()
		{
			if (_uiEnhanceInfo != null)
			{
				_uiEnhanceInfo.ShowItemText(base.gameObject);
			}
			if (!_isUnLocked && onClickImproveTechBtnCB != null)
			{
				onClickImproveTechBtnCB(techRow);
			}
		}
	}
}
