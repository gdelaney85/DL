using System;
using Photon;
using UnityEngine;

// Token: 0x020003BA RID: 954
[RequireComponent(typeof(PhotonView))]
public class ShowInfoOfPlayer : Photon.MonoBehaviour
{
	// Token: 0x06001F55 RID: 8021 RVA: 0x00094E84 File Offset: 0x00093084
	private void Start()
	{
		if (this.font == null)
		{
			this.font = (Font)Resources.FindObjectsOfTypeAll(typeof(Font))[0];
			Debug.LogWarning("No font defined. Found font: " + this.font);
		}
		if (this.tm == null)
		{
			this.textGo = new GameObject("3d text");
			this.textGo.transform.parent = base.gameObject.transform;
			this.textGo.transform.localPosition = Vector3.zero;
			MeshRenderer meshRenderer = this.textGo.AddComponent<MeshRenderer>();
			meshRenderer.material = this.font.material;
			this.tm = this.textGo.AddComponent<TextMesh>();
			this.tm.font = this.font;
			this.tm.anchor = TextAnchor.MiddleCenter;
			if (this.CharacterSize > 0f)
			{
				this.tm.characterSize = this.CharacterSize;
			}
		}
	}

	// Token: 0x06001F56 RID: 8022 RVA: 0x00094F90 File Offset: 0x00093190
	private void Update()
	{
		bool flag = !this.DisableOnOwnObjects || base.photonView.isMine;
		if (this.textGo != null)
		{
			this.textGo.SetActive(flag);
		}
		if (!flag)
		{
			return;
		}
		PhotonPlayer owner = base.photonView.owner;
		if (owner != null)
		{
			this.tm.text = ((!string.IsNullOrEmpty(owner.name)) ? owner.name : ("player" + owner.ID));
		}
		else if (base.photonView.isSceneView)
		{
			this.tm.text = "scn";
		}
		else
		{
			this.tm.text = "n/a";
		}
	}

	// Token: 0x040017DD RID: 6109
	private GameObject textGo;

	// Token: 0x040017DE RID: 6110
	private TextMesh tm;

	// Token: 0x040017DF RID: 6111
	public float CharacterSize;

	// Token: 0x040017E0 RID: 6112
	public Font font;

	// Token: 0x040017E1 RID: 6113
	public bool DisableOnOwnObjects;
}
