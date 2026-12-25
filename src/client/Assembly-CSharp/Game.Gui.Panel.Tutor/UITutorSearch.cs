using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.General;
using Game.Player.Referee;
using UnityEngine;

namespace Game.Gui.Panel.Tutor
{
	public class UITutorSearch : MonoBehaviour
	{
		[SerializeField]
		private UILabel _nameLabel;

		[SerializeField]
		private Collider _nameLabelCollider;

		[SerializeField]
		private UIClick _confirmBtn;

		[SerializeField]
		private UIClick _cancelBtn;

		[SerializeField]
		private GameObject _ruleDescObj;

		[SerializeField]
		private GameObject _errorLabel;

		[SerializeField]
		private UITutor _tutor;

		private RefereeInfo _referal;

		private float _cdTime;

		private void OnEnable()
		{
			AddEvents();
			InitUI();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveEvents();
				_nameLabel.text = string.Empty;
			}
		}

		private void AddEvents()
		{
			_confirmBtn.Event.AddNotExistListener(1, OnConfirmClick);
			_cancelBtn.Event.AddNotExistListener(1, OnCancelClick);
			SingletonBase<PlayerReferee>.Instance.Event.AddNotExistListener(3, OnReferalRply);
			SingletonBase<PlayerReferee>.Instance.Event.AddNotExistListener(2, OnError);
		}

		private void RemoveEvents()
		{
			_confirmBtn.Event.RemoveExistListener(1, OnConfirmClick);
			_cancelBtn.Event.RemoveExistListener(1, OnCancelClick);
			SingletonBase<PlayerReferee>.Instance.Event.RemoveExistListener(3, OnReferalRply);
			SingletonBase<PlayerReferee>.Instance.Event.RemoveExistListener(2, OnError);
		}

		private void OnCancelClick(UIClickEvent obj)
		{
			BR.GPanelMgr.RegPureNeedShow("RefereeUpdate");
			SingletonBase<PlayerReferee>.Instance.RequestServerRefereeCancel(_referal.PlayerInfo.uid);
		}

		private void OnConfirmClick(UIClickEvent obj)
		{
			if (!(_nameLabel.text == string.Empty))
			{
				if (_nameLabel.text == SingletonBase<PlayerGeneral>.Instance.Name)
				{
					_nameLabel.text = string.Empty;
					return;
				}
				if (_cdTime > Time.realtimeSinceStartup)
				{
					BR.GSceneMgr.ShowConfirmMsg(2001405, null);
					return;
				}
				_cdTime = Time.realtimeSinceStartup + 60f;
				BR.GPanelMgr.RegPureNeedShow("RefereeUpdate");
				SingletonBase<PlayerReferee>.Instance.RequestServerRefereeApply(_nameLabel.text);
			}
		}

		private void OnReferalRply(RefereeEvent obj)
		{
			BR.GPanelMgr.UnRegPureNeedShow("RefereeUpdate");
			InitUI();
		}

		private void OnError(RefereeEvent obj)
		{
			BR.GPanelMgr.UnRegPureNeedShow("RefereeUpdate");
		}

		private void InitUI()
		{
			_referal = SingletonBase<PlayerReferee>.Instance.referral;
			_errorLabel.SetGoActive(bActive: false);
			if (_referal == null)
			{
				_cancelBtn.gameObject.SetGoActive(bActive: false);
				_confirmBtn.gameObject.SetGoActive(bActive: true);
				_ruleDescObj.SetGoActive(bActive: true);
				_tutor.gameObject.SetGoActive(bActive: false);
				_nameLabelCollider.enabled = true;
				_nameLabel.text = string.Empty;
			}
			else if (_referal != null && _referal.state == "apply")
			{
				_cancelBtn.gameObject.SetGoActive(bActive: true);
				_confirmBtn.gameObject.SetGoActive(bActive: false);
				_ruleDescObj.SetGoActive(bActive: false);
				_tutor.gameObject.SetGoActive(bActive: true);
				_tutor.Show(_referal, showRemoveOption: false);
				_nameLabel.text = _referal.PlayerInfo.playername;
				_nameLabelCollider.enabled = false;
			}
			else
			{
				_cancelBtn.gameObject.SetGoActive(bActive: false);
				_confirmBtn.gameObject.SetGoActive(bActive: false);
				_ruleDescObj.SetGoActive(bActive: false);
				_tutor.gameObject.SetGoActive(bActive: false);
				_nameLabel.text = string.Empty;
				_nameLabelCollider.enabled = false;
				SingletonBase<PlayerReferee>.Instance.Event.Dispatch(6, new RefereeEvent());
			}
		}
	}
}
