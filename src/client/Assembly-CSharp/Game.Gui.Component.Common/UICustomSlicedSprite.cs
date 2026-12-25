using UnityEngine;

namespace Game.Gui.Component.Common
{
	[ExecuteInEditMode]
	public class UICustomSlicedSprite : UISprite
	{
		[SerializeField]
		private Vector4 _borderToExtend = Vector4.zero;

		[SerializeField]
		private Vector4 _borderSize = Vector4.zero;

		public Vector4 CustomBorder
		{
			get
			{
				return _borderToExtend;
			}
			set
			{
				_borderToExtend = value;
			}
		}

		public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
		{
			Texture texture = mainTexture;
			if (!(texture == null))
			{
				if (mSprite == null)
				{
					mSprite = base.atlas.GetSprite(base.spriteName);
				}
				UISpriteData uISpriteData = mSprite;
				if (uISpriteData != null)
				{
					SlicedFill(texture, uISpriteData, verts, uvs, cols);
					ExtendedFill(texture, uISpriteData, verts, uvs, cols);
				}
			}
		}

		protected override void Awake()
		{
			base.Awake();
		}

		private void SlicedFill(Texture t, UISpriteData s, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
		{
			Rect rect = new Rect((float)s.x + _borderToExtend.x, (float)s.y + _borderToExtend.w, (float)s.width - _borderToExtend.x - _borderToExtend.z, (float)s.height - _borderToExtend.y - _borderToExtend.w);
			Rect rect2 = new Rect(rect.x + (float)s.borderLeft, rect.y + (float)s.borderTop, rect.width - (float)s.borderLeft - (float)s.borderRight, rect.height - (float)s.borderBottom - (float)s.borderTop);
			rect = NGUIMath.ConvertToTexCoords(rect, t.width, t.height);
			rect2 = NGUIMath.ConvertToTexCoords(rect2, t.width, t.height);
			Fill(verts, uvs, cols, rect, rect2);
		}

		private void ExtendedFill(Texture t, UISpriteData s, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
		{
			if (!_borderToExtend.Equals(Vector4.zero) && !_borderSize.Equals(Vector4.zero))
			{
				Rect rect = new Rect(s.x, s.y, s.width, s.height);
				Rect rect2 = new Rect((float)s.x + _borderToExtend.x, (float)s.y + _borderToExtend.w, (float)s.width - _borderToExtend.x - _borderToExtend.z, (float)s.height - _borderToExtend.y - _borderToExtend.w);
				rect = NGUIMath.ConvertToTexCoords(rect, t.width, t.height);
				rect2 = NGUIMath.ConvertToTexCoords(rect2, t.width, t.height);
				FillExtendedBorder(verts, uvs, cols, rect, rect2);
			}
		}

		private void FillExtendedBorder(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, Rect outer, Rect inner)
		{
			Color32 item = base.drawingColor;
			Vector4 vector = drawingDimensions;
			UIBasicSprite.mTempPos[1].x = vector.x;
			UIBasicSprite.mTempPos[1].y = vector.y;
			UIBasicSprite.mTempPos[2].x = vector.z;
			UIBasicSprite.mTempPos[2].y = vector.w;
			if (mFlip == Flip.Horizontally || mFlip == Flip.Both)
			{
				UIBasicSprite.mTempPos[0].x = UIBasicSprite.mTempPos[1].x - _borderSize.z;
				UIBasicSprite.mTempPos[3].x = UIBasicSprite.mTempPos[2].x + _borderSize.x;
				UIBasicSprite.mTempUVs[3].x = outer.xMin;
				UIBasicSprite.mTempUVs[2].x = inner.xMin;
				UIBasicSprite.mTempUVs[1].x = inner.xMax;
				UIBasicSprite.mTempUVs[0].x = outer.xMax;
			}
			else
			{
				UIBasicSprite.mTempPos[0].x = UIBasicSprite.mTempPos[1].x - _borderSize.x;
				UIBasicSprite.mTempPos[3].x = UIBasicSprite.mTempPos[2].x + _borderSize.z;
				UIBasicSprite.mTempUVs[0].x = outer.xMin;
				UIBasicSprite.mTempUVs[1].x = inner.xMin;
				UIBasicSprite.mTempUVs[2].x = inner.xMax;
				UIBasicSprite.mTempUVs[3].x = outer.xMax;
			}
			if (mFlip == Flip.Vertically || mFlip == Flip.Both)
			{
				UIBasicSprite.mTempPos[0].y = UIBasicSprite.mTempPos[1].y - _borderSize.w;
				UIBasicSprite.mTempPos[3].y = UIBasicSprite.mTempPos[2].y + _borderSize.y;
				UIBasicSprite.mTempUVs[3].y = outer.yMin;
				UIBasicSprite.mTempUVs[2].y = inner.yMin;
				UIBasicSprite.mTempUVs[1].y = inner.yMax;
				UIBasicSprite.mTempUVs[0].y = outer.yMax;
			}
			else
			{
				UIBasicSprite.mTempPos[0].y = UIBasicSprite.mTempPos[1].y - _borderSize.y;
				UIBasicSprite.mTempPos[3].y = UIBasicSprite.mTempPos[2].y + _borderSize.w;
				UIBasicSprite.mTempUVs[0].y = outer.yMin;
				UIBasicSprite.mTempUVs[1].y = inner.yMin;
				UIBasicSprite.mTempUVs[2].y = inner.yMax;
				UIBasicSprite.mTempUVs[3].y = outer.yMax;
			}
			for (int i = 0; i < 3; i++)
			{
				int num = i + 1;
				for (int j = 0; j < 3; j++)
				{
					int num2 = j + 1;
					if (i != 1 || j != 1)
					{
						verts.Add(new Vector3(UIBasicSprite.mTempPos[i].x, UIBasicSprite.mTempPos[j].y));
						verts.Add(new Vector3(UIBasicSprite.mTempPos[i].x, UIBasicSprite.mTempPos[num2].y));
						verts.Add(new Vector3(UIBasicSprite.mTempPos[num].x, UIBasicSprite.mTempPos[num2].y));
						verts.Add(new Vector3(UIBasicSprite.mTempPos[num].x, UIBasicSprite.mTempPos[j].y));
						uvs.Add(new Vector2(UIBasicSprite.mTempUVs[i].x, UIBasicSprite.mTempUVs[j].y));
						uvs.Add(new Vector2(UIBasicSprite.mTempUVs[i].x, UIBasicSprite.mTempUVs[num2].y));
						uvs.Add(new Vector2(UIBasicSprite.mTempUVs[num].x, UIBasicSprite.mTempUVs[num2].y));
						uvs.Add(new Vector2(UIBasicSprite.mTempUVs[num].x, UIBasicSprite.mTempUVs[j].y));
						cols.Add(item);
						cols.Add(item);
						cols.Add(item);
						cols.Add(item);
					}
				}
			}
		}
	}
}
