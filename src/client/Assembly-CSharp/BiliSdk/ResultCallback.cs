using System;
using System.Collections;
using UnityEngine;

namespace BiliSdk
{
	public class ResultCallback : MonoBehaviour
	{
		private static readonly string CB_OBJ = "bili_sdk_cb_obj";

		private static ResultCallback _instance;

		private static object _lock = new object();

		private long mFrameCount;

		private long mLastFrameTime;

		public static long mLastFps = 0L;

		private float mRefreshTime = 1000f;

		public static ResultCallback Instance
		{
			get
			{
				if (_instance == null)
				{
					InitCallback();
				}
				return _instance;
			}
		}

		public static void InitCallback()
		{
			lock (_lock)
			{
				if (_instance == null)
				{
					GameObject gameObject = GameObject.Find(CB_OBJ);
					if (gameObject == null)
					{
						gameObject = new GameObject(CB_OBJ);
						UnityEngine.Object.DontDestroyOnLoad(gameObject);
						_instance = gameObject.AddComponent<ResultCallback>();
					}
					else
					{
						_instance = gameObject.GetComponent<ResultCallback>();
					}
				}
			}
		}

		public void onCommonResult(string jsonParam)
		{
			Debug.Log(jsonParam);
			if (PlatformGame.game().callback != null)
			{
				PlatformGame.game().callback(jsonParam);
				return;
			}
			throw new Exception("error code");
		}

		private void Start()
		{
			StartCoroutine(Timer());
		}

		private IEnumerator Timer()
		{
			while (true)
			{
				yield return new WaitForSeconds(1f);
			}
		}

		private void Update()
		{
			UpdateTick();
		}

		private void UpdateTick()
		{
			mFrameCount++;
			long num = TickToMilliSec(DateTime.Now.Ticks);
			if (mLastFrameTime == 0L)
			{
				mLastFrameTime = TickToMilliSec(DateTime.Now.Ticks);
			}
			if ((float)(num - mLastFrameTime) >= mRefreshTime)
			{
				long num2 = (long)((float)mFrameCount * 1f / ((float)(num - mLastFrameTime) / 1000f));
				mLastFps = num2;
				mFrameCount = 0L;
				mLastFrameTime = num;
			}
		}

		public static long TickToMilliSec(long tick)
		{
			return tick / 10000;
		}
	}
}
