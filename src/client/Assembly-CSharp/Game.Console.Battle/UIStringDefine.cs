using UnityEngine;

namespace Game.Console.Battle
{
	public class UIStringDefine : MonoBehaviour
	{
		private static UIStringDefine _define;

		[SerializeField]
		private string _load = string.Empty;

		[SerializeField]
		private string _save = string.Empty;

		[SerializeField]
		private string _saveOverride = string.Empty;

		[SerializeField]
		private string _cancel = string.Empty;

		[SerializeField]
		private string _success = string.Empty;

		public static string Load => _define._load;

		public static string Save => _define._save;

		public static string Override => _define._saveOverride;

		public static string Cancel => _define._cancel;

		public static string Success => _define._success;

		private void Awake()
		{
			_define = this;
		}
	}
}
