using System;

namespace DG.Tweening
{
	// Token: 0x02000267 RID: 615
	public static class DOTweenAnimationExtensions
	{
		// Token: 0x0600135B RID: 4955 RVA: 0x00045B34 File Offset: 0x00043D34
		public static bool IsSameOrSubclassOf(this Type t, Type tBase)
		{
			return t.IsSubclassOf(tBase) || t == tBase;
		}
	}
}
