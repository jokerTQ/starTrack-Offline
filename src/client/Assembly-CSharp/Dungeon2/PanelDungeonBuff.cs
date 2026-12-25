using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Player.Dungeon;
using UnityEngine;

namespace Dungeon2
{
	public class PanelDungeonBuff : PanelBase
	{
		private const int _threeCard = 3;

		private const int _twoCard = 2;

		private const int _oneCard = 1;

		[SerializeField]
		private GameObject _buffSelect;

		[SerializeField]
		private GameObject _buffStatus;

		[SerializeField]
		private GameObject _threeCardsChoosePage;

		[SerializeField]
		private UIBuffCard[] _threeCardsBuffCards;

		[SerializeField]
		private UISelectBuffCard _threeCardsSelectBuffCards;

		[SerializeField]
		private UISprite _threeCardsSelectBuffCardsTitle;

		[SerializeField]
		private GameObject _twoCardsChoosePage;

		[SerializeField]
		private UIBuffCard[] _twoCardsBuffCards;

		[SerializeField]
		private UISelectBuffCard _twoCardsSelectBuffCards;

		[SerializeField]
		private UISprite _twoCardsSelectBuffCardsTitle;

		[SerializeField]
		private GameObject _oneCardsChoosePage;

		[SerializeField]
		private UISelectBuffCard _oneCardsSelectBuffCards;

		[SerializeField]
		private UISprite _oneCardsSelectBuffCardsTitle;

		[SerializeField]
		private UIPlayTween _cardsInPlayTween;

		[SerializeField]
		public UIPlayTween CardRightChooseInPlayTween;

		[SerializeField]
		public UIPlayTween CardMiddleChooseInPlayTween;

		[SerializeField]
		public UIPlayTween CardLeftChooseInPlayTween;

		[SerializeField]
		private UIPlayTween _afterChosePlayTween;

		[SerializeField]
		private GameObject _cardRes;

		[SerializeField]
		private UIGrid _cardGrid;

		public List<int> SkillList = new List<int>();

		public int SalvageId;

		private int _floatGroup = 200;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			_threeCardsSelectBuffCards.gameObject.SetGoActive(bActive: false);
			_twoCardsSelectBuffCards.gameObject.SetGoActive(bActive: false);
			_oneCardsSelectBuffCards.gameObject.SetGoActive(bActive: false);
			_threeCardsSelectBuffCardsTitle.gameObject.SetGoActive(bActive: false);
			_twoCardsSelectBuffCardsTitle.gameObject.SetGoActive(bActive: false);
			_oneCardsSelectBuffCardsTitle.gameObject.SetGoActive(bActive: false);
		}

		protected override void OnPanelDisable()
		{
			_cardGrid.transform.DestroyChildren();
			_buffSelect.SetGoActive(bActive: false);
			_buffStatus.SetGoActive(bActive: false);
			CardRightChooseInPlayTween.onFinished.Clear();
			CardMiddleChooseInPlayTween.onFinished.Clear();
			CardLeftChooseInPlayTween.onFinished.Clear();
			_threeCardsChoosePage.SetGoActive(bActive: false);
			_twoCardsChoosePage.SetGoActive(bActive: false);
			_oneCardsChoosePage.SetGoActive(bActive: false);
			SingletonBase<PlayerDungeon>.Instance.IsMobMove = true;
		}

		protected override void OnPanelDestroy()
		{
		}

		public void OpenBuffSelect()
		{
			_buffSelect.SetGoActive(bActive: true);
			SingletonBase<PlayerDungeon>.Instance.IsMobMove = false;
			switch (SkillList.Count)
			{
			case 3:
			{
				for (int j = 0; j < _threeCardsBuffCards.Length; j++)
				{
					_threeCardsBuffCards[j].setCardInfo(SalvageId, SkillList[j]);
				}
				_threeCardsChoosePage.SetGoActive(bActive: true);
				_cardsInPlayTween.Play(forward: true);
				break;
			}
			case 2:
			{
				for (int i = 0; i < _twoCardsBuffCards.Length; i++)
				{
					_twoCardsBuffCards[i].setCardInfo(SalvageId, SkillList[i]);
				}
				_twoCardsChoosePage.SetGoActive(bActive: true);
				_cardsInPlayTween.Play(forward: true);
				break;
			}
			case 1:
				_oneCardsChoosePage.SetGoActive(bActive: true);
				AfterChooseCard(SalvageId, SkillList[0]);
				break;
			default:
				ClosePanel();
				Debug.LogError(SkillList.Count + "is not between 1~3");
				break;
			}
			TweenPosition[] componentsInChildren = GetComponentsInChildren<TweenPosition>();
			for (int k = 0; k < componentsInChildren.Length; k++)
			{
				if (componentsInChildren[k].tweenGroup == _floatGroup)
				{
					componentsInChildren[k].PlayForward();
				}
			}
		}

		public void OpenBuffStatus(Dictionary<int, int> dic)
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel, this);
			_buffStatus.SetGoActive(bActive: true);
			if (dic != null)
			{
				Dictionary<int, int>.Enumerator enumerator = dic.GetEnumerator();
				while (enumerator.MoveNext())
				{
					GameObject gameObject = Object.Instantiate(_cardRes) as GameObject;
					gameObject.GetComponent<UIBuffStatusCard>().setCardInfo(enumerator.Current.Value, enumerator.Current.Key);
					gameObject.transform.SetParent(_cardGrid.transform);
					gameObject.transform.localScale = Vector3.one;
					_cardGrid.Reposition();
				}
			}
		}

		public void ClosePanel()
		{
			_afterChosePlayTween.Stop();
			BR.GCorePanelMgr.ClosePanel("panel_dungeon_buff");
		}

		public void AfterChooseCard(int salvageId, int skillId)
		{
			switch (SkillList.Count)
			{
			case 3:
				_threeCardsSelectBuffCards.setCardInfo(salvageId, skillId);
				break;
			case 2:
				_twoCardsSelectBuffCards.setCardInfo(salvageId, skillId);
				break;
			case 1:
				_oneCardsSelectBuffCards.setCardInfo(salvageId, skillId);
				break;
			}
			_threeCardsSelectBuffCards.gameObject.SetGoActive(bActive: true);
			_twoCardsSelectBuffCards.gameObject.SetGoActive(bActive: true);
			_oneCardsSelectBuffCards.gameObject.SetGoActive(bActive: true);
			_threeCardsSelectBuffCardsTitle.gameObject.SetGoActive(bActive: true);
			_twoCardsSelectBuffCardsTitle.gameObject.SetGoActive(bActive: true);
			_oneCardsSelectBuffCardsTitle.gameObject.SetGoActive(bActive: true);
			_afterChosePlayTween.Play(forward: true);
			SingletonBase<PlayerDungeon>.Instance.AddSkillId(salvageId, skillId);
		}
	}
}
