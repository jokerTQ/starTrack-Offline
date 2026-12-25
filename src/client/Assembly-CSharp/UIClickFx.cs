using UnityEngine;

public class UIClickFx : MonoBehaviour
{
	[SerializeField]
	private GameObject _clickFx;

	private Camera _camera;

	private UIPlayTween _palyTween;

	public void Start()
	{
		_palyTween = _clickFx.GetComponent<UIPlayTween>();
		_camera = NGUITools.FindCameraForLayer(8);
	}

	public void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			ShowFX();
		}
	}

	public void ShowFX()
	{
		_clickFx.SetGoActive(bActive: false);
		_clickFx.transform.position = _camera.ScreenToWorldPoint(Input.mousePosition);
		_clickFx.SetGoActive(bActive: true);
		_palyTween.Play(forward: true);
	}
}
