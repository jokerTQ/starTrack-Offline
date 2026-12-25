using System.Collections.Generic;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class InputBlocker : MonoBehaviour
	{
		public List<UITweener> exceptUITweeners = new List<UITweener>();

		public List<UITweener> uiTweeners = new List<UITweener>();

		private int tweenIndex;

		private int camIndex;

		private bool needBlockInput;

		private float stopTimer;

		private bool haveShowedDebugInfo;

		private static LayerMask[] oriLayerMasks;

		private static UICamera[] uiCams;

		private static InputBlocker curWorkingBlocker;

		private static bool haveForceDisableInput;

		public static UICamera[] UICameras
		{
			get
			{
				if (uiCams == null)
				{
					FindUICameras();
				}
				return uiCams;
			}
		}

		public static void FindUICameras()
		{
			if (uiCams != null)
			{
				return;
			}
			List<UICamera> list = new List<UICamera>();
			List<LayerMask> list2 = new List<LayerMask>();
			GameObject gameObject = null;
			BetterList<UICamera> list3 = UICamera.list;
			for (int i = 0; i < list3.size; i++)
			{
				gameObject = list3[i].gameObject;
				if (gameObject.layer == 8 || (gameObject.layer == 5 && gameObject.name == "ForeNGUICamera") || (gameObject.layer == 9 && gameObject.name == "TopNGUICamera"))
				{
					list.Add(list3[i]);
					list2.Add(list3[i].eventReceiverMask);
				}
			}
			if (list.Count == 0)
			{
				Log.Warn("uiCamList.Count == 0");
			}
			uiCams = list.ToArray();
			oriLayerMasks = list2.ToArray();
		}

		public static void ForceDisableInput()
		{
			if (!haveForceDisableInput)
			{
				FindUICameras();
				for (int i = 0; i < uiCams.Length; i++)
				{
					uiCams[i].eventReceiverMask = 0;
				}
				haveForceDisableInput = true;
			}
		}

		public static void ForceEnableInput()
		{
			if (haveForceDisableInput)
			{
				FindUICameras();
				for (int i = 0; i < uiCams.Length; i++)
				{
					uiCams[i].eventReceiverMask = oriLayerMasks[i];
				}
				haveForceDisableInput = false;
			}
		}

		private void Awake()
		{
			FindUICameras();
		}

		private void OnDisable()
		{
			if (!haveForceDisableInput)
			{
				stopTimer = 0f;
				RecoverCameraInput();
			}
		}

		private void Update()
		{
			if (haveForceDisableInput || (curWorkingBlocker != null && curWorkingBlocker != this))
			{
				return;
			}
			needBlockInput = false;
			for (tweenIndex = 0; tweenIndex < uiTweeners.Count; tweenIndex++)
			{
				if (uiTweeners[tweenIndex] != null && uiTweeners[tweenIndex].enabled && uiTweeners[tweenIndex].gameObject.activeInHierarchy)
				{
					needBlockInput = true;
					break;
				}
			}
			if (needBlockInput)
			{
				stopTimer += Time.deltaTime;
				if (stopTimer > 15f)
				{
					if (haveShowedDebugInfo)
					{
						return;
					}
					haveShowedDebugInfo = true;
					if (tweenIndex < uiTweeners.Count)
					{
						if (uiTweeners[tweenIndex].transform.parent != null)
						{
							Log.Warn($"{base.gameObject.name} -- uiTweener at {uiTweeners[tweenIndex].transform.parent.gameObject.name}/{uiTweeners[tweenIndex].name} ");
						}
						else
						{
							Log.Warn($"{base.gameObject.name} -- uiTweener at {uiTweeners[tweenIndex].name} ");
						}
					}
					RecoverCameraInput();
				}
				else
				{
					curWorkingBlocker = this;
					for (camIndex = 0; camIndex < uiCams.Length; camIndex++)
					{
						uiCams[camIndex].eventReceiverMask = 0;
					}
				}
			}
			else
			{
				stopTimer = 0f;
				haveShowedDebugInfo = false;
				RecoverCameraInput();
			}
		}

		private void RecoverCameraInput()
		{
			if (curWorkingBlocker == this)
			{
				for (camIndex = 0; camIndex < uiCams.Length; camIndex++)
				{
					uiCams[camIndex].eventReceiverMask = oriLayerMasks[camIndex];
				}
				curWorkingBlocker = null;
			}
		}
	}
}
