using UnityEngine;

public class Overdraw : MonoBehaviour
{
	private Material mat;

	private Texture2D checkRamp;

	private GameObject overdrawCamGO;

	private Camera overdrawCam;

	private Transform overdrawTrans;

	private RenderTexture rt;

	private void Awake()
	{
		mat = new Material(Shader.Find("OverdrawUtility"));
		checkRamp = new Texture2D(256, 1, TextureFormat.RGBA32, mipmap: false);
		checkRamp.filterMode = FilterMode.Point;
		checkRamp.wrapMode = TextureWrapMode.Clamp;
		for (int i = 0; i < 256; i++)
		{
			Color color = new Color(0f, 0f, 0f, 1f);
			if (i >= 254)
			{
				color = new Color(1f, 0f, 0f, 0f);
			}
			else if (i > 239)
			{
				color = new Color(0f, 1f, 1f, 0f);
			}
			checkRamp.SetPixel(i, 0, color);
		}
		checkRamp.Apply();
		mat.SetTexture("_CheckRamp", checkRamp);
		if (overdrawCam == null)
		{
			overdrawCamGO = new GameObject("overdrawCam");
			overdrawTrans = overdrawCamGO.transform;
			overdrawTrans.SetParent(base.transform, worldPositionStays: false);
			overdrawTrans.localPosition = Vector3.zero;
			overdrawTrans.localRotation = Quaternion.Euler(0f, 0f, 0f);
			overdrawCam = overdrawCamGO.AddComponent<Camera>();
			overdrawCam.CopyFrom(base.camera);
			overdrawCam.renderingPath = RenderingPath.Forward;
			overdrawCam.clearFlags = CameraClearFlags.Color;
			overdrawCam.backgroundColor = Color.black;
			rt = new RenderTexture(1136, 640, 24);
			rt.name = "UJ_Overdraw_CamRenTex";
			rt.Create();
			rt.name = "UJ_RdnTex_overdrawCamUse";
			overdrawCam.targetTexture = rt;
			overdrawCam.SetReplacementShader(Shader.Find("Overdraw"), null);
		}
	}

	private void OnEnable()
	{
		if (overdrawCam != null)
		{
			overdrawCam.enabled = true;
		}
	}

	private void Update()
	{
		overdrawCam.cullingMask = base.camera.cullingMask;
		overdrawTrans.localPosition = Vector3.zero;
		overdrawTrans.localRotation = Quaternion.Euler(0f, 0f, 0f);
	}

	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		mat.SetTexture("_OverdrawTex", rt);
		Graphics.Blit(src, dest, mat);
	}

	private void OnDisable()
	{
		if (overdrawCam != null)
		{
			overdrawCam.enabled = false;
		}
	}

	private void OnDestroy()
	{
		Object.DestroyImmediate(overdrawCamGO);
		Object.DestroyImmediate(rt);
		Object.DestroyImmediate(checkRamp);
	}
}
