using Game.Battle.TimeLine;
using UnityEngine;

namespace Game.Gui.Component.Battle.Timeline
{
	public abstract class UICardBase : MonoBehaviour
	{
		protected TimeLineData _data;

		public int ID => _data.ID;

		public string ViewDelay => _data.ViewDelay;

		public TLHotPoint HP { get; protected set; }
	}
}
