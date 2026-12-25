using System.Collections.Generic;
using UnityEngine;

public class UIMaskedSpriteStorage : MonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	public List<UIMaskedSpriteData> sprites = new List<UIMaskedSpriteData>();

	public Vector2 offset = Vector2.zero;

	public float scale = 1f;
}
