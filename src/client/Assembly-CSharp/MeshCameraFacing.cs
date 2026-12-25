using UnityEngine;

public class MeshCameraFacing : MonoBehaviour
{
	public enum Axis1
	{
		X,
		Y,
		Z
	}

	public enum Axis2
	{
		Up,
		Down,
		Left,
		Right,
		Forward,
		Back
	}

	[SerializeField]
	public bool reverseFace;

	[SerializeField]
	public Axis1 axis1 = Axis1.Z;

	[SerializeField]
	public Axis2 axis2;

	private Transform _referenceCamera;

	private void OnWillRenderObject()
	{
		_referenceCamera = Camera.current.transform;
		if (!(Camera.current == null))
		{
			Vector3 worldPosition = base.transform.position + _referenceCamera.rotation * GetAxis1(axis1);
			Vector3 worldUp = _referenceCamera.rotation * GetAxis2(axis2);
			base.transform.LookAt(worldPosition, worldUp);
		}
	}

	private Vector3 GetAxis1(Axis1 refAxis)
	{
		switch (refAxis)
		{
		case Axis1.X:
			return (!reverseFace) ? Vector3.left : Vector3.right;
		case Axis1.Y:
			return (!reverseFace) ? Vector3.down : Vector3.up;
		default:
			return (!reverseFace) ? Vector3.back : Vector3.forward;
		}
	}

	private Vector3 GetAxis2(Axis2 refAxis)
	{
		switch (refAxis)
		{
		case Axis2.Down:
			return Vector3.down;
		case Axis2.Forward:
			return Vector3.forward;
		case Axis2.Back:
			return Vector3.back;
		case Axis2.Left:
			return Vector3.left;
		case Axis2.Right:
			return Vector3.right;
		default:
			return Vector3.up;
		}
	}
}
