using System;
using UnityEngine;

namespace Game.Exploration.WorldMapV2
{
	public class AirshipCtr : MonoBehaviour
	{
		public delegate void OnAirshipReadyToFly();

		private OnAirshipReadyToFly onAirshipReadyToFlyCB;

		public AirshipFlyTarget flyTarget;

		public AirshipModel airship;

		public float speed;

		public float torque;

		public float lowestHeight;

		public float maxPullUpAngle = 30f;

		private Transform target;

		private Transform myTrans;

		private float curSpeed;

		private float minSpeed = 2f;

		private float torquePercent = 1f;

		private bool isTurnRight;

		private Vector3 myWorldPos;

		private Vector3 targetWorldPos;

		private Vector3 myForward3DVec;

		private Vector3 target3DDir;

		private Vector3 curRotEuler;

		private Vector2 my2DPos;

		private Vector2 target2DPos;

		private Vector2 target2DDir;

		private Vector2 forward2DDir;

		private float dotValue;

		private float dis2D;

		private float arrived2DDis = 2f;

		private bool isInTrigger;

		private float curMaxPullUpAngle = 30f;

		private float curPullUpAngle;

		private float lastPullUpAngle;

		private float pullDownPercent;

		private bool isArrivedTarget;

		private float startReadyTimer;

		private bool needStopping;

		public Transform MyTrans
		{
			get
			{
				if (myTrans == null)
				{
					myTrans = base.transform;
				}
				return myTrans;
			}
		}

		public bool IsReadyToFly => !airship.IsIdle;

		public bool IsArrivedTarget => isArrivedTarget && curSpeed == 0f && !needStopping;

		private void Awake()
		{
			myTrans = base.transform;
			airship.EnableStartFlyFx(enableState: false);
			airship.EnableCheckSavingArea(enableState: true);
		}

		private void Update()
		{
			if (target == null)
			{
				target = flyTarget.MyTransf;
				return;
			}
			myWorldPos = myTrans.position;
			targetWorldPos = target.position;
			myForward3DVec = myTrans.right;
			target3DDir = target.position - myTrans.position;
			my2DPos = new Vector2(myWorldPos.x, myWorldPos.z);
			target2DPos = new Vector2(targetWorldPos.x, targetWorldPos.z);
			if (needStopping)
			{
				if (curSpeed > 0f)
				{
					curSpeed -= speed * Time.deltaTime * 2f;
					if (curSpeed < 0f)
					{
						curSpeed = 0f;
					}
					myTrans.position += myForward3DVec * curSpeed * Time.deltaTime;
				}
				// Reaching lowestHeight is enough to finish the arrival. A marker-only story point
				// (world_event action_time=1) can keep AirshipModel.IsInSavingArea false forever
				// because its trigger volume never lets the ship exit; the old condition
				// (!IsInSavingArea || y < lowestHeight) then lifted the ship every frame and
				// onAirshipReadyToFlyCB never fired (reports/CLIENT_KNOWN_ISSUES.md, quest 868).
				else if (myTrans.position.y < lowestHeight)
				{
					if (lowestHeight - myTrans.position.y > 1f)
					{
						myTrans.position += Vector3.up * Time.deltaTime * 2f;
					}
					else
					{
						myTrans.position += Vector3.up * Time.deltaTime;
					}
				}
				else
				{
					needStopping = false;
					if (onAirshipReadyToFlyCB != null)
					{
						onAirshipReadyToFlyCB();
						onAirshipReadyToFlyCB = null;
					}
				}
				RecoverPullupAngle(0.5f);
				UpdatePitch();
				return;
			}
			dis2D = (target2DPos - my2DPos).magnitude;
			isArrivedTarget = dis2D < arrived2DDis;
			if (isArrivedTarget)
			{
				airship.Idle();
				airship.EnableStartFlyFx(enableState: false);
				needStopping = true;
				startReadyTimer = 0f;
				return;
			}
			if (startReadyTimer < 0.25f)
			{
				if (airship.IsInSavingArea && myTrans.position.y >= lowestHeight)
				{
					airship.StopIdle();
					airship.EnableStartFlyFx(enableState: true);
				}
				else
				{
					airship.EnableStartFlyFx(enableState: false);
					myTrans.position += Vector3.up * 3f * Time.deltaTime;
					UpdateTurnDirection(enableModelTurn: false);
				}
				startReadyTimer += Time.deltaTime;
				return;
			}
			minSpeed = 5f;
			UpdateTurnDirection(enableModelTurn: true);
			if (dis2D < speed * 0.5f || (dis2D < 20f && dotValue < 0.7f))
			{
				curSpeed -= speed * Time.deltaTime * 0.5f;
				if (curSpeed <= minSpeed)
				{
					curSpeed = minSpeed;
					torquePercent = 1f;
				}
			}
			else if (curSpeed < speed)
			{
				curSpeed += speed * Time.deltaTime * 0.5f;
				if (curSpeed > speed)
				{
					curSpeed = speed;
					torquePercent = 0.8f;
				}
			}
			if (isInTrigger)
			{
				curPullUpAngle += curMaxPullUpAngle * Time.deltaTime;
				if (curPullUpAngle > curMaxPullUpAngle)
				{
					curPullUpAngle = curMaxPullUpAngle;
				}
			}
			else if (myWorldPos.y - lowestHeight > 0.1f)
			{
				curPullUpAngle -= curMaxPullUpAngle * Time.deltaTime * pullDownPercent;
				if (curPullUpAngle < 0f - curMaxPullUpAngle)
				{
					curPullUpAngle = 0f - curMaxPullUpAngle;
				}
				pullDownPercent += Time.deltaTime;
				if (pullDownPercent > 1f)
				{
					pullDownPercent = 1f;
				}
			}
			else
			{
				RecoverPullupAngle(1f);
			}
			UpdatePitch();
			myTrans.position += myForward3DVec * curSpeed * Time.deltaTime;
		}

