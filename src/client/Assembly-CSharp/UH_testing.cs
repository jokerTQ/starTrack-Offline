using UnityEngine;

public class UH_testing : MonoBehaviour
{
	public static uint _monoHeap;

	public static uint _monoUsed;

	public static uint _allocMem;

	public static uint _totRsvdM;

	public static uint _unuseMem;

	private GUIStyle _cSt;

	public static uint gMonoHeap => _monoHeap / 1024 / 1024;

	public static uint gMonoUsed => _monoUsed / 1024 / 1024;

	public static uint gAllocMem => _allocMem / 1024 / 1024;

	public static uint gTotRsvdM => _totRsvdM / 1024 / 1024;

	public static uint gUnuseMem => _unuseMem / 1024 / 1024;

	public static UH_testing Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		_cSt = new GUIStyle();
	}

	private void Start()
	{
		InvokeRepeating("getMem", 0f, 1f);
	}

	private void OnDestroy()
	{
		Instance = null;
		_cSt = null;
	}

	public static void LogMemOnce(string strMsgHead)
	{
		if ((bool)Instance && BR.GDeveLog)
		{
			_GetMemOnce();
			Debug.Log($"{strMsgHead} allocMem:{gAllocMem}, Heap:{gMonoHeap}");
		}
	}

	private static void _GetMemOnce()
	{
		_monoHeap = Profiler.GetMonoHeapSize();
		_monoUsed = Profiler.GetMonoUsedSize();
		_allocMem = Profiler.GetTotalAllocatedMemory();
		_totRsvdM = Profiler.GetTotalReservedMemory();
		_unuseMem = Profiler.GetTotalUnusedReservedMemory();
	}

	private void getMem()
	{
		_GetMemOnce();
	}

	private void _guiOutOne(string strHead, uint uiSize, ref string strOut)
	{
		double num = (double)uiSize / 1024.0 / 1024.0;
		if (!string.IsNullOrEmpty(strOut))
		{
			strOut += ", ";
		}
		strOut = strOut + strHead + "=" + num.ToString("F2");
	}

	private void OnGUI()
	{
		if (Event.current != null && Event.current.type == EventType.Repaint)
		{
			int num = 5;
			int num2 = Screen.height - 20;
			string empty = string.Empty;
			empty = empty + "FPS: " + BR.FPS + " ";
			_guiOutOne("UsedHeap", _monoUsed, ref empty);
			_guiOutOne("UnusedHeap", _monoHeap - _monoUsed, ref empty);
			_guiOutOne("AllocTot", _allocMem, ref empty);
			_cSt.normal.textColor = Color.black;
			GUI.Label(new Rect(num + 1, num2 + 1, 1000f, 20f), empty, _cSt);
			_cSt.normal.textColor = Color.white;
			GUI.Label(new Rect(num, num2, 1000f, 20f), empty, _cSt);
		}
	}
}
