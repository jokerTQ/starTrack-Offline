using UnityEngine;

public class CameraMove : MonoBehaviour
{
	public delegate void CamMaunallyMoved();

	public float speed = 10f;

	public Transform target;

	public bool followTarget;

	public bool allowInput = true;

	public Transform camTr;

	public Vector2 min_xz;

	public Vector2 max_xz;

	private Transform tr;

	public CamMaunallyMoved OnCamManuallyMoved;

	private bool moved;

	private void Start()
	{
		tr = base.transform;
		if ((bool)target && followTarget)
		{
			tr.position = target.position;
		}
	}

	private void Update()
	{
		if (!Input.anyKey || !allowInput)
		{
			return;
		}
		moved = false;
		if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
		{
			moved = true;
			Translate(Vector3.forward * Time.deltaTime * speed);
		}
		if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
		{
			moved = true;
			Translate(Vector3.back * Time.deltaTime * speed);
		}
		if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
		{
			moved = true;
			Translate(Vector3.left * Time.deltaTime * speed);
		}
		if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
		{
			moved = true;
			Translate(Vector3.right * Time.deltaTime * speed);
		}
		if (OnCamManuallyMoved != null && moved)
		{
			Vector3 position = tr.position;
			if (position.x < min_xz.x)
			{
				position.x = min_xz.x;
			}
			if (position.x > max_xz.x)
			{
				position.x = max_xz.x;
			}
			if (position.z < min_xz.y)
			{
				position.z = min_xz.y;
			}
			if (position.z > max_xz.y)
			{
				position.z = max_xz.y;
			}
			tr.position = position;
			OnCamManuallyMoved();
		}
	}

	private void LateUpdate()
	{
		if ((bool)target && followTarget)
		{
			Vector3 vector = target.position - tr.position;
			tr.position = Vector3.Slerp(tr.position, target.position, Time.deltaTime * Mathf.Clamp(vector.magnitude, 0f, 2f));
		}
	}

	private void Translate(Vector3 pos)
	{
		followTarget = false;
		if (Input.GetKey(KeyCode.RightShift) || Input.GetKey(KeyCode.LeftShift))
		{
			pos *= 2.5f;
		}
		Vector3 eulerAngles = camTr.eulerAngles;
		eulerAngles.x = 0f;
		tr.position += Quaternion.Euler(eulerAngles) * pos;
	}

	public void Follow(bool doFollowCurrentTarget)
	{
		followTarget = doFollowCurrentTarget;
	}

	public void Follow(Transform t)
	{
		target = t;
		followTarget = true;
	}
}
