using System;
using UnityEngine;

// Token: 0x02000D3D RID: 3389
public class ScreenResolution
{
	// Token: 0x06006494 RID: 25748 RVA: 0x001D91A4 File Offset: 0x001D73A4
	private ScreenResolution()
	{
		this._screenResolutionWidth = (float)Screen.width;
		this._screenResolutionHeight = (float)Screen.height;
		this._screenDPI = Screen.dpi;
		this._screenResolutionDefaultWidth = 1334f;
		this._screenResolutionDefaultHeight = 750f;
		this._aspectRatio = Mathf.Round(this._screenResolutionWidth / this._screenResolutionHeight * 10f) / 10f;
	}

	// Token: 0x17000B4B RID: 2891
	// (get) Token: 0x06006495 RID: 25749 RVA: 0x001D9214 File Offset: 0x001D7414
	public static ScreenResolution Instance
	{
		get
		{
			if (ScreenResolution._screenResolution == null)
			{
				ScreenResolution._screenResolution = new ScreenResolution();
			}
			return ScreenResolution._screenResolution;
		}
	}

	// Token: 0x17000B4C RID: 2892
	// (get) Token: 0x06006496 RID: 25750 RVA: 0x001D9230 File Offset: 0x001D7430
	public float DeviceHeight
	{
		get
		{
			return this._screenResolutionHeight / this._screenDPI;
		}
	}

	// Token: 0x17000B4D RID: 2893
	// (get) Token: 0x06006497 RID: 25751 RVA: 0x001D9240 File Offset: 0x001D7440
	public ScreenResolution.deviceSize DeviceSize
	{
		get
		{
			if (this.IsMobile)
			{
				return ScreenResolution.deviceSize.MOBILE;
			}
			if (this.IsTabletMini)
			{
				return ScreenResolution.deviceSize.TABLET_MINI;
			}
			if (this.IsTablet)
			{
				return ScreenResolution.deviceSize.TABLET;
			}
			return ScreenResolution.deviceSize.UNKNOWN;
		}
	}

	// Token: 0x17000B4E RID: 2894
	// (get) Token: 0x06006498 RID: 25752 RVA: 0x001D9278 File Offset: 0x001D7478
	public bool IsMobile
	{
		get
		{
			return this.DeviceHeight < 3.8f;
		}
	}

	// Token: 0x17000B4F RID: 2895
	// (get) Token: 0x06006499 RID: 25753 RVA: 0x001D9288 File Offset: 0x001D7488
	public bool IsTabletMini
	{
		get
		{
			return this.DeviceHeight >= 3.8f && this.DeviceHeight < 5f;
		}
	}

	// Token: 0x17000B50 RID: 2896
	// (get) Token: 0x0600649A RID: 25754 RVA: 0x001D92B8 File Offset: 0x001D74B8
	public bool IsTablet
	{
		get
		{
			return this.DeviceHeight >= 5f;
		}
	}

	// Token: 0x17000B51 RID: 2897
	// (get) Token: 0x0600649B RID: 25755 RVA: 0x001D92CC File Offset: 0x001D74CC
	public bool IsDifferentThanMobile
	{
		get
		{
			return this.DeviceHeight >= 3.8f;
		}
	}

	// Token: 0x17000B52 RID: 2898
	// (get) Token: 0x0600649C RID: 25756 RVA: 0x001D92E0 File Offset: 0x001D74E0
	public bool IsAspectRatioBaseMobile
	{
		get
		{
			return this._aspectRatio >= 1.5f;
		}
	}

	// Token: 0x17000B53 RID: 2899
	// (get) Token: 0x0600649D RID: 25757 RVA: 0x001D92F4 File Offset: 0x001D74F4
	public bool IsAspectRatioBaseTablet
	{
		get
		{
			return this._aspectRatio < 1.5f;
		}
	}

	// Token: 0x17000B54 RID: 2900
	// (get) Token: 0x0600649E RID: 25758 RVA: 0x001D9304 File Offset: 0x001D7504
	public bool IsAspectRatioPanoramic
	{
		get
		{
			return this._aspectRatio >= 1.6f;
		}
	}

