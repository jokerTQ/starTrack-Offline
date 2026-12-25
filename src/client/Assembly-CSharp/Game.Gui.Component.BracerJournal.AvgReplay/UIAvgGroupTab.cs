using System;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.AvgReplay
{
	public class UIAvgGroupTab : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private UISprite _bg;

		[SerializeField]
		private UILabel _label;

		[SerializeField]
		private UISprite _spArrow;

		private GroupType _type;

		private string SpriteName => (Type != GroupType.Main) ? "btn_SubItem" : "btn_MainItem";

		private R_DesignTextForm TextForm => RTDesignUtil.TextForm;

		public GroupType Type
		{
			get
			{
				return _type;
			}
			private set
			{
				_type = value;
				_bg.spriteName = SpriteName;
			}
		}

		public int Id { get; private set; }

		public int SortId { get; private set; }

		public Action<int> OnTabClick { get; set; }

		public void Init(int id, int order, GroupType type = GroupType.Main)
		{
			Id = id;
			Type = type;
			SortId = order;
			_label.text = TextForm.GetText(id);
			Foucs(value: false);
		}

		public void OnTab()
		{
			if (OnTabClick != null)
			{
				OnTabClick(Id);
			}
		}

		public void Foucs(bool value)
		{
			_spArrow.alpha = (value ? 1 : 0);
		}

		private void Awake()
		{
			EventDelegate.Add(_btn.onClick, OnTab);
		}
	}
}
