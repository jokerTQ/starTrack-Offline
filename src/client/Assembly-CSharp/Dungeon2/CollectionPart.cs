using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using Game.Player.Dungeon;
using UnityEngine;

namespace Dungeon2
{
	public class CollectionPart : MonoBehaviour
	{
		[SerializeField]
		private UIClickDelegate _click;

		[SerializeField]
		private UIElasticity _startElasticity;

		[SerializeField]
		private UIElasticity _loopElasticity;

		[SerializeField]
		private UIElasticity _endElasticity;

		[SerializeField]
		private UISprite _uiPictureSprite;

		[SerializeField]
		private GameObject _uiButton;

		private Camera _cam;

		private Transform _follwTarget;

		private Renderer[] _renObj;

		private Color[] _recordColor;

		private UIFollow _uiFollow;

		private bool _thisFound;

		private void Awake()
		{
			Init();
		}

		private void Start()
		{
			_startElasticity.OnEndPlay = DoStartPlay;
		}

		private void OnDestroy()
		{
			_follwTarget = null;
			_renObj = null;
			_recordColor = null;
		}

		public void ChangeCollectionSprite(string sprite)
		{
			_uiPictureSprite.spriteName = sprite;
		}

		public void SetFollowTarget(Transform target)
		{
			_follwTarget = target;
			_renObj = _follwTarget.GetComponentsInChildren<Renderer>();
			_recordColor = new Color[_renObj.Length];
			Init();
		}

		private void DoStartPlay()
		{
			_loopElasticity.enabled = true;
			_thisFound = true;
		}

		private void Init()
		{
			if (_cam == null)
			{
				_cam = SingletonBase<DungeonManager>.Instance.CameraCtrl.camera;
			}
			if (_uiFollow == null)
			{
				_uiFollow = GetComponent<UIFollow>();
			}
			if (_follwTarget != null && _cam != null)
			{
				_uiFollow.SetTarget(_follwTarget, _cam);
			}
			if (_uiButton != null)
			{
				_uiButton.GetOrAddComponent<UIEventListener>().onClick = OnButtonClick;
			}
		}

		private void OnButtonClick(GameObject go)
		{
			if (!(_follwTarget != null) || !(SingletonBase<DungeonManager>.Instance != null))
			{
				return;
			}
			Vector3 position = _follwTarget.transform.position;
			SingletonBase<DungeonManager>.Instance.UpdateSelectedUnit(position);
			if (!SingletonBase<DungeonManager>.Instance.IsCaptainCanInteractWithTarget())
			{
				Vector3 target = position;
				if (!SingletonBase<DungeonManager>.Instance.HaveSelectTarget())
				{
					target = SingletonBase<DungeonManager>.Instance.GetRoundValidPos(position);
				}
				if (!SingletonBase<DungeonManager>.Instance.AvgCtrl.IsPlaying && !SingletonBase<DungeonManager>.Instance.MovePlayer(target))
				{
					SingletonBase<DungeonManager>.Instance.CaptainLookAt(target);
				}
			}
			int num = 1;
			if (num != (SingletonBase<PlayerDungeon>.Instance.SceneFloorStatusFlag & num))
			{
				SingletonBase<PlayerDungeon>.Instance.IsMobMove = true;
				Debug.Log("Set Mob Movable - CollectionPart");
			}
		}
	}
}
