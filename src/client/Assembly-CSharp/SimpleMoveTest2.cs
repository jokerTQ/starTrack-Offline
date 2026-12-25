using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

public class SimpleMoveTest2 : MonoBehaviour
{
	public enum MoveType
	{
		Mode_Foward,
		Mode_Back
	}

	private MoveType eMoveType;

	public float moveSpeed = 1f;

	public GameObject goTarget1;

	private Vector3 vPlayerOriginPos;

	public bool bGeneraterefCube;

	private Animator animator;

	public Vector3 RotationLeft = new Vector3(0f, 90f, 0f);

	public Vector3 RotationRight = new Vector3(0f, -90f, 0f);

	public bool bGUIDebug;

	public bool bAutoRotate = true;

	public ThresholdSet PartsThreshold = new ThresholdSet(1f, 5f, 4f);

	private int nParts = 1;

	private int nDecreaseParts;

	private float startTime;

	private float time;

	private float fTimeDuration;

	private Vector3 startPoint;

	private Vector3 endPoint;

	private bool bEnabled;

	public float duration = 50f;

	public bool bRandomDistance;

	public float fRealDistance;

	private bool bIdle;

	private float fIdleStartTime;

	private float fIdleTime;

	public ThresholdSet RandomWaitTimeThreshold = new ThresholdSet(6f, 10f, 7f);

	public void Awake()
	{
	}

	public void Start()
	{
		animator = GetComponentInChildren<Animator>();
		if (PartsThreshold.bRandom)
		{
			PartsThreshold.fValue = Random.Range((int)PartsThreshold.fMin, (int)PartsThreshold.fMax);
		}
		nParts = (int)PartsThreshold.fValue;
		nDecreaseParts = nParts;
		vPlayerOriginPos = base.transform.position;
		GenerateCube(base.transform.position, "PlayerOriginPosCube");
		GetTargetPosAndMove(goTarget1.transform.position, base.transform.position);
	}

