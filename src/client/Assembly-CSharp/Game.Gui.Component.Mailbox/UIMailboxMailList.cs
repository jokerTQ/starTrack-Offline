using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Scene;
using Game.Player.Backpack;
using Game.Player.Mail;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Mailbox
{
	public class UIMailboxMailList : MonoBehaviour
	{
		public delegate void TipLight();

		public TipLight Chk_Notification;

		[SerializeField]
		private UILabel _mailCount;

		[SerializeField]
		private UIButton _receiveAll;

		[SerializeField]
		private UIButton _deleteAll;

		[SerializeField]
		private UICustomGrid _grid;

		[SerializeField]
		private UICustomScrollView _scrollView;

		[SerializeField]
		private UIMailboxMailItem[] _itemList;

		[SerializeField]
		private UIMailBoxMailDetail _mailDetailUI;

		private List<Mail> _mailList;

		private PlayerMail _playerMail;

		private bool _firstGetlist;

		private void Awake()
		{
			_grid.onDragChangeItem = OnGridDragChange;
		}

		private void Start()
		{
			EventDelegate.Add(_receiveAll.onClick, ReceiveAllOnClick);
			EventDelegate.Add(_deleteAll.onClick, DeleteAllOnClick);
		}

		private void OnEnable()
		{
			for (int i = 0; i < _itemList.Length; i++)
			{
				if (_itemList[i] != null)
				{
					_itemList[i].Event.AddListener(1, ReadOnClick);
					_itemList[i].Event.AddListener(2, DeleteOnClick);
					_itemList[i].gameObject.SetGoActive(bActive: false);
				}
			}
			_mailDetailUI.Event.AddListener(2, DeleteOnClick);
			_mailDetailUI.Event.AddListener(3, JoinOnClick);
			_firstGetlist = false;
			_playerMail = SingletonBase<PlayerMail>.Instance;
			_playerMail.Event.AddListener(1, ReceiveMailList);
			_playerMail.Event.AddListener(3, ReceiveAttachment);
			_playerMail.Event.AddListener(4, ReceiveAllAttachments);
			_playerMail.Event.AddListener(5, DeleteMail);
			_playerMail.Event.AddListener(6, DeleteAllMails);
			_playerMail.Event.AddListener(2, ChangeMailCount);
			_playerMail.SendMailListReq();
		}

		private void OnDisable()
		{
			for (int i = 0; i < _itemList.Length; i++)
			{
				if (_itemList[i] != null)
				{
					_itemList[i].Event.RemoveListener(1, ReadOnClick);
					_itemList[i].Event.RemoveListener(2, DeleteOnClick);
				}
			}
			_mailDetailUI.Event.RemoveListener(2, DeleteOnClick);
			_mailDetailUI.Event.RemoveListener(3, JoinOnClick);
			_playerMail.Event.RemoveListener(1, ReceiveMailList);
			_playerMail.Event.RemoveListener(3, ReceiveAttachment);
			_playerMail.Event.RemoveListener(4, ReceiveAllAttachments);
			_playerMail.Event.RemoveListener(5, DeleteMail);
			_playerMail.Event.RemoveListener(6, DeleteAllMails);
			_playerMail.Event.RemoveListener(2, ChangeMailCount);
		}

		private void OnDestroy()
		{
			for (int i = 0; i < _itemList.Length; i++)
			{
				if (_itemList[i] != null)
				{
					_itemList[i].Event.RemoveListener(1, ReadOnClick);
					_itemList[i].Event.RemoveListener(2, DeleteOnClick);
				}
			}
			_mailDetailUI.Event.RemoveListener(2, DeleteOnClick);
		}

		public void SetAlpha(float alpha)
		{
			UIWidget component = base.gameObject.GetComponent<UIWidget>();
			component.alpha = alpha;
		}

		public void CloseMailDetail()
		{
			UIWidget component = _mailDetailUI.gameObject.GetComponent<UIWidget>();
			component.alpha = 0f;
			_mailDetailUI.ClearChar();
		}

		public void UpdateMailList(List<Mail> list)
		{
			_mailList = list;
			for (int i = 0; i < _itemList.Length; i++)
			{
				if (_itemList[i] != null)
				{
					_itemList[i].gameObject.SetGoActive(bActive: false);
				}
			}
			if (list == null)
			{
				_mailCount.text = $"0 / {100.ToString()}";
				return;
			}
			for (int j = 0; j < _itemList.Length; j++)
			{
				if (_itemList[j] != null)
				{
					UICustomScrollViewItem component = _itemList[j].gameObject.GetComponent<UICustomScrollViewItem>();
					ItemDataBind(j, component);
				}
			}
			string text = $"{list.Count.ToString()} / {100.ToString()}";
			_mailCount.text = text;
			UICustomScrollView component2 = _grid.gameObject.transform.parent.GetComponent<UICustomScrollView>();
			component2.RealItemNum = _mailList.Count;
			component2.UpdatePosition();
		}

		public void SetMailList(List<Mail> list)
		{
			_mailList = list;
			for (int i = 0; i < _itemList.Length; i++)
			{
				if (_itemList[i] != null)
				{
					_itemList[i].gameObject.SetGoActive(bActive: false);
				}
			}
			if (list == null)
			{
				_mailCount.text = $"0 / {100.ToString()}";
				return;
			}
			for (int j = 0; j < _itemList.Length; j++)
			{
				if (_itemList[j] != null)
				{
					UICustomScrollViewItem component = _itemList[j].gameObject.GetComponent<UICustomScrollViewItem>();
					ItemDataBind(j, component);
				}
			}
			string text = $"{list.Count.ToString()} / {100.ToString()}";
			_mailCount.text = text;
			UICustomScrollView component2 = _grid.gameObject.transform.parent.GetComponent<UICustomScrollView>();
			component2.RealItemNum = _mailList.Count;
			component2.ResetPosition();
			_grid.Reposition();
		}

		private bool ItemDataBind(int itemIdx, UICustomScrollViewItem scrollViewItem)
		{
			UIMailboxMailItem component = scrollViewItem.GetComponent<UIMailboxMailItem>();
			if (component == null || _mailList == null)
			{
				return false;
			}
			bool flag = itemIdx >= 0 && itemIdx < _mailList.Count;
			if (flag)
			{
				component.mailData = _mailList[itemIdx];
			}
			scrollViewItem.gameObject.SetGoActive(flag);
			return flag;
		}

		private bool OnGridDragChange(int idx, UICustomScrollViewItem scrollViewItem)
		{
			if (idx < 0 || idx >= _mailList.Count)
			{
				return false;
			}
			ItemDataBind(idx, scrollViewItem);
			return true;
		}

		private void ReceiveMailList(MailEvent e)
		{
			SetMailList(_playerMail.MailList);
			if (!_firstGetlist)
			{
				if (_playerMail.MailCount >= 100)
				{
					SingletonBase<SceneManager>.Instance.ShowConfirmMsg(8513, null);
				}
				else if ((double)_playerMail.MailCount >= 80.0)
				{
					SingletonBase<SceneManager>.Instance.ShowConfirmMsg(8512, null);
				}
				_firstGetlist = true;
			}
		}

		private void ReceiveAttachment(MailEvent e)
		{
			int num = (int)e.Value;
			for (int i = 0; i < _itemList.Length; i++)
			{
				if (_itemList[i] != null)
				{
					UICustomScrollViewItem component = _itemList[i].gameObject.GetComponent<UICustomScrollViewItem>();
					if (component.Index == num)
					{
						_itemList[i].SetRead();
						_mailDetailUI.SetMail(_itemList[i].mailData);
					}
				}
			}
		}

		private void ReceiveAllAttachments(MailEvent e)
		{
			SetMailList(_playerMail.MailList);
		}

		private void DeleteMail(MailEvent e)
		{
			int num = (int)e.Value;
			if (num != -1)
			{
				_mailList = _playerMail.MailList;
				_scrollView.RealItemNum = _playerMail.MailList.Count;
				_scrollView.RemoveItem(num, _grid);
			}
			string text = $"{_mailList.Count.ToString()} / {100.ToString()}";
			_mailCount.text = text;
		}

		private void DeleteAllMails(MailEvent e)
		{
			SetMailList(_playerMail.MailList);
		}

		private void ChangeMailCount(MailEvent e)
		{
			if (Chk_Notification != null)
			{
				Chk_Notification();
			}
		}

		private void ReadOnClick(MailItemEvent e)
		{
			Mail mail = e.Value as Mail;
			if (!mail.read && (mail.item.Count <= 0 || !SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull()) && (mail.role.Count <= 0 || !SingletonBase<PlayerRole>.Instance.IsRoleOverflow(showMsg: true)) && (mail.Type == 1 || mail.Type == 3))
			{
				SingletonBase<PlayerMail>.Instance.SendReceiveReq(mail.uid);
			}
			_mailDetailUI.SetMail(mail);
		}

		private void DeleteOnClick(MailItemEvent e)
		{
			Mail mail = e.Value as Mail;
			SingletonBase<PlayerMail>.Instance.SendDeleteReq(mail.uid);
		}

		private void DeleteOnClick(MailDetailEvent e)
		{
			Mail mail = e.Value as Mail;
			SingletonBase<PlayerMail>.Instance.SendDeleteReq(mail.uid);
		}

		private void JoinOnClick(MailDetailEvent e)
		{
		}

		private void ReceiveAllOnClick()
		{
			if (_playerMail.MailCount == 0)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(8520, null);
			}
			else if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull() && !SingletonBase<PlayerRole>.Instance.IsRoleOverflow(showMsg: true))
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(8511, ReceiveAll, null);
			}
		}

		private void DeleteAllOnClick()
		{
			if (_playerMail.MailCount == 0)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(8520, null);
			}
			else
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(8510, DeleteAll, null);
			}
		}

		private void ReceiveAll(UnitSettingOption[] options)
		{
			if (_playerMail.UnreadMailCount != 0)
			{
				_playerMail.SendReceiveAllReq();
			}
		}

		private void DeleteAll(UnitSettingOption[] options)
		{
			_playerMail.SendDeleteAllReq();
		}
	}
}
