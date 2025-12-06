using System;
using System.IO;
using Spine;
using UnityEngine;

// Token: 0x0200041B RID: 1051
public class SkeletonDataAsset : ScriptableObject
{
	// Token: 0x06002324 RID: 8996 RVA: 0x000A6A24 File Offset: 0x000A4C24
	private void OnEnable()
	{
		if (this.atlasAssets == null)
		{
			this.atlasAssets = new AtlasAsset[0];
		}
	}

	// Token: 0x06002325 RID: 8997 RVA: 0x000A6A40 File Offset: 0x000A4C40
	public void Reset()
	{
		this.skeletonData = null;
		this.stateData = null;
	}

	// Token: 0x06002326 RID: 8998 RVA: 0x000A6A50 File Offset: 0x000A4C50
	public SkeletonData GetSkeletonData(bool quiet)
	{
		if (this.atlasAssets == null)
		{
			this.atlasAssets = new AtlasAsset[0];
			if (!quiet)
			{
				Debug.LogError("Atlas not set for SkeletonData asset: " + base.name, this);
			}
			this.Reset();
			return null;
		}
		if (this.skeletonJSON == null)
		{
			if (!quiet)
			{
				Debug.LogError("Skeleton JSON file not set for SkeletonData asset: " + base.name, this);
			}
			this.Reset();
			return null;
		}
		if (this.atlasAssets.Length == 0)
		{
			this.Reset();
			return null;
		}
		Atlas[] array = new Atlas[this.atlasAssets.Length];
		for (int i = 0; i < this.atlasAssets.Length; i++)
		{
			if (this.atlasAssets[i] == null)
			{
				this.Reset();
				return null;
			}
			array[i] = this.atlasAssets[i].GetAtlas();
			if (array[i] == null)
			{
				this.Reset();
				return null;
			}
		}
		if (this.skeletonData != null)
		{
			return this.skeletonData;
		}
		AttachmentLoader attachmentLoader = new AtlasAttachmentLoader(array);
		float num = this.scale;
		try
		{
			if (this.skeletonJSON.name.ToLower().Contains(".skel"))
			{
				MemoryStream input = new MemoryStream(this.skeletonJSON.bytes);
				this.skeletonData = new SkeletonBinary(attachmentLoader)
				{
					Scale = num
				}.ReadSkeletonData(input);
			}
			else
			{
				StringReader reader = new StringReader(this.skeletonJSON.text);
				this.skeletonData = new SkeletonJson(attachmentLoader)
				{
					Scale = num
				}.ReadSkeletonData(reader);
			}
		}
		catch (Exception ex)
		{
			if (!quiet)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Error reading skeleton JSON file for SkeletonData asset: ",
					base.name,
					"\n",
					ex.Message,
					"\n",
					ex.StackTrace
				}), this);
			}
			return null;
		}
		this.stateData = new AnimationStateData(this.skeletonData);
		this.FillStateData();
		return this.skeletonData;
	}

	// Token: 0x06002327 RID: 8999 RVA: 0x000A6C88 File Offset: 0x000A4E88
	public void FillStateData()
	{
		if (this.stateData == null)
		{
			return;
		}
		this.stateData.DefaultMix = this.defaultMix;
		int i = 0;
		int num = this.fromAnimation.Length;
		while (i < num)
		{
			if (this.fromAnimation[i].Length != 0 && this.toAnimation[i].Length != 0)
			{
				this.stateData.SetMix(this.fromAnimation[i], this.toAnimation[i], this.duration[i]);
			}
			i++;
		}
	}

	// Token: 0x06002328 RID: 9000 RVA: 0x000A6D1C File Offset: 0x000A4F1C
	public AnimationStateData GetAnimationStateData()
	{
		if (this.stateData != null)
		{
			return this.stateData;
		}
		this.GetSkeletonData(false);
		return this.stateData;
	}

	// Token: 0x04001A42 RID: 6722
	public AtlasAsset[] atlasAssets;

	// Token: 0x04001A43 RID: 6723
	public TextAsset skeletonJSON;

	// Token: 0x04001A44 RID: 6724
	public float scale = 1f;

	// Token: 0x04001A45 RID: 6725
	public string[] fromAnimation;

	// Token: 0x04001A46 RID: 6726
	public string[] toAnimation;

	// Token: 0x04001A47 RID: 6727
	public float[] duration;

	// Token: 0x04001A48 RID: 6728
	public float defaultMix;

	// Token: 0x04001A49 RID: 6729
	public RuntimeAnimatorController controller;

	// Token: 0x04001A4A RID: 6730
	private SkeletonData skeletonData;

	// Token: 0x04001A4B RID: 6731
	private AnimationStateData stateData;
}
