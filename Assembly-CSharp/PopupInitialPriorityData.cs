using System;
using System.Collections.Generic;

// Token: 0x02000B56 RID: 2902
public class PopupInitialPriorityData
{
	// Token: 0x060057B7 RID: 22455 RVA: 0x0018F88C File Offset: 0x0018DA8C
	public PopupInitialPriorityData(Dictionary<int, PriorityPopups> aDic)
	{
		this._priorityDic = aDic;
	}

	// Token: 0x060057B8 RID: 22456 RVA: 0x0018F89C File Offset: 0x0018DA9C
	private bool CanOpenPopup()
	{
		return !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.NO_TUTORIAL) && !NodeMapHelper.IsFirstSessionEpisodes();
	}

	// Token: 0x060057B9 RID: 22457 RVA: 0x0018F8BC File Offset: 0x0018DABC
	public void OpenPopups()
	{
		if (!SharedDataDragon.Instance.IsOpenedPriorityPopup())
		{
			SharedDataDragon.Instance.OpenPriorityPopup(true);
			if (this.CanOpenPopup())
			{
				foreach (KeyValuePair<int, PriorityPopups> keyValuePair in this._priorityDic)
				{
					this.Open(keyValuePair.Value);
					if (this._stopOpening)
					{
						break;
					}
				}
			}
		}
		if (!this._stopOpening)
		{
			SharedDataDragon.Instance.OpenPopupAfterEvent(false);
		}
		else
		{
			this._stopOpening = false;
		}
	}

	// Token: 0x060057BA RID: 22458 RVA: 0x0018F980 File Offset: 0x0018DB80
	private void Open(PriorityPopups pp)
	{
		if (pp == PriorityPopups.MESSAGE_CENTER)
		{
			if (SharedDataDragon.Instance.nodeMapPopUpController.FirstTimeEnter && SharedDataDragon.Instance.CanShowInboxMessageCenter())
			{
				this._stopOpening = true;
				SharedDataDragon.Instance.nodeMapPopUpController.ShowInbox();
				SharedDataDragon.Instance.nodeMapPopUpController.FirstTimeEnter = false;
			}
		}
	}

	// Token: 0x04004921 RID: 18721
	private Dictionary<int, PriorityPopups> _priorityDic;

	// Token: 0x04004922 RID: 18722
	private bool _stopOpening;
}
