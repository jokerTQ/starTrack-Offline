using Game.Design;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.EquipmentUpgrade
{
	public class UIEquipmentInfo : MonoBehaviour
	{
		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private UILabel _name;

		[SerializeField]
		private UILabel _note1;

		[SerializeField]
		private UILabel _note2;

		[SerializeField]
		private bool _bbCode;

		public int id;

		public void Set(int eqId, int lv = 0)
		{
			id = eqId;
			if (eqId == 0)
			{
				_icon.spriteName = null;
				_name.text = string.Empty;
				_note1.text = string.Empty;
				_note2.text = string.Empty;
				return;
			}
			R_DesignEquipmentRow row = RTDesignUtil.EquipmentForm.GetRow(eqId);
			if ((bool)_icon && row.Icon != 0)
			{
				AtlasUtil.LoadAtlas(row.Icon, _icon);
			}
			if ((bool)_name)
			{
				string text = ((!_bbCode) ? row.NameNoColor : row.Name);
				if (lv > 0)
				{
					_name.text = $"{text} + {lv.ToString()}";
				}
				else
				{
					_name.text = text;
				}
			}
			if ((bool)_note1)
			{
				_note1.text = $"{row.GetEqDescription(lv)}{row.Note1}";
			}
			if ((bool)_note2)
			{
				_note2.text = row.Note2;
			}
		}
	}
}