	private GameObject GenerateCube(Vector3 tPos, string sName)
	{
		if (bGeneraterefCube)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject.name = sName + nDecreaseParts;
			gameObject.transform.position = new Vector3(tPos.x, tPos.y, tPos.z);
			return gameObject;
		}
		return null;
	}

	private void GetTargetPosAndMove(Vector3 tTargetPos, Vector3 tSelfPos)
	{
		if (bAutoRotate)
		{
			Vector3 forward = tTargetPos - tSelfPos;
			Quaternion rotation = Quaternion.LookRotation(forward);
			base.transform.rotation = rotation;
		}
		float magnitude = (tTargetPos - tSelfPos).magnitude;
		Debug.Log("Sanlilog_FinishTime1~~~~離目標距離:" + magnitude + " 還剩多少次數: " + nDecreaseParts);
		if (magnitude > 0.01f)
		{
			Vector3 vector = (tTargetPos - tSelfPos) / magnitude;
			float max = (fRealDistance = magnitude / (float)nDecreaseParts);
			if (nDecreaseParts > 1 && bRandomDistance)
			{
				fRealDistance = Random.Range(0f, max);
			}
			Vector3 tPos = base.transform.position + vector * fRealDistance;
			GenerateCube(tPos, "refPosCube");
			nDecreaseParts--;
			StartMove(tPos);
		}
	}

	public void StartMove(Vector3 _endPoint)
	{
		startPoint = base.transform.position;
		endPoint = _endPoint;
		duration = (endPoint - startPoint).magnitude / moveSpeed;
		startTime = Time.time;
		if ((bool)animator)
		{
			PlayMoveAnim();
		}
		bEnabled = true;
	}

	public void PlayMoveAnim()
	{
		if (animator.name.Contains("nm"))
		{
			animator.SetTrigger("StartMove");
			animator.SetBool("LoopMove", value: true);
		}
		else
		{
			animator.SetTrigger("Walk");
		}
	}

	public void PlayIdleAnim()
	{
		if (animator.name.Contains("nm"))
		{
			animator.SetBool("LoopMove", value: false);
		}
		else
		{
			animator.SetTrigger("Idle");
		}
	}

	public void Update()
	{
		if (bEnabled)
		{
			time = Time.time - startTime;
			fTimeDuration = time / duration;
			base.transform.position = Vector3.Lerp(startPoint, endPoint, fTimeDuration);
		}
		if (fTimeDuration > 1f && !bIdle)
		{
			fTimeDuration = 0f;
			bEnabled = false;
			bIdle = true;
			fIdleStartTime = Time.time;
			if (RandomWaitTimeThreshold.bRandom)
			{
				RandomWaitTimeThreshold.fValue = Random.Range(RandomWaitTimeThreshold.fMin, RandomWaitTimeThreshold.fMax);
			}
			if ((bool)animator)
			{
				PlayIdleAnim();
			}
			Timing.RunCoroutine(StopAndRemove());
		}
		if (bIdle)
		{
			fIdleTime = Time.time - fIdleStartTime;
		}
	}

	private IEnumerator<float> StopAndRemove()
	{
		Debug.Log("三立log_StopAndRemove1");
		yield return Timing.WaitForSeconds(RandomWaitTimeThreshold.fValue);
		Debug.Log("三立log_StopAndRemove2");
		bIdle = false;
		if (nDecreaseParts >= 1)
		{
			switch (eMoveType)
			{
			case MoveType.Mode_Foward:
				GetTargetPosAndMove(goTarget1.transform.position, base.transform.position);
				break;
			case MoveType.Mode_Back:
				GetTargetPosAndMove(vPlayerOriginPos, base.transform.position);
				break;
			}
		}
		else if (nDecreaseParts == 0)
		{
			if (PartsThreshold.bRandom)
			{
				PartsThreshold.fValue = Random.Range((int)PartsThreshold.fMin, (int)PartsThreshold.fMax);
			}
			nParts = (int)PartsThreshold.fValue;
			nDecreaseParts = nParts;
			switch (eMoveType)
			{
			case MoveType.Mode_Foward:
				eMoveType = MoveType.Mode_Back;
				GetTargetPosAndMove(vPlayerOriginPos, base.transform.position);
				break;
			case MoveType.Mode_Back:
				eMoveType = MoveType.Mode_Foward;
				GetTargetPosAndMove(goTarget1.transform.position, base.transform.position);
				break;
			}
		}
	}

	public void FinishTime()
	{
		bIdle = false;
		if (nDecreaseParts >= 1)
		{
			switch (eMoveType)
			{
			case MoveType.Mode_Foward:
				GetTargetPosAndMove(goTarget1.transform.position, base.transform.position);
				break;
			case MoveType.Mode_Back:
				GetTargetPosAndMove(vPlayerOriginPos, base.transform.position);
				break;
			}
		}
		else if (nDecreaseParts == 0)
		{
			if (PartsThreshold.bRandom)
			{
				PartsThreshold.fValue = Random.Range((int)PartsThreshold.fMin, (int)PartsThreshold.fMax);
			}
			nParts = (int)PartsThreshold.fValue;
			nDecreaseParts = nParts;
			switch (eMoveType)
			{
			case MoveType.Mode_Foward:
				eMoveType = MoveType.Mode_Back;
				GetTargetPosAndMove(vPlayerOriginPos, base.transform.position);
				break;
			case MoveType.Mode_Back:
				eMoveType = MoveType.Mode_Foward;
				GetTargetPosAndMove(goTarget1.transform.position, base.transform.position);
				break;
			}
		}
	}

	private void OnGUI()
	{
		if (bGUIDebug)
		{
			GUILayout.Label("移動中: " + bEnabled);
			GUILayout.Label("待機中: " + fIdleTime);
			if (bEnabled)
			{
				GUILayout.Label(Time.time.ToString());
				GUILayout.Label(fTimeDuration.ToString());
				GUILayout.Label(time.ToString());
			}
		}
	}
}
