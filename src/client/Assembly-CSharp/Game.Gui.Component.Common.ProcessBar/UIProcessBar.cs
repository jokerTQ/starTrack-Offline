using System;
using Game.Gui.Component.Cabin;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Common.ProcessBar
{
	public class UIProcessBar : MonoBehaviour
	{
		public delegate void ProcessDoneCB();

		private ProcessDoneCB processDoneCB;

		[SerializeField]
		private UILabel timeLeftLabel;

		[SerializeField]
		private UILabel percentLabel;

		[SerializeField]
		private UISprite processBarSprite;

		private float totalBarLength;

		private float totalSecondsLeft;

		private float lastSecondsLeft;

		private float curSecondsLeft;

		private float endTimeSec;

		private int lastPercent;

		private float curPercent;

		public float CurPercent => curPercent;

		private void Update()
		{
			if (base.gameObject.activeInHierarchy)
			{
				UpdateValue();
			}
		}

		public void SetValue(float secondsLeft, float totalSeconds)
		{
			if (totalSeconds > 0f)
			{
				totalSecondsLeft = totalSeconds;
			}
			else
			{
				totalSecondsLeft = 1f;
				Log.Warn("totalSeconds <= 0 " + totalSeconds);
			}
			if (secondsLeft > totalSeconds)
			{
				Log.Warn($"secondsLeft > totalSeconds {secondsLeft} > {totalSeconds}");
				totalSeconds = secondsLeft;
			}
			endTimeSec = Time.realtimeSinceStartup + secondsLeft;
			lastSecondsLeft = secondsLeft;
			if (timeLeftLabel != null)
			{
				timeLeftLabel.text = UICabinUtil.GetTimeStringFromSeconds((int)secondsLeft);
			}
			if (percentLabel != null)
			{
				percentLabel.text = "0%";
			}
			curPercent = 0f;
			lastPercent = 0;
			if (totalBarLength == 0f)
			{
				totalBarLength = processBarSprite.width;
			}
			processBarSprite.width = processBarSprite.minWidth;
		}

		public void UpdateValue()
		{
			if (totalSecondsLeft == 0f)
			{
				return;
			}
			curSecondsLeft = endTimeSec - Time.realtimeSinceStartup;
			if (curSecondsLeft < 0f)
			{
				curSecondsLeft = 0f;
			}
			curPercent = 1f - curSecondsLeft / totalSecondsLeft;
			if (curPercent < 0.01f)
			{
				processBarSprite.enabled = false;
			}
			else
			{
				processBarSprite.enabled = true;
				processBarSprite.width = (int)(totalBarLength * curPercent);
			}
			if (percentLabel != null && lastPercent != (int)(curPercent * 100f))
			{
				lastPercent = (int)(curPercent * 100f);
				percentLabel.text = lastPercent + "%";
			}
			if (lastSecondsLeft - curSecondsLeft > 1f || (curSecondsLeft == 0f && lastSecondsLeft != 0f))
			{
				lastSecondsLeft = curSecondsLeft;
				if (timeLeftLabel != null)
				{
					timeLeftLabel.text = UICabinUtil.GetTimeStringFromSeconds((int)curSecondsLeft);
				}
				if (curSecondsLeft == 0f && processDoneCB != null)
				{
					processDoneCB();
				}
			}
		}

		public void SetEnableState(bool enableState)
		{
			if (!enableState)
			{
				SetColor(Color.gray);
				if (totalBarLength == 0f)
				{
					totalBarLength = processBarSprite.width;
				}
				processBarSprite.width = (int)totalBarLength;
			}
			else
			{
				SetColor(Color.white);
			}
		}

		public void AddProcessDoneCB(ProcessDoneCB callback)
		{
			processDoneCB = (ProcessDoneCB)Delegate.Combine(processDoneCB, callback);
		}

		private void SetColor(Color color)
		{
			processBarSprite.color = color;
			if (timeLeftLabel != null)
			{
				timeLeftLabel.color = color;
			}
			if (percentLabel != null)
			{
				percentLabel.color = color;
			}
		}
	}
}