		private void OnTriggerStay()
		{
			isInTrigger = true;
			pullDownPercent = 0f;
		}

		private void OnTriggerExit()
		{
			isInTrigger = false;
		}

		public void Reset()
		{
			isInTrigger = false;
			curSpeed = 0f;
			curPullUpAngle = 0f;
			pullDownPercent = 0f;
			if (myTrans == null)
			{
				myTrans = base.transform;
			}
			myTrans.rotation = Quaternion.identity;
		}

		public void AddOnAirshipReadyToFlyCB(OnAirshipReadyToFly callback)
		{
			onAirshipReadyToFlyCB = (OnAirshipReadyToFly)Delegate.Combine(onAirshipReadyToFlyCB, callback);
		}

		private void UpdatePitch()
		{
			if (lastPullUpAngle != curPullUpAngle)
			{
				lastPullUpAngle = curPullUpAngle;
				curRotEuler = myTrans.localRotation.eulerAngles;
				myTrans.localRotation = Quaternion.Euler(curRotEuler.x, curRotEuler.y, curPullUpAngle);
			}
		}

		private void UpdateTurnDirection(bool enableModelTurn)
		{
			target2DDir = (target2DPos - my2DPos).normalized;
			isTurnRight = Vector3.Dot(-myTrans.forward, target3DDir) > 0f;
			forward2DDir = new Vector2(myForward3DVec.x, myForward3DVec.z).normalized;
			dotValue = Vector3.Dot(forward2DDir, target2DDir);
			if (!(dotValue < 0.99f))
			{
				return;
			}
			if (isTurnRight)
			{
				myTrans.RotateAround(myWorldPos, Vector3.up, torque * Time.deltaTime * torquePercent);
				if (enableModelTurn)
				{
					airship.TurnRight();
				}
			}
			else
			{
				myTrans.RotateAround(myWorldPos, Vector3.up, (0f - torque) * Time.deltaTime * torquePercent);
				if (enableModelTurn)
				{
					airship.TurnLeft();
				}
			}
			if (dis2D < minSpeed * 2f)
			{
				minSpeed = dis2D * 0.5f;
			}
		}

		private void RecoverPullupAngle(float speedPercent)
		{
			if (curPullUpAngle > 0f)
			{
				curPullUpAngle -= curMaxPullUpAngle * Time.deltaTime * speedPercent;
				if (curPullUpAngle < 0f)
				{
					curPullUpAngle = 0f;
				}
			}
			else if (curPullUpAngle < 0f)
			{
				curPullUpAngle += curMaxPullUpAngle * Time.deltaTime * speedPercent;
				if (curPullUpAngle > 0f)
				{
					curPullUpAngle = 0f;
				}
			}
		}
	}
}
