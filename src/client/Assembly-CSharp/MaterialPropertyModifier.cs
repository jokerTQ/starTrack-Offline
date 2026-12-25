using UnityEngine;

public class MaterialPropertyModifier : MonoBehaviour
{
	public enum PropertyType
	{
		Float,
		Vector,
		Color
	}

	[Header("Property")]
	public string propertyName = "_TintColor";

	public PropertyType propertyType = PropertyType.Color;

	[Header("Time")]
	public float delay;

	public float duration = 1f;

	public AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(1f, 1f, 1f, 1f));

	[Header("Float")]
	public float fromFloat;

	public float toFloat = 1f;

	[Header("Vector")]
	public Vector4 fromVector = default(Vector4);

	public Vector4 toVector = new Vector4(1f, 1f, 1f, 1f);

	[Header("Color")]
	public Color fromColor = Color.white;

	public Color toColor = Color.red;

	private float startTime;

	private Renderer ren;

	private int nameID;

	private float CurrentTime => Mathf.Clamp01((Time.time - startTime) / Mathf.Max(0.01f, duration));

	private void OnEnable()
	{
		startTime = Time.time + delay;
		ren = GetComponent<Renderer>();
		nameID = Shader.PropertyToID(propertyName);
		Update();
	}

	private void Update()
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		ren.GetPropertyBlock(materialPropertyBlock);
		float t = curve.Evaluate(CurrentTime);
		if (propertyType == PropertyType.Float)
		{
			materialPropertyBlock.SetFloat(nameID, Mathf.Lerp(fromFloat, toFloat, t));
		}
		else if (propertyType == PropertyType.Vector)
		{
			materialPropertyBlock.SetVector(nameID, Vector4.Lerp(fromVector, toVector, t));
		}
		else if (propertyType == PropertyType.Color)
		{
			materialPropertyBlock.SetColor(nameID, Color.Lerp(fromColor, toColor, t));
		}
		ren.SetPropertyBlock(materialPropertyBlock);
	}
}
