using System.Collections.Generic;
using Game.Gui.Component.Item;
using Game.Item;
using MovementEffects;
using UnityEngine;

namespace Game.Console.Item
{
	public class UIItemConsole : MonoBehaviour
	{
		[SerializeField]
		private UIItemMenu _menu;

		[SerializeField]
		private UIItemHint _hint;

		[SerializeField]
		private UIItemCreate _creater;

		private bool _firstEnable = true;

		private void Start()
		{
			_menu.OnItemClickCb = OnItemClick;
			_menu.OnItemHoverCb = OnItemHover;
			_menu.OnTabClickCb = OnTabChange;
			_creater.OnRaritySelectCb = OnRaritySelect;
			_hint.Hide();
		}

		private void OnEnable()
		{
			if (_firstEnable)
			{
				_firstEnable = false;
				Timing.RunCoroutine(FirstEnable());
			}
			else
			{
				ConsoleEnable();
			}
		}

		private IEnumerator<float> FirstEnable()
		{
			yield return Timing.WaitForOneFrame;
			ConsoleEnable();
		}

		private void ConsoleEnable()
		{
			_menu.UpdateMenu();
			OnItemClick();
		}

		private void OnItemClick()
		{
			_creater.SetItem(_menu.CurrentItem);
			_hint.Show(_menu.CurrentItem);
		}

		private void OnItemHover(ItemStruct item, bool isOver)
		{
			_hint.Show((!isOver) ? _menu.CurrentItem : item);
		}

		private void OnTabChange()
		{
			_creater.SetTab(_menu.CurrentTab);
		}

		private void OnRaritySelect(RarityType type)
		{
			_menu.SetRarity(type);
		}
	}
}
