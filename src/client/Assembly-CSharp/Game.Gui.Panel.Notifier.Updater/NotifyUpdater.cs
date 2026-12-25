using UnityEngine;

namespace Game.Gui.Panel.Notifier.Updater
{
	public abstract class NotifyUpdater : MonoBehaviour
	{
		public abstract void UpdateNotifier(object[] args);
	}
}
