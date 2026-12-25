using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UIMobTip : MonoBehaviour
	{
		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private UILabel _nameLabel;

		[SerializeField]
		private UILabel _idLabel;

		[SerializeField]
		private Color _normal;

		[SerializeField]
		private Color _elite;

		[SerializeField]
		private Color _boss;

		private List<UIRoleAttributeLabel> _attributeLabels;

		private UIPanel _panel;

		public static UIMobTip Instance;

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

		private UIPanel Panel
		{
			get
			{
				if (!_panel)
				{
					_panel = GetComponent<UIPanel>();
				}
				return _panel;
			}
		}

		private Transform Target { get; set; }

		private UITipResTool ResTool { get; set; }

		public void Show(int id, Transform target)
		{
			if (!(target == null))
			{
				RoleData mobClone = SingletonBase<PlayerRole>.Instance.GetMobClone(id, 1);
				SetRoleIcon(mobClone.BattlePortrait);
				_nameLabel.text = mobClone.Name;
				_nameLabel.color = GetMobTypeColor((MobType)mobClone.MobType);
				_idLabel.text = $"({mobClone.id})";
				for (int i = 0; i < AttributeLabels.Count; i++)
				{
					AttributeLabels[i].SetLabel(mobClone);
				}
				Target = target;
				Panel.alpha = 1f;
			}
		}

		public void Hide()
		{
			Panel.alpha = 0f;
		}

		private void Awake()
		{
			Instance = this;
			ResTool = base.gameObject.AddComponent<UITipResTool>();
			Hide();
		}

		private void Update()
		{
			if (!(Target == null))
			{
				if (!Target.gameObject.activeInHierarchy)
				{
					Hide();
				}
				base.transform.position = Target.position;
			}
		}

		private void SetRoleIcon(int value)
		{
			if ((bool)_icon)
			{
				ResTool.LoadAtlas(_icon, value);
			}
		}

		private Color GetMobTypeColor(MobType type)
		{
			switch (type)
			{
			case MobType.Normal:
				return _normal;
			case MobType.Elite:
				return _elite;
			case MobType.Boss:
				return _boss;
			default:
				return _normal;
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
	}
}
