using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000381 RID: 897
public class PhotonStreamQueue
{
	// Token: 0x06001E56 RID: 7766 RVA: 0x0009020C File Offset: 0x0008E40C
	public PhotonStreamQueue(int sampleRate)
	{
		this.m_SampleRate = sampleRate;
	}

	// Token: 0x06001E57 RID: 7767 RVA: 0x00090254 File Offset: 0x0008E454
	private void BeginWritePackage()
	{
		if (Time.realtimeSinceStartup < this.m_LastSampleTime + 1f / (float)this.m_SampleRate)
		{
			this.m_IsWriting = false;
			return;
		}
		if (this.m_SampleCount == 1)
		{
			this.m_ObjectsPerSample = this.m_Objects.Count;
		}
		else if (this.m_SampleCount > 1 && this.m_Objects.Count / this.m_SampleCount != this.m_ObjectsPerSample)
		{
			Debug.LogWarning("The number of objects sent via a PhotonStreamQueue has to be the same each frame");
			Debug.LogWarning(string.Concat(new object[]
			{
				"Objects in List: ",
				this.m_Objects.Count,
				" / Sample Count: ",
				this.m_SampleCount,
				" = ",
				this.m_Objects.Count / this.m_SampleCount,
				" != ",
				this.m_ObjectsPerSample
			}));
		}
		this.m_IsWriting = true;
		this.m_SampleCount++;
		this.m_LastSampleTime = Time.realtimeSinceStartup;
	}

	// Token: 0x06001E58 RID: 7768 RVA: 0x00090378 File Offset: 0x0008E578
	public void Reset()
	{
		this.m_SampleCount = 0;
		this.m_ObjectsPerSample = -1;
		this.m_LastSampleTime = float.NegativeInfinity;
		this.m_LastFrameCount = -1;
		this.m_Objects.Clear();
	}

	// Token: 0x06001E59 RID: 7769 RVA: 0x000903A8 File Offset: 0x0008E5A8
	public void SendNext(object obj)
	{
		if (Time.frameCount != this.m_LastFrameCount)
		{
			this.BeginWritePackage();
		}
		this.m_LastFrameCount = Time.frameCount;
		if (!this.m_IsWriting)
		{
			return;
		}
		this.m_Objects.Add(obj);
	}

	// Token: 0x06001E5A RID: 7770 RVA: 0x000903E4 File Offset: 0x0008E5E4
	public bool HasQueuedObjects()
	{
		return this.m_NextObjectIndex != -1;
	}

	// Token: 0x06001E5B RID: 7771 RVA: 0x000903F4 File Offset: 0x0008E5F4
	public object ReceiveNext()
	{
		if (this.m_NextObjectIndex == -1)
		{
			return null;
		}
		if (this.m_NextObjectIndex >= this.m_Objects.Count)
		{
			this.m_NextObjectIndex -= this.m_ObjectsPerSample;
		}
		return this.m_Objects[this.m_NextObjectIndex++];
	}

	// Token: 0x06001E5C RID: 7772 RVA: 0x00090454 File Offset: 0x0008E654
	public void Serialize(PhotonStream stream)
	{
		if (this.m_Objects.Count > 0 && this.m_ObjectsPerSample < 0)
		{
			this.m_ObjectsPerSample = this.m_Objects.Count;
		}
		stream.SendNext(this.m_SampleCount);
		stream.SendNext(this.m_ObjectsPerSample);
		for (int i = 0; i < this.m_Objects.Count; i++)
		{
			stream.SendNext(this.m_Objects[i]);
		}
		this.m_Objects.Clear();
		this.m_SampleCount = 0;
	}

	// Token: 0x06001E5D RID: 7773 RVA: 0x000904F4 File Offset: 0x0008E6F4
	public void Deserialize(PhotonStream stream)
	{
		this.m_Objects.Clear();
		this.m_SampleCount = (int)stream.ReceiveNext();
		this.m_ObjectsPerSample = (int)stream.ReceiveNext();
		for (int i = 0; i < this.m_SampleCount * this.m_ObjectsPerSample; i++)
		{
			this.m_Objects.Add(stream.ReceiveNext());
		}
		if (this.m_Objects.Count > 0)
		{
			this.m_NextObjectIndex = 0;
		}
		else
		{
			this.m_NextObjectIndex = -1;
		}
	}

	// Token: 0x040016E7 RID: 5863
	private int m_SampleRate;

	// Token: 0x040016E8 RID: 5864
	private int m_SampleCount;

	// Token: 0x040016E9 RID: 5865
	private int m_ObjectsPerSample = -1;

	// Token: 0x040016EA RID: 5866
	private float m_LastSampleTime = float.NegativeInfinity;

	// Token: 0x040016EB RID: 5867
	private int m_LastFrameCount = -1;

	// Token: 0x040016EC RID: 5868
	private int m_NextObjectIndex = -1;

	// Token: 0x040016ED RID: 5869
	private List<object> m_Objects = new List<object>();

	// Token: 0x040016EE RID: 5870
	private bool m_IsWriting;
}
