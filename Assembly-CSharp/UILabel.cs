using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000336 RID: 822
[ExecuteInEditMode]
[RequireComponent(typeof(LocalizeLabel))]
[AddComponentMenu("NGUI/UI/NGUI Label")]
public class UILabel : UIWidget
{
	// Token: 0x17000399 RID: 921
	// (get) Token: 0x06001B0D RID: 6925 RVA: 0x0007BDEC File Offset: 0x00079FEC
	public int finalFontSize
	{
		get
		{
			if (this.trueTypeFont)
			{
				return Mathf.RoundToInt(this.mScale * (float)this.mFinalFontSize);
			}
			return Mathf.RoundToInt((float)this.mFinalFontSize * this.mScale);
		}
	}

	// Token: 0x1700039A RID: 922
	// (get) Token: 0x06001B0E RID: 6926 RVA: 0x0007BE28 File Offset: 0x0007A028
	// (set) Token: 0x06001B0F RID: 6927 RVA: 0x0007BE30 File Offset: 0x0007A030
	private bool shouldBeProcessed
	{
		get
		{
			return this.mShouldBeProcessed;
		}
		set
		{
			if (value)
			{
				this.mChanged = true;
				this.mShouldBeProcessed = true;
			}
			else
			{
				this.mShouldBeProcessed = false;
			}
		}
	}

	// Token: 0x1700039B RID: 923
	// (get) Token: 0x06001B10 RID: 6928 RVA: 0x0007BE60 File Offset: 0x0007A060
	public override bool isAnchoredHorizontally
	{
		get
		{
			return base.isAnchoredHorizontally || this.mOverflow == UILabel.Overflow.ResizeFreely;
		}
	}

	// Token: 0x1700039C RID: 924
	// (get) Token: 0x06001B11 RID: 6929 RVA: 0x0007BE7C File Offset: 0x0007A07C
	public override bool isAnchoredVertically
	{
		get
		{
			return base.isAnchoredVertically || this.mOverflow == UILabel.Overflow.ResizeFreely || this.mOverflow == UILabel.Overflow.ResizeHeight || this.mOverflow == UILabel.Overflow.IncreaseUntilSize;
		}
	}

