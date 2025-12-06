using System;

// Token: 0x020004C2 RID: 1218
public class NavigationUIData
{
	// Token: 0x060027D5 RID: 10197 RVA: 0x000BC3FC File Offset: 0x000BA5FC
	public NavigationUIData(string nameButton, string left, string right, string up, string down, bool generic, string name_no_generic_button, string typeButton, bool first_clickable, string type_highlight, float scrollviewOffset, float scalefactorhighlight, float rotationArrow)
	{
		this._nameButton = nameButton;
		this._left = left;
		this._right = right;
		this._up = up;
		this._down = down;
		this._generic = generic;
		this._nameSpecificButton = name_no_generic_button;
		this._firstClick = first_clickable;
		this._scrollviewOffset = scrollviewOffset;
		this._scalefactorhighlight = scalefactorhighlight;
		this._rotationArrow = rotationArrow;
		try
		{
			if (type_highlight.Length == 0)
			{
				this._typeHighlight = TypeHightLightEnum.NO_HIGHLIGHT;
			}
			else
			{
				object obj = Enum.Parse(typeof(TypeHightLightEnum), type_highlight.ToUpper());
				if (obj != null)
				{
					this._typeHighlight = (TypeHightLightEnum)((int)obj);
				}
				else
				{
					this._typeHighlight = TypeHightLightEnum.NO_HIGHLIGHT;
				}
			}
		}
		catch
		{
		}
		try
		{
			if (typeButton.Length == 0)
			{
				this._typeButton = TypeButtonNavigationEnum.NO_BUTTON;
			}
			else
			{
				object obj2 = Enum.Parse(typeof(TypeButtonNavigationEnum), typeButton.ToUpper());
				if (obj2 != null)
				{
					this._typeButton = (TypeButtonNavigationEnum)((int)obj2);
				}
				else
				{
					this._typeButton = TypeButtonNavigationEnum.NO_BUTTON;
				}
			}
		}
		catch
		{
		}
	}

	// Token: 0x170005D3 RID: 1491
	// (get) Token: 0x060027D6 RID: 10198 RVA: 0x000BC548 File Offset: 0x000BA748
	public string NameButton
	{
		get
		{
			return this._nameButton;
		}
	}

	// Token: 0x170005D4 RID: 1492
	// (get) Token: 0x060027D7 RID: 10199 RVA: 0x000BC550 File Offset: 0x000BA750
	public string LeftButton
	{
		get
		{
			return this._left;
		}
	}

	// Token: 0x170005D5 RID: 1493
	// (get) Token: 0x060027D8 RID: 10200 RVA: 0x000BC558 File Offset: 0x000BA758
	public string RightButton
	{
		get
		{
			return this._right;
		}
	}

	// Token: 0x170005D6 RID: 1494
	// (get) Token: 0x060027D9 RID: 10201 RVA: 0x000BC560 File Offset: 0x000BA760
	public string UpButton
	{
		get
		{
			return this._up;
		}
	}

	// Token: 0x170005D7 RID: 1495
	// (get) Token: 0x060027DA RID: 10202 RVA: 0x000BC568 File Offset: 0x000BA768
	public string DownButton
	{
		get
		{
			return this._down;
		}
	}

	// Token: 0x170005D8 RID: 1496
	// (get) Token: 0x060027DB RID: 10203 RVA: 0x000BC570 File Offset: 0x000BA770
	public bool IsGeneric
	{
		get
		{
			return this._generic;
		}
	}

	// Token: 0x170005D9 RID: 1497
	// (get) Token: 0x060027DC RID: 10204 RVA: 0x000BC578 File Offset: 0x000BA778
	public string NameSpecificButton
	{
		get
		{
			return this._nameSpecificButton;
		}
	}

	// Token: 0x170005DA RID: 1498
	// (get) Token: 0x060027DD RID: 10205 RVA: 0x000BC580 File Offset: 0x000BA780
	public TypeButtonNavigationEnum TypeButton
	{
		get
		{
			return this._typeButton;
		}
	}

	// Token: 0x170005DB RID: 1499
	// (get) Token: 0x060027DE RID: 10206 RVA: 0x000BC588 File Offset: 0x000BA788
	public bool FirstClick
	{
		get
		{
			return this._firstClick;
		}
	}

	// Token: 0x170005DC RID: 1500
	// (get) Token: 0x060027DF RID: 10207 RVA: 0x000BC590 File Offset: 0x000BA790
	public TypeHightLightEnum TypeHighlight
	{
		get
		{
			return this._typeHighlight;
		}
	}

	// Token: 0x170005DD RID: 1501
	// (get) Token: 0x060027E0 RID: 10208 RVA: 0x000BC598 File Offset: 0x000BA798
	public float ScrollViewOffset
	{
		get
		{
			return this._scrollviewOffset;
		}
	}

	// Token: 0x170005DE RID: 1502
	// (get) Token: 0x060027E1 RID: 10209 RVA: 0x000BC5A0 File Offset: 0x000BA7A0
	public float ScaleFactorHighlight
	{
		get
		{
			return this._scalefactorhighlight;
		}
	}

	// Token: 0x170005DF RID: 1503
	// (get) Token: 0x060027E2 RID: 10210 RVA: 0x000BC5A8 File Offset: 0x000BA7A8
	public float RotationArrow
	{
		get
		{
			return this._rotationArrow;
		}
	}

	// Token: 0x04001C98 RID: 7320
	private string _nameButton;

	// Token: 0x04001C99 RID: 7321
	private string _left;

	// Token: 0x04001C9A RID: 7322
	private string _right;

	// Token: 0x04001C9B RID: 7323
	private string _up;

	// Token: 0x04001C9C RID: 7324
	private string _down;

	// Token: 0x04001C9D RID: 7325
	private bool _generic;

	// Token: 0x04001C9E RID: 7326
	private string _nameSpecificButton;

	// Token: 0x04001C9F RID: 7327
	private TypeButtonNavigationEnum _typeButton;

	// Token: 0x04001CA0 RID: 7328
	private bool _firstClick;

	// Token: 0x04001CA1 RID: 7329
	private float _scrollviewOffset;

	// Token: 0x04001CA2 RID: 7330
	private TypeHightLightEnum _typeHighlight;

	// Token: 0x04001CA3 RID: 7331
	private float _scalefactorhighlight;

	// Token: 0x04001CA4 RID: 7332
	private float _rotationArrow;
}
