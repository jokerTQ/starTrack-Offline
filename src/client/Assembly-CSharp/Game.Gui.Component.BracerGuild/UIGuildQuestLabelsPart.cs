using System;
using Game.Core.Common;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	[ExecuteInEditMode]
	public class UIGuildQuestLabelsPart : MonoBehaviour
	{
		public delegate void OnClick(int LabelNumber, UIPlayTween playTween);

		public delegate void GuideClickAction(int questID);

		public Color browsableQuestColor;

		[SerializeField]
		private Color _originalNormal;

		[SerializeField]
		private Color _originalHover;

		[SerializeField]
		private Color _originalPressed;

		[SerializeField]
		private UILabel _questLabel;

		[SerializeField]
		private UILabel _questType;

		[SerializeField]
		private UILabel _questStatus;

		[SerializeField]
		private UILabel _questSteps;

		[SerializeField]
		private UISprite _questTypeIcon;

		[SerializeField]
		private UIPlayTween _playTween;

		[SerializeField]
		private UIButton _btnGuide;

		public GuideClickAction Guide;

		public OnClick DoClick { get; set; }

		public UILabel Status => _questStatus;

		public UILabel Steps => _questSteps;

		public void SetLableIcon(string spriteName)
		{
			_questTypeIcon.spriteName = spriteName;
		}

		public void SetQuestLabelText(string text, Color color)
		{
			_questLabel.text = text;
			_questLabel.color = color;
		}

		public void SetQuestTypeText(string text, Color color)
		{
			_questType.text = text;
			_questType.color = color;
		}

		public void EnableBtnGuide()
		{
			_btnGuide.gameObject.SetGoActive(bActive: true);
		}

		public void DisableBtnGuide()
		{
			_btnGuide.gameObject.SetGoActive(bActive: false);
		}

		public void UpdateBrowsableQuestColor(bool browsableColor)
		{
			UIButton component = GetComponent<UIButton>();
			if (browsableColor)
			{
				component.defaultColor = _originalNormal * browsableQuestColor;
				component.hover = _originalHover * browsableQuestColor;
				component.pressed = _originalPressed * browsableQuestColor;
			}
			else
			{
				component.defaultColor = _originalNormal;
				component.hover = _originalHover;
				component.pressed = _originalPressed;
			}
		}

		private void DoLeftClick()
		{
			DoClick(Convert.ToInt32(base.name), _playTween);
		}

		private void OnGuideClick(GameObject obj)
		{
			Guide(Convert.ToInt32(base.name));
		}

		private void Awake()
		{
			if (!GameRuntime.IsDevelopmentMode)
			{
				GetComponent<UIClickDelegate>().DoLeftClick = DoLeftClick;
				UIEventListener.Get(_btnGuide.gameObject).onClick = OnGuideClick;
			}
		}
	}
}
