using Game.Battle.Cameras;
using Game.Battle.Map;
using Game.Battle.Mouse;
using Game.Common;
using UnityEngine;

namespace Game.Battle.Edit.Preview
{
	public class BatArtPreview : MonoBehaviour
	{
		private MapManager _mapManager;

		private BatCameraCtrl _cameraCtrl;

		private MouseInputer _mouseInput;

		private bool _mapBool = true;

		[SerializeField]
		private UILabel _prompt;

		[SerializeField]
		private UIWidget _help;

		private void Start()
		{
			_mapManager = GetComponent<MapManager>();
			Init();
		}

		private void Init()
		{
			InitMap();
			InitCamera();
			InitUI();
			OnStart();
		}

		private void InitMap()
		{
			_mapManager.CreateMap(new Point(17, 17), base.gameObject);
			_mapManager.MapShow(_mapBool);
		}

		private void InitCamera()
		{
			_mouseInput = base.gameObject.AddComponent<MouseInputer>();
			_mouseInput.Init(_mapManager);
			_cameraCtrl = GetComponentInChildren<BatCameraCtrl>();
			_cameraCtrl.Target = base.transform;
			CameraMoveView();
			DestoryCamera();
		}

		private void InitUI()
		{
			_help.alpha = 0f;
		}

		private void DestoryCamera()
		{
			GameObject gameObject = GameObject.Find("MainCamera");
			if (!gameObject)
			{
				gameObject = GameObject.Find("Camera");
			}
			if (!gameObject)
			{
				gameObject = GameObject.Find("camera");
			}
			if ((bool)gameObject)
			{
				Camera camera = gameObject.camera;
				if ((bool)camera)
				{
					_cameraCtrl.BackgroundColor = camera.backgroundColor;
					Object.Destroy(gameObject);
				}
			}
		}

		private void OnStart()
		{
			_mouseInput.Event.AddNotExistListener(BattleMouseEvent.MOUSE_DRAG, MouseDrag);
		}

		private void MouseDrag(BattleMouseEvent e)
		{
			_cameraCtrl.Target = e.ScreenCenter.transform;
		}

		private void CameraNormalView()
		{
			_cameraCtrl.ChangeState(EnBCState.NVLinearState);
			_mouseInput.MouseStatus = EnMouseStatus.Off;
		}

		private void CameraMoveView()
		{
			_cameraCtrl.ChangeState(EnBCState.MoveViewState);
			_mouseInput.OnMouseStatus(null);
		}

		private void CameraAttackView()
		{
			_cameraCtrl.ChangeState(EnBCState.AttackViewState);
			_mouseInput.OnMouseStatus(null);
		}

		private void OnKey()
		{
			if (Input.GetKeyUp(KeyCode.H))
			{
				if (_help.alpha == 0f)
				{
					_help.alpha = 1f;
					_prompt.gameObject.SetGoActive(bActive: false);
				}
				else
				{
					_help.alpha = 0f;
					_prompt.gameObject.SetGoActive(bActive: true);
				}
			}
			if (Input.GetKeyUp(KeyCode.Space))
			{
				_mapBool = !_mapBool;
				_mapManager.MapShow(_mapBool);
			}
			if (Input.GetKeyUp(KeyCode.N))
			{
				CameraNormalView();
			}
			if (Input.GetKeyUp(KeyCode.M))
			{
				CameraMoveView();
			}
			if (Input.GetKeyUp(KeyCode.A))
			{
				CameraAttackView();
			}
		}
	}
}
