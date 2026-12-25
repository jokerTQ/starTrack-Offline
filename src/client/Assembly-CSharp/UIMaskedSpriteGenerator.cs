using UnityEngine;

[RequireComponent(typeof(Camera))]
[RequireComponent(typeof(UIPanel))]
[ExecuteInEditMode]
public class UIMaskedSpriteGenerator : MonoBehaviour
{
	public enum TextureSize
	{
		Size4096x2048,
		Size2048x1024,
		Size1024x512
	}

	public TextureSize size = TextureSize.Size2048x1024;

	public Vector2 offset = Vector2.zero;

	public float scale = 1f;

	public int depthOffest;

	public bool fixedX = true;

	public bool fixedY = true;
}
