using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000CBB RID: 3259
public class ImpulseDragon : MonoBehaviour
{
	// Token: 0x17000B31 RID: 2865
	// (get) Token: 0x0600605F RID: 24671 RVA: 0x001BF708 File Offset: 0x001BD908
	// (set) Token: 0x06006060 RID: 24672 RVA: 0x001BF710 File Offset: 0x001BD910
	public bool Flare
	{
		get
		{
			return this._flare;
		}
		set
		{
			this._flare = value;
		}
	}

	// Token: 0x06006061 RID: 24673 RVA: 0x001BF71C File Offset: 0x001BD91C
	private void Start()
	{
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(GameObject.FindGameObjectWithTag("Player").GetComponent<DragonCharacterController>());
		this._dCC = proxyPlayer;
	}

	// Token: 0x06006062 RID: 24674 RVA: 0x001BF74C File Offset: 0x001BD94C
	private void Update()
	{
		if (this._flare)
		{
			base.StartCoroutine(this.onFlared());
		}
	}

	// Token: 0x06006063 RID: 24675 RVA: 0x001BF768 File Offset: 0x001BD968
	private bool isInsideCone(Transform player)
	{
		float num = Mathf.Cos(0.5235988f);
		Vector3 normalized = (base.transform.position - player.position).normalized;
		return Vector3.Dot(player.forward, normalized) > num;
	}

	// Token: 0x06006064 RID: 24676 RVA: 0x001BF7B0 File Offset: 0x001BD9B0
	public IEnumerator onFlared()
	{
		if (this.isInsideCone(this._dCC.GetDragon().transform) && Vector3.Distance(this._dCC.GetDragon().transform.position, base.transform.position) > 4f && this._isFirstEnterFlare)
		{
			ParticleSystem p = base.transform.FindChild("particle").GetComponent<ParticleSystem>();
			this._isFirstEnterFlare = false;
			yield return new WaitForSeconds(1.5f);
			this._flared = true;
			p.startColor = Color.white;
		}
		yield break;
	}

	// Token: 0x06006065 RID: 24677 RVA: 0x001BF7CC File Offset: 0x001BD9CC
	private IEnumerator onStartJump()
	{
		ParticleSystem p = base.transform.FindChild("particle").GetComponent<ParticleSystem>();
		p.startSpeed *= 3f;
		p.maxParticles *= 3;
		p.emissionRate *= 3f;
		yield return new WaitForSeconds(2f);
		GameObject g = UnityEngine.Object.Instantiate(ResourcesEx.Load("ImpactPlatformFlare")) as GameObject;
		g.transform.position = p.transform.position + Vector3.up * 3f;
		base.transform.parent.GetComponent<MeshCollider>().enabled = false;
		this._dCC.GetDragon().transform.rotation = base.transform.rotation;
		iTween.MoveTo(this._dCC.GetDragon().gameObject, iTween.Hash(new object[]
		{
			"position",
			this._dCC.GetDragon().transform.position + Vector3.up * this.offsetPositionUp + this._dCC.GetDragon().transform.forward * this.offsetPositionForward,
			"time",
			this.timeFly,
			"oncomplete",
			"onRestoreControl",
			"oncompletetarget",
			base.gameObject,
			"easetype",
			"easeOutQuad"
		}));
		yield break;
	}

	// Token: 0x06006066 RID: 24678 RVA: 0x001BF7E8 File Offset: 0x001BD9E8
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && this._isFirstEnter && this._flared)
		{
			this._isFirstEnter = false;
			base.StartCoroutine(this.onStartJump());
		}
	}

	// Token: 0x06006067 RID: 24679 RVA: 0x001BF834 File Offset: 0x001BDA34
	private void OnAdvance()
	{
		iTween.MoveTo(this._dCC.GetDragon().gameObject, iTween.Hash(new object[]
		{
			"position",
			this._dCC.GetDragon().transform.position,
			"time",
			3f,
			"oncomplete",
			"onRestoreControl",
			"oncompletetarget",
			base.gameObject,
			"easetype",
			"easeOutQuad"
		}));
	}

	// Token: 0x06006068 RID: 24680 RVA: 0x001BF8D0 File Offset: 0x001BDAD0
	private void onRestoreControl()
	{
		base.transform.parent.GetComponent<MeshCollider>().enabled = true;
	}

	// Token: 0x040051E2 RID: 20962
	public float timeFly = 7f;

	// Token: 0x040051E3 RID: 20963
	public float offsetPositionUp = 60f;

	// Token: 0x040051E4 RID: 20964
	public float offsetPositionForward = 40f;

	// Token: 0x040051E5 RID: 20965
	private bool _flare;

	// Token: 0x040051E6 RID: 20966
	private bool _isFirstEnter = true;

	// Token: 0x040051E7 RID: 20967
	private bool _isFirstEnterFlare = true;

	// Token: 0x040051E8 RID: 20968
	private bool _flared;

	// Token: 0x040051E9 RID: 20969
	private ProxyPlayer _dCC;
}
