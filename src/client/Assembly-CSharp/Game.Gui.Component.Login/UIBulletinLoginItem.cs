using Game.Common;
using Game.Core.Common;
using Game.Pandora;
using UnityEngine;

namespace Game.Gui.Component.Login
{
	public class UIBulletinLoginItem : MonoBehaviour
	{
		[SerializeField]
		private UIBulletinLoginList _uiBulletinLoginList;

		[SerializeField]
		[Header("Item")]
		private UILabel _titleLabel;

		[SerializeField]
		private UIButton _itemButton;

		[SerializeField]
		private GameObject _itemSelected;

		[SerializeField]
		private GameObject _itemNotifier;

		[SerializeField]
		[Header("Tag")]
		private UILabel _tagLabel;

		[SerializeField]
		private UISprite _tagSprite;

		[Header("bulletin")]
		[SerializeField]
		private UILabel _bulletinTitle;

		[SerializeField]
		private UILabel _bulletinContent;

		[SerializeField]
		private GameObject _bulletin;

		[SerializeField]
		private GameObject _pandoraErrorTip;

		[SerializeField]
		private UIScrollView _bulletinScrollView;

		private int _itemIndex;

		private void Awake()
		{
			EventDelegate.Add(_itemButton.onClick, OnItemClick);
		}

		private void Start()
		{
		}

		private void OnDestory()
		{
			EventDelegate.Remove(_itemButton.onClick, OnItemClick);
		}

		private void SetTag(int tagType)
		{
			switch (tagType)
			{
			case 1:
				_tagLabel.text = CommonUtil.GetText(200006006);
				_tagSprite.spriteName = "operation_label_01";
				_tagSprite.gameObject.SetGoActive(bActive: true);
				break;
			case 2:
				_tagLabel.text = CommonUtil.GetText(200006016);
				_tagSprite.spriteName = "operation_label_02";
				_tagSprite.gameObject.SetGoActive(bActive: true);
				break;
			case 3:
				_tagLabel.text = CommonUtil.GetText(200006017);
				_tagSprite.spriteName = "operation_label_03";
				_tagSprite.gameObject.SetGoActive(bActive: true);
				break;
			case 4:
				_tagLabel.text = CommonUtil.GetText(200006019);
				_tagSprite.spriteName = "operation_label_01";
				_tagSprite.gameObject.SetGoActive(bActive: true);
				break;
			case 5:
				_tagLabel.text = CommonUtil.GetText(200006021);
				_tagSprite.spriteName = "operation_label_01";
				_tagSprite.gameObject.SetGoActive(bActive: true);
				break;
			default:
				_tagSprite.gameObject.SetGoActive(bActive: false);
				break;
			}
		}

		private void SetNotifer(bool isNew)
		{
			_itemNotifier.SetGoActive(isNew);
		}

		public void SetSelected()
		{
			_itemSelected.SetGoActive(_itemIndex == _uiBulletinLoginList.SelectIndex);
		}

		public void ClickItem()
		{
			OnItemClick();
		}

		private void OnItemClick()
		{
			_uiBulletinLoginList.UpdateSelected(_itemIndex);
			OpenBulletin();
		}

		public bool IsNotifierShow(int index)
		{
			return false;
		}

		private void OpenBulletin()
		{
			if (SingletonBase<PandoraManager>.Instance.BoardList != null && SingletonBase<PandoraManager>.Instance.BoardList.Count > 0)
			{
				PandoraBoardData pandoraBoardData = SingletonBase<PandoraManager>.Instance.BoardList[_itemIndex];
				_bulletinContent.gameObject.SetGoActive(bActive: false);
				_bulletinTitle.text = pandoraBoardData.title;
				_bulletinContent.text = pandoraBoardData.content;
				_pandoraErrorTip.SetGoActive(bActive: false);
				_bulletin.SetGoActive(bActive: true);
				_itemSelected.SetGoActive(bActive: true);
				_bulletinContent.gameObject.SetGoActive(bActive: true);
				_bulletinScrollView.ResetPosition();
			}
			else
			{
				_pandoraErrorTip.SetGoActive(bActive: true);
				_bulletin.SetGoActive(bActive: false);
			}
		}

		public void SetItem(int index, int tagType, string itemTitle)
		{
			_itemIndex = index;
			_titleLabel.text = itemTitle;
			SetTag(tagType);
			_titleLabel.text = itemTitle;
			SetSelected();
			SetNotifer(IsNotifierShow(_itemIndex));
		}
	}
}
