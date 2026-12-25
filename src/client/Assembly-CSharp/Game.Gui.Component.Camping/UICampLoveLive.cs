using System.Collections.Generic;
using Game.Gui.Component.Common.Bar;
using Game.Player.Role;
using Game.Res.Atlas;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.Camping
{
	public class UICampLoveLive : MonoBehaviour
	{
		public delegate void animeFinish();

		private const int STATE_NONE = 0;

		private const int STATE_SHOW = 1;

		private const int STATE_END = 2;

		[SerializeField]
		private UILabel txtLoveMsg;

		[SerializeField]
		private UILabel txtLoveInfo;

		[SerializeField]
		private UILabel txtLoveGrade;

		[SerializeField]
		private UILabel txtLovePercent;

		[SerializeField]
		private UISprite spRoleHead;

		[SerializeField]
		private UIBar uiLoveBar;

		[SerializeField]
		private GameObject uiPanelNext;

		[SerializeField]
		private UIWidget roleStage;

		public animeFinish CB_AnimeFinish;

		private int nowState;

		private int lovePoint;

		private int nowLoveGrade;

		private bool isEndAnime;

		private RoleData currentRole;

		public void initModel(RoleData role)
		{
			nowState = 0;
			currentRole = role;
			isEndAnime = false;
			setExpressionet();
			uiPanelNext.SetGoActive(bActive: false);
			base.gameObject.SetGoActive(bActive: false);
		}

		public void SetLoveInfo(int grade, int love, int maxLove, string relation)
		{
			nowLoveGrade = grade;
			lovePoint = love;
			txtLoveGrade.text = (nowLoveGrade + 1).ToString();
			txtLoveInfo.text = relation;
			uiLoveBar.Max = maxLove;
		}

		public void ShowLoveLive(int add, string msg)
		{
			if (add != 0)
			{
				nowState = 1;
				base.gameObject.SetGoActive(bActive: true);
				isEndAnime = false;
				txtLoveMsg.text = msg;
				uiLoveBar.OnFinish = EndAnime;
				uiLoveBar.Value = lovePoint;
				uiLoveBar.UpdateToValue(lovePoint + add);
			}
		}

		private void setExpressionet()
		{
			AtlasUtil.LoadAtlas(currentRole.CharAvgHead, spRoleHead, LoadAtlasOptions.None, CBPortraitLoad);
		}

		private void CBPortraitLoad(UISprite sprite)
		{
			sprite.MakePixelPerfect();
		}

		private IEnumerator<float> waitToEnd()
		{
			yield return Timing.WaitForSeconds(0.3f);
			uiPanelNext.SetGoActive(bActive: true);
			isEndAnime = true;
		}

		private void EndAnime()
		{
			Timing.RunCoroutine(waitToEnd());
		}

		private void endAddFriendship()
		{
			if (CB_AnimeFinish != null)
			{
				nowState = 0;
				base.gameObject.SetGoActive(bActive: false);
				CB_AnimeFinish();
				CB_AnimeFinish = null;
			}
		}

		private void Update()
		{
			switch (nowState)
			{
			case 0:
				break;
			case 1:
				if (isEndAnime)
				{
					nowState = 2;
				}
				break;
			case 2:
				if (Input.GetMouseButtonDown(0))
				{
					endAddFriendship();
				}
				break;
			}
		}
	}
}
