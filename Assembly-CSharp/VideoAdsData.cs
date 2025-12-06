using System;
using System.Collections.Generic;

// Token: 0x02000B6B RID: 2923
public class VideoAdsData
{
	// Token: 0x06005860 RID: 22624 RVA: 0x00191BCC File Offset: 0x0018FDCC
	public VideoAdsData(bool enable, int minLevelIdLivesRequired, int minLevelIdResourceRequired, int minLiveRequired, int dailyMax, float cooldown, ResourceData reward, float cooldownRewardResources, float variabilityGold, List<ResourceData> rewardresources, bool showAtLobby, bool showAtNodemap)
	{
		this.Enable = enable;
		this.MinLevelIdLivesRequired = minLevelIdLivesRequired;
		this.MinLevelIdResourceRequired = minLevelIdResourceRequired;
		this.MinLiveRequired = minLiveRequired;
		this.DailyMaxLive = dailyMax;
		this.CooldownLive = cooldown;
		this.RewardLive = reward;
		this.CooldownRewardResources = cooldownRewardResources;
		this.VariabilityGold = variabilityGold;
		this.RewardResources = rewardresources;
		this.ShowAtLobby = showAtLobby;
		this.ShowAtNodemap = showAtNodemap;
	}

	// Token: 0x17000AD5 RID: 2773
	// (get) Token: 0x06005861 RID: 22625 RVA: 0x00191C3C File Offset: 0x0018FE3C
	// (set) Token: 0x06005862 RID: 22626 RVA: 0x00191C44 File Offset: 0x0018FE44
	public bool Enable { get; private set; }

	// Token: 0x17000AD6 RID: 2774
	// (get) Token: 0x06005863 RID: 22627 RVA: 0x00191C50 File Offset: 0x0018FE50
	// (set) Token: 0x06005864 RID: 22628 RVA: 0x00191C58 File Offset: 0x0018FE58
	public int MinLevelIdLivesRequired { get; private set; }

	// Token: 0x17000AD7 RID: 2775
	// (get) Token: 0x06005865 RID: 22629 RVA: 0x00191C64 File Offset: 0x0018FE64
	// (set) Token: 0x06005866 RID: 22630 RVA: 0x00191C6C File Offset: 0x0018FE6C
	public int MinLevelIdResourceRequired { get; private set; }

	// Token: 0x17000AD8 RID: 2776
	// (get) Token: 0x06005867 RID: 22631 RVA: 0x00191C78 File Offset: 0x0018FE78
	// (set) Token: 0x06005868 RID: 22632 RVA: 0x00191C80 File Offset: 0x0018FE80
	public int MinLiveRequired { get; private set; }

	// Token: 0x17000AD9 RID: 2777
	// (get) Token: 0x06005869 RID: 22633 RVA: 0x00191C8C File Offset: 0x0018FE8C
	// (set) Token: 0x0600586A RID: 22634 RVA: 0x00191C94 File Offset: 0x0018FE94
	public int DailyMaxLive { get; private set; }

	// Token: 0x17000ADA RID: 2778
	// (get) Token: 0x0600586B RID: 22635 RVA: 0x00191CA0 File Offset: 0x0018FEA0
	// (set) Token: 0x0600586C RID: 22636 RVA: 0x00191CA8 File Offset: 0x0018FEA8
	public float CooldownLive { get; private set; }

	// Token: 0x17000ADB RID: 2779
	// (get) Token: 0x0600586D RID: 22637 RVA: 0x00191CB4 File Offset: 0x0018FEB4
	// (set) Token: 0x0600586E RID: 22638 RVA: 0x00191CBC File Offset: 0x0018FEBC
	public ResourceData RewardLive { get; private set; }

	// Token: 0x17000ADC RID: 2780
	// (get) Token: 0x0600586F RID: 22639 RVA: 0x00191CC8 File Offset: 0x0018FEC8
	// (set) Token: 0x06005870 RID: 22640 RVA: 0x00191CD0 File Offset: 0x0018FED0
	public float CooldownRewardResources { get; private set; }

	// Token: 0x17000ADD RID: 2781
	// (get) Token: 0x06005871 RID: 22641 RVA: 0x00191CDC File Offset: 0x0018FEDC
	// (set) Token: 0x06005872 RID: 22642 RVA: 0x00191CE4 File Offset: 0x0018FEE4
	public float VariabilityGold { get; private set; }

	// Token: 0x17000ADE RID: 2782
	// (get) Token: 0x06005873 RID: 22643 RVA: 0x00191CF0 File Offset: 0x0018FEF0
	// (set) Token: 0x06005874 RID: 22644 RVA: 0x00191CF8 File Offset: 0x0018FEF8
	public List<ResourceData> RewardResources { get; private set; }

	// Token: 0x17000ADF RID: 2783
	// (get) Token: 0x06005875 RID: 22645 RVA: 0x00191D04 File Offset: 0x0018FF04
	// (set) Token: 0x06005876 RID: 22646 RVA: 0x00191D0C File Offset: 0x0018FF0C
	public bool ShowAtLobby { get; private set; }

	// Token: 0x17000AE0 RID: 2784
	// (get) Token: 0x06005877 RID: 22647 RVA: 0x00191D18 File Offset: 0x0018FF18
	// (set) Token: 0x06005878 RID: 22648 RVA: 0x00191D20 File Offset: 0x0018FF20
	public bool ShowAtNodemap { get; private set; }
}
