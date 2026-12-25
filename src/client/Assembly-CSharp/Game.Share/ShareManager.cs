#define LOG_DEBUG
using System.Collections;
using BiliSdk;
using Defines;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using TitanUtil;
using UnityEngine;
using cn.sharesdk.unity3d;

namespace Game.Share
{
	public class ShareManager : MonoBehaviour
	{
		private const float OPEN_SHARE_TIME = 2f;

		private const float AUTO_CLOSE_LOADING_TIME = 999f;

		private const string CHAR_BOOK_SHARE = "CharBookShare";

		public ShareSDK _shareSdk;

		private void Awake()
		{
			GameInterface gameInterface = PlatformGame.game();
			if (gameInterface.GameSdkType != GameSdkType.BiliUO && !GameSdkTypeUtil.IsUsingMars(gameInterface.GameSdkType))
			{
				if (_shareSdk == null)
				{
					_shareSdk = base.gameObject.GetComponent<ShareSDK>();
				}
				if (_shareSdk == null)
				{
					Debug.LogError("can not add shareSDK");
					return;
				}
				_shareSdk.Init();
				_shareSdk.authHandler = OnAuthResultHandler;
				_shareSdk.shareHandler = OnShareResultHandler;
			}
		}

		private void OnDisable()
		{
		}

		private void OnApplicationFocus(bool isFocus)
		{
			if (isFocus)
			{
				SingletonBase<PanelManager>.Instance.CloseTempLoadingPanel();
			}
		}

		public void ShareImage(string imagePath, PlatformType platformType)
		{
			SingletonBase<PanelManager>.Instance.OpenTempLoadingPanel(2f, TempLoadingErrorCode.ShareSDK, 999f);
			R_DesignSystemSwitcherForm systemSwitcherForm = RTDesignUtil.SystemSwitcherForm;
			R_DesignSystemSwitcherRow r_DesignSystemSwitcherRow = systemSwitcherForm.LookUp["CharBookShare"];
			int result = 0;
			int.TryParse(r_DesignSystemSwitcherRow.Params[0].ToString(), out result);
			ShareContent shareContent = new ShareContent();
			shareContent.SetImagePath(imagePath);
			shareContent.SetTitle(CommonUtil.GetText(36));
			shareContent.SetTitleUrl(CommonUtil.GetText(26));
			shareContent.SetUrl(CommonUtil.GetText(26));
			if (platformType == PlatformType.SinaWeibo)
			{
				result = 2;
				shareContent.SetText(CommonUtil.GetText(26));
			}
			Debug.Log($"shareType = {result}");
			shareContent.SetShareType(result);
			_shareSdk.ShareContent(platformType, shareContent);
		}

		private void OnAuthResultHandler(int reqID, ResponseState state, PlatformType type, Hashtable result)
		{
			switch (state)
			{
			case ResponseState.Success:
				if (result != null && result.Count > 0)
				{
					Log.Debug("authorize success !, Platform : {0}, result : {1}", type, MiniJSON.jsonEncode(result));
				}
				else
				{
					Log.Debug("authorize success ! Platform : {0}", type);
				}
				break;
			case ResponseState.Fail:
				Log.Debug(string.Concat("fail! Auth throwable stack = ", result["stack"], "; error msg = ", result["msg"]));
				BR.GSceneMgr.ShowConfirmMsg(193, null);
				break;
			case ResponseState.Cancel:
				MonoBehaviour.print("Auth cancel !");
				break;
			}
			SingletonBase<PanelManager>.Instance.CloseTempLoadingPanel();
		}

		private void OnShareResultHandler(int reqID, ResponseState state, PlatformType type, Hashtable result)
		{
			switch (state)
			{
			case ResponseState.Success:
				Log.Debug("share success ,result : {0}", MiniJSON.jsonEncode(result));
				BR.GSceneMgr.ShowConfirmMsg(5501, null);
				break;
			case ResponseState.Fail:
				Log.Debug("fail! throwable stack = {0}; error msg = {1}", result["stack"], result["msg"]);
				BR.GSceneMgr.ShowConfirmMsg(5502, null);
				break;
			case ResponseState.Cancel:
				Log.Debug("share cancel !");
				break;
			}
			SingletonBase<PanelManager>.Instance.CloseTempLoadingPanel();
		}
	}
}
