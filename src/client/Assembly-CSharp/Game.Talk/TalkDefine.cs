using UnityEngine;

namespace Game.Talk
{
	public class TalkDefine : MonoBehaviour
	{
		public const string COS_FOLDER = "BRSpeech";

		private const string SAVE_FILE_EXT = ".wav";

		public static string GetFolderPath()
		{
			return $"{Application.temporaryCachePath}/TalkVoices";
		}

		public static string GetFilePath(string audioId)
		{
			return string.Format("{0}/{1}{2}", GetFolderPath(), audioId, ".wav");
		}
	}
}
