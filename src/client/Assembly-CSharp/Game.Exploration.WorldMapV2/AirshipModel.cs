using UnityEngine;

namespace Game.Exploration.WorldMapV2
{
	public class AirshipModel : MonoBehaviour
	{
		public GameObject startflyFxObj;

		public GameObject stopFlyFxObj;

		public Collider savingAreaCollider;

		private Transform myTransf;

		private float curRotValue;

		private float oriRotValue;

		private Quaternion oriRot;

		private float rotValue = 30f;

		private bool isTurningRight;

		private bool isTurningLeft;

		private bool isIdle;

		private float curUpDownValue;

		private float curRecoverUpDownValue;

		private float curUpDownDeltaValue;

		private float maxUpDownDis = 0.1f;

		private bool isInSavingArea = true;

		public bool IsIdle => isIdle;

		public bool IsInSavingArea => isInSavingArea;

		private void Awake()
		{
			myTransf = base.transform;
			oriRot = myTransf.localRotation;
			oriRotValue = oriRot.eulerAngles.x;
		}

		private void Update()
		{
			if (isTurningRight)
			{
				UpdateTurnRight();
				isTurningRight = false;
				return;
			}
			if (isTurningLeft)
			{
				UpdateTurnLeft();
				isTurningLeft = false;
				return;
			}
			UpdateToNormal();
			if (isIdle)
			{
				UpdateIdle();
			}
			else
			{
				RecoverIdle();
			}
		}

		private void OnTriggerStay()
		{
			isInSavingArea = false;
		}

		private void OnTriggerExit()
		{
			isInSavingArea = true;
		}

		public void Idle()
		{
			isIdle = true;
		}

		public void StopIdle()
		{
			isIdle = false;
		}

		public void TurnLeft()
		{
			isTurningLeft = true;
		}

		public void TurnRight()
		{
			isTurningRight = true;
		}

		public void EnableStartFlyFx(bool enableState)
		{
			startflyFxObj.SetGoActive(enableState);
			stopFlyFxObj.SetGoActive(bActive: true);
		}

		public void EnableStopFlyFx(bool enableState)
		{
			stopFlyFxObj.SetGoActive(enableState);
		}

		public void EnableCheckSavingArea(bool enableState)
		{
			savingAreaCollider.enabled = enableState;
		}

		private void UpdateTurnLeft()
		{
			curRotValue += rotValue * Time.deltaTime;
			if (curRotValue > rotValue)
			{
				curRotValue = rotValue;
			}
			myTransf.localRotation = Quaternion.Euler(oriRotValue + curRotValue, 0f, 0f);
		}

		private void UpdateTurnRight()
		{
			curRotValue -= rotValue * Time.deltaTime;
			if (curRotValue < 0f - rotValue)
			{
				curRotValue = 0f - rotValue;
			}
			myTransf.localRotation = Quaternion.Euler(oriRotValue + curRotValue, 0f, 0f);
		}

		private void UpdateToNormal()
		{
			if (curRotValue > 0f)
			{
				curRotValue -= rotValue * Time.deltaTime;
				if (curRotValue < 0f)
				{
					curRotValue = 0f;
				}
			}
			else
			{
				curRotValue += rotValue * Time.deltaTime;
				if (curRotValue > 0f)
				{
					curRotValue = 0f;
				}
			}
			if (curRotValue != 0f)
			{
				myTransf.localRotation = Quaternion.Euler(oriRotValue + curRotValue, 0f, 0f);
			}
			else
			{
				myTransf.localRotation = oriRot;
			}
		}

		private void UpdateIdle()
		{
			curRecoverUpDownValue = 0f;
			curUpDownDeltaValue = maxUpDownDis * Time.deltaTime;
			curUpDownValue += curUpDownDeltaValue;
			if (Mathf.Abs(curUpDownValue) - Mathf.Abs(maxUpDownDis) > 0f)
			{
				curUpDownValue = maxUpDownDis;
				maxUpDownDis *= -1f;
			}
			myTransf.localPosition += Vector3.up * curUpDownDeltaValue;
		}

		private void RecoverIdle()
		{
			if (Mathf.Abs(curUpDownValue) - Mathf.Abs(curRecoverUpDownValue) > 0f)
			{
				curUpDownDeltaValue = Time.deltaTime * (0f - Mathf.Sign(curUpDownValue)) * 0.2f;
				curRecoverUpDownValue += curUpDownDeltaValue;
				myTransf.localPosition += Vector3.up * curUpDownDeltaValue;
			}
		}
	}
}
