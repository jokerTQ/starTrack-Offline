using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.Player.Role;
using Game.Res;
using Game.Res.Cutin;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIGachaNewRole : MonoBehaviour
	{
		private const string _BG_COMMON = "ui_gacha_bg_fx_common";

		private const string _BG_SPECIAL = "ui_gacha_bg_fx_special";

		private const string _BG_LEGEND = "ui_gacha_bg_fx_legend";

		private RoleData _role;

		private bool _inWork;

		public int uiCharDepth = 101;

		public Camera bookCamera;

		[SerializeField]
		private PanelGacha gachaPanel;

		[SerializeField]
		private UIButton _btnCloseCharInfo;

		[SerializeField]
		private UINewCharInfo _charInfo;

		[SerializeField]
		private Transform _charCutinTransform;

		private GameObject _charCutinObject;

		[SerializeField]
		private UISprite _rarityText;

		[SerializeField]
		private UISprite _backgroundFX;

		[SerializeField]
		private UIPlayTween _fadeOut;

		[SerializeField]
		private UIPlayTween _goIn;

		[SerializeField]
		private UIPlayTween _goNot;

		[SerializeField]
		private Animator _letterHigh;

		[SerializeField]
		private Animator _letterMed;

		[SerializeField]
		private Animator _letterLow;

		[SerializeField]
		private UITexture[] _roleRankTextures;

		private bool _closeNewRoleUI;

		private float _aniStartTime;

		private readonly int audio131 = 131;

		public RoleData Role
		{
			get
			{
				return _role;
			}
			set
			{
				_role = value;
				SetRole();
			}
		}

		public bool InWork
		{
			get
			{
				return _inWork;
			}
			set
			{
				_inWork = value;
			}
		}

		public void Play()
		{
			AnimatorIn();
		}

		public void PlayFadeOut()
		{
			PlayInfo();
			_fadeOut.Play(forward: true);
			AnimatorClose();
		}

		private void PlayInfo()
		{
			_goIn.Play(forward: true);
			OpenCharInfo();
			bookCamera.enabled = false;
		}

		public void PlayEnd()
		{
			if (!_closeNewRoleUI)
			{
				_closeNewRoleUI = true;
				_goNot.Play(forward: false);
				WorkEnd();
				bookCamera.enabled = true;
			}
		}

		public void WorkEnd()
		{
			if (_closeNewRoleUI)
			{
				CloseCharInfo();
				_inWork = false;
				_closeNewRoleUI = false;
			}
		}

		private void SetRole()
		{
			UpdatePicture();
			UpdateRarityText();
			UpdateBackgroundFX();
			UpdateRoleRankTexture();
		}

		private void UpdatePicture()
		{
			if (_charCutinObject != null)
			{
				Object.Destroy(_charCutinObject);
			}
			BR.GPanelMgr.RegPureNeedShow("Gacha");
			ResAgent resAgent = BR.GCorePanelMgr.GetPanel<PanelGacha>().ResAgent;
			resAgent.AddCommand(ResType.CutIn, _role.BattlePortrait, new CutInResCmd(_role.BattlePortrait));
			resAgent.ResetProgress();
			resAgent.ExecuteAllCmd(0f);
			Timing.RunCoroutine(UpdatePictureObj(resAgent, _role.BattlePortrait));
		}

		private IEnumerator<float> UpdatePictureObj(ResAgent resAgent, int rolePortrait)
		{
			while (resAgent.IsAgentExecuting)
			{
				yield return Timing.WaitForOneFrame;
			}
			BR.GPanelMgr.UnRegPureNeedShow("Gacha");
			GameObject resAgentCutIn = resAgent.GetObject<CutInRes>(ResType.CutIn, rolePortrait).CutIn;
			if (!resAgentCutIn)
			{
				Debug.LogError("缺角色CutIn圖檔資源! CutIn Res Portrait = " + rolePortrait, this);
				_inWork = false;
				yield break;
			}
			GameObject CutIn = (GameObject)Object.Instantiate(resAgentCutIn);
			CutIn.transform.SetParent(_charCutinTransform, worldPositionStays: false);
			CutIn.transform.localScale = Vector3.one;
			UITexture texture = CutIn.GetComponent<UITexture>();
			if (texture != null)
			{
				texture.depth = uiCharDepth;
			}
			_charCutinObject = CutIn;
			if (_role.ShowHalf)
			{
				Play();
			}
			else
			{
				_inWork = false;
			}
		}

		private void UpdateRarityText()
		{
			_rarityText.gameObject.SetGoActive(bActive: false);
		}

		private void UpdateBackgroundFX()
		{
			switch (_role.Rank)
			{
			case RoleRank.N:
			case RoleRank.R:
				_backgroundFX.spriteName = "ui_gacha_bg_fx_common";
				break;
			case RoleRank.SR:
			case RoleRank.SSR:
				_backgroundFX.spriteName = "ui_gacha_bg_fx_special";
				break;
			case RoleRank.LE:
				_backgroundFX.spriteName = "ui_gacha_bg_fx_legend";
				break;
			default:
				_backgroundFX.spriteName = "ui_gacha_bg_fx_common";
				break;
			}
		}

		private void UpdateRoleRankTexture()
		{
			for (int i = 0; i < _roleRankTextures.Length; i++)
			{
				_roleRankTextures[i].gameObject.SetGoActive(bActive: false);
			}
			switch (_role.Rank)
			{
			case RoleRank.N:
				_roleRankTextures[0].gameObject.SetGoActive(bActive: true);
				break;
			case RoleRank.R:
				_roleRankTextures[1].gameObject.SetGoActive(bActive: true);
				break;
			case RoleRank.SR:
				_roleRankTextures[2].gameObject.SetGoActive(bActive: true);
				break;
			case RoleRank.SSR:
				_roleRankTextures[3].gameObject.SetGoActive(bActive: true);
				break;
			case RoleRank.LE:
				_roleRankTextures[4].gameObject.SetGoActive(bActive: true);
				break;
			}
		}

		private Animator GetLetterObj()
		{
			switch (_role.Rank)
			{
			case RoleRank.N:
				return _letterLow;
			case RoleRank.R:
				return _letterMed;
			case RoleRank.SR:
			case RoleRank.SSR:
			case RoleRank.LE:
				return _letterHigh;
			default:
				Log.Warn("Invalid role rank {0} detected", _role.Rank);
				return _letterLow;
			}
		}

		public void OpenCharInfo()
		{
			PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, OpenCharInfoCallBack);
		}

		private void OpenCharInfoCallBack()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			panel.SetRole(_role, DisplayType.Gacha);
			panel.OnClosePanel = OnCloseCharInfo;
			panel.portrait.gameObject.SetGoActive(bActive: false);
			panel.bg.gameObject.SetGoActive(bActive: false);
			panel.autobiography.gameObject.SetGoActive(bActive: false);
			panel.SetSharingType(RoleSharingType.Gacha);
			panel._openSlotSkillGroupPanelBtn.SetActive(value: false);
		}

		private void CloseCharInfo()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			if (panel != null)
			{
				panel.ClosePanel();
			}
		}

		private void OnCloseCharInfo()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			if (!(panel == null))
			{
				panel.transform.localPosition = Vector3.zero;
				panel.transform.localScale = Vector3.one;
				panel.portrait.gameObject.SetGoActive(bActive: true);
				panel.bg.gameObject.SetGoActive(bActive: true);
				panel.autobiography.gameObject.SetGoActive(bActive: true);
				panel.SetSharingType(RoleSharingType.Normal);
				panel._openSlotSkillGroupPanelBtn.SetActive(value: true);
			}
		}

		public void AnimatorIn()
		{
			Animator letterObj = GetLetterObj();
			letterObj.transform.localPosition = Vector3.zero;
			letterObj.SetTrigger("In");
			gachaPanel.PlayAudio(audio131);
			Timing.RunCoroutine(AnimatorInEnd());
		}

		public IEnumerator<float> AnimatorInEnd()
		{
			_aniStartTime = Time.time;
			bool next = false;
			while (true)
			{
				AnimatorStateInfo animatorStateInfo = GetLetterObj().GetCurrentAnimatorStateInfo(0);
				if (animatorStateInfo.IsName("close_idle") && animatorStateInfo.normalizedTime >= 1f)
				{
					next = true;
				}
				if ((double)(Time.time - _aniStartTime) > 0.3)
				{
					next = true;
				}
				if (next)
				{
					break;
				}
				yield return Timing.WaitForSeconds(0.01f);
			}
			AnimatorOpen();
		}

		public void AnimatorOpen()
		{
			ShowParticleSystem(show: true);
			Animator letterObj = GetLetterObj();
			letterObj.SetBool("Status", value: true);
			Timing.RunCoroutine(AnimatorOpenEnd());
		}

		public IEnumerator<float> AnimatorOpenEnd()
		{
			_aniStartTime = Time.time;
			bool next = false;
			while (true)
			{
				AnimatorStateInfo animatorStateInfo = GetLetterObj().GetCurrentAnimatorStateInfo(0);
				if (animatorStateInfo.IsName("open") && animatorStateInfo.normalizedTime >= 1f)
				{
					next = true;
				}
				if (Time.time - _aniStartTime > 1f)
				{
					next = true;
				}
				if (next)
				{
					break;
				}
				yield return Timing.WaitForSeconds(0.01f);
			}
			PlayFadeOut();
		}

		public void AnimatorClose()
		{
			ShowParticleSystem(show: false);
			Animator letterObj = GetLetterObj();
			letterObj.SetBool("Status", value: false);
			letterObj.transform.localPosition = new Vector3(0f, -30f, 0f);
		}

		private void ShowParticleSystem(bool show)
		{
			ParticleSystem[] componentsInChildren = GetLetterObj().GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.SetGoActive(show);
			}
		}

		private void Awake()
		{
			_charInfo.gameObject.SetGoActive(bActive: false);
		}

		private void Start()
		{
			EventDelegate.Add(_btnCloseCharInfo.onClick, PlayEnd);
		}
	}
}
