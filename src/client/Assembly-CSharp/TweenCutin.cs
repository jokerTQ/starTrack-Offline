using System;
using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

public class TweenCutin : UITweener
{
	private const string c_spec_cutin_name = "new_cutin";

	private const string c_my_bg_obj_name = "bg";

	private const string c_sub_cutin_name = "sub_cutin";

	private const string c_tmp_obj_name = "ghost";

	private const int c_particle_emit_num = 1;

	private const int c_special_render_num = 1;

	public Color from = Color.white;

	public Color to = Color.white;

	public int NewRenderQueue = 5000;

	private bool _isSpecialNewCutin;

	private GameObject bg;

	private ParticleSystemRenderer psr;

	private bool _swich;

	private GameObject[] newMesh = new GameObject[3];

	[Obsolete("Use 'value' instead")]
	public Color color
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
		}
	}

	public Color value
	{
		get
		{
			if (!base.renderer || !base.renderer.material)
			{
				return Color.black;
			}
			return base.renderer.material.GetColor("_TintColor");
		}
		set
		{
			if ((bool)base.renderer && (bool)base.renderer.material)
			{
				base.renderer.material.SetColor("_TintColor", value);
			}
		}
	}

	private void Awake()
	{
		_isSpecialNewCutin = base.name.Equals("new_cutin", StringComparison.Ordinal);
		OnSpecialCutinAwake();
		int num = NewRenderQueue + 2000;
		if (base.renderer != null && base.renderer.material.renderQueue != num)
		{
			base.renderer.material.renderQueue = num;
		}
	}

	private void OnDestroy()
	{
		OnDestroySpecialCreate();
		if ((bool)base.renderer && (bool)base.renderer.material)
		{
			UnityEngine.Object.Destroy(base.renderer.material);
		}
		if ((bool)psr && (bool)psr.material)
		{
			UnityEngine.Object.Destroy(psr.material);
		}
		bg = null;
	}

	private void OnEnable()
	{
		OnSpecialCutinEnable();
	}

	private void OnDisable()
	{
		OnSpecialCutinDisable();
	}

	private void OnSpecialCutinAwake()
	{
		if (_isSpecialNewCutin)
		{
			bg = base.transform.parent.FindChild("bg").gameObject;
			Timing.RunCoroutine(BGWait(1f));
			GameObject go = base.transform.FindChild("sub_cutin").gameObject;
			go.SetGoActive(bActive: false);
		}
	}

	private void OnSpecialCutinEnable()
	{
		if (_isSpecialNewCutin && _swich)
		{
			_swich = false;
			ParticleSystem component = bg.GetComponent<ParticleSystem>();
			component.Emit(1);
			psr = bg.GetComponent<ParticleSystemRenderer>();
			psr.renderer.material.renderQueue = Mathf.RoundToInt(NewRenderQueue / 2);
			TweenPosition component2 = GetComponent<TweenPosition>();
			Vector3 vector = component2.from;
			Vector3 vector2 = component2.to;
			Vector3 vector3 = vector2 - vector;
			Vector3 vector4 = vector3 / 3f;
			Vector3 vector5 = vector3 / 4f;
			Mesh mesh = GetComponent<MeshFilter>().mesh;
			Material material = base.renderer.material;
			MeshFilter[] array = new MeshFilter[1];
			MeshRenderer[] array2 = new MeshRenderer[1];
			TweenCutin[] array3 = new TweenCutin[1];
			for (int i = 0; i < 1; i++)
			{
				Vector3 b = ((!(vector.y > 0f)) ? new Vector3(1f, -1f, 1f) : new Vector3(1f, 1f, 1f));
				newMesh[i] = new GameObject("ghost" + i);
				newMesh[i].transform.parent = base.transform;
				Vector3 a = vector4 + vector5 * i;
				Vector3 localPosition = Vector3.Scale(a, b);
				newMesh[i].transform.localPosition = localPosition;
				newMesh[i].transform.localRotation = Quaternion.identity;
				newMesh[i].transform.localScale = Vector3.one;
				array[i] = newMesh[i].AddComponent<MeshFilter>();
				array[i].mesh = mesh;
				array2[i] = newMesh[i].AddComponent<MeshRenderer>();
				array2[i].renderer.material = material;
				array2[i].renderer.material.renderQueue = NewRenderQueue - NewRenderQueue / 5 * (i + 1);
				array3[i] = newMesh[i].AddComponent<TweenCutin>();
				array3[i].from = Color.black;
				array3[i].from.a = 0f;
				array3[i].to = Color.gray;
				array3[i].to.a = 0f;
				array3[i].duration = 0.15f - 0.04f * (float)i;
				array3[i].animationCurve = animationCurve;
				array3[i].ignoreTimeScale = false;
			}
		}
	}

	private void OnSpecialCutinDisable()
	{
		if (_isSpecialNewCutin)
		{
			_swich = true;
			OnDestroySpecialCreate();
		}
	}

	private void OnDestroySpecialCreate()
	{
		if (!_isSpecialNewCutin)
		{
			return;
		}
		for (int i = 0; i < 1; i++)
		{
			if ((bool)newMesh[i])
			{
				if ((bool)newMesh[i].renderer && (bool)newMesh[i].renderer.material)
				{
					UnityEngine.Object.Destroy(newMesh[i].renderer.material);
					newMesh[i].renderer.material = null;
				}
				UnityEngine.Object.Destroy(newMesh[i]);
			}
		}
	}

	private IEnumerator<float> BGWait(float sec)
	{
		yield return Timing.WaitForSeconds(sec);
		_swich = true;
	}

	protected override void OnUpdate(float factor, bool isFinished)
	{
		value = Color.Lerp(from, to, factor);
	}

	public static TweenCutin Begin(GameObject go, float duration, Color color)
	{
		TweenCutin tweenCutin = UITweener.Begin<TweenCutin>(go, duration);
		tweenCutin.from = tweenCutin.value;
		tweenCutin.to = color;
		if (duration <= 0f)
		{
			tweenCutin.Sample(1f, isFinished: true);
			tweenCutin.enabled = false;
		}
		return tweenCutin;
	}

	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		from = value;
	}

	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		to = value;
	}

	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		value = from;
	}

	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		value = to;
	}
}