	// Token: 0x1700039D RID: 925
	// (get) Token: 0x06001B12 RID: 6930 RVA: 0x0007BEB0 File Offset: 0x0007A0B0
	// (set) Token: 0x06001B13 RID: 6931 RVA: 0x0007BF10 File Offset: 0x0007A110
	public override Material material
	{
		get
		{
			if (this.mMaterial != null)
			{
				return this.mMaterial;
			}
			if (this.mFont != null)
			{
				return this.mFont.material;
			}
			if (this.mTrueTypeFont != null)
			{
				return this.mTrueTypeFont.material;
			}
			return null;
		}
		set
		{
			if (this.mMaterial != value)
			{
				base.RemoveFromPanel();
				this.mMaterial = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x1700039E RID: 926
	// (get) Token: 0x06001B14 RID: 6932 RVA: 0x0007BF44 File Offset: 0x0007A144
	// (set) Token: 0x06001B15 RID: 6933 RVA: 0x0007BF4C File Offset: 0x0007A14C
	[Obsolete("Use UILabel.bitmapFont instead")]
	public UIFont font
	{
		get
		{
			return this.bitmapFont;
		}
		set
		{
			this.bitmapFont = value;
		}
	}

	// Token: 0x1700039F RID: 927
	// (get) Token: 0x06001B16 RID: 6934 RVA: 0x0007BF58 File Offset: 0x0007A158
	// (set) Token: 0x06001B17 RID: 6935 RVA: 0x0007BF60 File Offset: 0x0007A160
	public UIFont bitmapFont
	{
		get
		{
			return this.mFont;
		}
		set
		{
			if (this.mFont != value)
			{
				base.RemoveFromPanel();
				this.mFont = value;
				this.mTrueTypeFont = null;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170003A0 RID: 928
	// (get) Token: 0x06001B18 RID: 6936 RVA: 0x0007BF90 File Offset: 0x0007A190
	// (set) Token: 0x06001B19 RID: 6937 RVA: 0x0007BFD8 File Offset: 0x0007A1D8
	public Font trueTypeFont
	{
		get
		{
			if (this.mTrueTypeFont != null)
			{
				return this.mTrueTypeFont;
			}
			return (!(this.mFont != null)) ? null : this.mFont.dynamicFont;
		}
		set
		{
			if (this.mTrueTypeFont != value)
			{
				this.SetActiveFont(null);
				base.RemoveFromPanel();
				this.mTrueTypeFont = value;
				this.shouldBeProcessed = true;
				this.mFont = null;
				this.SetActiveFont(value);
				this.ProcessAndRequest();
				if (this.mActiveTTF != null)
				{
					base.MarkAsChanged();
				}
			}
		}
	}

	// Token: 0x170003A1 RID: 929
	// (get) Token: 0x06001B1A RID: 6938 RVA: 0x0007C03C File Offset: 0x0007A23C
	// (set) Token: 0x06001B1B RID: 6939 RVA: 0x0007C054 File Offset: 0x0007A254
	public UnityEngine.Object ambigiousFont
	{
		get
		{
			return this.mFont ?? this.mTrueTypeFont;
		}
		set
		{
			UIFont uifont = value as UIFont;
			if (uifont != null)
			{
				this.bitmapFont = uifont;
			}
			else
			{
				this.trueTypeFont = (value as Font);
			}
		}
	}

	// Token: 0x170003A2 RID: 930
	// (get) Token: 0x06001B1C RID: 6940 RVA: 0x0007C08C File Offset: 0x0007A28C
	// (set) Token: 0x06001B1D RID: 6941 RVA: 0x0007C094 File Offset: 0x0007A294
	public string text
	{
		get
		{
			return this.mText;
		}
		set
		{
			if (this.mText == value)
			{
				return;
			}
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(this.mText))
				{
					this.mText = string.Empty;
					this.MarkAsChanged();
					this.ProcessAndRequest();
				}
			}
			else if (this.mText != value)
			{
				this.mText = value;
				this.MarkAsChanged();
				this.ProcessAndRequest();
			}
			if (this.autoResizeBoxCollider)
			{
				base.ResizeCollider();
			}
		}
	}

	// Token: 0x170003A3 RID: 931
	// (get) Token: 0x06001B1E RID: 6942 RVA: 0x0007C120 File Offset: 0x0007A320
	public int defaultFontSize
	{
		get
		{
			return (!(this.trueTypeFont != null)) ? ((!(this.mFont != null)) ? 16 : this.mFont.defaultSize) : this.mFontSize;
		}
	}

	// Token: 0x170003A4 RID: 932
	// (get) Token: 0x06001B1F RID: 6943 RVA: 0x0007C16C File Offset: 0x0007A36C
	// (set) Token: 0x06001B20 RID: 6944 RVA: 0x0007C174 File Offset: 0x0007A374
	public int fontSize
	{
		get
		{
			return this.mFontSize;
		}
		set
		{
			value = Mathf.Clamp(value, 0, 256);
			if (this.mFontSize != value)
			{
				this.mFontSize = value;
				this.shouldBeProcessed = true;
				this.ProcessAndRequest();
			}
		}
	}

	// Token: 0x170003A5 RID: 933
	// (get) Token: 0x06001B21 RID: 6945 RVA: 0x0007C1B0 File Offset: 0x0007A3B0
	// (set) Token: 0x06001B22 RID: 6946 RVA: 0x0007C1B8 File Offset: 0x0007A3B8
	public FontStyle fontStyle
	{
		get
		{
			return this.mFontStyle;
		}
		set
		{
			if (this.mFontStyle != value)
			{
				this.mFontStyle = value;
				this.shouldBeProcessed = true;
				this.ProcessAndRequest();
			}
		}
	}

	// Token: 0x170003A6 RID: 934
	// (get) Token: 0x06001B23 RID: 6947 RVA: 0x0007C1E8 File Offset: 0x0007A3E8
	// (set) Token: 0x06001B24 RID: 6948 RVA: 0x0007C1F0 File Offset: 0x0007A3F0
	public NGUIText.Alignment alignment
	{
		get
		{
			return this.mAlignment;
		}
		set
		{
			if (this.mAlignment != value)
			{
				this.mAlignment = value;
				this.shouldBeProcessed = true;
				this.ProcessAndRequest();
			}
		}
	}

	// Token: 0x170003A7 RID: 935
	// (get) Token: 0x06001B25 RID: 6949 RVA: 0x0007C220 File Offset: 0x0007A420
	// (set) Token: 0x06001B26 RID: 6950 RVA: 0x0007C228 File Offset: 0x0007A428
	public bool applyGradient
	{
		get
		{
			return this.mApplyGradient;
		}
		set
		{
			if (this.mApplyGradient != value)
			{
				this.mApplyGradient = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170003A8 RID: 936
	// (get) Token: 0x06001B27 RID: 6951 RVA: 0x0007C244 File Offset: 0x0007A444
	// (set) Token: 0x06001B28 RID: 6952 RVA: 0x0007C24C File Offset: 0x0007A44C
	public Color gradientTop
	{
		get
		{
			return this.mGradientTop;
		}
		set
		{
			if (this.mGradientTop != value)
			{
				this.mGradientTop = value;
				if (this.mApplyGradient)
				{
					this.MarkAsChanged();
				}
			}
		}
	}

	// Token: 0x170003A9 RID: 937
	// (get) Token: 0x06001B29 RID: 6953 RVA: 0x0007C278 File Offset: 0x0007A478
	// (set) Token: 0x06001B2A RID: 6954 RVA: 0x0007C280 File Offset: 0x0007A480
	public Color gradientBottom
	{
		get
		{
			return this.mGradientBottom;
		}
		set
		{
			if (this.mGradientBottom != value)
			{
				this.mGradientBottom = value;
				if (this.mApplyGradient)
				{
					this.MarkAsChanged();
				}
			}
		}
	}

	// Token: 0x170003AA RID: 938
	// (get) Token: 0x06001B2B RID: 6955 RVA: 0x0007C2AC File Offset: 0x0007A4AC
	// (set) Token: 0x06001B2C RID: 6956 RVA: 0x0007C2B4 File Offset: 0x0007A4B4
	public int spacingX
	{
		get
		{
			return this.mSpacingX;
		}
		set
		{
			if (this.mSpacingX != value)
			{
				this.mSpacingX = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170003AB RID: 939
	// (get) Token: 0x06001B2D RID: 6957 RVA: 0x0007C2D0 File Offset: 0x0007A4D0
	// (set) Token: 0x06001B2E RID: 6958 RVA: 0x0007C2D8 File Offset: 0x0007A4D8
	public int spacingY
	{
		get
		{
			return this.mSpacingY;
		}
		set
		{
			if (this.mSpacingY != value)
			{
				this.mSpacingY = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170003AC RID: 940
	// (get) Token: 0x06001B2F RID: 6959 RVA: 0x0007C2F4 File Offset: 0x0007A4F4
	// (set) Token: 0x06001B30 RID: 6960 RVA: 0x0007C2FC File Offset: 0x0007A4FC
	public bool useFloatSpacing
	{
		get
		{
			return this.mUseFloatSpacing;
		}
		set
		{
			if (this.mUseFloatSpacing != value)
			{
				this.mUseFloatSpacing = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170003AD RID: 941
	// (get) Token: 0x06001B31 RID: 6961 RVA: 0x0007C318 File Offset: 0x0007A518
	// (set) Token: 0x06001B32 RID: 6962 RVA: 0x0007C320 File Offset: 0x0007A520
	public float floatSpacingX
	{
		get
		{
			return this.mFloatSpacingX;
		}
		set
		{
			if (!Mathf.Approximately(this.mFloatSpacingX, value))
			{
				this.mFloatSpacingX = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170003AE RID: 942
	// (get) Token: 0x06001B33 RID: 6963 RVA: 0x0007C340 File Offset: 0x0007A540
	// (set) Token: 0x06001B34 RID: 6964 RVA: 0x0007C348 File Offset: 0x0007A548
	public float floatSpacingY
	{
		get
		{
			return this.mFloatSpacingY;
		}
		set
		{
			if (!Mathf.Approximately(this.mFloatSpacingY, value))
			{
				this.mFloatSpacingY = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170003AF RID: 943
	// (get) Token: 0x06001B35 RID: 6965 RVA: 0x0007C368 File Offset: 0x0007A568
	public float effectiveSpacingY
	{
		get
		{
			return (!this.mUseFloatSpacing) ? ((float)this.mSpacingY) : this.mFloatSpacingY;
		}
	}

	// Token: 0x170003B0 RID: 944
	// (get) Token: 0x06001B36 RID: 6966 RVA: 0x0007C388 File Offset: 0x0007A588
	public float effectiveSpacingX
	{
		get
		{
			return (!this.mUseFloatSpacing) ? ((float)this.mSpacingX) : this.mFloatSpacingX;
		}
	}

	// Token: 0x170003B1 RID: 945
	// (get) Token: 0x06001B37 RID: 6967 RVA: 0x0007C3A8 File Offset: 0x0007A5A8
	// (set) Token: 0x06001B38 RID: 6968 RVA: 0x0007C3B0 File Offset: 0x0007A5B0
	public bool overflowEllipsis
	{
		get
		{
			return this.mOverflowEllipsis;
		}
		set
		{
			if (this.mOverflowEllipsis != value)
			{
				this.mOverflowEllipsis = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170003B2 RID: 946
	// (get) Token: 0x06001B39 RID: 6969 RVA: 0x0007C3CC File Offset: 0x0007A5CC
	private bool keepCrisp
	{
		get
		{
			return this.trueTypeFont != null && this.keepCrispWhenShrunk != UILabel.Crispness.Never && this.keepCrispWhenShrunk == UILabel.Crispness.Always;
		}
	}

	// Token: 0x170003B3 RID: 947
	// (get) Token: 0x06001B3A RID: 6970 RVA: 0x0007C3F8 File Offset: 0x0007A5F8
	// (set) Token: 0x06001B3B RID: 6971 RVA: 0x0007C400 File Offset: 0x0007A600
	public bool supportEncoding
	{
		get
		{
			return this.mEncoding;
		}
		set
		{
			if (this.mEncoding != value)
			{
				this.mEncoding = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170003B4 RID: 948
	// (get) Token: 0x06001B3C RID: 6972 RVA: 0x0007C41C File Offset: 0x0007A61C
	// (set) Token: 0x06001B3D RID: 6973 RVA: 0x0007C424 File Offset: 0x0007A624
	public NGUIText.SymbolStyle symbolStyle
	{
		get
		{
			return this.mSymbols;
		}
		set
		{
			if (this.mSymbols != value)
			{
				this.mSymbols = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170003B5 RID: 949
	// (get) Token: 0x06001B3E RID: 6974 RVA: 0x0007C440 File Offset: 0x0007A640
	// (set) Token: 0x06001B3F RID: 6975 RVA: 0x0007C448 File Offset: 0x0007A648
	public UILabel.Overflow overflowMethod
	{
		get
		{
			return this.mOverflow;
		}
		set
		{
			if (this.mOverflow != value)
			{
				this.mOverflow = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170003B6 RID: 950
	// (get) Token: 0x06001B40 RID: 6976 RVA: 0x0007C464 File Offset: 0x0007A664
	// (set) Token: 0x06001B41 RID: 6977 RVA: 0x0007C46C File Offset: 0x0007A66C
	[Obsolete("Use 'width' instead")]
	public int lineWidth
	{
		get
		{
			return base.width;
		}
		set
		{
			base.width = value;
		}
	}

	// Token: 0x170003B7 RID: 951
	// (get) Token: 0x06001B42 RID: 6978 RVA: 0x0007C478 File Offset: 0x0007A678
	// (set) Token: 0x06001B43 RID: 6979 RVA: 0x0007C480 File Offset: 0x0007A680
	[Obsolete("Use 'height' instead")]
	public int lineHeight
	{
		get
		{
			return base.height;
		}
		set
		{
			base.height = value;
		}
	}

	// Token: 0x170003B8 RID: 952
	// (get) Token: 0x06001B44 RID: 6980 RVA: 0x0007C48C File Offset: 0x0007A68C
	// (set) Token: 0x06001B45 RID: 6981 RVA: 0x0007C49C File Offset: 0x0007A69C
	public bool multiLine
	{
		get
		{
			return this.mMaxLineCount != 1;
		}
		set
		{
			if (this.mMaxLineCount != 1 != value)
			{
				this.mMaxLineCount = ((!value) ? 1 : 0);
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170003B9 RID: 953
	// (get) Token: 0x06001B46 RID: 6982 RVA: 0x0007C4D8 File Offset: 0x0007A6D8
	public override Vector3[] localCorners
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText();
			}
			return base.localCorners;
		}
	}

	// Token: 0x170003BA RID: 954
	// (get) Token: 0x06001B47 RID: 6983 RVA: 0x0007C4F4 File Offset: 0x0007A6F4
	public override Vector3[] worldCorners
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText();
			}
			return base.worldCorners;
		}
	}

	// Token: 0x170003BB RID: 955
	// (get) Token: 0x06001B48 RID: 6984 RVA: 0x0007C510 File Offset: 0x0007A710
	public override Vector4 drawingDimensions
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText();
			}
			return base.drawingDimensions;
		}
	}

	// Token: 0x170003BC RID: 956
	// (get) Token: 0x06001B49 RID: 6985 RVA: 0x0007C52C File Offset: 0x0007A72C
	// (set) Token: 0x06001B4A RID: 6986 RVA: 0x0007C534 File Offset: 0x0007A734
	public int maxLineCount
	{
		get
		{
			return this.mMaxLineCount;
		}
		set
		{
			if (this.mMaxLineCount != value)
			{
				this.mMaxLineCount = Mathf.Max(value, 0);
				this.shouldBeProcessed = true;
				if (this.overflowMethod == UILabel.Overflow.ShrinkContent)
				{
					this.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x170003BD RID: 957
	// (get) Token: 0x06001B4B RID: 6987 RVA: 0x0007C568 File Offset: 0x0007A768
	// (set) Token: 0x06001B4C RID: 6988 RVA: 0x0007C570 File Offset: 0x0007A770
	public UILabel.Effect effectStyle
	{
		get
		{
			return this.mEffectStyle;
		}
		set
		{
			if (this.mEffectStyle != value)
			{
				this.mEffectStyle = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170003BE RID: 958
	// (get) Token: 0x06001B4D RID: 6989 RVA: 0x0007C58C File Offset: 0x0007A78C
	// (set) Token: 0x06001B4E RID: 6990 RVA: 0x0007C594 File Offset: 0x0007A794
	public Color effectColor
	{
		get
		{
			return this.mEffectColor;
		}
		set
		{
			if (this.mEffectColor != value)
			{
				this.mEffectColor = value;
				if (this.mEffectStyle != UILabel.Effect.None)
				{
					this.shouldBeProcessed = true;
				}
			}
		}
	}

	// Token: 0x170003BF RID: 959
	// (get) Token: 0x06001B4F RID: 6991 RVA: 0x0007C5CC File Offset: 0x0007A7CC
	// (set) Token: 0x06001B50 RID: 6992 RVA: 0x0007C5D4 File Offset: 0x0007A7D4
	public Vector2 effectDistance
	{
		get
		{
			return this.mEffectDistance;
		}
		set
		{
			if (this.mEffectDistance != value)
			{
				this.mEffectDistance = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170003C0 RID: 960
	// (get) Token: 0x06001B51 RID: 6993 RVA: 0x0007C5F8 File Offset: 0x0007A7F8
	// (set) Token: 0x06001B52 RID: 6994 RVA: 0x0007C604 File Offset: 0x0007A804
	[Obsolete("Use 'overflowMethod == UILabel.Overflow.ShrinkContent' instead")]
	public bool shrinkToFit
	{
		get
		{
			return this.mOverflow == UILabel.Overflow.ShrinkContent;
		}
		set
		{
			if (value)
			{
				this.overflowMethod = UILabel.Overflow.ShrinkContent;
			}
		}
	}

	// Token: 0x170003C1 RID: 961
	// (get) Token: 0x06001B53 RID: 6995 RVA: 0x0007C614 File Offset: 0x0007A814
	public string processedText
	{
		get
		{
			if (this.mLastWidth != this.mWidth || this.mLastHeight != this.mHeight)
			{
				this.mLastWidth = this.mWidth;
				this.mLastHeight = this.mHeight;
				this.mShouldBeProcessed = true;
			}
			if (this.shouldBeProcessed)
			{
				this.ProcessText();
			}
			return this.mProcessedText;
		}
	}

	// Token: 0x170003C2 RID: 962
	// (get) Token: 0x06001B54 RID: 6996 RVA: 0x0007C67C File Offset: 0x0007A87C
	public Vector2 printedSize
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText();
			}
			return this.mCalculatedSize;
		}
	}

	// Token: 0x170003C3 RID: 963
	// (get) Token: 0x06001B55 RID: 6997 RVA: 0x0007C698 File Offset: 0x0007A898
	public override Vector2 localSize
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText();
			}
			return base.localSize;
		}
	}

	// Token: 0x170003C4 RID: 964
	// (get) Token: 0x06001B56 RID: 6998 RVA: 0x0007C6B4 File Offset: 0x0007A8B4
	private bool isValid
	{
		get
		{
			return this.mFont != null || this.mTrueTypeFont != null;
		}
	}

	// Token: 0x06001B57 RID: 6999 RVA: 0x0007C6E4 File Offset: 0x0007A8E4
	protected override void OnInit()
	{
		base.OnInit();
		UILabel.mList.Add(this);
		this.SetActiveFont(this.trueTypeFont);
	}

	// Token: 0x06001B58 RID: 7000 RVA: 0x0007C710 File Offset: 0x0007A910
	protected override void OnDisable()
	{
		this.SetActiveFont(null);
		UILabel.mList.Remove(this);
		base.OnDisable();
	}

	// Token: 0x06001B59 RID: 7001 RVA: 0x0007C72C File Offset: 0x0007A92C
	protected void SetActiveFont(Font fnt)
	{
		if (this.mActiveTTF != fnt)
		{
			Font font = this.mActiveTTF;
			int num;
			if (font != null && UILabel.mFontUsage.TryGetValue(font, out num))
			{
				num = Mathf.Max(0, --num);
				if (num == 0)
				{
					UILabel.mFontUsage.Remove(font);
				}
				else
				{
					UILabel.mFontUsage[font] = num;
				}
			}
			this.mActiveTTF = fnt;
			if (fnt != null)
			{
				int num2 = 0;
				UILabel.mFontUsage[fnt] = num2 + 1;
			}
		}
	}

	// Token: 0x06001B5A RID: 7002 RVA: 0x0007C7C8 File Offset: 0x0007A9C8
	private static void OnFontChanged(Font font)
	{
		for (int i = 0; i < UILabel.mList.size; i++)
		{
			UILabel uilabel = UILabel.mList[i];
			if (uilabel != null)
			{
				Font trueTypeFont = uilabel.trueTypeFont;
				if (trueTypeFont == font)
				{
					trueTypeFont.RequestCharactersInTexture(uilabel.mText, uilabel.mFinalFontSize, uilabel.mFontStyle);
					uilabel.RemoveFromPanel();
					uilabel.CreatePanel();
					if (UILabel.mTempPanelList == null)
					{
						UILabel.mTempPanelList = new List<UIPanel>();
					}
					if (!UILabel.mTempPanelList.Contains(uilabel.panel))
					{
						UILabel.mTempPanelList.Add(uilabel.panel);
					}
				}
			}
		}
		if (UILabel.mTempPanelList != null)
		{
			int j = 0;
			int count = UILabel.mTempPanelList.Count;
			while (j < count)
			{
				UIPanel uipanel = UILabel.mTempPanelList[j];
				uipanel.Refresh();
				j++;
			}
			UILabel.mTempPanelList.Clear();
		}
	}

	// Token: 0x06001B5B RID: 7003 RVA: 0x0007C8C0 File Offset: 0x0007AAC0
	public override Vector3[] GetSides(Transform relativeTo)
	{
		if (this.shouldBeProcessed)
		{
			this.ProcessText();
		}
		return base.GetSides(relativeTo);
	}

	// Token: 0x06001B5C RID: 7004 RVA: 0x0007C8DC File Offset: 0x0007AADC
	protected override void UpgradeFrom265()
	{
		this.ProcessText(true, true);
		if (this.mShrinkToFit)
		{
			this.overflowMethod = UILabel.Overflow.ShrinkContent;
			this.mMaxLineCount = 0;
		}
		if (this.mMaxLineWidth != 0)
		{
			base.width = this.mMaxLineWidth;
			this.overflowMethod = ((this.mMaxLineCount <= 0) ? UILabel.Overflow.ShrinkContent : UILabel.Overflow.ResizeHeight);
		}
		else
		{
			this.overflowMethod = UILabel.Overflow.ResizeFreely;
		}
		if (this.mMaxLineHeight != 0)
		{
			base.height = this.mMaxLineHeight;
		}
		if (this.mFont != null)
		{
			int defaultSize = this.mFont.defaultSize;
			if (base.height < defaultSize)
			{
				base.height = defaultSize;
			}
			this.fontSize = defaultSize;
		}
		this.mMaxLineWidth = 0;
		this.mMaxLineHeight = 0;
		this.mShrinkToFit = false;
		NGUITools.UpdateWidgetCollider(base.gameObject, true);
	}

	// Token: 0x06001B5D RID: 7005 RVA: 0x0007C9B8 File Offset: 0x0007ABB8
	protected override void OnAnchor()
	{
		if (this.mOverflow == UILabel.Overflow.ResizeFreely)
		{
			if (base.isFullyAnchored)
			{
				this.mOverflow = UILabel.Overflow.ShrinkContent;
			}
		}
		else if (this.mOverflow == UILabel.Overflow.ResizeHeight && this.topAnchor.target != null && this.bottomAnchor.target != null)
		{
			this.mOverflow = UILabel.Overflow.ShrinkContent;
		}
		base.OnAnchor();
	}

	// Token: 0x06001B5E RID: 7006 RVA: 0x0007CA30 File Offset: 0x0007AC30
	private void ProcessAndRequest()
	{
		if (this.ambigiousFont != null)
		{
			this.ProcessText();
		}
	}

	// Token: 0x06001B5F RID: 7007 RVA: 0x0007CA4C File Offset: 0x0007AC4C
	protected override void OnEnable()
	{
		base.OnEnable();
		if (!UILabel.mTexRebuildAdded)
		{
			UILabel.mTexRebuildAdded = true;
			Font.textureRebuilt += UILabel.OnFontChanged;
		}
	}

	// Token: 0x06001B60 RID: 7008 RVA: 0x0007CA78 File Offset: 0x0007AC78
	protected override void OnStart()
	{
		base.OnStart();
		if (this.mLineWidth > 0f)
		{
			this.mMaxLineWidth = Mathf.RoundToInt(this.mLineWidth);
			this.mLineWidth = 0f;
		}
		if (!this.mMultiline)
		{
			this.mMaxLineCount = 1;
			this.mMultiline = true;
		}
		this.mPremultiply = (this.material != null && this.material.shader != null && this.material.shader.name.Contains("Premultiplied"));
		this.ProcessAndRequest();
		if (this.trueTypeFont != null && this._localizeLabel.ChangeLocalization)
		{
			Debug.LogError("This label is not using Dragon Land Localized version. Change me please!!!", base.gameObject);
		}
	}

	// Token: 0x06001B61 RID: 7009 RVA: 0x0007CB54 File Offset: 0x0007AD54
	protected override void Awake()
	{
		base.Awake();
		this.GetLocalizationComponent();
	}

	// Token: 0x06001B62 RID: 7010 RVA: 0x0007CB64 File Offset: 0x0007AD64
	private void GetLocalizationComponent()
	{
		if (this._localizeLabel == null)
		{
			this._localizeLabel = base.GetComponent<LocalizeLabel>();
		}
	}

	// Token: 0x06001B63 RID: 7011 RVA: 0x0007CB84 File Offset: 0x0007AD84
	public void SetText(string text, bool toUp = false)
	{
		this.GetLocalizationComponent();
		this._localizeLabel.SetText(text, toUp);
	}

	// Token: 0x06001B64 RID: 7012 RVA: 0x0007CB9C File Offset: 0x0007AD9C
	public void SetKey(string key, bool toUp = false)
	{
		this.GetLocalizationComponent();
		this._localizeLabel.SetKey(key, toUp);
	}

	// Token: 0x06001B65 RID: 7013 RVA: 0x0007CBB4 File Offset: 0x0007ADB4
	public void SetKey(string key, bool toUp, params string[] parameters)
	{
		this.GetLocalizationComponent();
		this._localizeLabel.SetKey(key, toUp, parameters);
	}

	// Token: 0x06001B66 RID: 7014 RVA: 0x0007CBCC File Offset: 0x0007ADCC
	public void SetKey(string[] parameters)
	{
		this.GetLocalizationComponent();
		this._localizeLabel.SetKey(parameters);
	}

	// Token: 0x06001B67 RID: 7015 RVA: 0x0007CBE0 File Offset: 0x0007ADE0
	public void Clear()
	{
		this.GetLocalizationComponent();
		this._localizeLabel.Clear();
	}

	// Token: 0x06001B68 RID: 7016 RVA: 0x0007CBF4 File Offset: 0x0007ADF4
	public void ChangeLocalization(bool changeLocalization)
	{
		this.GetLocalizationComponent();
		this._localizeLabel.ChangeLocalization = changeLocalization;
	}

	// Token: 0x06001B69 RID: 7017 RVA: 0x0007CC08 File Offset: 0x0007AE08
	public void SetLocalizedLabel(bool value)
	{
		this.GetLocalizationComponent();
		this._localizeLabel.ChangeLocalization = value;
	}

	// Token: 0x06001B6A RID: 7018 RVA: 0x0007CC1C File Offset: 0x0007AE1C
	public override void MarkAsChanged()
	{
		this.shouldBeProcessed = true;
		base.MarkAsChanged();
	}

	// Token: 0x06001B6B RID: 7019 RVA: 0x0007CC2C File Offset: 0x0007AE2C
	public void ProcessText()
	{
		this.ProcessText(false, true);
	}

	// Token: 0x06001B6C RID: 7020 RVA: 0x0007CC38 File Offset: 0x0007AE38
	private void ProcessText(bool legacyMode, bool full)
	{
		if (!this.isValid)
		{
			return;
		}
		this.mChanged = true;
		this.shouldBeProcessed = false;
		float num = this.mDrawRegion.z - this.mDrawRegion.x;
		float num2 = this.mDrawRegion.w - this.mDrawRegion.y;
		NGUIText.rectWidth = ((!legacyMode) ? base.width : ((this.mMaxLineWidth == 0) ? 1000000 : this.mMaxLineWidth));
		NGUIText.rectHeight = ((!legacyMode) ? base.height : ((this.mMaxLineHeight == 0) ? 1000000 : this.mMaxLineHeight));
		NGUIText.regionWidth = ((num == 1f) ? NGUIText.rectWidth : Mathf.RoundToInt((float)NGUIText.rectWidth * num));
		NGUIText.regionHeight = ((num2 == 1f) ? NGUIText.rectHeight : Mathf.RoundToInt((float)NGUIText.rectHeight * num2));
		this.mFinalFontSize = Mathf.Abs((!legacyMode) ? this.defaultFontSize : Mathf.RoundToInt(base.cachedTransform.localScale.x));
		this.mScale = 1f;
		if (NGUIText.regionWidth < 1 || NGUIText.regionHeight < 0)
		{
			this.mProcessedText = string.Empty;
			return;
		}
		bool flag = this.trueTypeFont != null;
		if (flag && this.keepCrisp)
		{
			UIRoot root = base.root;
			if (root != null)
			{
				this.mDensity = ((!(root != null)) ? 1f : root.pixelSizeAdjustment);
			}
		}
		else
		{
			this.mDensity = 1f;
		}
		if (full)
		{
			this.UpdateNGUIText();
		}
		if (this.mOverflow == UILabel.Overflow.ResizeFreely)
		{
			NGUIText.rectWidth = 1000000;
			NGUIText.regionWidth = 1000000;
		}
		if (this.mOverflow == UILabel.Overflow.ResizeFreely || this.mOverflow == UILabel.Overflow.ResizeHeight)
		{
			NGUIText.rectHeight = 1000000;
			NGUIText.regionHeight = 1000000;
		}
		if (this.mFinalFontSize > 0)
		{
			bool keepCrisp = this.keepCrisp;
			for (int i = this.mFinalFontSize; i > 0; i--)
			{
				if (keepCrisp)
				{
					this.mFinalFontSize = i;
					NGUIText.fontSize = this.mFinalFontSize;
				}
				else
				{
					this.mScale = (float)i / (float)this.mFinalFontSize;
					NGUIText.fontScale = ((!flag) ? ((float)this.mFontSize / (float)this.mFont.defaultSize * this.mScale) : this.mScale);
				}
				NGUIText.Update(false);
				int num3 = 0;
				bool flag2 = NGUIText.WrapText(this.mText, out this.mProcessedText, out num3, true, false, this.mOverflowEllipsis && this.mOverflow == UILabel.Overflow.ClampContent);
				if (this.mOverflow != UILabel.Overflow.ShrinkContent || flag2)
				{
					if (this.mOverflow == UILabel.Overflow.ResizeFreely)
					{
						this.mCalculatedSize = NGUIText.CalculatePrintedSize(this.mProcessedText);
						this.mWidth = Mathf.Max(this.minWidth, Mathf.RoundToInt(this.mCalculatedSize.x));
						if (num != 1f)
						{
							this.mWidth = Mathf.RoundToInt((float)this.mWidth / num);
						}
						this.mHeight = Mathf.Max(this.minHeight, Mathf.RoundToInt(this.mCalculatedSize.y));
						if (num2 != 1f)
						{
							this.mHeight = Mathf.RoundToInt((float)this.mHeight / num2);
						}
						if ((this.mWidth & 1) == 1)
						{
							this.mWidth++;
						}
						if ((this.mHeight & 1) == 1)
						{
							this.mHeight++;
						}
					}
					else if (this.mOverflow == UILabel.Overflow.IncreaseUntilSize)
					{
						if (this.mMaxWidgetToFit == null)
						{
							if (Application.isPlaying)
							{
								Debug.LogError("Needs a widget attached if wants to Increase until size", this);
							}
							goto IL_68E;
						}
						NGUIText.rectWidth = this.mMaxWidgetToFit.width;
						NGUIText.regionWidth = ((num == 1f) ? this.mMaxWidgetToFit.width : Mathf.RoundToInt((float)this.mMaxWidgetToFit.width * num));
						NGUIText.rectHeight = this.mMaxWidgetToFit.height;
						NGUIText.regionHeight = ((num2 == 1f) ? this.mMaxWidgetToFit.height : Mathf.RoundToInt((float)this.mMaxWidgetToFit.height * num2));
						if (!NGUIText.WrapText(this.mText, out this.mProcessedText, out num3, true, false, this.mOverflowEllipsis && this.mOverflow == UILabel.Overflow.ClampContent) && num3 == 2)
						{
							if (--i > 1)
							{
								goto IL_68E;
							}
							break;
						}
						else
						{
							this.mCalculatedSize = NGUIText.CalculatePrintedSize(this.mProcessedText);
							this.mWidth = Mathf.Max(this.minWidth, Mathf.RoundToInt(this.mCalculatedSize.x));
							if ((float)this.mWidth != 1f)
							{
								this.mWidth = Mathf.RoundToInt((float)this.mWidth / num);
							}
							this.mHeight = Mathf.Max(this.minHeight, Mathf.RoundToInt(this.mCalculatedSize.y));
							if (num2 != 1f)
							{
								this.mHeight = Mathf.RoundToInt((float)this.mHeight / num2);
							}
							if ((this.mWidth & 1) == 1)
							{
								this.mWidth++;
							}
							if ((this.mHeight & 1) == 1)
							{
								this.mHeight++;
							}
						}
					}
					else if (this.mOverflow == UILabel.Overflow.ResizeHeight)
					{
						this.mCalculatedSize = NGUIText.CalculatePrintedSize(this.mProcessedText);
						this.mHeight = Mathf.Max(this.minHeight, Mathf.RoundToInt(this.mCalculatedSize.y));
						if (num2 != 1f)
						{
							this.mHeight = Mathf.RoundToInt((float)this.mHeight / num2);
						}
						if ((this.mHeight & 1) == 1)
						{
							this.mHeight++;
						}
					}
					else
					{
						this.mCalculatedSize = NGUIText.CalculatePrintedSize(this.mProcessedText);
					}
					if (legacyMode)
					{
						base.width = Mathf.RoundToInt(this.mCalculatedSize.x);
						base.height = Mathf.RoundToInt(this.mCalculatedSize.y);
						base.cachedTransform.localScale = Vector3.one;
					}
					break;
				}
				if (--i <= 1)
				{
					break;
				}
				IL_68E:;
			}
		}
		else
		{
			base.cachedTransform.localScale = Vector3.one;
			this.mProcessedText = string.Empty;
			this.mScale = 1f;
		}
		if (full)
		{
			NGUIText.bitmapFont = null;
			NGUIText.dynamicFont = null;
		}
	}

	// Token: 0x06001B6D RID: 7021 RVA: 0x0007D320 File Offset: 0x0007B520
	public override void MakePixelPerfect()
	{
		if (this.ambigiousFont != null)
		{
			Vector3 localPosition = base.cachedTransform.localPosition;
			localPosition.x = (float)Mathf.RoundToInt(localPosition.x);
			localPosition.y = (float)Mathf.RoundToInt(localPosition.y);
			localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
			base.cachedTransform.localPosition = localPosition;
			base.cachedTransform.localScale = Vector3.one;
			if (this.mOverflow == UILabel.Overflow.ResizeFreely)
			{
				this.AssumeNaturalSize();
			}
			else
			{
				int width = base.width;
				int height = base.height;
				UILabel.Overflow overflow = this.mOverflow;
				if (overflow != UILabel.Overflow.ResizeHeight)
				{
					this.mWidth = 100000;
				}
				this.mHeight = 100000;
				this.mOverflow = UILabel.Overflow.ShrinkContent;
				this.ProcessText(false, true);
				this.mOverflow = overflow;
				int num = Mathf.RoundToInt(this.mCalculatedSize.x);
				int num2 = Mathf.RoundToInt(this.mCalculatedSize.y);
				num = Mathf.Max(num, base.minWidth);
				num2 = Mathf.Max(num2, base.minHeight);
				if ((num & 1) == 1)
				{
					num++;
				}
				if ((num2 & 1) == 1)
				{
					num2++;
				}
				this.mWidth = Mathf.Max(width, num);
				this.mHeight = Mathf.Max(height, num2);
				this.MarkAsChanged();
			}
		}
		else
		{
			base.MakePixelPerfect();
		}
	}

	// Token: 0x06001B6E RID: 7022 RVA: 0x0007D490 File Offset: 0x0007B690
	public void AssumeNaturalSize()
	{
		if (this.ambigiousFont != null)
		{
			this.mWidth = 100000;
			this.mHeight = 100000;
			this.ProcessText(false, true);
			this.mWidth = Mathf.RoundToInt(this.mCalculatedSize.x);
			this.mHeight = Mathf.RoundToInt(this.mCalculatedSize.y);
			if ((this.mWidth & 1) == 1)
			{
				this.mWidth++;
			}
			if ((this.mHeight & 1) == 1)
			{
				this.mHeight++;
			}
			this.MarkAsChanged();
		}
	}

	// Token: 0x06001B6F RID: 7023 RVA: 0x0007D538 File Offset: 0x0007B738
	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector3 worldPos)
	{
		return this.GetCharacterIndexAtPosition(worldPos, false);
	}

	// Token: 0x06001B70 RID: 7024 RVA: 0x0007D544 File Offset: 0x0007B744
	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector2 localPos)
	{
		return this.GetCharacterIndexAtPosition(localPos, false);
	}

	// Token: 0x06001B71 RID: 7025 RVA: 0x0007D550 File Offset: 0x0007B750
	public int GetCharacterIndexAtPosition(Vector3 worldPos, bool precise)
	{
		Vector2 localPos = base.cachedTransform.InverseTransformPoint(worldPos);
		return this.GetCharacterIndexAtPosition(localPos, precise);
	}

	// Token: 0x06001B72 RID: 7026 RVA: 0x0007D578 File Offset: 0x0007B778
	public int GetCharacterIndexAtPosition(Vector2 localPos, bool precise)
	{
		if (this.isValid)
		{
			string processedText = this.processedText;
			if (string.IsNullOrEmpty(processedText))
			{
				return 0;
			}
			this.UpdateNGUIText();
			if (precise)
			{
				NGUIText.PrintExactCharacterPositions(processedText, UILabel.mTempVerts, UILabel.mTempIndices);
			}
			else
			{
				NGUIText.PrintApproximateCharacterPositions(processedText, UILabel.mTempVerts, UILabel.mTempIndices);
			}
			if (UILabel.mTempVerts.size > 0)
			{
				this.ApplyOffset(UILabel.mTempVerts, 0);
				int result = (!precise) ? NGUIText.GetApproximateCharacterIndex(UILabel.mTempVerts, UILabel.mTempIndices, localPos) : NGUIText.GetExactCharacterIndex(UILabel.mTempVerts, UILabel.mTempIndices, localPos);
				UILabel.mTempVerts.Clear();
				UILabel.mTempIndices.Clear();
				NGUIText.bitmapFont = null;
				NGUIText.dynamicFont = null;
				return result;
			}
			NGUIText.bitmapFont = null;
			NGUIText.dynamicFont = null;
		}
		return 0;
	}

	// Token: 0x06001B73 RID: 7027 RVA: 0x0007D650 File Offset: 0x0007B850
	public string GetWordAtPosition(Vector3 worldPos)
	{
		int characterIndexAtPosition = this.GetCharacterIndexAtPosition(worldPos, true);
		return this.GetWordAtCharacterIndex(characterIndexAtPosition);
	}

	// Token: 0x06001B74 RID: 7028 RVA: 0x0007D670 File Offset: 0x0007B870
	public string GetWordAtPosition(Vector2 localPos)
	{
		int characterIndexAtPosition = this.GetCharacterIndexAtPosition(localPos, true);
		return this.GetWordAtCharacterIndex(characterIndexAtPosition);
	}

	// Token: 0x06001B75 RID: 7029 RVA: 0x0007D690 File Offset: 0x0007B890
	public string GetWordAtCharacterIndex(int characterIndex)
	{
		if (characterIndex != -1 && characterIndex < this.mText.Length)
		{
			int num = this.mText.LastIndexOfAny(new char[]
			{
				' ',
				'\n'
			}, characterIndex) + 1;
			int num2 = this.mText.IndexOfAny(new char[]
			{
				' ',
				'\n',
				',',
				'.'
			}, characterIndex);
			if (num2 == -1)
			{
				num2 = this.mText.Length;
			}
			if (num != num2)
			{
				int num3 = num2 - num;
				if (num3 > 0)
				{
					string text = this.mText.Substring(num, num3);
					return NGUIText.StripSymbols(text);
				}
			}
		}
		return null;
	}

	// Token: 0x06001B76 RID: 7030 RVA: 0x0007D730 File Offset: 0x0007B930
	public string GetUrlAtPosition(Vector3 worldPos)
	{
		return this.GetUrlAtCharacterIndex(this.GetCharacterIndexAtPosition(worldPos, true));
	}

	// Token: 0x06001B77 RID: 7031 RVA: 0x0007D740 File Offset: 0x0007B940
	public string GetUrlAtPosition(Vector2 localPos)
	{
		return this.GetUrlAtCharacterIndex(this.GetCharacterIndexAtPosition(localPos, true));
	}

	// Token: 0x06001B78 RID: 7032 RVA: 0x0007D750 File Offset: 0x0007B950
	public string GetUrlAtCharacterIndex(int characterIndex)
	{
		if (characterIndex != -1 && characterIndex < this.mText.Length - 6)
		{
			int num;
			if (this.mText[characterIndex] == '[' && this.mText[characterIndex + 1] == 'u' && this.mText[characterIndex + 2] == 'r' && this.mText[characterIndex + 3] == 'l' && this.mText[characterIndex + 4] == '=')
			{
				num = characterIndex;
			}
			else
			{
				num = this.mText.LastIndexOf("[url=", characterIndex);
			}
			if (num == -1)
			{
				return null;
			}
			num += 5;
			int num2 = this.mText.IndexOf("]", num);
			if (num2 == -1)
			{
				return null;
			}
			int num3 = this.mText.IndexOf("[/url]", num2);
			if (num3 == -1 || characterIndex <= num3)
			{
				return this.mText.Substring(num, num2 - num);
			}
		}
		return null;
	}

	// Token: 0x06001B79 RID: 7033 RVA: 0x0007D850 File Offset: 0x0007BA50
	public int GetCharacterIndex(int currentIndex, KeyCode key)
	{
		if (this.isValid)
		{
			string processedText = this.processedText;
			if (string.IsNullOrEmpty(processedText))
			{
				return 0;
			}
			int defaultFontSize = this.defaultFontSize;
			this.UpdateNGUIText();
			NGUIText.PrintApproximateCharacterPositions(processedText, UILabel.mTempVerts, UILabel.mTempIndices);
			if (UILabel.mTempVerts.size > 0)
			{
				this.ApplyOffset(UILabel.mTempVerts, 0);
				int i = 0;
				while (i < UILabel.mTempIndices.size)
				{
					if (UILabel.mTempIndices[i] == currentIndex)
					{
						Vector2 pos = UILabel.mTempVerts[i];
						if (key == KeyCode.UpArrow)
						{
							pos.y += (float)defaultFontSize + this.effectiveSpacingY;
						}
						else if (key == KeyCode.DownArrow)
						{
							pos.y -= (float)defaultFontSize + this.effectiveSpacingY;
						}
						else if (key == KeyCode.Home)
						{
							pos.x -= 1000f;
						}
						else if (key == KeyCode.End)
						{
							pos.x += 1000f;
						}
						int approximateCharacterIndex = NGUIText.GetApproximateCharacterIndex(UILabel.mTempVerts, UILabel.mTempIndices, pos);
						if (approximateCharacterIndex == currentIndex)
						{
							break;
						}
						UILabel.mTempVerts.Clear();
						UILabel.mTempIndices.Clear();
						return approximateCharacterIndex;
					}
					else
					{
						i++;
					}
				}
				UILabel.mTempVerts.Clear();
				UILabel.mTempIndices.Clear();
			}
			NGUIText.bitmapFont = null;
			NGUIText.dynamicFont = null;
			if (key == KeyCode.UpArrow || key == KeyCode.Home)
			{
				return 0;
			}
			if (key == KeyCode.DownArrow || key == KeyCode.End)
			{
				return processedText.Length;
			}
		}
		return currentIndex;
	}

	// Token: 0x06001B7A RID: 7034 RVA: 0x0007DA10 File Offset: 0x0007BC10
	public void PrintOverlay(int start, int end, UIGeometry caret, UIGeometry highlight, Color caretColor, Color highlightColor)
	{
		if (caret != null)
		{
			caret.Clear();
		}
		if (highlight != null)
		{
			highlight.Clear();
		}
		if (!this.isValid)
		{
			return;
		}
		string processedText = this.processedText;
		this.UpdateNGUIText();
		int size = caret.verts.size;
		Vector2 item = new Vector2(0.5f, 0.5f);
		float finalAlpha = this.finalAlpha;
		if (highlight != null && start != end)
		{
			int size2 = highlight.verts.size;
			NGUIText.PrintCaretAndSelection(processedText, start, end, caret.verts, highlight.verts);
			if (highlight.verts.size > size2)
			{
				this.ApplyOffset(highlight.verts, size2);
				Color32 item2 = new Color(highlightColor.r, highlightColor.g, highlightColor.b, highlightColor.a * finalAlpha);
				for (int i = size2; i < highlight.verts.size; i++)
				{
					highlight.uvs.Add(item);
					highlight.cols.Add(item2);
				}
			}
		}
		else
		{
			NGUIText.PrintCaretAndSelection(processedText, start, end, caret.verts, null);
		}
		this.ApplyOffset(caret.verts, size);
		Color32 item3 = new Color(caretColor.r, caretColor.g, caretColor.b, caretColor.a * finalAlpha);
		for (int j = size; j < caret.verts.size; j++)
		{
			caret.uvs.Add(item);
			caret.cols.Add(item3);
		}
		NGUIText.bitmapFont = null;
		NGUIText.dynamicFont = null;
	}

	// Token: 0x06001B7B RID: 7035 RVA: 0x0007DBC0 File Offset: 0x0007BDC0
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		if (!this.isValid)
		{
			return;
		}
		int num = verts.size;
		Color color = base.color;
		color.a = this.finalAlpha;
		if (this.mFont != null && this.mFont.premultipliedAlphaShader)
		{
			color = NGUITools.ApplyPMA(color);
		}
		if (QualitySettings.activeColorSpace == ColorSpace.Linear)
		{
			color.r = Mathf.GammaToLinearSpace(color.r);
			color.g = Mathf.GammaToLinearSpace(color.g);
			color.b = Mathf.GammaToLinearSpace(color.b);
			color.a = Mathf.GammaToLinearSpace(color.a);
		}
		string processedText = this.processedText;
		int size = verts.size;
		this.UpdateNGUIText();
		NGUIText.tint = color;
		NGUIText.Print(processedText, verts, uvs, cols);
		NGUIText.bitmapFont = null;
		NGUIText.dynamicFont = null;
		Vector2 vector = this.ApplyOffset(verts, size);
		if (this.mFont != null && this.mFont.packedFontShader)
		{
			return;
		}
		if (this.effectStyle != UILabel.Effect.None)
		{
			int size2 = verts.size;
			vector.x = this.mEffectDistance.x;
			vector.y = this.mEffectDistance.y;
			this.ApplyShadow(verts, uvs, cols, num, size2, vector.x, -vector.y);
			if (this.effectStyle == UILabel.Effect.Outline || this.effectStyle == UILabel.Effect.Outline8)
			{
				num = size2;
				size2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, size2, -vector.x, vector.y);
				num = size2;
				size2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, size2, vector.x, vector.y);
				num = size2;
				size2 = verts.size;
				this.ApplyShadow(verts, uvs, cols, num, size2, -vector.x, -vector.y);
				if (this.effectStyle == UILabel.Effect.Outline8)
				{
					num = size2;
					size2 = verts.size;
					this.ApplyShadow(verts, uvs, cols, num, size2, -vector.x, 0f);
					num = size2;
					size2 = verts.size;
					this.ApplyShadow(verts, uvs, cols, num, size2, vector.x, 0f);
					num = size2;
					size2 = verts.size;
					this.ApplyShadow(verts, uvs, cols, num, size2, 0f, vector.y);
					num = size2;
					size2 = verts.size;
					this.ApplyShadow(verts, uvs, cols, num, size2, 0f, -vector.y);
				}
			}
		}
		if (this.onPostFill != null)
		{
			this.onPostFill(this, num, verts, uvs, cols);
		}
	}

	// Token: 0x06001B7C RID: 7036 RVA: 0x0007DE60 File Offset: 0x0007C060
	public Vector2 ApplyOffset(BetterList<Vector3> verts, int start)
	{
		Vector2 pivotOffset = base.pivotOffset;
		float num = Mathf.Lerp(0f, (float)(-(float)this.mWidth), pivotOffset.x);
		float num2 = Mathf.Lerp((float)this.mHeight, 0f, pivotOffset.y) + Mathf.Lerp(this.mCalculatedSize.y - (float)this.mHeight, 0f, pivotOffset.y);
		num = Mathf.Round(num);
		num2 = Mathf.Round(num2);
		for (int i = start; i < verts.size; i++)
		{
			Vector3[] buffer = verts.buffer;
			int num3 = i;
			buffer[num3].x = buffer[num3].x + num;
			Vector3[] buffer2 = verts.buffer;
			int num4 = i;
			buffer2[num4].y = buffer2[num4].y + num2;
		}
		return new Vector2(num, num2);
	}

	// Token: 0x06001B7D RID: 7037 RVA: 0x0007DF2C File Offset: 0x0007C12C
	public void ApplyShadow(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols, int start, int end, float x, float y)
	{
		Color color = this.mEffectColor;
		color.a *= this.finalAlpha;
		Color32 color2 = (!(this.bitmapFont != null) || !this.bitmapFont.premultipliedAlphaShader) ? color : NGUITools.ApplyPMA(color);
		for (int i = start; i < end; i++)
		{
			verts.Add(verts.buffer[i]);
			uvs.Add(uvs.buffer[i]);
			cols.Add(cols.buffer[i]);
			Vector3 vector = verts.buffer[i];
			vector.x += x;
			vector.y += y;
			verts.buffer[i] = vector;
			Color32 color3 = cols.buffer[i];
			if (color3.a == 255)
			{
				cols.buffer[i] = color2;
			}
			else
			{
				Color color4 = color;
				color4.a = (float)color3.a / 255f * color.a;
				cols.buffer[i] = ((!(this.bitmapFont != null) || !this.bitmapFont.premultipliedAlphaShader) ? color4 : NGUITools.ApplyPMA(color4));
			}
		}
	}

	// Token: 0x06001B7E RID: 7038 RVA: 0x0007E0C4 File Offset: 0x0007C2C4
	public int CalculateOffsetToFit(string text)
	{
		this.UpdateNGUIText();
		NGUIText.encoding = false;
		NGUIText.symbolStyle = NGUIText.SymbolStyle.None;
		int result = NGUIText.CalculateOffsetToFit(text);
		NGUIText.bitmapFont = null;
		NGUIText.dynamicFont = null;
		return result;
	}

	// Token: 0x06001B7F RID: 7039 RVA: 0x0007E0F8 File Offset: 0x0007C2F8
	public void SetCurrentProgress()
	{
		if (UIProgressBar.current != null)
		{
			this.text = UIProgressBar.current.value.ToString("F");
		}
	}

	// Token: 0x06001B80 RID: 7040 RVA: 0x0007E134 File Offset: 0x0007C334
	public void SetCurrentPercent()
	{
		if (UIProgressBar.current != null)
		{
			this.text = Mathf.RoundToInt(UIProgressBar.current.value * 100f) + "%";
		}
	}

	// Token: 0x06001B81 RID: 7041 RVA: 0x0007E17C File Offset: 0x0007C37C
	public void SetCurrentSelection()
	{
		if (UIPopupList.current != null)
		{
			this.text = ((!UIPopupList.current.isLocalized) ? UIPopupList.current.value : Localization.Get(UIPopupList.current.value));
		}
	}

	// Token: 0x06001B82 RID: 7042 RVA: 0x0007E1CC File Offset: 0x0007C3CC
	public bool Wrap(string text, out string final)
	{
		return this.Wrap(text, out final, 1000000);
	}

	// Token: 0x06001B83 RID: 7043 RVA: 0x0007E1DC File Offset: 0x0007C3DC
	public bool Wrap(string text, out string final, int height)
	{
		this.UpdateNGUIText();
		NGUIText.rectHeight = height;
		NGUIText.regionHeight = height;
		int num;
		bool result = NGUIText.WrapText(text, out final, out num, false);
		NGUIText.bitmapFont = null;
		NGUIText.dynamicFont = null;
		return result;
	}

	// Token: 0x06001B84 RID: 7044 RVA: 0x0007E214 File Offset: 0x0007C414
	public void UpdateNGUIText()
	{
		Font trueTypeFont = this.trueTypeFont;
		bool flag = trueTypeFont != null;
		NGUIText.fontSize = this.mFinalFontSize;
		NGUIText.fontStyle = this.mFontStyle;
		NGUIText.rectWidth = this.mWidth;
		NGUIText.rectHeight = this.mHeight;
		NGUIText.regionWidth = Mathf.RoundToInt((float)this.mWidth * (this.mDrawRegion.z - this.mDrawRegion.x));
		NGUIText.regionHeight = Mathf.RoundToInt((float)this.mHeight * (this.mDrawRegion.w - this.mDrawRegion.y));
		NGUIText.gradient = (this.mApplyGradient && (this.mFont == null || !this.mFont.packedFontShader));
		NGUIText.gradientTop = this.mGradientTop;
		NGUIText.gradientBottom = this.mGradientBottom;
		NGUIText.encoding = this.mEncoding;
		NGUIText.premultiply = this.mPremultiply;
		NGUIText.symbolStyle = this.mSymbols;
		NGUIText.maxLines = this.mMaxLineCount;
		NGUIText.spacingX = this.effectiveSpacingX;
		NGUIText.spacingY = this.effectiveSpacingY;
		NGUIText.fontScale = ((!flag) ? ((float)this.mFontSize / (float)this.mFont.defaultSize * this.mScale) : this.mScale);
		if (this.mFont != null)
		{
			NGUIText.bitmapFont = this.mFont;
			for (;;)
			{
				UIFont replacement = NGUIText.bitmapFont.replacement;
				if (replacement == null)
				{
					break;
				}
				NGUIText.bitmapFont = replacement;
			}
			if (NGUIText.bitmapFont.isDynamic)
			{
				NGUIText.dynamicFont = NGUIText.bitmapFont.dynamicFont;
				NGUIText.bitmapFont = null;
			}
			else
			{
				NGUIText.dynamicFont = null;
			}
		}
		else
		{
			NGUIText.dynamicFont = trueTypeFont;
			NGUIText.bitmapFont = null;
		}
		if (flag && this.keepCrisp)
		{
			UIRoot root = base.root;
			if (root != null)
			{
				NGUIText.pixelDensity = ((!(root != null)) ? 1f : root.pixelSizeAdjustment);
			}
		}
		else
		{
			NGUIText.pixelDensity = 1f;
		}
		if (this.mDensity != NGUIText.pixelDensity)
		{
			this.ProcessText(false, false);
			NGUIText.rectWidth = this.mWidth;
			NGUIText.rectHeight = this.mHeight;
			NGUIText.regionWidth = Mathf.RoundToInt((float)this.mWidth * (this.mDrawRegion.z - this.mDrawRegion.x));
			NGUIText.regionHeight = Mathf.RoundToInt((float)this.mHeight * (this.mDrawRegion.w - this.mDrawRegion.y));
		}
		if (this.alignment == NGUIText.Alignment.Automatic)
		{
			UIWidget.Pivot pivot = base.pivot;
			if (pivot == UIWidget.Pivot.Left || pivot == UIWidget.Pivot.TopLeft || pivot == UIWidget.Pivot.BottomLeft)
			{
				NGUIText.alignment = NGUIText.Alignment.Left;
			}
			else if (pivot == UIWidget.Pivot.Right || pivot == UIWidget.Pivot.TopRight || pivot == UIWidget.Pivot.BottomRight)
			{
				NGUIText.alignment = NGUIText.Alignment.Right;
			}
			else
			{
				NGUIText.alignment = NGUIText.Alignment.Center;
			}
		}
		else
		{
			NGUIText.alignment = this.alignment;
		}
		NGUIText.Update();
	}

	// Token: 0x06001B85 RID: 7045 RVA: 0x0007E53C File Offset: 0x0007C73C
	private void OnApplicationPause(bool paused)
	{
		if (!paused && this.mTrueTypeFont != null)
		{
			this.Invalidate(false);
		}
	}

	// Token: 0x0400142A RID: 5162
	public UILabel.Crispness keepCrispWhenShrunk = UILabel.Crispness.OnDesktop;

	// Token: 0x0400142B RID: 5163
	[HideInInspector]
	[SerializeField]
	private Font mTrueTypeFont;

	// Token: 0x0400142C RID: 5164
	[HideInInspector]
	[SerializeField]
	private UIFont mFont;

	// Token: 0x0400142D RID: 5165
	[HideInInspector]
	[Multiline(6)]
	[SerializeField]
	private string mText = string.Empty;

	// Token: 0x0400142E RID: 5166
	[HideInInspector]
	[SerializeField]
	private int mFontSize = 16;

	// Token: 0x0400142F RID: 5167
	[HideInInspector]
	[SerializeField]
	private FontStyle mFontStyle;

	// Token: 0x04001430 RID: 5168
	[SerializeField]
	[HideInInspector]
	private NGUIText.Alignment mAlignment;

	// Token: 0x04001431 RID: 5169
	[HideInInspector]
	[SerializeField]
	private bool mEncoding = true;

	// Token: 0x04001432 RID: 5170
	[HideInInspector]
	[SerializeField]
	private int mMaxLineCount;

	// Token: 0x04001433 RID: 5171
	[HideInInspector]
	[SerializeField]
	private UILabel.Effect mEffectStyle;

	// Token: 0x04001434 RID: 5172
	[SerializeField]
	[HideInInspector]
	private Color mEffectColor = Color.black;

	// Token: 0x04001435 RID: 5173
	[HideInInspector]
	[SerializeField]
	private NGUIText.SymbolStyle mSymbols = NGUIText.SymbolStyle.Normal;

	// Token: 0x04001436 RID: 5174
	[HideInInspector]
	[SerializeField]
	private Vector2 mEffectDistance = Vector2.one;

	// Token: 0x04001437 RID: 5175
	[HideInInspector]
	[SerializeField]
	private UILabel.Overflow mOverflow;

	// Token: 0x04001438 RID: 5176
	[SerializeField]
	[HideInInspector]
	private Material mMaterial;

	// Token: 0x04001439 RID: 5177
	[HideInInspector]
	[SerializeField]
	private bool mApplyGradient;

	// Token: 0x0400143A RID: 5178
	[SerializeField]
	[HideInInspector]
	private Color mGradientTop = Color.white;

	// Token: 0x0400143B RID: 5179
	[HideInInspector]
	[SerializeField]
	private Color mGradientBottom = new Color(0.7f, 0.7f, 0.7f);

	// Token: 0x0400143C RID: 5180
	[SerializeField]
	[HideInInspector]
	private int mSpacingX;

	// Token: 0x0400143D RID: 5181
	[SerializeField]
	[HideInInspector]
	private int mSpacingY;

	// Token: 0x0400143E RID: 5182
	[SerializeField]
	[HideInInspector]
	private bool mUseFloatSpacing;

	// Token: 0x0400143F RID: 5183
	[SerializeField]
	[HideInInspector]
	private float mFloatSpacingX;

	// Token: 0x04001440 RID: 5184
	[SerializeField]
	[HideInInspector]
	private float mFloatSpacingY;

	// Token: 0x04001441 RID: 5185
	[SerializeField]
	[HideInInspector]
	private bool mOverflowEllipsis;

	// Token: 0x04001442 RID: 5186
	[SerializeField]
	[HideInInspector]
	private bool mShrinkToFit;

	// Token: 0x04001443 RID: 5187
	[SerializeField]
	[HideInInspector]
	private int mMaxLineWidth;

	// Token: 0x04001444 RID: 5188
	[SerializeField]
	[HideInInspector]
	private int mMaxLineHeight;

	// Token: 0x04001445 RID: 5189
	[SerializeField]
	[HideInInspector]
	private float mLineWidth;

	// Token: 0x04001446 RID: 5190
	[SerializeField]
	[HideInInspector]
	private bool mMultiline = true;

	// Token: 0x04001447 RID: 5191
	private LocalizeLabel _localizeLabel;

	// Token: 0x04001448 RID: 5192
	[NonSerialized]
	private Font mActiveTTF;

	// Token: 0x04001449 RID: 5193
	[NonSerialized]
	private float mDensity = 1f;

	// Token: 0x0400144A RID: 5194
	[NonSerialized]
	private bool mShouldBeProcessed = true;

	// Token: 0x0400144B RID: 5195
	[NonSerialized]
	private string mProcessedText;

	// Token: 0x0400144C RID: 5196
	[NonSerialized]
	private bool mPremultiply;

	// Token: 0x0400144D RID: 5197
	[NonSerialized]
	private Vector2 mCalculatedSize = Vector2.zero;

	// Token: 0x0400144E RID: 5198
	[NonSerialized]
	private float mScale = 1f;

	// Token: 0x0400144F RID: 5199
	[NonSerialized]
	private int mFinalFontSize;

	// Token: 0x04001450 RID: 5200
	[NonSerialized]
	private int mLastWidth;

	// Token: 0x04001451 RID: 5201
	[NonSerialized]
	private int mLastHeight;

	// Token: 0x04001452 RID: 5202
	[SerializeField]
	[HideInInspector]
	private UIWidget mMaxWidgetToFit;

	// Token: 0x04001453 RID: 5203
	private static BetterList<UILabel> mList = new BetterList<UILabel>();

	// Token: 0x04001454 RID: 5204
	private static Dictionary<Font, int> mFontUsage = new Dictionary<Font, int>();

	// Token: 0x04001455 RID: 5205
	private static List<UIPanel> mTempPanelList;

	// Token: 0x04001456 RID: 5206
	private static bool mTexRebuildAdded = false;

	// Token: 0x04001457 RID: 5207
	private static BetterList<Vector3> mTempVerts = new BetterList<Vector3>();

	// Token: 0x04001458 RID: 5208
	private static BetterList<int> mTempIndices = new BetterList<int>();

	// Token: 0x02000337 RID: 823
	public enum Effect
	{
		// Token: 0x0400145A RID: 5210
		None,
		// Token: 0x0400145B RID: 5211
		Shadow,
		// Token: 0x0400145C RID: 5212
		Outline,
		// Token: 0x0400145D RID: 5213
		Outline8
	}

	// Token: 0x02000338 RID: 824
	public enum Overflow
	{
		// Token: 0x0400145F RID: 5215
		ShrinkContent,
		// Token: 0x04001460 RID: 5216
		ClampContent,
		// Token: 0x04001461 RID: 5217
		ResizeFreely,
		// Token: 0x04001462 RID: 5218
		ResizeHeight,
		// Token: 0x04001463 RID: 5219
		IncreaseUntilSize
	}

	// Token: 0x02000339 RID: 825
	public enum Crispness
	{
		// Token: 0x04001465 RID: 5221
		Never,
		// Token: 0x04001466 RID: 5222
		OnDesktop,
		// Token: 0x04001467 RID: 5223
		Always
	}
}
