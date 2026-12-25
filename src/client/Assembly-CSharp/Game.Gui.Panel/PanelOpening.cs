using System;
using Defines;
using Game.Common;
using Game.Core.Gui.Panel;
using Game.Opening;
using Game.Utility;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelOpening : PanelBase
	{
		private const string c_logo_obj_path_container = "Logo/Sprite_LogoCY&BL&UJ";

		private const string c_logo_obj_path_bili = "Logo/Sprite_LogoCY&BL&UJ/Sprite_LogoBL";

		private const string c_logo_obj_path_cy = "Logo/Sprite_LogoCY&BL&UJ/Sprite_LogoCY";

		private const string c_logo_obj_path_uj = "Logo/Sprite_LogoCY&BL&UJ/Sprite_LogoUJ";

		private const string c_logo_obj_path_sub_container = "Logo/Sprite_AntiAddiction&Warning";

		private const string c_logo_obj_path_anti = "Logo/Sprite_AntiAddiction&Warning/Sprite_AntiAddiction";

		private const string c_logo_obj_path_warning = "Logo/Sprite_AntiAddiction&Warning/Sprite_Warning";

		private const string c_install_prefs_key = "IsFirstInstall";

		private static Vector3 s_cy_logo_zh_pos = new Vector3(-80f, 102f);

		private static Vector3 s_uj_logo_jp_pos = Vector3.zero;

		private static Vector3 s_uj_logo_jp_scale = new Vector3(2f, 2f);

		[SerializeField]
		private GameObject _logo;

		[SerializeField]
		private TweenAlpha _logoFalcom;

		private bool _isLogoEnd;

		protected override void OnPanelAwake()
		{
			switch (BR.Edition)
			{
			case E_Edition.ZHTW:
				ToZhTwLogo();
				break;
			case E_Edition.JAPAN:
				ToJapanLogo();
				break;
			}
		}

		protected override void OnPanelStart()
		{
			PlayLogo();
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

		public void PlayLogo()
		{
			_logoFalcom.Play(forward: true);
			_isLogoEnd = false;
		}

		public void End()
		{
			if (!_isLogoEnd)
			{
				_isLogoEnd = true;
				if (BR.GHideOpening || BR.Edition == E_Edition.JAPAN || !CheckFirstInstall())
				{
					OpeningManager.Instance.StopMedia();
					CloseLogo();
				}
				else
				{
					PlayerPrefs.SetInt("IsFirstInstall", 1);
					BR.GSceneMgr.ShowConfirmCacelMsg(SysMsgString.PlayMovieContent, SysMsgString.PlayMovieOk, SysMsgString.PlayMovieCancel, (Action<UnitSettingOption[]>)CheckPlayMovie, (Action<UnitSettingOption[]>)CancelPlayMovie, (UnitSettingOption[])null);
				}
			}
		}

		private bool CheckFirstInstall()
		{
			return PlayerPrefs.GetInt("IsFirstInstall", 0) == 0;
		}

		private void CheckPlayMovie(UnitSettingOption[] settingOption)
		{
			OpeningManager.Instance.PlayMedia();
			CloseLogo();
		}

		private void CancelPlayMovie(UnitSettingOption[] settingOption)
		{
			OpeningManager.Instance.StopMedia();
			CloseLogo();
		}

		private void CloseLogo()
		{
			_logo.SetGoActive(bActive: false);
		}

		private void ToZhTwLogo()
		{
			Transform transform = base.transform.FindChild("Logo/Sprite_LogoCY&BL&UJ/Sprite_LogoBL");
			if ((bool)transform)
			{
				UnityEngine.Object.Destroy(transform.gameObject);
			}
			transform = base.transform.FindChild("Logo/Sprite_LogoCY&BL&UJ/Sprite_LogoCY");
			if ((bool)transform)
			{
				transform.localPosition = s_cy_logo_zh_pos;
			}
			transform = base.transform.FindChild("Logo/Sprite_LogoCY&BL&UJ");
			if ((bool)transform)
			{
				try
				{
					UISprite[] componentsInChildren = transform.GetComponentsInChildren<UISprite>();
					if (componentsInChildren != null && componentsInChildren.Length > 0)
					{
						for (int i = 0; i < componentsInChildren.Length; i++)
						{
							if ((bool)componentsInChildren[i] && !(componentsInChildren[i].transform == transform))
							{
								if (!componentsInChildren[i].atlas)
								{
									Debug.LogWarning(componentsInChildren[i].spriteName + " has no atlas !", componentsInChildren[i]);
								}
								if ((bool)componentsInChildren[i].atlas && (bool)componentsInChildren[i].atlas.gameObject && !componentsInChildren[i].atlas.gameObject.activeSelf)
								{
									GlobalFunc.SetGOActive(componentsInChildren[i].atlas, bActive: true);
								}
								componentsInChildren[i].depth = componentsInChildren[i].depth + 10;
							}
						}
					}
				}
				catch
				{
				}
				TweenAlpha component = transform.GetComponent<TweenAlpha>();
				component.onFinished.Clear();
				component.onFinished.Add(new EventDelegate(End));
			}
			transform = base.transform.FindChild("Logo/Sprite_AntiAddiction&Warning/Sprite_AntiAddiction");
			if ((bool)transform)
			{
				UnityEngine.Object.Destroy(transform.gameObject);
			}
		}

		private void ToJapanLogo()
		{
			Transform transform = base.transform.FindChild("Logo/Sprite_LogoCY&BL&UJ/Sprite_LogoBL");
			if ((bool)transform)
			{
				UnityEngine.Object.Destroy(transform.gameObject);
			}
			transform = base.transform.FindChild("Logo/Sprite_LogoCY&BL&UJ/Sprite_LogoCY");
			if ((bool)transform)
			{
				UnityEngine.Object.Destroy(transform.gameObject);
			}
			transform = base.transform.FindChild("Logo/Sprite_LogoCY&BL&UJ/Sprite_LogoUJ");
			if ((bool)transform)
			{
				UISprite component = transform.GetComponent<UISprite>();
				if ((bool)component)
				{
					component.MakePixelPerfect();
				}
				transform.localPosition = s_uj_logo_jp_pos;
				transform.localScale = s_uj_logo_jp_scale;
			}
			transform = base.transform.FindChild("Logo/Sprite_AntiAddiction&Warning/Sprite_AntiAddiction");
			if ((bool)transform)
			{
				transform.gameObject.SetGoActive(bActive: false);
			}
			transform = base.transform.FindChild("Logo/Sprite_AntiAddiction&Warning/Sprite_Warning");
			if ((bool)transform)
			{
				transform.gameObject.SetGoActive(bActive: true);
			}
		}
	}
}
