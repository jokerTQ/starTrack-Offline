using Game.Common;
using Game.Core.Event;
using UnityEngine;

namespace Dungeon2.Edit
{
	public abstract class BaseDungeonDesignManager<T> : MonoBehaviour
	{
		[SerializeField]
		protected int height = 16;

		[SerializeField]
		protected int width = 16;

		[SerializeField]
		private bool _displayGizmos;

		private bool _enable;

		private EventDispatcher<DdmEvent> _eventDispatcher;

		public float tileSize = 1f;

		public float tileHeight = 1f;

		private static Color _Grid3D_ColorOutline = new Color(1f, 1f, 1f, 0.6f);

		private static Color _Grid3D_Color = new Color(1f, 1f, 1f, 0.3f);

		public EventDispatcher<DdmEvent> EventDispatcher
		{
			get
			{
				if (_eventDispatcher == null)
				{
					_eventDispatcher = new EventDispatcher<DdmEvent>();
				}
				return _eventDispatcher;
			}
		}

		public bool EnableTool
		{
			get
			{
				return _enable;
			}
			set
			{
				_enable = value;
				if (_enable)
				{
					UpdateCameraPos();
				}
			}
		}

		public int Width => width;

		public int Height => height;

		public bool DisplayGizmos
		{
			get
			{
				return _displayGizmos;
			}
			set
			{
				_displayGizmos = value;
			}
		}

		public abstract DDMType DDMType { get; }

		public abstract void UpdateGrid(Point pos, params object[] args);

		public abstract void Reload();

		public abstract void Clear();

		public void UpdateCameraPos()
		{
			if (Camera.main != null)
			{
				Vector3 position = new Vector3(((float)Width * 0.5f - 0.5f) * tileSize, 50f * tileSize, ((float)Height * 0.5f - 0.5f) * tileHeight);
				Camera.main.transform.position = position;
				EventDispatcher.Dispatch(1, new DdmEvent());
			}
		}

		private void OnDrawGizmos()
		{
			if (DisplayGizmos)
			{
				Vector3 position = base.transform.position;
				position.x -= tileSize / 2f;
				position.z -= tileSize / 2f;
				position.y += 0.01f;
				Color color = Gizmos.color;
				Gizmos.color = _Grid3D_ColorOutline;
				Gizmos.DrawLine(position, position + new Vector3((float)Width * tileSize, 0f, 0f));
				Gizmos.DrawLine(position, position + new Vector3(0f, 0f, (float)Height * tileSize));
				Gizmos.DrawLine(position + new Vector3((float)Width * tileSize, 0f, (float)Height * tileSize), position + new Vector3((float)Width * tileSize, 0f, 0f));
				Gizmos.DrawLine(position + new Vector3((float)Width * tileSize, 0f, (float)Height * tileSize), position + new Vector3(0f, 0f, (float)Height * tileSize));
				Gizmos.color = _Grid3D_Color;
				DrawGridLines(position);
				Gizmos.color = Color.white;
				Vector3 position2 = base.transform.position;
				position2.x -= tileSize / 2f;
				position2.z -= tileSize / 2f;
				Gizmos.DrawCube(position2 - new Vector3(0.05f, 0f, 0.05f), new Vector3(0.2f, 0.05f, 0.2f));
				Gizmos.DrawLine(position2, position);
				Gizmos.color = color;
			}
		}

		protected abstract void DrawGridLines(Vector3 pos);
	}
}
