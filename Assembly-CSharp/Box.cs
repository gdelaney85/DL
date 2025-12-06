using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B71 RID: 2929
public class Box : StackableElement
{
	// Token: 0x0600588C RID: 22668 RVA: 0x001922EC File Offset: 0x001904EC
	protected void Init()
	{
		if (!this._isPhysicAttack)
		{
			return;
		}
		Transform transform = (!(base.transform.parent != null) || (!base.transform.parent.GetComponent<BoxParameters>() && !base.transform.parent.name.Contains("Box"))) ? base.transform : base.transform.parent;
		MeshRenderer[] componentsInChildren = transform.GetComponentsInChildren<MeshRenderer>();
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			if (meshRenderer.gameObject.name.Contains("Wood"))
			{
				this.ObjectToRebount = meshRenderer.transform;
				break;
			}
		}
		if (this.ObjectToRebount == null && transform.name.Contains("Gift"))
		{
			this.ObjectToRebount = transform;
		}
		if (this.ObjectToRebount == null)
		{
			this.ObjectToRebount = base.transform;
		}
		this._startPosition = this.ObjectToRebount.position;
		if (!this._collider && this._canInstantiateCollider)
		{
			this._collider = (UnityEngine.Object.Instantiate(Resources.Load("ColliderBoxes"), this._startPosition + Vector3.up * 0.01f, this.ObjectToRebount.transform.rotation) as GameObject);
		}
	}

	// Token: 0x0600588D RID: 22669 RVA: 0x00192478 File Offset: 0x00190678
	protected virtual void OnFinishActionMovementBox()
	{
	}

	// Token: 0x0600588E RID: 22670 RVA: 0x0019247C File Offset: 0x0019067C
	protected virtual void OnHit()
	{
		EventDelegate.Execute(this.OnBoxHit);
	}

	// Token: 0x0600588F RID: 22671 RVA: 0x0019248C File Offset: 0x0019068C
	protected virtual void OnMovementBox()
	{
	}

	// Token: 0x06005890 RID: 22672 RVA: 0x00192490 File Offset: 0x00190690
	private void Start()
	{
		this.InitBox();
	}

	// Token: 0x06005891 RID: 22673 RVA: 0x00192498 File Offset: 0x00190698
	protected void InitBox()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddBox(this);
		}
	}

	// Token: 0x06005892 RID: 22674 RVA: 0x001924B4 File Offset: 0x001906B4
	private void OnEnable()
	{
		this.InitBox();
	}

	// Token: 0x06005893 RID: 22675 RVA: 0x001924BC File Offset: 0x001906BC
	private void OnDisable()
	{
		if (IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemoveBox(this);
		}
	}

	// Token: 0x06005894 RID: 22676 RVA: 0x001924D8 File Offset: 0x001906D8
	private void OnHitInstant()
	{
		this._hit = false;
		this._sign *= -1;
		this._deltaTimeRebount = 0f;
		if (this.ObjectToRebount != null)
		{
			this.ObjectToRebount.transform.position = this._startPosition;
		}
		this.OnFinishActionMovementBox();
	}

	// Token: 0x06005895 RID: 22677 RVA: 0x00192534 File Offset: 0x00190734
	protected void UpdatePhysicMovement()
	{
		if (this._hit)
		{
			if (!this._isPhysicAttack)
			{
				this.OnHitInstant();
				this.OnFinishActionMovementBox();
			}
			this._deltaTimeRebount += Time.fixedDeltaTime;
			if (this._deltaTimeRebount >= this.timeRebount / 2f)
			{
				if (this._sign == 1)
				{
					this._sign *= -1;
					this._deltaTimeRebount = 0f;
				}
				else
				{
					this.OnHitInstant();
					this.OnFinishActionMovementBox();
				}
			}
			if (this._sign == 1 && this.ObjectToRebount != null)
			{
				this.ObjectToRebount.transform.position = Vector3.Lerp(this._startPosition, this._startPosition + base.transform.up * this.OffsetRebount, this._deltaTimeRebount / (this.timeRebount * 0.5f));
			}
			else if (this.ObjectToRebount != null)
			{
				this.ObjectToRebount.transform.position = Vector3.Lerp(this._startPosition, this._startPosition + base.transform.up * this.OffsetRebount, 1f - this._deltaTimeRebount / (this.timeRebount * 0.5f));
			}
		}
	}

	// Token: 0x06005896 RID: 22678 RVA: 0x0019269C File Offset: 0x0019089C
	private void OnDestroy()
	{
		if (this._collider != null)
		{
			UnityEngine.Object.Destroy(this._collider);
		}
	}

	// Token: 0x06005897 RID: 22679 RVA: 0x001926BC File Offset: 0x001908BC
	private IEnumerator HitInBox(bool isPhysicAttack)
	{
		yield return new WaitForSeconds(0.05f);
		if (this.IdBox == Box.TypeBox.Explosive)
		{
			base.GetComponent<ExplosiveBox>().SetTNTBoxState(ExplosiveBox.TNTState.ActiveHot);
		}
		else
		{
			this.OnHitPlayer(isPhysicAttack);
		}
		if (this.IdBox == Box.TypeBox.Dynamic && !ScreenResolution.Instance.IsLowResolution)
		{
			UnityEngine.Object.Instantiate(Resources.Load("Particle box explosion"), base.transform.parent.position, Quaternion.identity);
		}
		EventDelegate.Execute(this.OnBoxHit);
		yield break;
	}

	// Token: 0x06005898 RID: 22680 RVA: 0x001926E8 File Offset: 0x001908E8
	public bool IsHit()
	{
		return this._hit;
	}

	// Token: 0x06005899 RID: 22681 RVA: 0x001926F0 File Offset: 0x001908F0
	public void SetCallbackHit(SpawnObjects.CallbackSpawnObject callback)
	{
		this._callbackDestroyed = (SpawnObjects.CallbackSpawnObject)Delegate.Combine(this._callbackDestroyed, callback);
	}

	// Token: 0x0600589A RID: 22682 RVA: 0x0019270C File Offset: 0x0019090C
	public void OnHitInBox(bool isPhysicAttack = true)
	{
		base.StartCoroutine(this.HitInBox(isPhysicAttack));
	}

	// Token: 0x0600589B RID: 22683 RVA: 0x0019271C File Offset: 0x0019091C
	public bool IsDestroyed()
	{
		return this._destroyed;
	}

	// Token: 0x0600589C RID: 22684 RVA: 0x00192724 File Offset: 0x00190924
	public override StackableElementType GetStackElement()
	{
		return StackableElementType.BOX;
	}

	// Token: 0x0600589D RID: 22685 RVA: 0x00192728 File Offset: 0x00190928
	public virtual void OnHitPlayer(bool isPhysicAttack = true)
	{
	}

	// Token: 0x0600589E RID: 22686 RVA: 0x0019272C File Offset: 0x0019092C
	public virtual void InstantlyDestroy()
	{
		EventDelegate.Execute(this.OnBoxHit);
	}

	// Token: 0x0600589F RID: 22687 RVA: 0x0019273C File Offset: 0x0019093C
	public void EnableCanMoveOver(bool enable)
	{
		this._canMoveOver = enable;
	}

	// Token: 0x060058A0 RID: 22688 RVA: 0x00192748 File Offset: 0x00190948
	public bool CanMoveOver()
	{
		return this._canMoveOver;
	}

	// Token: 0x040049CE RID: 18894
	protected float timeRebount = 0.2f;

	// Token: 0x040049CF RID: 18895
	protected float OffsetRebount = 0.7f;

	// Token: 0x040049D0 RID: 18896
	public BoxDestruction typeDestruction;

	// Token: 0x040049D1 RID: 18897
	[HideInInspector]
	public Box.TypeBox IdBox;

	// Token: 0x040049D2 RID: 18898
	protected bool _hit;

	// Token: 0x040049D3 RID: 18899
	protected float _deltaTimeRebount;

	// Token: 0x040049D4 RID: 18900
	protected int _sign = 1;

	// Token: 0x040049D5 RID: 18901
	protected Vector3 _startPosition;

	// Token: 0x040049D6 RID: 18902
	protected bool _IsOnBox;

	// Token: 0x040049D7 RID: 18903
	protected bool _destroyed;

	// Token: 0x040049D8 RID: 18904
	protected bool _isPhysicAttack = true;

	// Token: 0x040049D9 RID: 18905
	protected SpawnObjects.CallbackSpawnObject _callbackDestroyed;

	// Token: 0x040049DA RID: 18906
	private bool _canMoveOver;

	// Token: 0x040049DB RID: 18907
	protected bool _canInstantiateCollider;

	// Token: 0x040049DC RID: 18908
	private GameObject _collider;

	// Token: 0x040049DD RID: 18909
	private Transform ObjectToRebount;

	// Token: 0x040049DE RID: 18910
	public List<EventDelegate> OnBoxHit;

	// Token: 0x02000B72 RID: 2930
	public enum TypeBox
	{
		// Token: 0x040049E0 RID: 18912
		Blocked,
		// Token: 0x040049E1 RID: 18913
		Dynamic,
		// Token: 0x040049E2 RID: 18914
		Explosive
	}
}
