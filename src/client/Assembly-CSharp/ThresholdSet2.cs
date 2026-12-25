using System;
using UnityEngine;

[Serializable]
public class ThresholdSet2
{
	[SerializeField]
	public float fValue = 4f;

	[SerializeField]
	public bool bRandom;

	[SerializeField]
	public float fMin = 1f;

	[SerializeField]
	public float fMax = 5f;

	public ThresholdSet2(float _fMin = 1f, float _fMax = 5f, float _fValue = 4f)
	{
		fMin = _fMin;
		fMax = _fMax;
		fValue = _fValue;
	}
}
