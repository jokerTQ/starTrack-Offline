using System;
using System.Collections.Generic;
using Game.Design;
using Game.Player.Dungeon;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Complete
{
	public class UICompletePenalty : MonoBehaviour
	{
		public float motionTimeInterval = 0.4f;

		private RewardHolder _resultHolder;

		[SerializeField]
		private UIGrid _penaltyGrid;

		[SerializeField]
		private UIbgRecordPart _retreatChance;

		[SerializeField]
		private UIbgRecordPart _part;

		private List<UIbgRecordPart> _itemParts = new List<UIbgRecordPart>();

		private float _countTime;

		private int _queuePlayCount;

		public Action PlayEnd { get; set; }

		public RewardHolder ResultHolder
		{
			get
			{
				return _resultHolder;
			}
			set
			{
				_resultHolder = value;
				InitPenalty();
			}
		}

		public void PlayPenalty()
		{
			_countTime = 9999f;
			_queuePlayCount = 0;
			Timing.RunCoroutine(PlayBattlePenalty());
		}

		private void InitPenalty()
		{
			R_DesignDgnSectionRow row = RTDesignUtil.DungeonSectionForm.GetRow(ResultHolder.SectionId);
			_retreatChance.LabelValue.text = Convert.ToString(row.WithdrawRate);
			R_DesignItemForm itemForm = RTDesignUtil.ItemForm;
			List<List<int>> itemLost = ResultHolder.Data.ItemLost;
			int i;
			for (i = 1; i < itemLost.Count + 1; i++)
			{
				int index = i - 1;
				R_DesignItemRow row2;
				if (i < _itemParts.Count)
				{
					_itemParts[i].gameObject.SetActive(value: true);
					row2 = itemForm.GetRow(itemLost[index][0]);
					_itemParts[i].LabelName.text = row2.ItemName + " X " + Convert.ToString(itemLost[index][1]);
					continue;
				}
				GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(_part.gameObject);
				gameObject.transform.parent = _penaltyGrid.transform;
				gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
				row2 = itemForm.GetRow(itemLost[index][0]);
				UIbgRecordPart component = gameObject.GetComponent<UIbgRecordPart>();
				component.LabelName.text = row2.ItemName + " X " + Convert.ToString(itemLost[index][1]);
				_itemParts.Add(component);
			}
			for (; i < _itemParts.Count; i++)
			{
				_itemParts[i].gameObject.SetActive(value: false);
			}
			for (int j = 0; j < _itemParts.Count; j++)
			{
				UILabel labelName = _itemParts[j].LabelName;
				labelName.color = new Color(labelName.color.r, labelName.color.g, labelName.color.g, 0f);
			}
			_penaltyGrid.repositionNow = true;
		}

		private IEnumerator<float> PlayBattlePenalty()
		{
			while (_queuePlayCount < _itemParts.Count)
			{
				if (_countTime > motionTimeInterval)
				{
					UIPlayTween playTween = _itemParts[_queuePlayCount].GetComponent<UIPlayTween>();
					playTween.GetComponent<TweenPosition>().from.y = playTween.transform.localPosition.y;
					playTween.GetComponent<TweenPosition>().to.y = playTween.transform.localPosition.y;
					playTween.Play(forward: true);
					_countTime = 0f;
					_queuePlayCount++;
				}
				else
				{
					_countTime += Time.deltaTime;
				}
				yield return Timing.WaitForOneFrame;
			}
			if (PlayEnd != null)
			{
				PlayEnd();
			}
		}

		private void Awake()
		{
			_itemParts.Add(_retreatChance);
			_itemParts.Add(_part);
		}
	}
}
