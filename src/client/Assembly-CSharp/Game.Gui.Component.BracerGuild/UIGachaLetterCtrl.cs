using System.Collections.Generic;
using Game.Gui.Panel;
using Game.Player.Role;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIGachaLetterCtrl : MonoBehaviour
	{
		public PanelGacha gachaPanel;

		[SerializeField]
		private UIGachaNewRole _uiNewRole;

		public float CollectLettersIntervalTime = 0.2f;

		public List<RoleData> roles;

		public List<bool> rolesShow;

		[SerializeField]
		private TweenAlpha _taButton;

		[SerializeField]
		private BoxCollider _barrierCollider;

		[SerializeField]
		private UIGachaLetter _letterObj;

		[SerializeField]
		private GameObject _letterHigh;

		[SerializeField]
		private GameObject _letterMed;

		[SerializeField]
		private GameObject _letterLow;

		[SerializeField]
		private UITable _rolesTable;

		[SerializeField]
		private List<UISupportBookRole> _uiSupportBookRoles;

		[SerializeField]
		private GameObject _fxSr;

		[SerializeField]
		private GameObject _fxSSr;

		[SerializeField]
		private Transform _poolRoot;

		[SerializeField]
		private Transform[] _onePos;

		[SerializeField]
		private Transform[] _twoPos;

		[SerializeField]
		private Transform[] _threePos;

		[SerializeField]
		private Transform[] _fourPos;

		[SerializeField]
		private Transform[] _fivesPos;

		[SerializeField]
		private Transform[] _SixPos;

		private List<UIGachaLetter> _uiLetters = new List<UIGachaLetter>();

		private int _lettersCount;

		private float _deltaTime;

		private bool _onlyForGachaAgain;

		public void OnEnable()
		{
			EventDelegate.Add(_taButton.onFinished, AfterCloseUI);
		}

		public void OnDisable()
		{
			EventDelegate.Remove(_taButton.onFinished, AfterCloseUI);
		}

		public Transform GetOnePos(int slot)
		{
			return _onePos[slot];
		}

		public Transform GetTwoPos(int slot)
		{
			return _twoPos[slot];
		}

		public Transform GetThreePos(int slot)
		{
			return _threePos[slot];
		}

		public Transform GetFourPos(int slot)
		{
			return _fourPos[slot];
		}

		public Transform GetFivesPos(int slot)
		{
			return _fivesPos[slot];
		}

		public Transform GetSixPos(int slot)
		{
			return _SixPos[slot];
		}

		public void PlayLettersShow()
		{
			_barrierCollider.enabled = true;
			gachaPanel.uiSupportBookIntro.uiCamera.enabled = false;
			if (roles.Count <= 1)
			{
				RoleData roleData = roles[0];
				_uiSupportBookRoles[0].SetHeadData(roleData);
				_uiNewRole.InWork = true;
				_uiNewRole.Role = roleData;
				Timing.RunCoroutine(OneGachaPlayNewRole(), GetInstanceID());
			}
			else
			{
				Timing.RunCoroutine(CollectLetters(), GetInstanceID());
			}
		}

		public void SkipPlayLettetsShow()
		{
			gachaPanel.uiSupportBookIntro.uiCamera.enabled = false;
			Timing.KillCoroutines(GetInstanceID());
			DeleteUILetters();
			for (int i = 0; i < roles.Count; i++)
			{
				_uiSupportBookRoles[i].SetHeadData(roles[i]);
				_uiSupportBookRoles[i].RoleInfoPlayForward();
			}
			_barrierCollider.enabled = false;
			_taButton.PlayForward();
			gachaPanel.SetLastSelectGachaBoxID(gachaPanel.uiSupportBookIntro.NowGachaBoxId);
			gachaPanel.ShowOrHideSkipButton(show: false);
			gachaPanel.StartShowBatchBonusLog();
			gachaPanel.StartShowRoleBonusLog();
			gachaPanel.GachaAgain = true;
			gachaPanel.UnLockButton();
		}

		public void ResetPosition()
		{
			for (int i = 0; i < _uiSupportBookRoles.Count; i++)
			{
				if (i < roles.Count)
				{
					_uiSupportBookRoles[i].RoleInfoPlayReverse();
				}
				else
				{
					_uiSupportBookRoles[i].gameObject.SetGoActive(bActive: false);
				}
			}
			_rolesTable.Reposition();
		}

		public void LettersShowAgain()
		{
			_onlyForGachaAgain = true;
			_taButton.PlayReverse();
			for (int i = 0; i < _uiSupportBookRoles.Count; i++)
			{
				_uiSupportBookRoles[i].RoleInfoPlayReverse();
			}
			gachaPanel.CloseBonusObj();
		}

		private void AfterCloseUI()
		{
			if (_onlyForGachaAgain)
			{
				ResetPosition();
				PlayLettersShow();
				if (rolesShow.Count > 1)
				{
					gachaPanel.ShowOrHideSkipButton();
				}
				_onlyForGachaAgain = false;
			}
		}

		private IEnumerator<float> CollectLetters()
		{
			_deltaTime = 0f;
			_lettersCount = 0;
			DeleteUILetters();
			while (CollectLettersProcess())
			{
				yield return Timing.WaitForOneFrame;
			}
			Timing.RunCoroutine(SortOutLetters(), GetInstanceID());
		}

		private IEnumerator<float> SortOutLetters()
		{
			while (GetLetterBide())
			{
				yield return Timing.WaitForOneFrame;
			}
			for (int i = 0; i < _uiLetters.Count; i++)
			{
				_uiLetters[i].PlaySortOutLetters();
			}
			Timing.RunCoroutine(OpenLetters(), GetInstanceID());
		}

		private IEnumerator<float> OpenLetters()
		{
			_lettersCount = 0;
			while (OpenLettersProcess())
			{
				yield return Timing.WaitForSeconds(0.2f);
			}
			Timing.RunCoroutine(PlayLettersEnd(), GetInstanceID());
		}

		private IEnumerator<float> PlayLettersEnd()
		{
			while (GetLetterBide())
			{
				yield return Timing.WaitForOneFrame;
			}
			_barrierCollider.enabled = false;
			_taButton.PlayForward();
			gachaPanel.SetLastSelectGachaBoxID(gachaPanel.uiSupportBookIntro.NowGachaBoxId);
			gachaPanel.ShowOrHideSkipButton(show: false);
			gachaPanel.StartShowBatchBonusLog();
			gachaPanel.StartShowRoleBonusLog();
			gachaPanel.GachaAgain = true;
			gachaPanel.UnLockButton();
		}

		public void LettersCountAdd()
		{
			_lettersCount++;
		}

		private IEnumerator<float> OneGachaPlayNewRole()
		{
			while (_uiNewRole.InWork)
			{
				yield return Timing.WaitForOneFrame;
			}
			_uiSupportBookRoles[0].RoleInfoPlayForward();
			_barrierCollider.enabled = false;
			_taButton.PlayForward();
			gachaPanel.SetLastSelectGachaBoxID(gachaPanel.uiSupportBookIntro.NowGachaBoxId);
			gachaPanel.ShowOrHideSkipButton(show: false);
			gachaPanel.StartShowBatchBonusLog();
			gachaPanel.StartShowRoleBonusLog();
			gachaPanel.GachaAgain = true;
			gachaPanel.UnLockButton();
		}

		private bool CollectLettersProcess()
		{
			if (_lettersCount < roles.Count)
			{
				_deltaTime += Time.deltaTime;
				if (_deltaTime > CollectLettersIntervalTime)
				{
					UIGachaLetter uIGachaLetter = InstalUILetter(_lettersCount);
					uIGachaLetter.roleShow = rolesShow[_lettersCount];
					uIGachaLetter.Role = roles[_lettersCount];
					_uiLetters.Add(uIGachaLetter);
					_deltaTime = 0f;
					_lettersCount++;
				}
				return true;
			}
			return false;
		}

		private UIGachaLetter InstalUILetter(int number)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(_letterObj.gameObject);
			gameObject.SetGoActive(bActive: true);
			UIGachaLetter component = gameObject.GetComponent<UIGachaLetter>();
			component.transform.SetParent(_onePos[number].transform);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localEulerAngles = Vector3.zero;
			GameObject selectLetterObject = GetSelectLetterObject(roles[number]);
			if (selectLetterObject != null)
			{
				selectLetterObject.SetGoActive(bActive: true);
				selectLetterObject.transform.SetParent(gameObject.transform, worldPositionStays: true);
				selectLetterObject.transform.localPosition = Vector3.zero;
				selectLetterObject.transform.localEulerAngles = Vector3.zero;
				selectLetterObject.transform.localScale = Vector3.one;
			}
			component.roleInfo = _uiSupportBookRoles[number];
			int middleAddPos = GetMiddleAddPos(number);
			component.PlayGetLetterTween(middleAddPos);
			return component;
		}

		private int GetMiddleAddPos(int number)
		{
			switch (roles.Count)
			{
			case 1:
			case 2:
				return number + 4;
			case 3:
			case 4:
				return number + 3;
			case 5:
			case 6:
				return number + 2;
			case 7:
			case 8:
				return number + 1;
			case 9:
			case 10:
				return number;
			default:
				return number;
			}
		}

		private bool OpenLettersProcess()
		{
			if (_lettersCount < _uiLetters.Count)
			{
				_uiLetters[_lettersCount].PlayOpenLetters(_lettersCount);
				return true;
			}
			return false;
		}

		private GameObject GetSelectLetterObject(RoleData roleData)
		{
			switch (roleData.Rank)
			{
			case RoleRank.N:
				return (GameObject)Object.Instantiate(_letterLow);
			case RoleRank.R:
				return (GameObject)Object.Instantiate(_letterMed);
			case RoleRank.SR:
			case RoleRank.SSR:
			case RoleRank.LE:
				return (GameObject)Object.Instantiate(_letterHigh);
			default:
				return (GameObject)Object.Instantiate(_letterLow);
			}
		}

		private void DeleteUILetters()
		{
			for (int i = 0; i < _uiLetters.Count; i++)
			{
				if (_uiLetters[i] != null)
				{
					Object.Destroy(_uiLetters[i].gameObject);
				}
			}
			_uiLetters.Clear();
		}

		private bool GetLetterBide()
		{
			for (int i = 0; i < _uiLetters.Count; i++)
			{
				if (!_uiLetters[i].Bide)
				{
					return true;
				}
			}
			return false;
		}

		public void OnButton()
		{
			gachaPanel.OnPrevious();
		}

		public void UIReset()
		{
			if (gachaPanel.OpenSpTicketUI)
			{
				gachaPanel.ShowSpTicketButton(active: false);
				PanelGacha.GachaShowStatus lastStep = gachaPanel.GetLastStep();
				gachaPanel.SetStep(lastStep);
				return;
			}
			gachaPanel.GachaAgain = false;
			_taButton.PlayReverse();
			for (int i = 0; i < _uiSupportBookRoles.Count; i++)
			{
				_uiSupportBookRoles[i].RoleInfoPlayReverse();
			}
			gachaPanel.ResetBonusLog();
		}

		private void Start()
		{
			for (int i = 0; i < _uiSupportBookRoles.Count; i++)
			{
				if (_uiSupportBookRoles[i] != null)
				{
					_uiSupportBookRoles[i].gameObject.SetGoActive(bActive: false);
				}
			}
			UISupportBookRole.SetFxRes(_fxSr, _fxSSr, _poolRoot);
		}

		private void OnDestroy()
		{
			UISupportBookRole.ClearAllFxRes();
		}
	}
}
