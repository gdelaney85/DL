using System;
using UnityEngine;

// Token: 0x02000026 RID: 38
[Serializable]
public class TouchableControl
{
	// Token: 0x06000288 RID: 648 RVA: 0x0000F168 File Offset: 0x0000D368
	public virtual void Init(TouchController joy)
	{
		this.joy = joy;
		this.visible = true;
		this.enabled = true;
	}

	// Token: 0x06000289 RID: 649 RVA: 0x0000F180 File Offset: 0x0000D380
	public virtual TouchController.HitTestResult HitTest(Vector2 pos, int touchId)
	{
		return new TouchController.HitTestResult(false);
	}

	// Token: 0x0600028A RID: 650 RVA: 0x0000F188 File Offset: 0x0000D388
	public virtual TouchController.EventResult OnTouchStart(int touchId, Vector2 pos)
	{
		return TouchController.EventResult.NOT_HANDLED;
	}

	// Token: 0x0600028B RID: 651 RVA: 0x0000F18C File Offset: 0x0000D38C
	public virtual TouchController.EventResult OnTouchEnd(int touchId, bool cancel = false)
	{
		return TouchController.EventResult.NOT_HANDLED;
	}

	// Token: 0x0600028C RID: 652 RVA: 0x0000F190 File Offset: 0x0000D390
	public virtual TouchController.EventResult OnTouchMove(int touchId, Vector2 pos)
	{
		return TouchController.EventResult.NOT_HANDLED;
	}

	// Token: 0x0600028D RID: 653 RVA: 0x0000F194 File Offset: 0x0000D394
	public virtual void OnReset()
	{
	}

	// Token: 0x0600028E RID: 654 RVA: 0x0000F198 File Offset: 0x0000D398
	public virtual void OnPrePoll()
	{
	}

	// Token: 0x0600028F RID: 655 RVA: 0x0000F19C File Offset: 0x0000D39C
	public virtual void OnPostPoll()
	{
	}

	// Token: 0x06000290 RID: 656 RVA: 0x0000F1A0 File Offset: 0x0000D3A0
	public virtual void OnUpdate(bool firstPostPollUpdate)
	{
	}

	// Token: 0x06000291 RID: 657 RVA: 0x0000F1A4 File Offset: 0x0000D3A4
	public virtual void OnPostUpdate(bool firstPostPollUpdate)
	{
	}

	// Token: 0x06000292 RID: 658 RVA: 0x0000F1A8 File Offset: 0x0000D3A8
	public virtual void OnLayoutAddContent()
	{
	}

	// Token: 0x06000293 RID: 659 RVA: 0x0000F1AC File Offset: 0x0000D3AC
	public virtual void OnLayout()
	{
	}

	// Token: 0x06000294 RID: 660 RVA: 0x0000F1B0 File Offset: 0x0000D3B0
	public virtual void DrawGUI()
	{
	}

	// Token: 0x06000295 RID: 661 RVA: 0x0000F1B4 File Offset: 0x0000D3B4
	public virtual void ReleaseTouches()
	{
	}

	// Token: 0x06000296 RID: 662 RVA: 0x0000F1B8 File Offset: 0x0000D3B8
	public virtual void TakeoverTouches(TouchableControl controlToUntouch)
	{
	}

	// Token: 0x06000297 RID: 663 RVA: 0x0000F1BC File Offset: 0x0000D3BC
	public virtual void ResetRect()
	{
	}

	// Token: 0x06000298 RID: 664 RVA: 0x0000F1C0 File Offset: 0x0000D3C0
	public void DisableGUI()
	{
		this.disableGui = true;
	}

	// Token: 0x06000299 RID: 665 RVA: 0x0000F1CC File Offset: 0x0000D3CC
	public void EnableGUI()
	{
		this.disableGui = false;
	}

	// Token: 0x0600029A RID: 666 RVA: 0x0000F1D8 File Offset: 0x0000D3D8
	public bool DefaultGUIEnabled()
	{
		return !this.disableGui;
	}

	// Token: 0x0600029B RID: 667 RVA: 0x0000F1E4 File Offset: 0x0000D3E4
	public bool Enabled()
	{
		return this.enabled;
	}

	// Token: 0x0600029C RID: 668 RVA: 0x0000F1EC File Offset: 0x0000D3EC
	public virtual void Enable(bool skipAnimation)
	{
		this.enabled = true;
	}

	// Token: 0x0600029D RID: 669 RVA: 0x0000F1F8 File Offset: 0x0000D3F8
	public void Enable()
	{
		this.Enable(false);
	}

	// Token: 0x0600029E RID: 670 RVA: 0x0000F204 File Offset: 0x0000D404
	public virtual void Disable(bool skipAnimation)
	{
		this.enabled = false;
		this.ReleaseTouches();
	}

	// Token: 0x0600029F RID: 671 RVA: 0x0000F214 File Offset: 0x0000D414
	public void Disable()
	{
		this.Disable(false);
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x0000F220 File Offset: 0x0000D420
	public virtual void Show(bool skipAnim)
	{
		this.visible = true;
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x0000F22C File Offset: 0x0000D42C
	public void Show()
	{
		this.Show(false);
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x0000F238 File Offset: 0x0000D438
	public virtual void Hide(bool skipAnim)
	{
		this.visible = false;
		this.ReleaseTouches();
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x0000F248 File Offset: 0x0000D448
	public void Hide()
	{
		this.Hide(false);
	}

	// Token: 0x04000351 RID: 849
	public bool initiallyDisabled;

	// Token: 0x04000352 RID: 850
	public bool initiallyHidden;

	// Token: 0x04000353 RID: 851
	protected bool enabled;

	// Token: 0x04000354 RID: 852
	protected bool visible;

	// Token: 0x04000355 RID: 853
	public int prio;

	// Token: 0x04000356 RID: 854
	public float hitDistScale;

	// Token: 0x04000357 RID: 855
	public string name;

	// Token: 0x04000358 RID: 856
	public bool disableGui;

	// Token: 0x04000359 RID: 857
	public int guiDepth;

	// Token: 0x0400035A RID: 858
	public int layoutBoxId;

	// Token: 0x0400035B RID: 859
	public bool acceptSharedTouches;

	// Token: 0x0400035C RID: 860
	protected TouchController joy;
}
