using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	// Token: 0x020001C2 RID: 450
	internal class NativeScorePage : BaseReferenceHolder
	{
		// Token: 0x06000EB0 RID: 3760 RVA: 0x0002EC48 File Offset: 0x0002CE48
		internal NativeScorePage(IntPtr selfPtr) : base(selfPtr)
		{
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x0002EC54 File Offset: 0x0002CE54
		protected override void CallDispose(HandleRef selfPointer)
		{
			ScorePage.ScorePage_Dispose(selfPointer);
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x0002EC5C File Offset: 0x0002CE5C
		internal Types.LeaderboardCollection GetCollection()
		{
			return ScorePage.ScorePage_Collection(base.SelfPtr());
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x0002EC6C File Offset: 0x0002CE6C
		private UIntPtr Length()
		{
			return ScorePage.ScorePage_Entries_Length(base.SelfPtr());
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x0002EC7C File Offset: 0x0002CE7C
		private NativeScoreEntry GetElement(UIntPtr index)
		{
			if (index.ToUInt64() >= this.Length().ToUInt64())
			{
				throw new ArgumentOutOfRangeException();
			}
			return new NativeScoreEntry(ScorePage.ScorePage_Entries_GetElement(base.SelfPtr(), index));
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x0002ECBC File Offset: 0x0002CEBC
		public IEnumerator<NativeScoreEntry> GetEnumerator()
		{
			return PInvokeUtilities.ToEnumerator<NativeScoreEntry>(ScorePage.ScorePage_Entries_Length(base.SelfPtr()), (UIntPtr index) => this.GetElement(index));
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x0002ECDC File Offset: 0x0002CEDC
		internal bool HasNextScorePage()
		{
			return ScorePage.ScorePage_HasNextScorePage(base.SelfPtr());
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x0002ECEC File Offset: 0x0002CEEC
		internal bool HasPrevScorePage()
		{
			return ScorePage.ScorePage_HasPreviousScorePage(base.SelfPtr());
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x0002ECFC File Offset: 0x0002CEFC
		internal NativeScorePageToken GetNextScorePageToken()
		{
			return new NativeScorePageToken(ScorePage.ScorePage_NextScorePageToken(base.SelfPtr()));
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x0002ED10 File Offset: 0x0002CF10
		internal NativeScorePageToken GetPreviousScorePageToken()
		{
			return new NativeScorePageToken(ScorePage.ScorePage_PreviousScorePageToken(base.SelfPtr()));
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x0002ED24 File Offset: 0x0002CF24
		internal bool Valid()
		{
			return ScorePage.ScorePage_Valid(base.SelfPtr());
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x0002ED34 File Offset: 0x0002CF34
		internal Types.LeaderboardTimeSpan GetTimeSpan()
		{
			return ScorePage.ScorePage_TimeSpan(base.SelfPtr());
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x0002ED44 File Offset: 0x0002CF44
		internal Types.LeaderboardStart GetStart()
		{
			return ScorePage.ScorePage_Start(base.SelfPtr());
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x0002ED54 File Offset: 0x0002CF54
		internal string GetLeaderboardId()
		{
			return PInvokeUtilities.OutParamsToString((StringBuilder out_string, UIntPtr out_size) => ScorePage.ScorePage_LeaderboardId(base.SelfPtr(), out_string, out_size));
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x0002ED68 File Offset: 0x0002CF68
		internal static NativeScorePage FromPointer(IntPtr pointer)
		{
			if (pointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new NativeScorePage(pointer);
		}
	}
}
