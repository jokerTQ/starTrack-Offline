using Game.Common;
using Game.Core.Common;
using Game.Player.Redeem;
using UnityEngine;

namespace Game.Gui.Component.Redeem
{
	public class UIRedeem : MonoBehaviour
	{
		private const int REDEEM_SUCCESS = 7472;

		private const int RESULT_WRONG_SN = 7473;

		private const int RESULT_ALREADY_REDEEM = 7474;

		private const int RESULT_OVERTIME = 7475;

		private const int RESULT_MAIL_FAIL = 7476;

		[SerializeField]
		private UIButton _btnConfirm;

		[SerializeField]
		private UILabel _successText;

		[SerializeField]
		private UIInput _input;

		private void Start()
		{
			EventDelegate.Add(_btnConfirm.onClick, InputConfirm);
		}

		private void OnEnable()
		{
			SingletonBase<PlayerRedeem>.Instance.Event.AddNotExistListener(1, RedeemDone);
			Reset();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRedeem>.Instance.Event.RemoveExistListener(1, RedeemDone);
			}
		}

		private void RedeemDone(RedeemEvent evt)
		{
			RedeemRpcErrno errno = (RedeemRpcErrno)(int)evt.EventArgs;
			RedeemResult(errno);
		}

		private void Reset()
		{
			_successText.gameObject.SetGoActive(bActive: false);
			_input.value = string.Empty;
		}

		private void RedeemResult(RedeemRpcErrno errno)
		{
			_successText.color = new Color(1f, 0.1f, 0.2f, 1f);
			switch (errno)
			{
			case RedeemRpcErrno.Success:
				_successText.text = CommonUtil.GetText(7472);
				_successText.color = new Color(0.5f, 1f, 0f, 1f);
				break;
			case RedeemRpcErrno.WrongSerialNumber:
				_successText.text = CommonUtil.GetText(7473);
				break;
			case RedeemRpcErrno.AlreadyRedeem:
				_successText.text = CommonUtil.GetText(7474);
				break;
			case RedeemRpcErrno.Overtime:
				_successText.text = CommonUtil.GetText(7475);
				break;
			case RedeemRpcErrno.MailFail:
				_successText.text = CommonUtil.GetText(7476);
				break;
			default:
				_successText.text = CommonUtil.GetText(7473);
				break;
			}
			_successText.gameObject.SetGoActive(bActive: true);
		}

		private void InputConfirm()
		{
			if (_input.value.Length != 0)
			{
				if (!_input.value.Contains("E+") && _input.value.Length != 12)
				{
					RedeemResult(RedeemRpcErrno.WrongSerialNumber);
				}
				else
				{
					SingletonBase<PlayerRedeem>.Instance.RedeemSerialNumber(_input.value);
				}
			}
		}
	}
}
