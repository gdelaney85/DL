using System;

namespace SocialPoint.Social
{
	// Token: 0x02000585 RID: 1413
	public class GoogleAchievement
	{
		// Token: 0x060030AE RID: 12462 RVA: 0x000D6240 File Offset: 0x000D4440
		public GoogleAchievement(string id, int currentSteps)
		{
			this.Id = id;
			this.CurrentSteps = currentSteps;
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x060030AF RID: 12463 RVA: 0x000D6258 File Offset: 0x000D4458
		// (set) Token: 0x060030B0 RID: 12464 RVA: 0x000D6260 File Offset: 0x000D4460
		public string Id { get; private set; }

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060030B1 RID: 12465 RVA: 0x000D626C File Offset: 0x000D446C
		// (set) Token: 0x060030B2 RID: 12466 RVA: 0x000D6274 File Offset: 0x000D4474
		public int CurrentSteps { get; set; }

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x060030B3 RID: 12467 RVA: 0x000D6280 File Offset: 0x000D4480
		// (set) Token: 0x060030B4 RID: 12468 RVA: 0x000D6288 File Offset: 0x000D4488
		public int TotalSteps { get; private set; }

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x060030B5 RID: 12469 RVA: 0x000D6294 File Offset: 0x000D4494
		// (set) Token: 0x060030B6 RID: 12470 RVA: 0x000D629C File Offset: 0x000D449C
		public string Name { get; private set; }

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x060030B7 RID: 12471 RVA: 0x000D62A8 File Offset: 0x000D44A8
		// (set) Token: 0x060030B8 RID: 12472 RVA: 0x000D62B0 File Offset: 0x000D44B0
		public string Description { get; private set; }

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x060030B9 RID: 12473 RVA: 0x000D62BC File Offset: 0x000D44BC
		// (set) Token: 0x060030BA RID: 12474 RVA: 0x000D62C4 File Offset: 0x000D44C4
		public string ImageUrl { get; private set; }

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x060030BB RID: 12475 RVA: 0x000D62D0 File Offset: 0x000D44D0
		// (set) Token: 0x060030BC RID: 12476 RVA: 0x000D62D8 File Offset: 0x000D44D8
		public bool IsIncremental { get; private set; }

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x060030BD RID: 12477 RVA: 0x000D62E4 File Offset: 0x000D44E4
		// (set) Token: 0x060030BE RID: 12478 RVA: 0x000D62EC File Offset: 0x000D44EC
		public bool IsUnlocked { get; private set; }

		// Token: 0x060030BF RID: 12479 RVA: 0x000D62F8 File Offset: 0x000D44F8
		public void SetInfo(string name, string description, bool unlocked, int steps, bool incremental, string imageUrl)
		{
			this.Name = name;
			this.Description = description;
			this.IsUnlocked = unlocked;
			this.TotalSteps = steps;
			this.IsIncremental = incremental;
			this.ImageUrl = imageUrl;
		}
	}
}
