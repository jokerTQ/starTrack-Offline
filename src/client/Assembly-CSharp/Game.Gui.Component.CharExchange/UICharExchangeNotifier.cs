using Game.Common;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.CharExchange
{
	public class UICharExchangeNotifier : MonoBehaviour
	{
		[SerializeField]
		private UILabel mName;

		[SerializeField]
		private UISprite mIcon;

		[SerializeField]
		private UIPlayTween mTween;

		[SerializeField]
		private GameObject mBtnNext;

		[SerializeField]
		private GameObject mBoxCollider;

		public void Init(string strRoleName, int iRoleAvgHead)
		{
			mName.text = string.Format(CommonUtil.GetText(2000301), strRoleName);
			AtlasUtil.LoadAtlas(iRoleAvgHead, mIcon, LoadAtlasOptions.None, SpriteNotifyFinish);
			mBtnNext.SetGoActive(bActive: false);
			mBoxCollider.SetGoActive(bActive: true);
		}

		private void TweenPlay()
		{
			mTween.Play(forward: true);
		}

		private void SpriteNotifyFinish(UISprite uiSprite)
		{
			uiSprite.MakePixelPerfect();
			mIcon.gameObject.transform.localScale = new Vector2(0.5f, 0.5f);
			EventDelegate.Add(mTween.onFinished, onFinish_Anime, oneShot: true);
			base.gameObject.SetGoActive(bActive: true);
			TweenPlay();
		}

		private void onFinish_Anime()
		{
			mBtnNext.SetGoActive(bActive: true);
			mBoxCollider.SetGoActive(bActive: false);
		}
	}
}
