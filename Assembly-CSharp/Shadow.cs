using System;
using UnityEngine;

// Token: 0x02000A38 RID: 2616
public class Shadow : MonoBehaviour
{
	// Token: 0x170008E9 RID: 2281
	// (get) Token: 0x06004D55 RID: 19797 RVA: 0x0015B920 File Offset: 0x00159B20
	// (set) Token: 0x06004D54 RID: 19796 RVA: 0x0015B914 File Offset: 0x00159B14
	public float DelayPositionShadow
	{
		get
		{
			return this._delayPositionShadow;
		}
		set
		{
			this._delayPositionShadow = value;
		}
	}

	// Token: 0x170008EA RID: 2282
	// (get) Token: 0x06004D56 RID: 19798 RVA: 0x0015B928 File Offset: 0x00159B28
	public GameObject MyShadow
	{
		get
		{
			return this._shadow;
		}
	}

	// Token: 0x06004D57 RID: 19799 RVA: 0x0015B930 File Offset: 0x00159B30
	private void EnableShadow()
	{
		this._deltaCheckExistShadow = 0f;
		string text = "EnemyShadow";
		string fullPath = ResourcesFolderPathHelper.GetFullPath(text, ResourcesFolderPathHelper.ENEMY_PARTICLES);
		if (this.UpdateEveryFrames > 0)
		{
			if (base.transform.childCount > 0 && base.transform.GetChild(0).name == text)
			{
				this._shadow = base.transform.GetChild(0).gameObject;
				this._shadow.gameObject.SetActive(true);
			}
			else
			{
				this._shadow = (UnityEngine.Object.Instantiate(ResourcesEx.Load(fullPath)) as GameObject);
			}
		}
		else if (this._shadow != null)
		{
			this._shadow.gameObject.SetActive(false);
			return;
		}
		if (this._shadow != null)
		{
			this._scale = this._shadow.transform.localScale;
			this._shadow.name = "Shadow";
			this._shadow.tag = "Shadow";
			this._shadow.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("Shadow"));
			if (this.shadowMaterial)
			{
				this._shadow.transform.GetChild(0).GetComponent<MeshRenderer>().sharedMaterial = this.shadowMaterial;
			}
			if (this.AttachToParent)
			{
				if (this.attachObject)
				{
					this._shadow.transform.parent = this.attachObject.transform;
				}
				else
				{
					this._shadow.transform.parent = base.transform;
				}
			}
			this.UpdateHitWithFloor();
			this._shadow.transform.localScale = this.Scale * this._scale;
		}
	}

	// Token: 0x06004D58 RID: 19800 RVA: 0x0015BB08 File Offset: 0x00159D08
	private void UpdateHitWithFloor()
	{
		RaycastHit raycastHit;
		if (PhysicsHelper.DetectShadowPosition(base.transform, out raycastHit) && this.UpdateEveryFrames > 0)
		{
			this._shadow.gameObject.SetActive(true);
			this._shadow.transform.position = raycastHit.point + 0.01f * Vector3.up;
			if (this._shadow.transform.up.y != 1f)
			{
				this._shadow.transform.rotation = Quaternion.identity;
			}
		}
		else
		{
			this._shadow.gameObject.SetActive(false);
		}
	}

	// Token: 0x06004D59 RID: 19801 RVA: 0x0015BBBC File Offset: 0x00159DBC
	public void DetachShadow()
	{
		if (this._shadow)
		{
			this._shadow.transform.parent = null;
		}
	}

	// Token: 0x06004D5A RID: 19802 RVA: 0x0015BBE0 File Offset: 0x00159DE0
	private void UpdateTimeToAppearShadow()
	{
		this._deltaCheckPositionShadow += Time.deltaTime;
		if (this._deltaCheckPositionShadow >= this._delayPositionShadow)
		{
			this._deltaCheckPositionShadow = 0f;
			this._isDelayTimeToAppearShadow = false;
			if (!this._shadow)
			{
				this.EnableShadow();
			}
			else
			{
				this.UpdateHitWithFloor();
			}
		}
	}

	// Token: 0x06004D5B RID: 19803 RVA: 0x0015BC44 File Offset: 0x00159E44
	private void OnEnable()
	{
		this._isDelayTimeToAppearShadow = true;
	}

	// Token: 0x06004D5C RID: 19804 RVA: 0x0015BC50 File Offset: 0x00159E50
	private void OnDestroy()
	{
		if (this._shadow)
		{
			UnityEngine.Object.Destroy(this._shadow);
		}
	}

	// Token: 0x06004D5D RID: 19805 RVA: 0x0015BC70 File Offset: 0x00159E70
	public void OnReload()
	{
		if (!this._shadow)
		{
			this.EnableShadow();
		}
		if (this._shadow)
		{
			this._shadow.transform.localScale = this.Scale * this._scale;
			if (this.AttachToParent)
			{
				if (this.attachObject)
				{
					this._shadow.transform.parent = this.attachObject.transform;
				}
				else
				{
					this._shadow.transform.parent = base.transform;
				}
			}
		}
	}

	// Token: 0x06004D5E RID: 19806 RVA: 0x0015BD18 File Offset: 0x00159F18
	private void Update()
	{
		if (this._isDelayTimeToAppearShadow)
		{
			this.UpdateTimeToAppearShadow();
		}
		if (this._shadow && !this._shadow.gameObject.activeSelf && this.UpdateEveryFrames > 0)
		{
			this._deltaCheckExistShadow += Time.deltaTime;
			if (this._deltaCheckExistShadow > 0.1f)
			{
				this._deltaCheckExistShadow = 0f;
				this.UpdateHitWithFloor();
			}
		}
		if (this.UpdateEveryFrames > 0 && this.HaveToUpdateFloor && this._shadow)
		{
			this._frameCounter++;
			if (this._frameCounter >= this.UpdateEveryFrames)
			{
				this.UpdateHitWithFloor();
				this._frameCounter -= this.UpdateEveryFrames;
			}
		}
	}

	// Token: 0x06004D5F RID: 19807 RVA: 0x0015BDFC File Offset: 0x00159FFC
	public void RotateShadow(float angle)
	{
		if (this._shadow)
		{
			this._shadow.transform.localRotation = Quaternion.Euler(Vector3.up * angle);
		}
	}

	// Token: 0x06004D60 RID: 19808 RVA: 0x0015BE3C File Offset: 0x0015A03C
	public void DestroyShadow()
	{
		this.OnDestroy();
	}

	// Token: 0x04003C9D RID: 15517
	private const float kCheckExistShadow = 0.1f;

	// Token: 0x04003C9E RID: 15518
	public const string shadowTag = "Shadow";

	// Token: 0x04003C9F RID: 15519
	[HideInInspector]
	public GameObject attachObject;

	// Token: 0x04003CA0 RID: 15520
	public float Scale = 1f;

	// Token: 0x04003CA1 RID: 15521
	public Material shadowMaterial;

	// Token: 0x04003CA2 RID: 15522
	public bool AttachToParent;

	// Token: 0x04003CA3 RID: 15523
	public bool HaveToUpdateFloor;

	// Token: 0x04003CA4 RID: 15524
	public int UpdateEveryFrames = 1;

	// Token: 0x04003CA5 RID: 15525
	private int _frameCounter;

	// Token: 0x04003CA6 RID: 15526
	private float _deltaCheckExistShadow;

	// Token: 0x04003CA7 RID: 15527
	private GameObject _shadow;

	// Token: 0x04003CA8 RID: 15528
	private Vector3 _scale = Vector3.one;

	// Token: 0x04003CA9 RID: 15529
	private bool _isDelayTimeToAppearShadow;

	// Token: 0x04003CAA RID: 15530
	private float _deltaCheckPositionShadow;

	// Token: 0x04003CAB RID: 15531
	private float _delayPositionShadow = 0.1f;
}
