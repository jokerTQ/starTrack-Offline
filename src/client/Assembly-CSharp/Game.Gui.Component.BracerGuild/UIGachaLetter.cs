using System.Collections.Generic;
using Game.Gui.Panel;
using Game.Player.Role;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIGachaLetter : MonoBehaviour
	{
		private RoleData _role;

		private bool _bide = true;

		[SerializeField]
		private PanelGacha gachaPanel;

		[SerializeField]
		private UIGachaLetterCtrl _uiGachaLetterCtrl;

		[SerializeField]
		private UIGachaNewRole _uiNewRole;

		public bool roleShow;

		public UISupportBookRole roleInfo;

		[SerializeField]
		private TweenPosition _tpGetLetter1;

		[SerializeField]
		private TweenTransform _tpGetLetter2;

		[SerializeField]
		private TweenTransform _tpGetLetter3;

		[SerializeField]
		private TweenTransform _tpGetLetter4;

		[SerializeField]
		private TweenTransform _tpGetLetter5;

		[SerializeField]
		private TweenTransform _tpGetLetter6;

		[SerializeField]
		private UIPlayTween _ptFadeOut;

		private readonly int audio132 = 132;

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

		public bool Bide => _bide;

		public void PlayGetLetterTween(int number)
		{
			_tpGetLetter1.PlayForward();
			InitTween(number);
			_bide = false;
			gachaPanel.PlayAudio(audio132);
		}

		public void PlaySortOutLetters()
		{
			_tpGetLetter3.PlayForward();
			_bide = false;
		}

		public void PlayOpenLetters(int number)
		{
			if (_bide)
			{
				Transform transform = base.transform;
				transform.SetParent(_uiGachaLetterCtrl.GetFivesPos(number));
				transform.localPosition = Vector3.zero;
				transform.localEulerAngles = Vector3.zero;
				_tpGetLetter6.PlayForward();
				_ptFadeOut.Play(forward: true);
				_bide = false;
			}
		}

		private void InitTween(int number)
		{
			_tpGetLetter2.from = _uiGachaLetterCtrl.GetOnePos(number);
			_tpGetLetter2.to = _uiGachaLetterCtrl.GetTwoPos(number);
			_tpGetLetter3.from = _uiGachaLetterCtrl.GetTwoPos(number);
			_tpGetLetter3.to = _uiGachaLetterCtrl.GetThreePos(number);
			_tpGetLetter4.from = _uiGachaLetterCtrl.GetThreePos(number);
			_tpGetLetter4.to = _uiGachaLetterCtrl.GetFourPos(number);
			_tpGetLetter5.from = _uiGachaLetterCtrl.GetFourPos(number);
			_tpGetLetter5.to = _uiGachaLetterCtrl.GetFivesPos(number);
			_tpGetLetter6.from = _uiGachaLetterCtrl.GetFivesPos(number);
			_tpGetLetter6.to = _uiGachaLetterCtrl.GetSixPos(number);
		}

		private void SetRole()
		{
			roleInfo.SetHeadData(_role);
		}

		public void RoleInfoPlayForward()
		{
			roleInfo.RoleInfoPlayForward();
		}

		private void PlayRoleInfoEnd()
		{
			_uiGachaLetterCtrl.LettersCountAdd();
			PlayGetLetterTweenEnd();
			RoleInfoPlayForward();
		}

		public void PlayShowUINewRole()
		{
			_uiNewRole.InWork = true;
			_uiNewRole.Role = _role;
			Timing.RunCoroutine(PlayShowUINewRoleEnd());
		}

		private IEnumerator<float> PlayShowUINewRoleEnd()
		{
			while (_uiNewRole.InWork)
			{
				yield return Timing.WaitForSeconds(0.1f);
			}
			PlayRoleInfoEnd();
		}

		public void PlayGetLetterTween2()
		{
			_tpGetLetter2.PlayForward();
		}

		public void PlayGetLetterTween4()
		{
			_tpGetLetter4.PlayForward();
		}

		public void PlayGetLetterTween5()
		{
			_tpGetLetter5.PlayForward();
		}

		public void PlayGetLetterTweenEnd()
		{
			_bide = true;
		}

		public void PlayShowRoleInfo()
		{
			if (roleShow)
			{
				PlayShowUINewRole();
			}
			else
			{
				PlayRoleInfoEnd();
			}
		}
	}
}
