using Game.Battle.Res.CharUI;
using Game.Common;
using Game.Player.Arena;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIArenaCompetitor : MonoBehaviour
	{
		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UILabel mForce;

		[SerializeField]
		private UILabel mPSNID;

		[SerializeField]
		private GameObject mHeroModel;

		[SerializeField]
		private GameObject[] mResult;

		private string rolePortrait;

		public void Init(ArenaPlayerInfo info)
		{
			mName.text = info.playername;
			mForce.text = info.tbp.ToString();
			string text = CommonUtil.PName(info.ptype, info.pid);
			mPSNID.text = text;
		}

		public void SettingDetail(BattleCharUIRes role)
		{
			if (!(role == null))
			{
				GameObject gameObject = role.gameObject;
				mHeroModel.transform.DestroyChildren();
				gameObject.transform.SetParent(mHeroModel.transform);
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.Euler(Vector3.zero);
				gameObject.SetGoActive(bActive: true);
				role.CutIn.SetGoActive(bActive: false);
				role.SBreak.SetGoActive(bActive: true);
			}
		}
	}
}
