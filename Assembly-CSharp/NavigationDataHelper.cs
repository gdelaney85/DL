using System;

// Token: 0x020004BF RID: 1215
public static class NavigationDataHelper
{
	// Token: 0x060027D2 RID: 10194 RVA: 0x000BC3E4 File Offset: 0x000BA5E4
	public static bool IsScrollButton(TypeButtonNavigationEnum type)
	{
		return type == TypeButtonNavigationEnum.SCROLL;
	}

	// Token: 0x060027D3 RID: 10195 RVA: 0x000BC3EC File Offset: 0x000BA5EC
	public static bool IsNodeButton(TypeButtonNavigationEnum type)
	{
		return type == TypeButtonNavigationEnum.NODE;
	}

	// Token: 0x060027D4 RID: 10196 RVA: 0x000BC3F4 File Offset: 0x000BA5F4
	public static bool IsStaticButton(TypeButtonNavigationEnum type)
	{
		return type == TypeButtonNavigationEnum.STATIC;
	}
}
