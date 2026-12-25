using Game.Core.Gui.Panel;
using UnityEngine;

public class Panel_Mars_PC : PanelBase
{
	[SerializeField]
	[Header("PC版Mars")]
	private GameObject GroupMars;

	[SerializeField]
	private GameObject GroupMarsbackGround;

	[SerializeField]
	private GameObject btnMars_MainClose;

	[Header("PC版Mars - Account")]
	[SerializeField]
	private GameObject GroupMars_Account;

	[SerializeField]
	private GameObject btnMars_facebook;

	[SerializeField]
	private GameObject btnMars_login;

	[SerializeField]
	private GameObject btnMars_create;

	[SerializeField]
	private GameObject btnMars_back;

	[SerializeField]
	private GameObject GroupMars_Argeement;

	[SerializeField]
	private GameObject btnMars_openArgeement;

	[SerializeField]
	private UIToggle toggleMars_checkArgeement;

	[Header("PC版Mars-Account login")]
	[SerializeField]
	private GameObject GroupMars_AccountLogin;

	[SerializeField]
	private UIInput ipMars_Account;

	[SerializeField]
	private UIInput ipMars_Password;

	[SerializeField]
	private GameObject btnMars_AccountLogin;

	[SerializeField]
	private GameObject btnMars_AccountBack;

	[SerializeField]
	[Header("PC版Mars-AccountInfo")]
	private GameObject GroupMars_Info;

	[SerializeField]
	private UILabel lbMars_InfoAccount;

	[SerializeField]
	private UILabel lbMars_InfoPassword;

	[SerializeField]
	private UILabel lbMars_InfoNotice;

	[SerializeField]
	private GameObject btnMars_InfoChangePwd;

	[SerializeField]
	private GameObject btnMars_InfoLogin;

	[SerializeField]
	[Header("PC版Mars-Main")]
	private GameObject GroupMars_Main;

	[SerializeField]
	private UILabel lbMars_MainAccount;

	[SerializeField]
	private GameObject btnMars_MainLogin;

	[SerializeField]
	private GameObject btnMars_BindFB;

	[SerializeField]
	private GameObject btnMars_ChangePwd;

	[SerializeField]
	private GameObject btnMars_SwitchAccount;

	[SerializeField]
	[Header("PC版Mars-Modify Password")]
	private GameObject GroupMars_ChangePassword;

	[SerializeField]
	private UILabel lbMars_ChangePasswordAccount;

	[SerializeField]
	private UIInput ipMars_oldPassword;

	[SerializeField]
	private UIInput ipMars_newPassword;

	[SerializeField]
	private UIInput ipMars_confirmPassword;

	[SerializeField]
	private GameObject btnMars_ChangePassword;

	[SerializeField]
	private GameObject btnMars_ChangePasswordBack;

	[Header("PC版Mars-Msgbox")]
	[SerializeField]
	private GameObject GroupMars_Msgbox;

	[SerializeField]
	private UILabel lbMarsMsgboxTitle;

	[SerializeField]
	private UILabel lbMarsMsgboxText;

	[SerializeField]
	private GameObject btnMarsMsgbox_Yes;

	[SerializeField]
	private GameObject btnMarsMsgbox_No;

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
}
