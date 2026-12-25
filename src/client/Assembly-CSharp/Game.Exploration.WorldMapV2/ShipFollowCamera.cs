using System;
using Game.Core.Common;
using UnityEngine;

namespace Game.Exploration.WorldMapV2
{
	public class ShipFollowCamera : MonoBehaviour
	{
		public delegate void OnStartingPerformFinishedCB();

		private OnStartingPerformFinishedCB onStartingPerformFinishedCB;

		[SerializeField]
		private Transform _airShipTransf;

		[SerializeField]
		private Transform _mainTransf;

		[SerializeField]
		private Transform _targetTransform;

		[SerializeField]
		private Camera airshipCam;

		[SerializeField]
		private float minZPos = -31f;

		[SerializeField]
		private float maxEulerX = 51f;

		[SerializeField]
		private Vector2 groundRange = new Vector2(56f, 31f);

		[SerializeField]
		private Vector2 minDisWithTarget = new Vector2(8f, 4f);

		[SerializeField]
		private Vector2 maxDisWithTarget = new Vector2(40f, 12f);

		[SerializeField]
		private Vector2 tempDisWithTarget = new Vector2(8f, 4f);

		private Transform myTransf;

		private float minHeightDiff = 4f;

		private Ray inputRay;

		private RaycastHit inputRayHit;

		private bool isHitNow;

		private Camera myCamera;

		private Vector3 airshipVec;

		private float wheelDelta;

		private bool isLerpingToAirShipTarget;

		private bool isDoingStartingPerform;

		private float lerpRadius;

		private float lerpScaleValue = 1f;

		private Vector3 mouseWheelMinPos = Vector3.zero;

		private Vector3 mouseWheelMaxPos = Vector3.zero;

		private float curMouseWheelLerpValue;

		private float tartgetMouseWheelValue;

		private float curMouseWheelValue;

		private Vector3 backShipTargetFollowPos = Vector3.zero;

		private Quaternion backShipTargetRot = Quaternion.identity;

		private Quaternion lastTargetRot = Quaternion.identity;

		private bool _enableInput;

		private bool isTouchingUI;

		public Transform AirShipTransf
		{
			get
			{
				return _airShipTransf;
			}
			set
			{
				_airShipTransf = value;
			}
		}

		public Transform MainTransf
		{
			get
			{
				return _mainTransf;
			}
			set
			{
				_mainTransf = value;
			}
		}

		public Transform TarTr
		{
			get
			{
				return _targetTransform;
			}
			set
			{
				_targetTransform = value;
			}
		}

		public Camera AirshipCam => airshipCam;

		public Vector2 MinDisWithTarget
		{
			get
			{
				return minDisWithTarget;
			}
			set
			{
				minDisWithTarget = value;
			}
		}

		public Vector2 MaxDisWithTarget
		{
			get
			{
				return maxDisWithTarget;
			}
			set
			{
				maxDisWithTarget = value;
			}
		}

		public Vector2 TempDisWithTarget
		{
			get
			{
				return tempDisWithTarget;
			}
			set
			{
				tempDisWithTarget = value;
			}
		}

		public bool IsLerpingToNewTarget => isLerpingToAirShipTarget;

		public bool IsDoingStartingPerform => isDoingStartingPerform;

		public bool EnablePosInput
		{
			get
			{
				return _enableInput;
			}
			private set
			{
				if (_enableInput != value)
				{
					_enableInput = value;
				}
			}
		}

		private void OnDisable()
		{
			onStartingPerformFinishedCB = null;
		}

		private void Awake()
		{
			myTransf = base.transform;
			myCamera = GetComponent<Camera>();
			if (GameRuntime.IsDevelopmentMode)
			{
				SetStartingPerform();
			}
		}

		private void Update()
		{
			isTouchingUI = IsTouchingUI();
			if (isLerpingToAirShipTarget)
			{
				EnablePosInput = false;
				lerpRadius += 90f * Time.deltaTime * lerpScaleValue;
				if (lerpRadius > 90f)
				{
					lerpRadius = 90f;
					EnablePosInput = true;
					isLerpingToAirShipTarget = false;
				}
				float t = Mathf.Sin((float)Math.PI / 180f * lerpRadius);
				myTransf.rotation = Quaternion.Lerp(lastTargetRot, backShipTargetRot, t);
				myTransf.position = Vector3.Lerp(mouseWheelMinPos, backShipTargetFollowPos, t);
				return;
			}
			if (isDoingStartingPerform)
			{
				EnablePosInput = false;
				lerpRadius += 90f * Time.deltaTime * lerpScaleValue;
				if (lerpRadius >= 90f)
				{
					lerpRadius = 90f;
					EnablePosInput = true;
					isDoingStartingPerform = false;
					if (onStartingPerformFinishedCB != null)
					{
						onStartingPerformFinishedCB();
						onStartingPerformFinishedCB = null;
					}
				}
				tartgetMouseWheelValue = (curMouseWheelValue = (curMouseWheelLerpValue = Mathf.Sin((float)Math.PI / 180f * lerpRadius)));
			}
			Vector3 position = myTransf.position;
			Vector3 position2 = _mainTransf.position;
			mouseWheelMinPos = GetMyPosByTarget(position, position2, minDisWithTarget);
			mouseWheelMaxPos = GetMyPosByTarget(position, position2, maxDisWithTarget);
			position = Vector3.Lerp(mouseWheelMinPos, mouseWheelMaxPos, curMouseWheelLerpValue);
			myTransf.position = position;
			if (EnablePosInput && !isLerpingToAirShipTarget)
			{
				UpadteMouseClick();
				UpdateMouseWheel();
			}
			LerpMouseWheelValue();
			myTransf.rotation = GetLookTargetRotation(position2, position);
		}

