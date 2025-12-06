using System;
using UnityEngine;

// Token: 0x02000983 RID: 2435
public class IElementPosition : MonoBehaviour
{
	// Token: 0x06004749 RID: 18249 RVA: 0x00138D64 File Offset: 0x00136F64
	public bool HasToMoveToRoam()
	{
		return this.Dest != Vector3.zero;
	}

	// Token: 0x0600474A RID: 18250 RVA: 0x00138D78 File Offset: 0x00136F78
	protected bool GetIsOnlyOne()
	{
		return this._current._element._elementPosition == ElementPosition.FIRST && (this._next == null || this._next._element == null);
	}

	// Token: 0x0600474B RID: 18251 RVA: 0x00138DB4 File Offset: 0x00136FB4
	private ElementPosition GetCurrentPosition()
	{
		if (this._previous == null || this._previous._element == null)
		{
			return ElementPosition.FIRST;
		}
		if (this._next == null || this._next._element == null)
		{
			return ElementPosition.LAST;
		}
		return ElementPosition.MIDDLE;
	}

	// Token: 0x0600474C RID: 18252 RVA: 0x00138E08 File Offset: 0x00137008
	public virtual void Init(StackableEnemy stackableEnemy, ElementValues previous, ElementValues current, ElementValues next, bool followBaseOrientation)
	{
		this._startFalling = false;
		this._stackableEnemy = stackableEnemy;
		this._previous = previous;
		this._current = current;
		this._next = next;
		this._followBaseOrientation = followBaseOrientation;
		this._elementPosition = this.GetCurrentPosition();
		this._isOnlyOne = this.GetIsOnlyOne();
		this._withLerp = false;
	}

	// Token: 0x0600474D RID: 18253 RVA: 0x00138E60 File Offset: 0x00137060
	public virtual void UpdatePrevious(ElementValues next)
	{
		this._next = next;
		this._elementPosition = this.GetCurrentPosition();
		this._isOnlyOne = this.GetIsOnlyOne();
		this.SetValues();
	}

	// Token: 0x0600474E RID: 18254 RVA: 0x00138E88 File Offset: 0x00137088
	public virtual void UpdateNext(ElementValues previous, bool withLerp = false)
	{
		this._previous = previous;
		this._elementPosition = this.GetCurrentPosition();
		this._isOnlyOne = this.GetIsOnlyOne();
		this._withLerp = withLerp;
		this.SetValues();
	}

	// Token: 0x0600474F RID: 18255 RVA: 0x00138EC4 File Offset: 0x001370C4
	public virtual void UpdateFirst(ElementValues previous, bool withLerp = false)
	{
		this._previous = previous;
		this._elementPosition = this.GetCurrentPosition();
		this._isOnlyOne = this.GetIsOnlyOne();
		this._withLerp = withLerp;
		this.SetValues();
	}

	// Token: 0x06004750 RID: 18256 RVA: 0x00138F00 File Offset: 0x00137100
	public virtual bool IsWalkable()
	{
		return false;
	}

	// Token: 0x06004751 RID: 18257 RVA: 0x00138F04 File Offset: 0x00137104
	public virtual void InitializeFirstPosition()
	{
	}

	// Token: 0x06004752 RID: 18258 RVA: 0x00138F08 File Offset: 0x00137108
	public virtual void SetValues()
	{
	}

	// Token: 0x06004753 RID: 18259 RVA: 0x00138F0C File Offset: 0x0013710C
	public virtual void SetFirstValues()
	{
	}

	// Token: 0x06004754 RID: 18260 RVA: 0x00138F10 File Offset: 0x00137110
	public virtual void SetMiddleValues()
	{
	}

	// Token: 0x06004755 RID: 18261 RVA: 0x00138F14 File Offset: 0x00137114
	public virtual void SetLastValues()
	{
	}

	// Token: 0x04003732 RID: 14130
	[HideInInspector]
	public int InitialPos;

	// Token: 0x04003733 RID: 14131
	[HideInInspector]
	public StackableEnemy _stackableEnemy;

	// Token: 0x04003734 RID: 14132
	[HideInInspector]
	public ElementPosition _elementPosition = ElementPosition.NONE;

	// Token: 0x04003735 RID: 14133
	[HideInInspector]
	public ElementValues _previous;

	// Token: 0x04003736 RID: 14134
	[HideInInspector]
	public ElementValues _current;

	// Token: 0x04003737 RID: 14135
	[HideInInspector]
	public ElementValues _next;

	// Token: 0x04003738 RID: 14136
	[HideInInspector]
	public RoamBehavior RoamBehaviour;

	// Token: 0x04003739 RID: 14137
	[HideInInspector]
	public Vector3 Dest = Vector3.zero;

	// Token: 0x0400373A RID: 14138
	[HideInInspector]
	public IEnemy _enemy;

	// Token: 0x0400373B RID: 14139
	[HideInInspector]
	public Animator _animator;

	// Token: 0x0400373C RID: 14140
	[HideInInspector]
	public Rigidbody _rigidBody;

	// Token: 0x0400373D RID: 14141
	protected bool _withLerp;

	// Token: 0x0400373E RID: 14142
	protected bool _startFalling;

	// Token: 0x0400373F RID: 14143
	protected bool _isOnlyOne;

	// Token: 0x04003740 RID: 14144
	protected bool _followBaseOrientation;
}
