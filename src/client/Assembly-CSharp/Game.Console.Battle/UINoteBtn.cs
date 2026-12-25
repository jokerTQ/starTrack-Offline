using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UINoteBtn : MonoBehaviour
	{
		[SerializeField]
		private UILabel _nameLabel;

		[SerializeField]
		private UIButton _btn;

		private BattleConsoleData Data { get; set; }

		public int Id { get; private set; }

		public Action<UINoteBtn> OnClickCb { get; set; }

		public Action<UINoteBtn, bool> OnHoverCb { get; set; }

		public void SetNote(BattleConsoleData data, int id)
		{
			Id = id;
			Data = data;
			Refresh();
		}

		public void Refresh()
		{
			if (Data != null)
			{
				_nameLabel.text = Data.Mementos[Id].Name;
			}
		}

		public void Enable()
		{
			_btn.isEnabled = true;
		}

		public void Disable()
		{
			_btn.isEnabled = false;
		}

		private void Awake()
		{
			EventDelegate.Add(_btn.onClick, OnBtnClick);
		}

		private void OnBtnClick()
		{
			OnClickCb.SafeInvoke(this);
		}

		private void OnHover(bool isOver)
		{
			OnHoverCb.SafeInvoke(this, isOver);
		}
	}
}
