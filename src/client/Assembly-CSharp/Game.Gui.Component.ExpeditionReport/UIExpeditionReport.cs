using System;
using Game.Player.Expedition;
using UnityEngine;

namespace Game.Gui.Component.ExpeditionReport
{
	public class UIExpeditionReport : MonoBehaviour
	{
		private Action onFinishExpeditionReportCB;

		[SerializeField]
		protected UIWidget uiWidget;

		[SerializeField]
		protected UITweener[] showTweeners;

		[SerializeField]
		protected UIExpeditClickTip uiClickTip;

		[SerializeField]
		protected UIExpeditReportBook uiReportBook;

		[SerializeField]
		protected UIExpeditItemsView uiExpeditItemsView;

		[SerializeField]
		protected UISprite bgSprite;

		private bool haveShowed;

		private bool isHiding;

		private bool haveInit;

		public bool IsHiding => isHiding;

		private void Awake()
		{
			Hide();
		}

		public void Show()
		{
			if (isHiding)
			{
				base.gameObject.SetGoActive(bActive: true);
				for (int i = 0; i < showTweeners.Length; i++)
				{
					showTweeners[i].PlayForward();
				}
				bgSprite.enabled = true;
				uiReportBook.Show();
				isHiding = false;
			}
		}

		public void Hide()
		{
			if (!isHiding)
			{
				for (int i = 0; i < showTweeners.Length; i++)
				{
					showTweeners[i].ResetToBeginning();
				}
				bgSprite.enabled = false;
				base.gameObject.SetGoActive(bActive: false);
				isHiding = true;
			}
		}

		public void SetContent(ExpeditionGetEventArgs expeditionArgs)
		{
			Init();
			uiReportBook.SetContent(expeditionArgs);
			uiExpeditItemsView.SetContent(expeditionArgs);
			Show();
		}

		public void AddOnFinishExpeditionReportCB(Action callback)
		{
			onFinishExpeditionReportCB = (Action)Delegate.Combine(onFinishExpeditionReportCB, callback);
		}

		private void OnClick()
		{
			if (!haveShowed)
			{
				return;
			}
			if (!uiReportBook.IsHiding)
			{
				uiReportBook.Hide();
				uiExpeditItemsView.Show();
			}
			else if (!uiExpeditItemsView.IsHiding)
			{
				uiExpeditItemsView.Hide();
				uiClickTip.Hide();
				if (onFinishExpeditionReportCB != null)
				{
					onFinishExpeditionReportCB();
					onFinishExpeditionReportCB = null;
				}
				Hide();
			}
		}

		private void Init()
		{
			if (!haveInit)
			{
				haveInit = true;
				uiWidget.alpha = 1f;
				uiClickTip.Init();
				uiReportBook.Init();
				uiExpeditItemsView.Init();
				if (showTweeners.Length > 0)
				{
					EventDelegate.Add(showTweeners[0].onFinished, CbShowed);
				}
			}
		}

		private void CbShowed()
		{
			haveShowed = true;
			uiClickTip.Show();
		}
	}
}
