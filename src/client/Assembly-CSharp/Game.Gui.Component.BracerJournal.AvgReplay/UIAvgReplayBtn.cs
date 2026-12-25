using System;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.AvgReplay
{
	public class UIAvgReplayBtn : MonoBehaviour
	{
		[SerializeField]
		private UILabel _name;

		[SerializeField]
		private UILabel _info;

		private R_DesignTextForm TextForm => RTDesignUtil.TextForm;

		public int Id { get; private set; }

		public Action<int> OnAvgBtnCb { get; set; }

		public void Init(AvgReplayData data)
		{
			Id = data.AvgId;
			_name.text = data.AvgName;
			_info.text = data.AvgInfo;
		}

		private void OnClick()
		{
			if (OnAvgBtnCb != null)
			{
				OnAvgBtnCb(Id);
			}
		}
	}
}
