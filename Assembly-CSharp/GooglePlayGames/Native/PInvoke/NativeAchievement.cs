using System;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.BasicApi;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001B3 RID: 435
	internal class NativeAchievement : BaseReferenceHolder
	{
		// Token: 0x06000E12 RID: 3602 RVA: 0x0002DBDC File Offset: 0x0002BDDC
		internal NativeAchievement(IntPtr selfPointer) : base(selfPointer)
		{
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x0002DBE8 File Offset: 0x0002BDE8
		internal uint CurrentSteps()
		{
			return GooglePlayGames.Native.Cwrapper.Achievement.Achievement_CurrentSteps(base.SelfPtr());
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0002DBF8 File Offset: 0x0002BDF8
		internal string Description()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => GooglePlayGames.Native.Cwrapper.Achievement.Achievement_Description(base.SelfPtr(), out_string, out_size));
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0002DC0C File Offset: 0x0002BE0C
		internal string Id()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => GooglePlayGames.Native.Cwrapper.Achievement.Achievement_Id(base.SelfPtr(), out_string, out_size));
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0002DC20 File Offset: 0x0002BE20
		internal string Name()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => GooglePlayGames.Native.Cwrapper.Achievement.Achievement_Name(base.SelfPtr(), out_string, out_size));
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0002DC34 File Offset: 0x0002BE34
		internal Types.AchievementState State()
		{
			return GooglePlayGames.Native.Cwrapper.Achievement.Achievement_State(base.SelfPtr());
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0002DC44 File Offset: 0x0002BE44
		internal uint TotalSteps()
		{
			return GooglePlayGames.Native.Cwrapper.Achievement.Achievement_TotalSteps(base.SelfPtr());
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0002DC54 File Offset: 0x0002BE54
		internal Types.AchievementType Type()
		{
			return GooglePlayGames.Native.Cwrapper.Achievement.Achievement_Type(base.SelfPtr());
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0002DC64 File Offset: 0x0002BE64
		internal ulong LastModifiedTime()
		{
			if (GooglePlayGames.Native.Cwrapper.Achievement.Achievement_Valid(base.SelfPtr()))
			{
				return GooglePlayGames.Native.Cwrapper.Achievement.Achievement_LastModifiedTime(base.SelfPtr());
			}
			return 0UL;
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0002DC90 File Offset: 0x0002BE90
		internal ulong getXP()
		{
			return GooglePlayGames.Native.Cwrapper.Achievement.Achievement_XP(base.SelfPtr());
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0002DCA0 File Offset: 0x0002BEA0
		internal string getRevealedImageUrl()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => GooglePlayGames.Native.Cwrapper.Achievement.Achievement_RevealedIconUrl(base.SelfPtr(), out_string, out_size));
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0002DCB4 File Offset: 0x0002BEB4
		internal string getUnlockedImageUrl()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => GooglePlayGames.Native.Cwrapper.Achievement.Achievement_UnlockedIconUrl(base.SelfPtr(), out_string, out_size));
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0002DCC8 File Offset: 0x0002BEC8
		protected override void CallDispose(HandleRef selfPointer)
		{
			GooglePlayGames.Native.Cwrapper.Achievement.Achievement_Dispose(selfPointer);
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0002DCD0 File Offset: 0x0002BED0
		internal GooglePlayGames.BasicApi.Achievement AsAchievement()
		{
			GooglePlayGames.BasicApi.Achievement achievement = new GooglePlayGames.BasicApi.Achievement();
			achievement.Id = this.Id();
			achievement.Name = this.Name();
			achievement.Description = this.Description();
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
			ulong num = this.LastModifiedTime();
			if (num == 18446744073709551615UL)
			{
				num = 0UL;
			}
			achievement.LastModifiedTime = dateTime.AddMilliseconds(num);
			achievement.Points = this.getXP();
			achievement.RevealedImageUrl = this.getRevealedImageUrl();
			achievement.UnlockedImageUrl = this.getUnlockedImageUrl();
			if (this.Type() == Types.AchievementType.INCREMENTAL)
			{
				achievement.IsIncremental = true;
				achievement.CurrentSteps = (int)this.CurrentSteps();
				achievement.TotalSteps = (int)this.TotalSteps();
			}
			achievement.IsRevealed = (this.State() == Types.AchievementState.REVEALED);
			achievement.IsUnlocked = (this.State() == Types.AchievementState.UNLOCKED);
			return achievement;
		}

		// Token: 0x0400093E RID: 2366
		private const ulong MinusOne = 18446744073709551615UL;
	}
}
