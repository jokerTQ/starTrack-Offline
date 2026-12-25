using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UIMobTab : MonoBehaviour
	{
		[SerializeField]
		private UILabel _nameLabel;

		[SerializeField]
		private UIButton _btn;

		private bool _isOver;

		private BattleConsoleData Data { get; set; }

		public bool IsGroup { get; set; }

		public Action<int> OnClickCb { get; set; }

		public int Id { get; private set; }

		public void SetMob(BattleConsoleData data, int id)
		{
			Data = data;
			Id = id;
			SetInfo();
			if (_isOver)
			{
				OnHover(isOver: true);
			}
		}

		public void Show()
		{
			base.gameObject.SetGoActive(bActive: true);
		}

		public void Hide()
		{
			base.gameObject.SetGoActive(bActive: false);
		}

		private void Awake()
		{
			EventDelegate.Add(_btn.onClick, OnBtnClick);
		}

		private void OnBtnClick()
		{
			OnClickCb.SafeInvoke(Id);
		}

		private void SetInfo()
		{
			_nameLabel.text = ((!IsGroup) ? Data.GetMobNameById(Id) : Data.GetGroupFirstMobNameById(Id));
		}

		private void OnHover(bool isOver)
		{
			_isOver = isOver;
			if (isOver)
			{
				int id = ((!IsGroup) ? Id : Data.MobRolesTable[Id][0]);
				UIMobTip.Instance.Show(id, base.transform);
			}
			else
			{
				UIMobTip.Instance.Hide();
			}
		}
	}
}
