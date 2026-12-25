using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class CDrawGUIBase : MonoBehaviour
{
	private const int C_DefaultLeft = 5;

	private const int C_PageLineNum = 40;

	private const int C_PressJumpLine = 3;

	protected const string c_split_str = ";";

	protected const char c_split_chr = ';';

	private static GUIStyle FTxtStyle;

	private static int FFontSize;

	protected List<string> m_tShowList;

	public bool _ShowOnScreen = true;

	public int _showLeft = 5;

	public int _showTop;

	public int _LineWidth = 1024;

	public string _ShowMsgKey = string.Empty;

	public string _ShowNamePrefix = string.Empty;

	protected abstract bool Enable();

	protected abstract bool RefreshShowList();

	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		_ShowMsgKey = string.Empty;
		_ShowNamePrefix = string.Empty;
		if (FTxtStyle == null)
		{
			FTxtStyle = new GUIStyle();
			CalcScreenToFontSize();
		}
		_LineWidth = Screen.width;
	}

	private void OnGUI()
	{
		if (!Enable())
		{
			return;
		}
		int num = 3;
		int num2 = 5;
		int num3 = FFontSize * 3;
		int fFontSize = FFontSize;
		if (GUI.Button(new Rect(num, num2, num3, fFontSize), _ShowOnScreen ? "隱藏" : GetType().Name))
		{
			_ShowOnScreen = !_ShowOnScreen;
			if (_ShowOnScreen)
			{
				DoRefreshShow();
			}
		}
		if (!_ShowOnScreen || m_tShowList == null || m_tShowList.Count <= 0)
		{
			return;
		}
		if (Event.current != null && Event.current.type == EventType.Repaint)
		{
			int num4 = _showTop;
			string[] array = null;
			for (int num5 = m_tShowList.Count - 1; num5 >= 0; num5--)
			{
				string text = m_tShowList[num5];
				if (!string.IsNullOrEmpty(_ShowMsgKey) && text.IndexOf(_ShowMsgKey, StringComparison.Ordinal) < 0)
				{
					m_tShowList.RemoveAt(num5);
					continue;
				}
				if (!string.IsNullOrEmpty(_ShowNamePrefix))
				{
					if (_ShowNamePrefix.IndexOf(";", StringComparison.Ordinal) >= 0)
					{
						array = _ShowNamePrefix.Split(';');
						bool flag = false;
						foreach (string value in array)
						{
							if (text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							m_tShowList.RemoveAt(num5);
							continue;
						}
					}
					else if (text.IndexOf(_ShowNamePrefix, StringComparison.OrdinalIgnoreCase) < 0)
					{
						m_tShowList.RemoveAt(num5);
						continue;
					}
				}
				FTxtStyle.normal.textColor = Color.black;
				GUI.Label(new Rect(_showLeft + 1, num4 + 1, _LineWidth, FFontSize), text, FTxtStyle);
				FTxtStyle.normal.textColor = Color.yellow;
				GUI.Label(new Rect(_showLeft, num4, _LineWidth, FFontSize), text, FTxtStyle);
				num4 += FFontSize;
			}
		}
		num2 += fFontSize;
		_showTop += Mathf.RoundToInt(Input.mouseScrollDelta.y * 10f * 3f);
		if (GUI.Button(new Rect(num, num2, num3, fFontSize), "UP"))
		{
			_showTop -= FFontSize * 3;
		}
		num2 += fFontSize;
		if (GUI.Button(new Rect(num, num2, num3, fFontSize), "DN"))
		{
			_showTop += FFontSize * 3;
		}
		num2 += fFontSize;
	}

	private void CalcScreenToFontSize()
	{
		FFontSize = Screen.height / 40;
		FTxtStyle.fontSize = FFontSize;
	}

	private void RefreshAutoShowPos()
	{
		if (m_tShowList.Count <= 40)
		{
			_showTop = 0;
			return;
		}
		int num = Mathf.Max(0, Mathf.FloorToInt((float)m_tShowList.Count / 40f) - 1);
		int num2 = Mathf.Max(0, m_tShowList.Count % 40 - 1);
		int num3 = -(num * 40 * FFontSize + num2 * FFontSize);
		if (_showTop > num3)
		{
			_showTop = num3;
		}
	}

	protected void DoRefreshShow()
	{
		if (RefreshShowList())
		{
			RefreshAutoShowPos();
		}
	}
}
