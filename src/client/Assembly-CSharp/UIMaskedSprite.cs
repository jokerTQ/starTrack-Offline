using UnityEngine;

[ExecuteInEditMode]
public class UIMaskedSprite : UISprite
{
	[SerializeField]
	[HideInInspector]
	private Color mMaskedColor = Color.white;

	public Color maskedColor
	{
		get
		{
			return mMaskedColor;
		}
		set
		{
			if (mMaskedColor != value)
			{
				mMaskedColor = value;
				Invalidate(includeChildren: true);
			}
		}
	}

	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		Texture texture = mainTexture;
		if (texture == null)
		{
			return;
		}
		if (mSprite == null)
		{
			mSprite = base.atlas.GetSprite(base.spriteName);
		}
		if (mSprite != null)
		{
			Rect rect = new Rect(mSprite.x, mSprite.y, mSprite.width, mSprite.height);
			Rect rect2 = new Rect(mSprite.x + mSprite.borderLeft, mSprite.y + mSprite.borderTop, mSprite.width - mSprite.borderLeft - mSprite.borderRight, mSprite.height - mSprite.borderBottom - mSprite.borderTop);
			rect = NGUIMath.ConvertToTexCoords(rect, texture.width, texture.height / 2);
			rect2 = NGUIMath.ConvertToTexCoords(rect2, texture.width, texture.height / 2);
			int size = verts.size;
			Fill(verts, uvs, cols, rect, rect2);
			if (onPostFill != null)
			{
				onPostFill(this, size, verts, uvs, cols);
			}
		}
	}

	public override void WriteToBuffers(BetterList<Vector3> v, BetterList<Vector2> u, BetterList<Color32> c, BetterList<Vector3> n, BetterList<Vector4> t)
	{
		geometry.WriteToBuffers(v, u, c, n, t);
		if (n == null)
		{
			Debug.LogWarning("Please enable generating normals in UIPanel");
			return;
		}
		int num = n.size - geometry.verts.size;
		Vector4 value = new Vector4(mMaskedColor.r, mMaskedColor.g, mMaskedColor.b, mMaskedColor.a);
		for (int num2 = n.size - 1; num2 >= num; num2--)
		{
			t[num2] = value;
		}
	}
}
