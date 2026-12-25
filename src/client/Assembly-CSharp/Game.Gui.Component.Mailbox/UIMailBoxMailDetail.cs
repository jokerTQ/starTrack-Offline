using System.Collections.Generic;
using Game.Common;
using Game.Core.Event;
using Game.Core.Res;
using Game.Design;
using Game.Player.Mail;
using Game.Res;
using Game.Res.CharacterBust;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Mailbox
{
	public class UIMailBoxMailDetail : MonoBehaviour
	{
		[SerializeField]
		private UISprite _statusIcon;

		[SerializeField]
		private UILabel _subject;

		[SerializeField]
		private UILabel _timestamp;

		[SerializeField]
		private UILabel _senderName;

		[SerializeField]
		private UILabel _status;

		[SerializeField]
		private UILabel _content;

		[SerializeField]
		private UIButton _back;

		[SerializeField]
		private UIButton _delete;

		[SerializeField]
		private UIButton _join;

		[SerializeField]
		private Transform _charPosition;

		private EventDispatcher<MailDetailEvent> _event;

		private Mail _mail;

		private Dictionary<int, UIPlayTween> _tweens;

		private ResAgent _resAgent;

		private GameObject _avgChar;

		public EventDispatcher<MailDetailEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<MailDetailEvent>();
				}
				return _event;
			}
		}

		private void Awake()
		{
			_tweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>(includeInactive: true);
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (_tweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					Log.Warn("Multiple 'UIPlayTween' components have the same tween group {0}", uIPlayTween.tweenGroup);
					continue;
				}
				uIPlayTween.resetOnPlay = true;
				_tweens[uIPlayTween.tweenGroup] = uIPlayTween;
				EventDelegate eventDelegate = new EventDelegate(this, "OnPlayTweenGroupFinished");
				eventDelegate.parameters[0] = new EventDelegate.Parameter(uIPlayTween.tweenGroup);
				EventDelegate.Add(uIPlayTween.onFinished, eventDelegate);
			}
		}

		private void Start()
		{
			EventDelegate.Add(_back.onClick, OnBackClick);
			EventDelegate.Add(_delete.onClick, OnDeleteClick);
			EventDelegate.Add(_join.onClick, OnJoinClick);
		}

		private void OnEnable()
		{
			InvokeRepeating("UpdateTime", 60f, 60f);
		}

		private void OnDisable()
		{
			CancelInvoke("UpdateTime");
			_charPosition.DestroyChildren();
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_mail = null;
			_tweens.Clear();
			_tweens = null;
			_resAgent.KillMyGameObj();
			_avgChar = null;
		}

		public void SetMail(Mail mail)
		{
			R_DesignMailForm mailForm = RTDesignUtil.MailForm;
			R_DesignMailRow row = mailForm.GetRow(mail.formatId);
			R_DesignTextForm textForm = RTDesignUtil.TextForm;
			R_DesignAvgRoleForm avgRoleForm = RTDesignUtil.AvgRoleForm;
			_mail = mail;
			if (mail.read)
			{
				_status.text = textForm.GetRow(8505).Text;
			}
			else if (!mail.read && mail.hasAttachment)
			{
				_status.text = textForm.GetRow(8506).Text;
			}
			else
			{
				_status.text = textForm.GetRow(8504).Text;
			}
			if (!mail.read && mail.Type == 2)
			{
				_join.gameObject.SetGoActive(bActive: true);
				_delete.gameObject.SetGoActive(bActive: false);
			}
			else
			{
				_join.gameObject.SetGoActive(bActive: false);
				_delete.gameObject.SetGoActive(bActive: true);
			}
			_timestamp.text = mail.GetTimeString();
			if (!row.IsAvailable())
			{
				Log.Warn("Mail id {0} not found in design data.", mail.formatId);
				_content.text = $"{_content.text} {mail.GetAttachmentString()}";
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
			if (mail.content != string.Empty)
			{
				_content.text = mail.content;
			}
			else
			{
				_content.text = ((!textForm.HasRow(row.Content)) ? string.Empty : textForm.GetRow(row.Content).Text);
			}
			if (mail.hasAttachment)
			{
				_content.text = $"{_content.text} {mail.GetAttachmentString()}";
			}
			CreateChar(row.SenderId, row.Express);
		}

		public void ClearChar()
		{
			_charPosition.DestroyChildren();
		}

		private void CreateChar(int charId, int express)
		{
			if (charId == 0)
			{
				return;
			}
			if (_resAgent == null)
			{
				_resAgent = new GameObject("MailAvgResAgent").AddComponent<ResAgent>();
				_resAgent.transform.parent = _charPosition;
			}
			if (_resAgent.IsAgentExecuting)
			{
				return;
			}
			R_DesignAvgRoleForm avgRoleForm = RTDesignUtil.AvgRoleForm;
			R_DesignAvgRoleRow row = avgRoleForm.GetRow(charId);
			if (row.FolderName.Length <= 0)
			{
				return;
			}
			string prefabName = $"{row.FolderName}_half";
			ResAgentCmd<GameObject> resAgentCmd = new ResAgentCmd<GameObject>();
			resAgentCmd.Spec = new ChatacterBustSpec(row.FolderName, prefabName);
			_resAgent.AddCommand(Game.Res.ResType.CharBust, prefabName, resAgentCmd);
			_resAgent.CallBack = delegate
			{
				_avgChar = _resAgent.GetObject<GameObject>(Game.Res.ResType.CharBust, prefabName);
				if (_avgChar != null)
				{
					_avgChar.transform.parent = _charPosition;
					_avgChar.transform.localPosition = Vector3.zero;
					_avgChar.transform.localScale = Vector3.one;
					_avgChar.SetGoActive(bActive: true);
					UISprite component = _avgChar.gameObject.GetComponent<UISprite>();
					UISprite componentInChildren = _avgChar.transform.FindChild("face").gameObject.GetComponentInChildren<UISprite>();
					component.gameObject.layer = _charPosition.gameObject.layer;
					componentInChildren.gameObject.layer = _charPosition.gameObject.layer;
					component.depth = 10;
					componentInChildren.depth = 11;
					component.alpha = 0.372f;
					componentInChildren.alpha = 0f;
				}
			};
			_resAgent.ExecuteAllCmd(0f);
		}

		public void PlayTweenGroup(PanelMailboxTweenGroup group, bool forward)
		{
			if (_tweens.ContainsKey((int)group))
			{
				_tweens[(int)group].Play(forward);
				return;
			}
			Log.Warn("No 'UIPlayTween' component to play tween group {0}", (int)group);
		}

		private void OnPlayTweenGroupFinished(int group)
		{
			if (group == 119)
			{
				_charPosition.DestroyChildren();
			}
		}

		private void OnBackClick()
		{
			_charPosition.DestroyChildren();
			Event.Dispatch(1, new MailDetailEvent());
		}

		private void OnDeleteClick()
		{
			if (!_mail.read && _mail.hasAttachment)
			{
				BR.GSceneMgr.ShowConfirmMsg(8509, null);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(8508, DeleteMail, null);
			}
		}

		private void OnJoinClick()
		{
			Event.Dispatch(3, new MailDetailEvent(_mail));
		}

		private void DeleteMail(UnitSettingOption[] options)
		{
			Event.Dispatch(2, new MailDetailEvent(_mail));
			PlayTweenGroup(PanelMailboxTweenGroup.BgSwitch, forward: true);
			PlayTweenGroup(PanelMailboxTweenGroup.CloseMailDetail, forward: true);
			_charPosition.DestroyChildren();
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
