using Game.Gui.Component.Common.Remote;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Skill
{
	public class DungeonSkillMenuTabRmObjCtrl : MonoBehaviour
	{
		private const int BACKWARD_INDEX = 0;

		private const int FORWARD_INDEX = 5;

		private const int FRIEND_BACKWARD_INDEX = 0;

		private const int FRIEND_FORWARD_INDEX = 2;

		private const int BACK_START_INDEX = 4;

		private const int NEXT_START_INDEX = 1;

		private const int FRIEND_INDEX = 1;

		private const int FRIEND_MAXINDEX = 2;

		[SerializeField]
		private UIRemoteCtrl _RemoteCtrl;

		[SerializeField]
		private UIRemoteObject _backwardRemoteObj;

		[SerializeField]
		private UIRemoteObject _forwardRemoteObj;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}

		private void CheckTabRemoteObj()
		{
		}

		private void ResetFocus(int index)
		{
		}

		private void SetFucosIndex(int index)
		{
		}
	}
}
