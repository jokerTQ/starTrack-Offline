using System;
using System.Collections.Generic;
using Game.Core.Common;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Common.Button
{
	public class ConfirmBtn : MonoBehaviour
	{
		private Action onClickBtnCB;

		[SerializeField]
		private UIButton confirmBtn;

		[SerializeField]
		private UISprite bgSprite;

		[SerializeField]
		private List<UILabel> labelList = new List<UILabel>();

		private List<Color> oriLabelColorList = new List<Color>();

		private GameObject btnGameObj;

		private bool isHiding;

		private bool enableChangeLabelColor = true;

		private float coolDownSeconds;

		private IEnumerator<float> coolDownCoroutine;

		private bool enableSetting = true;

		private bool haveInit;

		public bool EnableChangeLabelColor
		{
			get
			{
				return enableChangeLabelColor;
			}
			set
			{
				enableChangeLabelColor = value;
			}
		}

		public float CoolDownSeconds
		{
			get
			{
				return coolDownSeconds;
			}
			set
			{
				coolDownSeconds = value;
			}
		}

		public bool IsEnable
		{
			get
			{
				return enableSetting;
			}
			set
			{
				enableSetting = value;
				SetEnable(value);
			}
		}

		private void OnEnable()
		{
			if (enableSetting != confirmBtn.enabled)
			{
				SetEnable(enableSetting);
			}
		}

		private void OnDisable()
		{
			Timing.KillCoroutines(GetInstanceID());
			if (enableSetting != confirmBtn.enabled)
			{
				SetEnable(enableSetting);
			}
		}

		public void Init()
		{
			btnGameObj = confirmBtn.gameObject;
			for (int i = 0; i < labelList.Count; i++)
			{
				oriLabelColorList.Add(labelList[i].color);
			}
			isHiding = !btnGameObj.activeSelf;
			EventDelegate.Add(confirmBtn.onClick, CbOnClickBtn);
			enableSetting = confirmBtn.enabled;
			haveInit = true;
		}

		public void AddOnClickBtnCB(Action callback)
		{
			if (!haveInit)
			{
				Log.Warn($"haveInit = false. {base.gameObject.name}");
				Init();
			}
			onClickBtnCB = (Action)Delegate.Combine(onClickBtnCB, callback);
		}

		public void Hide()
		{
			if (!isHiding)
			{
				if (btnGameObj == null)
				{
					Log.Warn("btnGameObj == null " + base.gameObject.name);
					return;
				}
				btnGameObj.SetGoActive(bActive: false);
				isHiding = true;
			}
		}

		public void Show()
		{
			if (isHiding)
			{
				btnGameObj.SetGoActive(bActive: true);
				isHiding = false;
			}
		}

		public void SetLabelText(int index, string text)
		{
			if (index < labelList.Count)
			{
				labelList[index].text = text;
			}
			else
			{
				Log.Warn("index out of range in SetLabelText(). index : " + index);
			}
		}

		private void CbOnClickBtn()
		{
			if (onClickBtnCB != null)
			{
				onClickBtnCB();
				if (coolDownSeconds > 0f && enableSetting)
				{
					SetEnable(enableState: false);
					coolDownCoroutine = WaitCoolDown();
					Timing.RunCoroutine(coolDownCoroutine, GetInstanceID());
				}
			}
		}

		private IEnumerator<float> WaitCoolDown()
		{
			yield return Timing.WaitForSeconds(coolDownSeconds);
			if (enableSetting)
			{
				SetEnable(enableState: true);
			}
		}

		[MonoScriptCheckerWhiteList]
		private void SetEnable(bool enableState)
		{
			if (enableState)
			{
				confirmBtn.enabled = true;
				bgSprite.color = Color.white;
				if (!enableChangeLabelColor)
				{
					return;
				}
				if (oriLabelColorList.Count != labelList.Count)
				{
					Log.Warn("oriLabelColorList.Count != labelList.Count. may not call Init()");
					return;
				}
				for (int i = 0; i < labelList.Count; i++)
				{
					labelList[i].color = oriLabelColorList[i];
				}
				return;
			}
			confirmBtn.enabled = false;
			bgSprite.color = Color.gray;
			if (!enableChangeLabelColor)
			{
				return;
			}
			if (oriLabelColorList.Count != labelList.Count)
			{
				Log.Warn("oriLabelColorList.Count != labelList.Count. may not call Init()");
				return;
			}
			for (int j = 0; j < labelList.Count; j++)
			{
				labelList[j].color = oriLabelColorList[j] * 0.5f;
			}
		}
	}
}
