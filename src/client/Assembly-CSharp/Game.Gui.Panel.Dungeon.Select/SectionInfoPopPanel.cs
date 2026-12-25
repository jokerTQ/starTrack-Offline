using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Dungeon;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon.Select
{
	public class SectionInfoPopPanel : MonoBehaviour
	{
		private const string _SCORE_SPRITE_FMT = "ui_dungeon_select_text_{0}";

		[SerializeField]
		private SectionDropItem _dropItemPrefab;

		[SerializeField]
		private UILabel _labelName;

		[SerializeField]
		private StarCounter _rating;

		[SerializeField]
		private UISprite _scoreSprite;

		[SerializeField]
		private UILabel _sectionDescribe;

		[SerializeField]
		private UILabel _prize;

		[SerializeField]
		private UILabel _rewardLable;

		[SerializeField]
		private UILabel _expLabel;

		[SerializeField]
		private UIScrollView _rewardScrollView;

		[SerializeField]
		private UIScrollView _dropItemScrollView;

		[SerializeField]
		private UIGrid _dropItemGrid;

		private List<SectionDropItem> _dropItemObjs = new List<SectionDropItem>();

		private int GetBonusValue(R_DesignDgnSectionRow design)
		{
			return 0;
		}

		public void Display(InstanceListData data, R_DesignDgnSectionRow design)
		{
			int bonusValue = GetBonusValue(design);
			_expLabel.text = bonusValue.ToString();
			_labelName.text = design.SecName;
			_rating.Display(design.Difficulty);
			if (data.Score != string.Empty)
			{
				_scoreSprite.spriteName = $"ui_dungeon_select_text_{data.Score.ToLower()}";
				if (!_scoreSprite.gameObject.activeSelf)
				{
					_scoreSprite.gameObject.SetActive(value: true);
				}
			}
			else if (_scoreSprite.gameObject.activeSelf)
			{
				_scoreSprite.gameObject.SetActive(value: false);
			}
			_sectionDescribe.text = design.SecDescribe;
			if (data.HasFlag(InstanceDataUpdatedFlag.Score))
			{
				data.ClearlUpdatedFlag(InstanceDataUpdatedFlag.Score);
			}
			SetRewardString(design);
		}

		public void Reset()
		{
			_expLabel.text = string.Empty;
			_labelName.text = string.Empty;
			_rating.Display(0);
			_sectionDescribe.text = string.Empty;
			if (_scoreSprite.gameObject.activeSelf)
			{
				_scoreSprite.gameObject.SetActive(value: false);
			}
			_prize.text = string.Empty;
			_rewardLable.text = string.Empty;
			ClearGrid();
		}

		private void SetRewardString(R_DesignDgnSectionRow design)
		{
			R_DesignDgnResultForm binForm = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignDgnResultForm>();
			_rewardLable.text = binForm.GetRow(design.ResultId).GiftListString;
			_rewardScrollView.ResetPosition();
		}

		private void SetDropItemInfo(List<int> dropItemIds)
		{
			ClearGrid();
			CreateItemObjs(dropItemIds);
		}

		private void CreateItemObjs(List<int> dropItemIds)
		{
			for (int i = 0; i < dropItemIds.Count; i++)
			{
				SectionDropItem sectionDropItem = (SectionDropItem)Object.Instantiate(_dropItemPrefab);
				sectionDropItem.SetItemInfo(dropItemIds[i]);
				sectionDropItem.gameObject.SetActive(value: true);
				_dropItemGrid.transform.AddChild(sectionDropItem.transform, resetLocal: true);
				_dropItemObjs.Add(sectionDropItem);
			}
			_dropItemGrid.Reposition();
			_dropItemScrollView.ResetPosition();
		}

		private void ClearGrid()
		{
			for (int i = 0; i < _dropItemObjs.Count; i++)
			{
				Object.Destroy(_dropItemObjs[i].gameObject);
			}
			_dropItemObjs.Clear();
		}
	}
}
