using System;
using UnityEngine;

// Token: 0x020009A2 RID: 2466
public class StackableElement : MonoBehaviour
{
	// Token: 0x0600483C RID: 18492 RVA: 0x0013E5B4 File Offset: 0x0013C7B4
	public virtual StackableElementType GetStackElement()
	{
		return StackableElementType.NONE;
	}

	// Token: 0x0600483D RID: 18493 RVA: 0x0013E5B8 File Offset: 0x0013C7B8
	public bool IsStackEnemy()
	{
		return this.StackableEnemy != null;
	}

	// Token: 0x0600483E RID: 18494 RVA: 0x0013E5C8 File Offset: 0x0013C7C8
	public bool IsVerticalStackEnemy()
	{
		return this.StackableEnemy != null && this.StackableEnemy.orientation == ColumnOrientation.VERTICAL;
	}

	// Token: 0x0600483F RID: 18495 RVA: 0x0013E5F8 File Offset: 0x0013C7F8
	public bool IsHorizontalStackEnemy()
	{
		return this.StackableEnemy != null && this.StackableEnemy.orientation == ColumnOrientation.HORIZONTAL;
	}

	// Token: 0x06004840 RID: 18496 RVA: 0x0013E628 File Offset: 0x0013C828
	public bool CanChangeBehaviourState()
	{
		return !this.IsHorizontalStackEnemy();
	}

	// Token: 0x0400385A RID: 14426
	[HideInInspector]
	public StackableEnemy StackableEnemy;
}
