using UnityEngine;

namespace AReplayKit
{
	public abstract class IReplayKitCallback : MonoBehaviour
	{
		public static void SetGameObjectName(string name)
		{
		}

		public static void MakeToast(string message)
		{
		}

		public abstract void ScreenRecorder_StartRecordingComplete(string err);

		public abstract void ScreenRecorder_StopRecordingComplete(string err);

		public abstract void ScreenRecorder_DiscardRecordingComplete(string err);

		public abstract void ScreenRecorder_EnableCameraComplete(string err);

		public abstract void ScreenRecorder_EnableMicrophoneComplete(string err);

		public abstract void ScreenRecorder_DidStopRecordingWithError(string err);

		public abstract void ScreenRecorder_PreviewControllerDidFinish(string _);

		public abstract void BroadcastActivityViewController_LoadComplete(string err);

		public abstract void BroadcastActivityViewController_DidFinish(string err);

		public abstract void Broadcast_StartBroadcastComplete(string err);

		public abstract void Broadcast_FinishBroadcastComplete(string err);

		public abstract void Broadcast_PauseBroadcastComplete(string err);

		public abstract void Broadcast_ResumeBroadcastComplete(string err);

		public abstract void BroadcastController_DidFinishWithError(string err);

		public abstract void BroadcastController_DidUpdateServiceInfo(string info);

		public abstract void DebugLog(string loginfo);
	}
}
