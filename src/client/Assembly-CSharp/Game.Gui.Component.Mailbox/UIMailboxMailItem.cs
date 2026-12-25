using Game.Common;
using Game.Core.Event;
using Game.Design;
using Game.Player.Mail;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Mailbox
{
	public class UIMailboxMailItem : MonoBehaviour
	{
		private const string _READ_SPRITE_NAME = "ui_mail_icon_envelope_read";

		private const string _UNREAD_SPRITE_NAME = "ui_mail_icon_envelope_unread";

		[SerializeField]
		private UISprite _statusIcon;

		[SerializeField]
		private UISprite _attachmentIcon;

		[SerializeField]
		private UILabel _subject;

		[SerializeField]
		private UILabel _timestamp;

		[SerializeField]
		private UILabel _senderName;

		[SerializeField]
		private UILabel _status;

		[SerializeField]
		private UIButton _read;

		private EventDispatcher<MailItemEvent> _event;

		private Mail _mail;

		public EventDispatcher<MailItemEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<MailItemEvent>();
				}
				return _event;
			}
		}

		public Mail mailData
		{
			get
			{
				return _mail;
			}
			set
			{
				_mail = value;
				SetMailData(value);
			}
		}

		private void Start()
		{
			EventDelegate.Add(_read.onClick, OnReadClick);
		}

		private void OnEnable()
		{
			InvokeRepeating("UpdateTime", 60f, 60f);
		}

		private void OnDisable()
		{
			CancelInvoke("UpdateTime");
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_mail = null;
		}

		public void SetRead()
		{
			R_DesignTextForm textForm = RTDesignUtil.TextForm;
			_statusIcon.spriteName = "ui_mail_icon_envelope_read";
			_status.text = textForm.GetRow(8505).Text;
		}

		private void SetMailData(Mail mail)
		{
			R_DesignMailForm mailForm = RTDesignUtil.MailForm;
			R_DesignMailRow row = mailForm.GetRow(mail.formatId);
			R_DesignTextForm textForm = RTDesignUtil.TextForm;
			R_DesignAvgRoleForm avgRoleForm = RTDesignUtil.AvgRoleForm;
			_timestamp.text = mail.GetTimeString();
			if (mail.read)
			{
				_status.text = textForm.GetRow(8505).Text;
			}
			else if (!mail.read && row.ExpiredDay > 0)
			{
				_status.text = string.Format(CommonUtil.GetText(200004737), mail.GetExpireTimeString());
			}
			else
			{
				_status.text = CommonUtil.GetText(200004738);
			}
			_attachmentIcon.gameObject.SetGoActive(mail.hasAttachment);
			if (mail.read)
			{
				_statusIcon.spriteName = "ui_mail_icon_envelope_read";
			}
			else
			{
				_statusIcon.spriteName = "ui_mail_icon_envelope_unread";
			}
			if (!row.IsAvailable())
			{
				Log.Warn("Mail id {0} not found in design data.", mail.formatId);
				return;
			}
			string arg = "???";
			if (mail.Type == 1)
			{
				arg = ((!avgRoleForm.HasRow(row.SenderId)) ? "???" : avgRoleForm.GetRow(row.SenderId).RoleName);
			}
			else if (mail.Type == 2 || mail.Type == 4)
			{
				arg = mail.sender;
			}
			else if (mail.Type == 3)
			{
				arg = CommonUtil.GetText(8522);
			}
			_senderName.text = string.Format(textForm.GetRow(8507).Text, arg);
			if (mail.subject != string.Empty)
			{
				_subject.text = mail.subject;
			}
			else
			{
				_subject.text = ((!textForm.HasRow(row.Subject)) ? string.Empty : textForm.GetRow(row.Subject).Text);
			}
		}

		private void OnReadClick()
		{
			if (_mail != null)
			{
				Event.Dispatch(1, new MailItemEvent(_mail));
			}
		}

		private void DeleteMail(UnitSettingOption[] options)
		{
			Event.Dispatch(2, new MailItemEvent(_mail));
		}

		private void UpdateTime()
		{
			if (_mail != null)
			{
				_timestamp.text = _mail.GetTimeString();
			}
		}
	}
}
