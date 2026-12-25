using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(ParticleSystemRenderer))]
public class UIParticle : UIWidget
{
	protected ParticleSystemRenderer mRenderer;

	protected Material mOriginalMat;

	public override Material material => mOriginalMat;

	public override Texture mainTexture => (!mOriginalMat) ? null : mOriginalMat.mainTexture;

	public override Shader shader => (!mOriginalMat) ? null : mOriginalMat.shader;

	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		verts.Add(Vector3.zero);
		verts.Add(Vector3.zero);
		verts.Add(Vector3.zero);
		verts.Add(Vector3.zero);
		uvs.Add(Vector2.zero);
		uvs.Add(Vector2.zero);
		uvs.Add(Vector2.zero);
		uvs.Add(Vector2.zero);
		cols.Add(Color.clear);
		cols.Add(Color.clear);
		cols.Add(Color.clear);
		cols.Add(Color.clear);
	}

	protected override void Awake()
	{
		base.Awake();
		mRenderer = GetComponent<ParticleSystemRenderer>();
		if ((bool)mRenderer)
		{
			mOriginalMat = mRenderer.sharedMaterial;
			mOnRender = OnRender;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if ((bool)mRenderer)
		{
			if ((bool)mRenderer && mRenderer.sharedMaterial == null)
			{
				mRenderer.sharedMaterial = mOriginalMat;
				SetDirty();
			}
			mRenderer.enabled = true;
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if ((bool)mRenderer)
		{
			mRenderer.enabled = false;
		}
	}

	private void OnRender(Material mat)
	{
		if ((bool)mRenderer && mRenderer.sharedMaterial != mat)
		{
			mRenderer.sharedMaterial = mat;
		}
		MeshFilter component = drawCall.GetComponent<MeshFilter>();
		component.mesh.Clear(keepVertexLayout: false);
		if (BR.GDeveLog)
		{
			Debug.Log(base.name + " set material " + mat.name + " - " + mat.GetInstanceID());
		}
	}
}