		public void AddOnStartingPerformFinishedCB(OnStartingPerformFinishedCB callback)
		{
			onStartingPerformFinishedCB = (OnStartingPerformFinishedCB)Delegate.Combine(onStartingPerformFinishedCB, callback);
		}

		public void BackToAirShip(Transform airShipTarget)
		{
			if (!(_mainTransf == airShipTarget))
			{
				_mainTransf = airShipTarget;
				lerpRadius = 0f;
				lerpScaleValue = 1f;
				Vector3 position = myTransf.position;
				Vector3 position2 = _mainTransf.position;
				backShipTargetFollowPos = GetMyPosByTarget(position, position2, minDisWithTarget);
				lastTargetRot = myTransf.rotation;
				backShipTargetRot = GetLookTargetRotation(position2, backShipTargetFollowPos);
				curMouseWheelLerpValue = 0f;
				tartgetMouseWheelValue = 0f;
				curMouseWheelValue = 0f;
				mouseWheelMinPos = position;
				isLerpingToAirShipTarget = true;
			}
		}

		public void SetStartingPerform()
		{
			lerpRadius = 0f;
			curMouseWheelLerpValue = 0f;
			tartgetMouseWheelValue = 0f;
			curMouseWheelValue = 0f;
			lerpScaleValue = 0.3f;
			isDoingStartingPerform = true;
		}

		public void Reset()
		{
			EnablePosInput = false;
			isLerpingToAirShipTarget = false;
			lerpRadius = 0f;
			curMouseWheelLerpValue = 0f;
			tartgetMouseWheelValue = 0f;
			curMouseWheelValue = 0f;
			base.camera.tag = "MainCamera";
		}

		public Vector3 GetMyPosByTarget(Vector3 myPos, Vector3 targetPos, Vector2 disWithTargetVec)
		{
			float num = targetPos.z - disWithTargetVec.x;
			if (num < minZPos)
			{
				num = minZPos;
			}
			myPos.y = targetPos.y;
			float num2 = myPos.y + disWithTargetVec.y;
			if (num2 < targetPos.y + minHeightDiff)
			{
				num2 = targetPos.y + minHeightDiff;
			}
			return new Vector3(targetPos.x, num2, num);
		}

		public Quaternion GetLookTargetRotation(Vector3 targetPos, Vector3 camPos)
		{
			targetPos.y -= 2f;
			if (myTransf == null)
			{
				myTransf = base.transform;
			}
			Quaternion result = myTransf.rotation;
			airshipVec = targetPos - camPos;
			if (airshipVec.z > 0f)
			{
				result = Quaternion.LookRotation(airshipVec);
				Vector3 eulerAngles = result.eulerAngles;
				if (eulerAngles.x > maxEulerX)
				{
					result = Quaternion.Euler(maxEulerX, eulerAngles.y, eulerAngles.z);
				}
			}
			return result;
		}

		private void UpadteMouseClick()
		{
			if (Input.GetMouseButton(0) && !isTouchingUI)
			{
				inputRay = myCamera.ScreenPointToRay(Input.mousePosition);
				isHitNow = false;
				isHitNow = Physics.Raycast(inputRay, out inputRayHit, 1000f, 1);
				if (isHitNow)
				{
					Vector3 zero = Vector3.zero;
					zero = inputRayHit.point;
					zero.x = Mathf.Clamp(zero.x, 0f - groundRange.x, groundRange.x);
					zero.z = Mathf.Clamp(zero.z, 0f - groundRange.y, groundRange.y);
					TarTr.position = zero;
					BackToAirShip(AirShipTransf);
				}
			}
		}

		private void UpdateMouseWheel()
		{
			wheelDelta = Input.GetAxis("Mouse ScrollWheel");
			if (wheelDelta != 0f)
			{
				tartgetMouseWheelValue -= wheelDelta * 0.5f;
				tartgetMouseWheelValue = Mathf.Clamp01(tartgetMouseWheelValue);
			}
		}

		private void LerpMouseWheelValue()
		{
			if (tartgetMouseWheelValue != curMouseWheelValue)
			{
				curMouseWheelValue = Mathf.Lerp(curMouseWheelValue, tartgetMouseWheelValue, Time.deltaTime * 2f);
				if (Mathf.Abs(curMouseWheelValue - tartgetMouseWheelValue) < 0.001f)
				{
					curMouseWheelValue = tartgetMouseWheelValue;
				}
				float num = 90f * curMouseWheelValue;
				curMouseWheelLerpValue = Mathf.Sin((float)Math.PI / 180f * num);
			}
		}

		private bool IsTouchingUI()
		{
			if (Input.mousePosition.y < 0f || Input.mousePosition.y > (float)Screen.height)
			{
				return true;
			}
			if (Input.mousePosition.x < 0f || Input.mousePosition.x > (float)Screen.width)
			{
				return true;
			}
			return UICamera.isOverUI;
		}
	}
}
