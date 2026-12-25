using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Common;
using Game.Player.Role;
using Game.Player.StarStone;
using UnityEngine;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneDetail : MonoBehaviour
	{
		[SerializeField]
		private GameObject _attrsMsgGroupObj;

		[SerializeField]
		private UILabel _attrMsg;

		[SerializeField]
		private UISprite _slotElementType;

		[SerializeField]
		private UIStarStoneElementList _uIStarStoneElementList;

		[SerializeField]
		private GameObject _skillNoteGroupObj;

		[SerializeField]
		private UILabel _skillNoteMsg;

		private void OnEnable()
		{
			_attrsMsgGroupObj.SetActive(value: false);
			_skillNoteGroupObj.SetActive(value: false);
		}

		public void ShowStoneDetail(StarStoneData starStoneData, bool hoverState)
		{
			_skillNoteGroupObj.SetActive(value: false);
			base.gameObject.SetActive(value: true);
			if (starStoneData == null || !hoverState)
			{
				_attrsMsgGroupObj.SetActive(value: false);
				return;
			}
			_attrsMsgGroupObj.SetActive(value: true);
			_uIStarStoneElementList.Init(starStoneData.GetValuableElementSumList());
			_uIStarStoneElementList.ShowData(starStoneData.GetValuableElementSumList().Count);
			string text = string.Empty;
			string empty = string.Empty;
			Dictionary<RoleAttribute, Dictionary<ValueType, int>> attrs = SingletonBase<PlayerStarStone>.Instance.GetAttrs(starStoneData.starStoneUid);
			using (Dictionary<RoleAttribute, Dictionary<ValueType, int>>.Enumerator enumerator = attrs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					RoleAttribute key = enumerator.Current.Key;
					Dictionary<ValueType, int> value = enumerator.Current.Value;
					using (Dictionary<ValueType, int>.Enumerator enumerator2 = value.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (key < RoleAttribute.Max)
							{
								int value2 = enumerator2.Current.Value;
								empty = $"{GetRoleAttributeName(key)}{CommonUtil.GetAttrDescription(key, value2)}";
								text = ((!(text == string.Empty)) ? $"{text}, {empty}" : empty);
							}
						}
					}
				}
			}
			_attrMsg.text = text;
			_slotElementType.spriteName = PlayerStarStoneDefine.GetStoneTextSpriteName(starStoneData.slotElementType);
		}

		public void ShowSkillNote(string skillNote, bool hoverState)
		{
			_attrsMsgGroupObj.SetActive(value: false);
			base.gameObject.SetActive(value: true);
			if (!hoverState)
			{
				_skillNoteGroupObj.SetActive(value: false);
				return;
			}
			_skillNoteGroupObj.SetActive(value: true);
			_skillNoteMsg.text = skillNote;
		}

		public void ShowItmeNote(string itemNote)
		{
			_attrMsg.text = itemNote;
		}

		private string GetRoleAttributeName(RoleAttribute roleAttribute)
		{
			return RTDesignUtil.EquipmentForm.GetAttrText(roleAttribute);
		}
	}
}
