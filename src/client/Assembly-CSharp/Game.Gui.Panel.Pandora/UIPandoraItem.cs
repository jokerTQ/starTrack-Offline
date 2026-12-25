using Game.Common;
using UnityEngine;

namespace Game.Gui.Panel.Pandora
{
	public class UIPandoraItem : MonoBehaviour
	{
		[Header("Pandora")]
		[SerializeField]
		private UIPandoraList _uiPandoraList;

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

		private int _itemIndex;

		private void Awake()
		{
			EventDelegate.Add(_itemButton.onClick, OnItemClick);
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
			_itemSelected.SetGoActive(_itemIndex == _uiPandoraList.SelectIndex);
		}

		private void OnItemClick()
		{
			_uiPandoraList.SelectIndex = _itemIndex;
			_uiPandoraList.UpdateSelected();
			SetNotifer(_uiPandoraList.IsNotifierShow(_itemIndex));
		}

		public void SetItem(int index, int tagType, string itemTitle)
		{
			_itemIndex = index;
			_titleLabel.text = itemTitle;
			SetTag(tagType);
			_titleLabel.text = itemTitle;
			SetSelected();
			SetNotifer(_uiPandoraList.IsNotifierShow(_itemIndex));
		}
	}
}
