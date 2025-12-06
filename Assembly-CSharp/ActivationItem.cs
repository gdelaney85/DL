using System;

// Token: 0x020008B2 RID: 2226
public class ActivationItem : UnsafeMapElement
{
	// Token: 0x17000847 RID: 2119
	// (get) Token: 0x06003F35 RID: 16181 RVA: 0x0010E7C8 File Offset: 0x0010C9C8
	// (set) Token: 0x06003F36 RID: 16182 RVA: 0x0010E7D0 File Offset: 0x0010C9D0
	public bool Activation
	{
		get
		{
			return this._activation;
		}
		set
		{
			this._activation = value;
			if (value)
			{
				this.OnStartAfterActivation();
			}
		}
	}

	// Token: 0x06003F37 RID: 16183 RVA: 0x0010E7E8 File Offset: 0x0010C9E8
	protected virtual void OnStartAfterActivation()
	{
	}

	// Token: 0x06003F38 RID: 16184 RVA: 0x0010E7EC File Offset: 0x0010C9EC
	public override bool IsSafe()
	{
		return true;
	}

	// Token: 0x04003165 RID: 12645
	private bool _activation;

	// Token: 0x04003166 RID: 12646
	public bool HaveTriggerAsigned;
}
