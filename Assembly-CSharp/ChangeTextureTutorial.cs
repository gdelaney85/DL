using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B97 RID: 2967
public class ChangeTextureTutorial : MonoBehaviour
{
	// Token: 0x06005956 RID: 22870 RVA: 0x001965A0 File Offset: 0x001947A0
	public void ChangeTextures(List<GameObject> text)
	{
		for (int i = 0; i < this.Textures.Count; i++)
		{
			UnityEngine.Object.Destroy(this.Textures[i]);
		}
		this.Textures.Clear();
		for (int j = 0; j < text.Count; j++)
		{
			GameObject item = UnityEngine.Object.Instantiate<GameObject>(text[j]);
			this.Textures.Add(item);
			this.Textures[j].transform.parent = base.transform;
			this.Textures[j].transform.localScale = Vector3.one;
			this.Textures[j].transform.localPosition = Vector3.zero;
			this.Textures[j].SetActive(false);
		}
		if (this.Textures.Count > 0)
		{
			this.Textures[0].SetActive(true);
		}
	}

	// Token: 0x06005957 RID: 22871 RVA: 0x0019669C File Offset: 0x0019489C
	public void RemoveScreens()
	{
		for (int i = 0; i < this.Textures.Count; i++)
		{
			UnityEngine.Object.Destroy(this.Textures[i]);
		}
		this.Textures.Clear();
	}

	// Token: 0x06005958 RID: 22872 RVA: 0x001966E4 File Offset: 0x001948E4
	private void ChangeScreenTutorial(int index)
	{
		for (int i = 0; i < this.Textures.Count; i++)
		{
			this.Textures[i].SetActive(false);
		}
		this.Textures[index].SetActive(true);
	}

	// Token: 0x06005959 RID: 22873 RVA: 0x00196734 File Offset: 0x00194934
	private void Update()
	{
		this._timeCounter += Time.fixedDeltaTime;
		if (this.Textures.Count > 0)
		{
			if (this._imageRef == 0)
			{
				if (this._timeCounter > this.MainImageTime)
				{
					this._imageRef = (this._imageRef + 1) % this.Textures.Count;
					this._timeCounter = 0f;
					this.ChangeScreenTutorial(this._imageRef);
				}
			}
			else if (this._imageRef == this.Textures.Count - 1)
			{
				if (this._timeCounter > this.LastImageTime)
				{
					this._imageRef = (this._imageRef + 1) % this.Textures.Count;
					this._timeCounter = 0f;
					this.ChangeScreenTutorial(this._imageRef);
				}
			}
			else if (this._timeCounter > this.TimeBetweenImages)
			{
				this._imageRef = (this._imageRef + 1) % this.Textures.Count;
				this._timeCounter = 0f;
				this.ChangeScreenTutorial(this._imageRef);
			}
		}
	}

	// Token: 0x04004AC5 RID: 19141
	public List<GameObject> Textures;

	// Token: 0x04004AC6 RID: 19142
	public float MainImageTime;

	// Token: 0x04004AC7 RID: 19143
	public float TimeBetweenImages;

	// Token: 0x04004AC8 RID: 19144
	public float LastImageTime;

	// Token: 0x04004AC9 RID: 19145
	private int _imageRef;

	// Token: 0x04004ACA RID: 19146
	private float _timeCounter;
}
