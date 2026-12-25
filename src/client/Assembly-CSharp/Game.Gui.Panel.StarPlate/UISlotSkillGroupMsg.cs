using Game.Design;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UISlotSkillGroupMsg : MonoBehaviour
	{
		[SerializeField]
		private UILabel _slotName;

		[SerializeField]
		private GameObject _noSlotPrompt;

		public void ShowData(SlotSkillGroupData slotSkillGroupData)
		{
			if (slotSkillGroupData == null)
			{
				_noSlotPrompt.SetActive(value: true);
				_slotName.gameObject.SetActive(value: false);
			}
			else
			{
				_noSlotPrompt.SetActive(value: false);
				_slotName.gameObject.SetActive(value: true);
				_slotName.text = slotSkillGroupData.GetSlotName();
			}
		}
	}
}
