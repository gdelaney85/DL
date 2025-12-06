using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C3B RID: 3131
public class SocialPictureReferenceDownload
{
	// Token: 0x06005E08 RID: 24072 RVA: 0x001AF1B0 File Offset: 0x001AD3B0
	public void SetTexture(string id, Texture aText)
	{
		if (this._dicTextures.ContainsKey(id))
		{
			this._dicTextures[id] = aText;
		}
		else
		{
			this._dicTextures.Add(id, aText);
		}
	}

	// Token: 0x06005E09 RID: 24073 RVA: 0x001AF1F0 File Offset: 0x001AD3F0
	public Texture GetTexture(string id)
	{
		if (this._dicTextures.ContainsKey(id))
		{
			return this._dicTextures[id];
		}
		return null;
	}

	// Token: 0x06005E0A RID: 24074 RVA: 0x001AF214 File Offset: 0x001AD414
	public bool IsStored(string id)
	{
		return this._dicTextures.ContainsKey(id);
	}

	// Token: 0x06005E0B RID: 24075 RVA: 0x001AF224 File Offset: 0x001AD424
	public void ClearTextures()
	{
		foreach (KeyValuePair<string, Texture> keyValuePair in this._dicTextures)
		{
			UnityEngine.Object.Destroy(keyValuePair.Value);
		}
		this._dicTextures.Clear();
	}

	// Token: 0x04004E7B RID: 20091
	private Dictionary<string, Texture> _dicTextures = new Dictionary<string, Texture>();
}
