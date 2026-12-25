using System.Collections.Generic;
using Game.Gui.Component.Common;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleAttributeInfo : MonoBehaviour
	{
		[SerializeField]
		private UISprite _head;

		[SerializeField]
		private UILabel _nameLabel;

		[SerializeField]
		private UILabel _scoreLabel;

		[SerializeField]
		private UILabel _scoreModifyLabel;

		[SerializeField]
		private Color _modifyPositiveColor;

		[SerializeField]
		private Color _modifyNegativeColor;

		private List<UIRoleAttributeLabel> _attributeLabels;

		private List<UIRoleAttributeLabel> AttributeLabels
		{
			get
			{
				if (_attributeLabels == null)
				{
					_attributeLabels = GetUIRoleAttributeLabels(base.transform);
				}
				return _attributeLabels;
			}
		}

		protected RoleData Role { get; private set; }

		public void SetRole(RoleData role)
		{
			Role = role;
			SetRoleHead(Role.CharAvgHead);
			SetName(Role.Name);
			SetScore(Role.GetRoleOriginScore());
			SetScoreModify(0);
			for (int i = 0; i < AttributeLabels.Count; i++)
			{
				AttributeLabels[i].SetLabel(Role);
				AttributeLabels[i].SetModifyLabel(string.Empty);
			}
		}

		public void SetModify(Dictionary<RoleAttribute, int> modifies, int score = 0)
		{
			SetModifyAndScore(modifies, score - Role.GetRoleOriginScore());
		}

		public void SetModifyAndScore(Dictionary<RoleAttribute, int> modifies, int score)
		{
			SetScoreModify(score);
			for (int i = 0; i < AttributeLabels.Count; i++)
			{
				AttributeLabels[i].SetModifyLabel(modifies);
			}
		}

		public void ClearModify()
		{
			SetScoreModify(0);
			for (int i = 0; i < AttributeLabels.Count; i++)
			{
				AttributeLabels[i].SetModifyLabel(string.Empty);
			}
		}

		private List<UIRoleAttributeLabel> GetUIRoleAttributeLabels(Transform transform)
		{
			List<UIRoleAttributeLabel> list = new List<UIRoleAttributeLabel>();
			GetUIRoleAttributeLabels(list, transform);
			return list;
		}

		private void GetUIRoleAttributeLabels(List<UIRoleAttributeLabel> collections, Transform transform)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				UIRoleAttributeLabel component = child.GetComponent<UIRoleAttributeLabel>();
				if ((bool)component)
				{
					collections.Add(component);
				}
				GetUIRoleAttributeLabels(collections, child);
			}
		}

		private void SetRoleHead(int value)
		{
			if ((bool)_head)
			{
				AtlasUtil.LoadAtlas(value, _head, LoadAtlasOptions.MakePixelPerfect);
			}
		}

		private void SetName(string value)
		{
			if ((bool)_nameLabel)
			{
				_nameLabel.text = value;
			}
		}

		private void SetScore(int value)
		{
			if ((bool)_scoreLabel)
			{
				_scoreLabel.text = value.ToString();
			}
		}

		private void SetScoreModify(int value)
		{
			string text = string.Empty;
			Color color = Color.white;
			if (value != 0)
			{
				text = string.Format("({0}{1})", (value <= 0) ? string.Empty : "+", value);
				color = ((value <= 0) ? _modifyNegativeColor : _modifyPositiveColor);
			}
			if ((bool)_scoreModifyLabel)
			{
				_scoreModifyLabel.color = color;
				_scoreModifyLabel.text = text;
			}
		}
	}
}
