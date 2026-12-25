using Game.Core.Common;
using Game.Player.Airship;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin
{
	public class UICabinBase : MonoBehaviour
	{
		public const string AIRSHIP_CAMERA_ENABLE_LAYER = "System";

		[SerializeField]
		protected UITweener showTweener;

		[SerializeField]
		protected UITweener hideTweener;

		protected bool isHideing = true;

		private bool haveTriggerRemoveCabinMode;

		public bool IsHiding => isHideing;

		public bool HaveTriggerRemoveCabinMode
		{
			get
			{
				return haveTriggerRemoveCabinMode;
			}
			set
			{
				haveTriggerRemoveCabinMode = value;
			}
		}

		public bool IsTweenMoving
		{
			get
			{
				if (showTweener != null && showTweener.enabled)
				{
					return true;
				}
				if (hideTweener != null && hideTweener.enabled)
				{
					return true;
				}
				return false;
			}
		}

		public static void DisableAirShipCamera()
		{
			UICamera uICamera = FindAirShipCamera();
			if (uICamera != null)
			{
				uICamera.eventReceiverMask = 0;
			}
			else
			{
				Log.Warn("airShipCamera = null");
			}
		}

		public static void EnableAirShipCamera()
		{
			UICamera uICamera = FindAirShipCamera();
			if (uICamera != null)
			{
				uICamera.eventReceiverMask = (1 << LayerMask.NameToLayer("System")) | (1 << LayerMask.NameToLayer("Default"));
			}
		}

		private static UICamera FindAirShipCamera()
		{
			if (SingletonBase<PlayerAirship>.Instance.currentAirship != null)
			{
				return SingletonBase<PlayerAirship>.Instance.currentAirship.ArishipUICamera;
			}
			return null;
		}

		public virtual void InitContent()
		{
		}

		public virtual void ClearContent()
		{
		}

		public virtual void DoShow()
		{
			if (hideTweener == null)
			{
				Log.Warn("showTweener == null at Show()");
			}
			else if (isHideing)
			{
				showTweener.PlayForward();
				isHideing = false;
			}
		}

		public void Hide()
		{
			DoHide();
		}

		public virtual bool DoHide()
		{
			if (hideTweener == null)
			{
				Log.Warn("hideTweener == null at Hide()");
				return false;
			}
			if (!isHideing)
			{
				hideTweener.PlayForward();
				isHideing = true;
			}
			return true;
		}
	}
}
