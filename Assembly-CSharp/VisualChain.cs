using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000BEE RID: 3054
public class VisualChain : MonoBehaviour
{
	// Token: 0x06005BAC RID: 23468 RVA: 0x001A0E24 File Offset: 0x0019F024
	private void Start()
	{
		this._links = new List<GameObject>();
		for (int i = 0; i < this.Links; i++)
		{
			this._links.Add(UnityEngine.Object.Instantiate(Resources.Load("ChainLink")) as GameObject);
		}
		this.UpdateChainLinkPositions();
	}

	// Token: 0x06005BAD RID: 23469 RVA: 0x001A0E78 File Offset: 0x0019F078
	private void Update()
	{
		if (!this._destroying)
		{
			this.UpdateChainLinkPositions();
		}
	}

	// Token: 0x06005BAE RID: 23470 RVA: 0x001A0E8C File Offset: 0x0019F08C
	private void UpdateChainLinkPositions()
	{
		Vector3 a = this.Dog.transform.position - this.Anchor.transform.position;
		for (int i = 0; i < this.Links; i++)
		{
			this._links[i].transform.position = this.Anchor.transform.position + a / (float)this.Links * (float)i;
		}
	}

	// Token: 0x06005BAF RID: 23471 RVA: 0x001A0F18 File Offset: 0x0019F118
	public void DestroyRecursive()
	{
		this._destroying = true;
		base.StartCoroutine(this.DestroyLinkEvery(0.25f));
	}

	// Token: 0x06005BB0 RID: 23472 RVA: 0x001A0F34 File Offset: 0x0019F134
	private IEnumerator DestroyLinkEvery(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		int linkCount = this._links.Count;
		if (linkCount > 0)
		{
			GameObject link = this._links[linkCount - 1];
			this._links.RemoveAt(linkCount - 1);
			UnityEngine.Object.Destroy(link);
			base.StartCoroutine(this.DestroyLinkEvery(seconds));
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		yield break;
	}

	// Token: 0x04004C3D RID: 19517
	public GameObject Anchor;

	// Token: 0x04004C3E RID: 19518
	public EnemyChained Dog;

	// Token: 0x04004C3F RID: 19519
	public int Links = 5;

	// Token: 0x04004C40 RID: 19520
	private bool _destroying;

	// Token: 0x04004C41 RID: 19521
	private List<GameObject> _links;
}