	// Token: 0x17000B55 RID: 2901
	// (get) Token: 0x0600649F RID: 25759 RVA: 0x001D9318 File Offset: 0x001D7518
	public bool IsLowResolution
	{
		get
		{
			return !RenderData.CheckIfHD();
		}
	}

	// Token: 0x17000B56 RID: 2902
	// (get) Token: 0x060064A0 RID: 25760 RVA: 0x001D932C File Offset: 0x001D752C
	public float AspectRatio
	{
		get
		{
			return this._aspectRatio;
		}
	}

	// Token: 0x17000B57 RID: 2903
	// (get) Token: 0x060064A1 RID: 25761 RVA: 0x001D9334 File Offset: 0x001D7534
	public float GetScreenResolutionDefaultWidth
	{
		get
		{
			return this._screenResolutionDefaultWidth;
		}
	}

	// Token: 0x17000B58 RID: 2904
	// (get) Token: 0x060064A2 RID: 25762 RVA: 0x001D933C File Offset: 0x001D753C
	public float GetScreenResolutionDefaultHeight
	{
		get
		{
			return this._screenResolutionDefaultHeight;
		}
	}

	// Token: 0x17000B59 RID: 2905
	// (get) Token: 0x060064A3 RID: 25763 RVA: 0x001D9344 File Offset: 0x001D7544
	public int GetScreenResolutionWidth
	{
		get
		{
			return (int)this._screenResolutionWidth;
		}
	}

	// Token: 0x17000B5A RID: 2906
	// (get) Token: 0x060064A4 RID: 25764 RVA: 0x001D9350 File Offset: 0x001D7550
	public int GetScreenResolutionHeight
	{
		get
		{
			return (int)this._screenResolutionHeight;
		}
	}

	// Token: 0x17000B5B RID: 2907
	// (get) Token: 0x060064A5 RID: 25765 RVA: 0x001D935C File Offset: 0x001D755C
	public float GetScreenDPI
	{
		get
		{
			return this._screenDPI;
		}
	}

	// Token: 0x060064A6 RID: 25766 RVA: 0x001D9364 File Offset: 0x001D7564
	public float GetFactorToMoveInScreenHeight()
	{
		return this._screenResolutionDefaultHeight / this._screenResolutionHeight;
	}

	// Token: 0x060064A7 RID: 25767 RVA: 0x001D9374 File Offset: 0x001D7574
	public float GetFactorToMoveInScreenWidth()
	{
		return this._screenResolutionDefaultWidth / this._screenResolutionWidth;
	}

	// Token: 0x0400565F RID: 22111
	private const float kMaxSizeForMobile = 3.8f;

	// Token: 0x04005660 RID: 22112
	private const float kMaxSizeForTabletMini = 5f;

	// Token: 0x04005661 RID: 22113
	private const float kAspectRatioBaseMobile = 1.5f;

	// Token: 0x04005662 RID: 22114
	private const float kAspectRatioBaseTablet = 1.3f;

	// Token: 0x04005663 RID: 22115
	private const float kAspectRatioPanoramic = 1.6f;

	// Token: 0x04005664 RID: 22116
	private const float kWidthResolutionDefault = 1334f;

	// Token: 0x04005665 RID: 22117
	private const float kHeightResolutionDefault = 750f;

	// Token: 0x04005666 RID: 22118
	private float _screenResolutionWidth;

	// Token: 0x04005667 RID: 22119
	private float _screenResolutionHeight;

	// Token: 0x04005668 RID: 22120
	private float _screenResolutionDefaultWidth;

	// Token: 0x04005669 RID: 22121
	private float _screenResolutionDefaultHeight;

	// Token: 0x0400566A RID: 22122
	private float _screenDPI;

	// Token: 0x0400566B RID: 22123
	private float _aspectRatio;

	// Token: 0x0400566C RID: 22124
	private static ScreenResolution _screenResolution;

	// Token: 0x02000D3E RID: 3390
	public enum deviceSize
	{
		// Token: 0x0400566E RID: 22126
		UNKNOWN,
		// Token: 0x0400566F RID: 22127
		MOBILE,
		// Token: 0x04005670 RID: 22128
		TABLET_MINI,
		// Token: 0x04005671 RID: 22129
		TABLET
	}
}
