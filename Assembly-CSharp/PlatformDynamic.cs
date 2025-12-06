using System;
using UnityEngine;

// Token: 0x02000CC8 RID: 3272
public class PlatformDynamic : Platform
{
	// Token: 0x060060B8 RID: 24760 RVA: 0x001C191C File Offset: 0x001BFB1C
	private void Start()
	{
		PlatformDynamicParameters componentInParent = base.transform.GetComponentInParent<PlatformDynamicParameters>();
		if (componentInParent)
		{
			this.HaveTriggerAsigned = componentInParent.HaveTriggerAsigner;
			this.time = componentInParent.time;
			this.parentPath = componentInParent.ParentPath;
			this.PlayerCanPositioned = componentInParent.PlayerCanPositioned;
			this.DestroyPlatform = componentInParent.DestroyPlatform;
			this.waitingTime = componentInParent.WaitingTime;
			this.FirstTime = componentInParent.FirstTime;
			this.InitialDelay = componentInParent.InitialDelay;
		}
		if (this.InitialDelay > 0f)
		{
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.Callback = new Action(this.OnEnablePlatform);
			waitForSecondsUpdate.MaxTime = this.InitialDelay;
		}
		else
		{
			this.OnEnablePlatform();
		}
		this._wfSU = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		this._wfSU.PauseStart();
	}

	// Token: 0x060060B9 RID: 24761 RVA: 0x001C1A04 File Offset: 0x001BFC04
	protected override bool CanApplyDifferentStartTime()
	{
		return this.FirstTime;
	}

	// Token: 0x060060BA RID: 24762 RVA: 0x001C1A0C File Offset: 0x001BFC0C
	protected override void ResetDifferentStartTime()
	{
		this.FirstTime = false;
	}

	// Token: 0x060060BB RID: 24763 RVA: 0x001C1A18 File Offset: 0x001BFC18
	protected override bool OnFinishActionLoop()
	{
		if (this.DestroyPlatform)
		{
			UnityEngine.Object.Destroy(base.transform.parent.gameObject);
			return true;
		}
		return false;
	}

	// Token: 0x060060BC RID: 24764 RVA: 0x001C1A48 File Offset: 0x001BFC48
	protected override void OnEndPoint()
	{
		this.OnStartAfterDelay();
	}

	// Token: 0x060060BD RID: 24765 RVA: 0x001C1A50 File Offset: 0x001BFC50
	private void OnStartAfterDelay()
	{
		this._canMove = false;
		this._indexCurrentPath++;
		int index = this._indexCurrentPath % this.parentPath.childCount;
		float num = this.parentPath.GetChild(index).GetComponent<PlatformPathNode>().WaitingTime;
		if (num != -1f)
		{
			this.waitingTime = num;
		}
		float time = this.parentPath.GetChild(index).GetComponent<PlatformPathNode>().Time;
		if (time != -1f)
		{
			this.time = time;
		}
		this._wfSU.Callback = delegate()
		{
			this._canMove = true;
			this._fixedDeltaTime = 0f;
			this._startPosition = base.transform.parent.position;
		};
		this._wfSU.MaxTime = this.waitingTime;
		this._wfSU.Restart();
	}

	// Token: 0x060060BE RID: 24766 RVA: 0x001C1B0C File Offset: 0x001BFD0C
	private void OnEnable()
	{
	}

	// Token: 0x060060BF RID: 24767 RVA: 0x001C1B10 File Offset: 0x001BFD10
	private void FixedUpdate()
	{
		base.UpdateTime();
		base.OnMovementPlatform();
	}

	// Token: 0x060060C0 RID: 24768 RVA: 0x001C1B20 File Offset: 0x001BFD20
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			base.OnTriggerEnterPlatform(true, other);
		}
		else
		{
			IEnemy component = other.GetComponent<IEnemy>();
			if (component && component.CanStayOnPlatforms())
			{
				base.OnEnemyTriggerPlatform(true, component);
			}
		}
	}

	// Token: 0x060060C1 RID: 24769 RVA: 0x001C1B70 File Offset: 0x001BFD70
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			base.OnTriggerEnterPlatform(false, other);
		}
		else
		{
			IEnemy component = other.GetComponent<IEnemy>();
			if (component && component.CanStayOnPlatforms())
			{
				base.OnEnemyTriggerPlatform(false, component);
			}
		}
	}

	// Token: 0x060060C2 RID: 24770 RVA: 0x001C1BC0 File Offset: 0x001BFDC0
	private void OnDrawGizmos()
	{
		base.OnDrawGizmosPlatform();
	}

	// Token: 0x04005258 RID: 21080
	public bool DestroyPlatform;

	// Token: 0x04005259 RID: 21081
	public float waitingTime = 1f;

	// Token: 0x0400525A RID: 21082
	public bool FirstTime = true;

	// Token: 0x0400525B RID: 21083
	public float InitialDelay;

	// Token: 0x0400525C RID: 21084
	private WaitForSecondsUpdate _wfSU;
}
