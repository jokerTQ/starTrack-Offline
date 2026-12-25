using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
	public Transform pivot;

	public Vector3 pivotOffset = Vector3.zero;

	public Transform target;

	public float distance = 10f;

	public float minDistance = 2f;

	public float maxDistance = 15f;

	public float zoomSpeed = 1f;

	public float xSpeed = 250f;

	public float ySpeed = 120f;

	public bool allowYTilt = true;

	public float yMinLimit = 30f;

	public float yMaxLimit = 80f;

	private float x;

	private float y;

	private float targetX;

	private float targetY;

	private float targetDistance;

	private float xVelocity = 1f;

	private float yVelocity = 1f;

	private float zoomVelocity = 1f;

	private void Start()
	{
		Vector3 eulerAngles = base.transform.eulerAngles;
		targetX = (x = eulerAngles.x);
		targetY = (y = ClampAngle(eulerAngles.y, yMinLimit, yMaxLimit));
		targetDistance = distance;
	}

	private void Update()
	{
		if (!pivot)
		{
			return;
		}
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (axis > 0f)
		{
			targetDistance -= zoomSpeed;
		}
		else if (axis < 0f)
		{
			targetDistance += zoomSpeed;
		}
		targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
		if (Input.GetMouseButton(1) || (Input.GetMouseButton(0) && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))))
		{
			targetX += Input.GetAxis("Mouse X") * xSpeed * 0.02f;
			if (allowYTilt)
			{
				targetY -= Input.GetAxis("Mouse Y") * ySpeed * 0.02f;
				targetY = ClampAngle(targetY, yMinLimit, yMaxLimit);
			}
		}
		x = Mathf.SmoothDampAngle(x, targetX, ref xVelocity, 0.3f);
		if (allowYTilt)
		{
			y = Mathf.SmoothDampAngle(y, targetY, ref yVelocity, 0.3f);
		}
		else
		{
			y = targetY;
		}
		Quaternion quaternion = Quaternion.Euler(y, x, 0f);
		distance = Mathf.SmoothDamp(distance, targetDistance, ref zoomVelocity, 0.5f);
		Vector3 position = quaternion * new Vector3(0f, 0f, 0f - distance) + pivot.position + pivotOffset;
		base.transform.rotation = quaternion;
		base.transform.position = position;
	}

	private float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}
}
