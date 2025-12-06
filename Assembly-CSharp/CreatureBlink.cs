using System;
using UnityEngine;

// Token: 0x020009B4 RID: 2484
public class CreatureBlink : MonoBehaviour
{
	// Token: 0x170008A2 RID: 2210
	// (get) Token: 0x060048BD RID: 18621 RVA: 0x00141884 File Offset: 0x0013FA84
	// (set) Token: 0x060048BE RID: 18622 RVA: 0x0014188C File Offset: 0x0013FA8C
	public bool IsBlink
	{
		get
		{
			return this._isBlink;
		}
		set
		{
			this._isBlink = value;
		}
	}

	// Token: 0x170008A3 RID: 2211
	// (get) Token: 0x060048BF RID: 18623 RVA: 0x00141898 File Offset: 0x0013FA98
	// (set) Token: 0x060048C0 RID: 18624 RVA: 0x001418A0 File Offset: 0x0013FAA0
	public bool OpenEyes
	{
		get
		{
			return this._isOpen;
		}
		set
		{
			this._isOpen = value;
			if (this.eyelidR != null)
			{
				this.eyelidR.GetComponent<Renderer>().enabled = !value;
			}
			if (this.eyelidL != null)
			{
				this.eyelidL.GetComponent<Renderer>().enabled = !value;
			}
			if (this.eyelidOpenR != null)
			{
				this.eyelidOpenR.GetComponent<Renderer>().enabled = value;
			}
			if (this.eyelidOpenL != null)
			{
				this.eyelidOpenL.GetComponent<Renderer>().enabled = value;
			}
		}
	}

	// Token: 0x060048C1 RID: 18625 RVA: 0x00141944 File Offset: 0x0013FB44
	private void Awake()
	{
		PrefabReferenceComponent componentInChildren = base.GetComponentInChildren<PrefabReferenceComponent>();
		if (componentInChildren != null)
		{
			componentInChildren.PrefabInstantiateEvent += this.OnPrefabLoaded;
		}
	}

	// Token: 0x060048C2 RID: 18626 RVA: 0x00141978 File Offset: 0x0013FB78
	private void Start()
	{
		this.LoadElements();
	}

	// Token: 0x060048C3 RID: 18627 RVA: 0x00141980 File Offset: 0x0013FB80
	private void LoadElements()
	{
		this.eyelidR = base.transform.GetChildRecursive("eyelidR", false);
		this.eyelidL = base.transform.GetChildRecursive("eyelidL", false);
		this.eyelidOpenR = base.transform.GetChildRecursive("eyelidOpenR", false);
		this.eyelidOpenL = base.transform.GetChildRecursive("eyelidOpenL", false);
		this.OpenEyes = this._isOpen;
		if (this._destroyed)
		{
			if (this.eyelidR != null)
			{
				Renderer component = this.eyelidR.GetComponent<Renderer>();
				if (component != null)
				{
					UnityEngine.Object.Destroy(component.gameObject);
				}
			}
			if (this.eyelidL != null)
			{
				Renderer component2 = this.eyelidL.GetComponent<Renderer>();
				if (component2 != null)
				{
					UnityEngine.Object.Destroy(component2.gameObject);
				}
			}
		}
	}

	// Token: 0x060048C4 RID: 18628 RVA: 0x00141A68 File Offset: 0x0013FC68
	public void DestroyEyes()
	{
		this._destroyed = true;
		if (this.eyelidR != null)
		{
			Renderer component = this.eyelidR.GetComponent<Renderer>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component.gameObject);
			}
		}
		else
		{
			this.eyelidR = base.transform.GetChildRecursive("eyelidR", false);
			if (this.eyelidR != null)
			{
				Renderer component2 = this.eyelidR.GetComponent<Renderer>();
				if (component2 != null)
				{
					UnityEngine.Object.Destroy(component2.gameObject);
				}
			}
		}
		if (this.eyelidL != null)
		{
			Renderer component3 = this.eyelidL.GetComponent<Renderer>();
			if (component3 != null)
			{
				UnityEngine.Object.Destroy(component3.gameObject);
			}
		}
		else
		{
			this.eyelidL = base.transform.GetChildRecursive("eyelidL", false);
			if (this.eyelidL != null)
			{
				Renderer component4 = this.eyelidL.GetComponent<Renderer>();
				if (component4 != null)
				{
					UnityEngine.Object.Destroy(component4.gameObject);
				}
			}
		}
	}

	// Token: 0x060048C5 RID: 18629 RVA: 0x00141B84 File Offset: 0x0013FD84
	private void OnPrefabLoaded()
	{
		this.LoadElements();
	}

	// Token: 0x060048C6 RID: 18630 RVA: 0x00141B8C File Offset: 0x0013FD8C
	private void Update()
	{
		if (!this._paused && !this._destroyed && this.IsBlink && (this.eyelidR != null || this.eyelidL != null) && Time.realtimeSinceStartup > this.timeEyelid)
		{
			this.OpenEyes = !this._isOpen;
			if (this._isOpen)
			{
				if (UnityEngine.Random.value > 0.6f)
				{
					this.timeEyelid = Time.realtimeSinceStartup + 0.25f;
				}
				else
				{
					this.timeEyelid = Time.realtimeSinceStartup + UnityEngine.Random.Range(1f, 3f);
				}
			}
			else
			{
				this.timeEyelid = Time.realtimeSinceStartup + 0.25f;
			}
		}
	}

	// Token: 0x060048C7 RID: 18631 RVA: 0x00141C5C File Offset: 0x0013FE5C
	public void SetPaused(bool paused)
	{
		this._paused = paused;
	}

	// Token: 0x0400390E RID: 14606
	private Transform eyelidR;

	// Token: 0x0400390F RID: 14607
	private Transform eyelidL;

	// Token: 0x04003910 RID: 14608
	private Transform eyelidOpenR;

	// Token: 0x04003911 RID: 14609
	private Transform eyelidOpenL;

	// Token: 0x04003912 RID: 14610
	private float timeEyelid;

	// Token: 0x04003913 RID: 14611
	private bool _isOpen = true;

	// Token: 0x04003914 RID: 14612
	private bool _isBlink = true;

	// Token: 0x04003915 RID: 14613
	private bool _paused;

	// Token: 0x04003916 RID: 14614
	private bool _destroyed;
}
