using System;
using UnityEngine;

// Token: 0x020002F8 RID: 760
[AddComponentMenu("NGUI/Internal/Property Binding")]
[ExecuteInEditMode]
public class PropertyBinding : MonoBehaviour
{
	// Token: 0x06001882 RID: 6274 RVA: 0x00068368 File Offset: 0x00066568
	private void Start()
	{
		this.UpdateTarget();
		if (this.update == PropertyBinding.UpdateCondition.OnStart)
		{
			base.enabled = false;
		}
	}

	// Token: 0x06001883 RID: 6275 RVA: 0x00068384 File Offset: 0x00066584
	private void Update()
	{
		if (this.update == PropertyBinding.UpdateCondition.OnUpdate)
		{
			this.UpdateTarget();
		}
	}

	// Token: 0x06001884 RID: 6276 RVA: 0x00068398 File Offset: 0x00066598
	private void LateUpdate()
	{
		if (this.update == PropertyBinding.UpdateCondition.OnLateUpdate)
		{
			this.UpdateTarget();
		}
	}

	// Token: 0x06001885 RID: 6277 RVA: 0x000683AC File Offset: 0x000665AC
	private void FixedUpdate()
	{
		if (this.update == PropertyBinding.UpdateCondition.OnFixedUpdate)
		{
			this.UpdateTarget();
		}
	}

	// Token: 0x06001886 RID: 6278 RVA: 0x000683C0 File Offset: 0x000665C0
	private void OnValidate()
	{
		if (this.source != null)
		{
			this.source.Reset();
		}
		if (this.target != null)
		{
			this.target.Reset();
		}
	}

	// Token: 0x06001887 RID: 6279 RVA: 0x000683FC File Offset: 0x000665FC
	[ContextMenu("Update Now")]
	public void UpdateTarget()
	{
		if (this.source != null && this.target != null && this.source.isValid && this.target.isValid)
		{
			if (this.direction == PropertyBinding.Direction.SourceUpdatesTarget)
			{
				this.target.Set(this.source.Get());
			}
			else if (this.direction == PropertyBinding.Direction.TargetUpdatesSource)
			{
				this.source.Set(this.target.Get());
			}
			else if (this.source.GetPropertyType() == this.target.GetPropertyType())
			{
				object obj = this.source.Get();
				if (this.mLastValue == null || !this.mLastValue.Equals(obj))
				{
					this.mLastValue = obj;
					this.target.Set(obj);
				}
				else
				{
					obj = this.target.Get();
					if (!this.mLastValue.Equals(obj))
					{
						this.mLastValue = obj;
						this.source.Set(obj);
					}
				}
			}
		}
	}

	// Token: 0x040011DC RID: 4572
	public PropertyReference source;

	// Token: 0x040011DD RID: 4573
	public PropertyReference target;

	// Token: 0x040011DE RID: 4574
	public PropertyBinding.Direction direction;

	// Token: 0x040011DF RID: 4575
	public PropertyBinding.UpdateCondition update = PropertyBinding.UpdateCondition.OnUpdate;

	// Token: 0x040011E0 RID: 4576
	public bool editMode = true;

	// Token: 0x040011E1 RID: 4577
	private object mLastValue;

	// Token: 0x020002F9 RID: 761
	public enum UpdateCondition
	{
		// Token: 0x040011E3 RID: 4579
		OnStart,
		// Token: 0x040011E4 RID: 4580
		OnUpdate,
		// Token: 0x040011E5 RID: 4581
		OnLateUpdate,
		// Token: 0x040011E6 RID: 4582
		OnFixedUpdate
	}

	// Token: 0x020002FA RID: 762
	public enum Direction
	{
		// Token: 0x040011E8 RID: 4584
		SourceUpdatesTarget,
		// Token: 0x040011E9 RID: 4585
		TargetUpdatesSource,
		// Token: 0x040011EA RID: 4586
		BiDirectional
	}
}
