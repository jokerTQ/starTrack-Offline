#define LOG_DEBUG
using System;
using System.Collections.Generic;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.AirshipSimulation
{
	public class CabinWalker : MonoBehaviour
	{
		private enum MoveType
		{
			Mode_Foward,
			Mode_Back
		}

		[Serializable]
		public class ValueSetting
		{
			[SerializeField]
			public float curValue = 4f;

			[SerializeField]
			public bool bRandom;

			[SerializeField]
			public float minValue = 1f;

			[SerializeField]
			public float maxValue = 5f;

			public ValueSetting(float minValue = 1f, float maxValue = 5f, float curValue = 4f)
			{
				this.minValue = minValue;
				this.maxValue = maxValue;
				this.curValue = curValue;
			}
		}

		[SerializeField]
		private ValueSetting idleSetting = new ValueSetting(1f, 5f, 4f);

		[SerializeField]
		private ValueSetting idleTimeSetting = new ValueSetting(6f, 10f, 7f);

		[SerializeField]
		private Transform targetTransf;

		[SerializeField]
		private float moveSpeed = 1f;

		[SerializeField]
		private bool bDebugMode;

		[SerializeField]
		private bool isUsingRandomIdle;

		private MoveType curMoveType;

		private int targetIdleTimes;

		private int curIdleTimes;

		private Vector3 walkStartPos;

		private Vector3 walkEndPos;

		private Vector3 curWalkStartPos;

		private Vector3 curWalkEndPos;

		private float curWalkTargetDis;

		private bool isWalking;

		private bool isIdling;

		private bool bFaceDir = true;

		private float curIdleDuration;

		private float idleStartTimer;

		private float walkStartTime;

		private float walkPassedTimes;

		private float normalizedWalkTime;

		private float totalWalkPassedTime;

		private Animator walkerAnimator;

		private GameObject curWalkerObj;

		private GameObject oriWalkerObj;

		private Transform myTransf;

		private Vector3 oriLocalStartPos = Vector3.zero;

		private int roleModelGroupID;

		private float nextCheckingTime;

		public float CurIdleDuration => curIdleDuration;

		public float TotalWalkPassedTime => totalWalkPassedTime;

		public int CurRoleModelGroupID
		{
			get
			{
				return roleModelGroupID;
			}
			set
			{
				roleModelGroupID = value;
			}
		}

		private void OnDisable()
		{
			Timing.KillCoroutines(GetInstanceID());
		}

		private void OnEnable()
		{
			if (idleSetting.bRandom)
			{
				idleSetting.curValue = UnityEngine.Random.Range((int)idleSetting.minValue, (int)idleSetting.maxValue);
			}
			if (walkerAnimator == null)
			{
				base.enabled = false;
			}
			else
			{
				StartWalk();
			}
		}

		private void Awake()
		{
			if (myTransf == null)
			{
				myTransf = base.transform;
			}
			if (walkerAnimator == null)
			{
				walkerAnimator = GetComponentInChildren<Animator>();
			}
			if (oriWalkerObj == null)
			{
				oriWalkerObj = walkerAnimator.gameObject;
				curWalkerObj = oriWalkerObj;
			}
			oriLocalStartPos = myTransf.localPosition;
		}

		private void Update()
		{
			if (targetTransf == null)
			{
				return;
			}
			if (isWalking)
			{
				walkPassedTimes = Time.time - walkStartTime;
				normalizedWalkTime = walkPassedTimes / totalWalkPassedTime;
				myTransf.position = Vector3.Lerp(curWalkStartPos, curWalkEndPos, normalizedWalkTime);
				if (Time.time > nextCheckingTime)
				{
					AnimatorStateInfo currentAnimatorStateInfo = walkerAnimator.GetCurrentAnimatorStateInfo(0);
					int num = Animator.StringToHash(WalkerState.WALK);
					if (currentAnimatorStateInfo.nameHash != num)
					{
						PlayMoveAnim();
					}
					nextCheckingTime = Time.time + 2f;
				}
			}
			if (normalizedWalkTime > 1f && !isIdling)
			{
				normalizedWalkTime = 0f;
				isWalking = false;
				isIdling = true;
				idleStartTimer = Time.time;
				if (idleTimeSetting.bRandom)
				{
					idleTimeSetting.curValue = UnityEngine.Random.Range(idleTimeSetting.minValue, idleTimeSetting.maxValue);
				}
				PlayIdleAnim();
				Timing.RunCoroutine(WaitIdleThenMove(), GetInstanceID());
			}
			if (bDebugMode && isIdling)
			{
				curIdleDuration = Time.time - idleStartTimer;
			}
		}

		public void StartWalk()
		{
			base.enabled = true;
			isIdling = false;
			walkerAnimator.logWarnings = false;
			targetIdleTimes = (int)idleSetting.curValue;
			curIdleTimes = targetIdleTimes;
			if (myTransf == null)
			{
				myTransf = base.transform;
			}
			myTransf.localPosition = oriLocalStartPos;
			walkStartPos = myTransf.position;
			if (targetTransf != null)
			{
				walkEndPos = targetTransf.position;
				SetIdlePosThenStartMove(walkEndPos, walkStartPos);
			}
		}

		public void SetOriWalker()
		{
			if (oriWalkerObj == null)
			{
				Log.Warn("oriWalkerObj == null");
			}
			else
			{
				SetNewWalker(oriWalkerObj);
			}
		}

		public void SetNewWalker(GameObject newWalkerObj)
		{
			if (newWalkerObj == null)
			{
				Log.Warn("newWalkerObj == null");
				return;
			}
			if (newWalkerObj != oriWalkerObj && oriWalkerObj.activeSelf)
			{
				oriWalkerObj.SetGoActive(bActive: false);
			}
			if (curWalkerObj != null && curWalkerObj != oriWalkerObj)
			{
				UnityEngine.Object.Destroy(curWalkerObj);
			}
			curWalkerObj = newWalkerObj;
			walkerAnimator = curWalkerObj.GetComponent<Animator>();
			curWalkerObj.transform.SetParent(myTransf, worldPositionStays: false);
			curWalkerObj.transform.localPosition = Vector3.zero;
			curWalkerObj.transform.localRotation = Quaternion.identity;
			curWalkerObj.SetGoActive(bActive: true);
		}

		private IEnumerator<float> WaitIdleThenMove()
		{
			yield return Timing.WaitForSeconds(idleTimeSetting.curValue);
			isIdling = false;
			if (curIdleTimes >= 1)
			{
				switch (curMoveType)
				{
				case MoveType.Mode_Foward:
					SetIdlePosThenStartMove(walkEndPos, myTransf.position);
					break;
				case MoveType.Mode_Back:
					SetIdlePosThenStartMove(walkStartPos, myTransf.position);
					break;
				}
			}
			else if (curIdleTimes <= 0)
			{
				if (idleSetting.bRandom)
				{
					idleSetting.curValue = UnityEngine.Random.Range((int)idleSetting.minValue, (int)idleSetting.maxValue);
				}
				targetIdleTimes = (int)idleSetting.curValue;
				curIdleTimes = targetIdleTimes;
				switch (curMoveType)
				{
				case MoveType.Mode_Foward:
					curMoveType = MoveType.Mode_Back;
					SetIdlePosThenStartMove(walkStartPos, myTransf.position);
					break;
				case MoveType.Mode_Back:
					curMoveType = MoveType.Mode_Foward;
					SetIdlePosThenStartMove(walkEndPos, myTransf.position);
					break;
				}
			}
		}

		private void CreateDebugCube(Vector3 pos, string name)
		{
		}

		private void SetIdlePosThenStartMove(Vector3 finalEndPos, Vector3 startPos)
		{
			curWalkStartPos = startPos;
			Vector3 vector = finalEndPos - curWalkStartPos;
			if (vector == Vector3.zero)
			{
				return;
			}
			if (bFaceDir)
			{
				myTransf.rotation = Quaternion.LookRotation(vector);
			}
			float magnitude = vector.magnitude;
			if (bDebugMode)
			{
				Log.Debug($"Total walk distance : {magnitude}. idleTimes : {curIdleTimes}");
			}
			if (magnitude > 0.01f)
			{
				vector /= magnitude;
				if (curIdleTimes == 0)
				{
					curIdleTimes = 1;
				}
				curWalkTargetDis = magnitude / (float)curIdleTimes;
				if (curIdleTimes > 1 && isUsingRandomIdle)
				{
					curWalkTargetDis = UnityEngine.Random.Range(0f, curWalkTargetDis);
				}
				curWalkEndPos = myTransf.position + vector * curWalkTargetDis;
				curIdleTimes--;
				curWalkStartPos = myTransf.position;
				totalWalkPassedTime = curWalkTargetDis / moveSpeed;
				walkStartTime = Time.time;
				PlayMoveAnim();
				isWalking = true;
			}
		}

		private void PlayMoveAnim()
		{
			if (!(walkerAnimator == null))
			{
				walkerAnimator.SetTrigger("Walk");
			}
		}

		private void PlayIdleAnim()
		{
			if (!(walkerAnimator == null))
			{
				walkerAnimator.SetTrigger("Idle");
			}
		}
	}
}
