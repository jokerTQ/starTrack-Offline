using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	[ExecuteInEditMode]
	public class ViewportCtrl : MonoBehaviour
	{
		[SerializeField]
		private GameObject _target;

		[SerializeField]
		private float _min = 1f;

		[SerializeField]
		private float _max = 3f;

		[SerializeField]
		private bool _needScroll = true;

		[SerializeField]
		private float _scrollForce = 1.5f;

		private UIViewportSprite _viewportSprite;

		private Vector3 _cameraPos = new Vector3(0f, 0f, -5f);

		private Vector3 _roleRotation = new Vector3(0f, 180.5f, 0f);

		private GameObject _currentTarget;

		private float _currentViewSize;

		private int _layer;

		private UIViewportSprite ViewportSprite
		{
			get
			{
				if (!_viewportSprite)
				{
					_viewportSprite = GetComponent<UIViewportSprite>();
				}
				return _viewportSprite;
			}
		}

		private GameObject CurrentTarget
		{
			get
			{
				return _currentTarget;
			}
			set
			{
				_currentTarget = value;
				_target = value;
			}
		}

		public int Layer
		{
			get
			{
				return _layer;
			}
			set
			{
				_layer = value;
				ViewportSprite.Mask = LayerMask.GetMask(LayerMask.LayerToName(_layer));
			}
		}

		public void ViewTarget(GameObject go, float size)
		{
			CurrentTarget = go;
			SetViewSize(size);
			if ((bool)CurrentTarget)
			{
				CurrentTarget.layer = Layer;
				CurrentTarget.transform.SetChildLayer(Layer);
				CurrentTarget.transform.position = Vector3.zero;
				CurrentTarget.transform.rotation = Quaternion.Euler(_roleRotation);
			}
		}

		private void Update()
		{
			if (CurrentTarget != _target)
			{
				ViewTarget(_target, ViewportSprite.ViewSize);
			}
			if (_currentViewSize != ViewportSprite.ViewSize)
			{
				SetViewSize(ViewportSprite.ViewSize);
			}
			ScrollView();
		}

		private void LateUpdate()
		{
			RotateModel();
		}

		private void SetViewSize(float size)
		{
			if ((bool)ViewportSprite && (bool)ViewportSprite.RenderCamera)
			{
				size = Mathf.Clamp(size, _min, _max);
				ViewportSprite.ViewSize = size;
				_currentViewSize = size;
				_cameraPos.y = size - 0.05f;
				ViewportSprite.RenderCamera.transform.position = _cameraPos;
			}
		}

		private void ScrollView()
		{
			if (_needScroll)
			{
				float viewSize = ViewportSprite.ViewSize - Input.GetAxis("Mouse ScrollWheel") * _scrollForce;
				SetViewSize(viewSize);
			}
		}

		private void RotateModel()
		{
			if ((bool)CurrentTarget)
			{
				Vector3 eulerAngles = CurrentTarget.transform.rotation.eulerAngles;
				eulerAngles.y += 1f;
				CurrentTarget.transform.rotation = Quaternion.Euler(eulerAngles);
			}
		}
	}
}
