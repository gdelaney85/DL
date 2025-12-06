using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001AA RID: 426
	internal class GameServices : BaseReferenceHolder
	{
		// Token: 0x06000DC1 RID: 3521 RVA: 0x0002CEF4 File Offset: 0x0002B0F4
		internal GameServices(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0002CF00 File Offset: 0x0002B100
		internal bool IsAuthenticated()
		{
			return GameServices.GameServices_IsAuthorized(base.SelfPtr());
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0002CF10 File Offset: 0x0002B110
		internal void SignOut()
		{
			GameServices.GameServices_SignOut(base.SelfPtr());
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0002CF20 File Offset: 0x0002B120
		internal void StartAuthorizationUI()
		{
			GameServices.GameServices_StartAuthorizationUI(base.SelfPtr());
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0002CF30 File Offset: 0x0002B130
		public AchievementManager AchievementManager()
		{
			return new AchievementManager(this);
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0002CF38 File Offset: 0x0002B138
		public LeaderboardManager LeaderboardManager()
		{
			return new LeaderboardManager(this);
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x0002CF40 File Offset: 0x0002B140
		public PlayerManager PlayerManager()
		{
			return new PlayerManager(this);
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0002CF48 File Offset: 0x0002B148
		internal HandleRef AsHandle()
		{
			return base.SelfPtr();
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0002CF50 File Offset: 0x0002B150
		protected override void CallDispose(HandleRef selfPointer)
		{
			GameServices.GameServices_Dispose(selfPointer);
		}
	}
}
