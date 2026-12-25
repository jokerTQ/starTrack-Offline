using Game.Design;
using UnityEngine;

namespace Dungeon2
{
	public class UIBuffCard : MonoBehaviour
	{
		private enum BuffCardPosition
		{
			Left,
			Middle,
			Right
		}

		private const string _onFinishMethodName = "AfterChooseCard";

		private const int _floatGroup = 200;

		[SerializeField]
		private UISprite _cardSprite;

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _context;

		[SerializeField]
		private BuffCardPosition _buffCardPosition;

		[SerializeField]
		private BoxCollider _collider;

		private int _salvageId;

		private int _skillId;

		public void setCardInfo(int salvageId, int skillId)
		{
			R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(skillId);
			_cardSprite.spriteName = RTDesignUtil.SalvageGroupForm.GetSkillSpriteGroupById(salvageId)[skillId];
			_title.text = row.Name;
			_context.text = row.GetNote1();
			_salvageId = salvageId;
			_skillId = skillId;
			UIEventListener.Get(base.gameObject).onClick = onClick;
			_collider.enabled = true;
		}

		private void onClick(GameObject go)
		{
			_collider.enabled = false;
			PanelDungeonBuff panel = BR.GCorePanelMgr.GetPanel<PanelDungeonBuff>("panel_dungeon_buff");
			if (!RTDesignUtil.SalvageGroupForm.GetSkillIdGroupById(_salvageId).ContainsKey(_skillId))
			{
				return;
			}
			EventDelegate eventDelegate = new EventDelegate(panel, "AfterChooseCard");
			eventDelegate.parameters[0].value = _salvageId;
			eventDelegate.parameters[1].value = _skillId;
			TweenPosition[] componentsInChildren = panel.GetComponentsInChildren<TweenPosition>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].tweenGroup == 200)
				{
					componentsInChildren[i].Stop();
				}
			}
			switch (_buffCardPosition)
			{
			case BuffCardPosition.Left:
				EventDelegate.Add(panel.CardRightChooseInPlayTween.onFinished, eventDelegate);
				panel.CardRightChooseInPlayTween.Play(forward: true);
				break;
			case BuffCardPosition.Middle:
				EventDelegate.Add(panel.CardMiddleChooseInPlayTween.onFinished, eventDelegate);
				panel.CardMiddleChooseInPlayTween.Play(forward: true);
				break;
			case BuffCardPosition.Right:
				EventDelegate.Add(panel.CardLeftChooseInPlayTween.onFinished, eventDelegate);
				panel.CardLeftChooseInPlayTween.Play(forward: true);
				break;
			}
		}

		private void onDisable()
		{
			UIEventListener.Get(base.gameObject).onClick = null;
		}
	}
}
