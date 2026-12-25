using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Player.General;
using UnityEngine;

namespace Game.Console.Server
{
	public class UIServerConsole : MonoBehaviour
	{
		[SerializeField]
		private UICustomGrid _grid;

		[SerializeField]
		private UICustomScrollView _scrollView;

		[SerializeField]
		private GameObject _resBtn;

		[SerializeField]
		private UIButton _resetBtn;

		private Dictionary<string, LoginServer> _servers;

		private void Start()
		{
			_servers = SingletonBase<PlayerGeneral>.FInstanced.Servers;
			if (_servers != null)
			{
				using (Dictionary<string, LoginServer>.Enumerator enumerator = _servers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GameObject gameObject = Object.Instantiate(_resBtn) as GameObject;
						gameObject.transform.SetParent(_grid.transform);
						gameObject.transform.localScale = Vector3.one;
						gameObject.SetGoActive(bActive: true);
						UILabel componentInChildren;
						if ((bool)(componentInChildren = gameObject.GetComponentInChildren<UILabel>()))
						{
							string text = (gameObject.name = enumerator.Current.Key);
							componentInChildren.text = text;
						}
						UIEventListener.Get(gameObject).onClick = OnServerBtnClick;
					}
				}
			}
			_resBtn.SetGoActive(bActive: false);
			_grid.Reposition();
			_scrollView.ResetPosition();
			EventDelegate.Add(_resetBtn.onClick, OnResetBtnClick);
		}

		private void OnServerBtnClick(GameObject go)
		{
			UILabel componentInChildren;
			if ((bool)(componentInChildren = go.GetComponentInChildren<UILabel>()) && _servers.TryGetValue(componentInChildren.text, out var value))
			{
				UnitSettingOption unitSettingOption = UnitSettingOption.ParamString(value.webURL, value.patchServer, value.loginServer);
				BR.GSceneMgr.ShowConfirmCacelMsg(100, ChangeServerParameter, null, unitSettingOption);
			}
		}

		private void OnResetBtnClick()
		{
			UnitSettingOption unitSettingOption = UnitSettingOption.ParamString(null, null, null);
			BR.GSceneMgr.ShowConfirmCacelMsg(100, ChangeServerParameter, null, unitSettingOption);
		}

		private static void ChangeServerParameter(params UnitSettingOption[] options)
		{
			ParamUnitSettingOption<string> paramUnitSettingOption = UnitSettingOption.FindOption(options, "string_param") as ParamUnitSettingOption<string>;
			GameStartInfo.WriteServerParameter(paramUnitSettingOption.paramLists[0], paramUnitSettingOption.paramLists[1], paramUnitSettingOption.paramLists[2]);
			ClientPrefs.DOWNLOAD_VERSION_SETTING.ClearPatchBundleVerPref();
			CommonUtil.RestartGame();
		}
	}
}
