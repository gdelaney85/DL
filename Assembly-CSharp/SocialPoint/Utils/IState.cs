using System;

namespace SocialPoint.Utils
{
	// Token: 0x020005AD RID: 1453
	public interface IState : ICloneable
	{
		// Token: 0x060031F8 RID: 12792
		void OnStateLoad();

		// Token: 0x060031F9 RID: 12793
		void OnStateUnload();

		// Token: 0x060031FA RID: 12794
		void OnStateEnter();

		// Token: 0x060031FB RID: 12795
		void OnStateExit();

		// Token: 0x060031FC RID: 12796
		void Update();

		// Token: 0x060031FD RID: 12797
		void FixedUpdate();
	}
}
