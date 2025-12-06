using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000379 RID: 889
public class PhotonStream
{
	// Token: 0x06001D78 RID: 7544 RVA: 0x0008C900 File Offset: 0x0008AB00
	public PhotonStream(bool write, object[] incomingData)
	{
		this.write = write;
		if (incomingData == null)
		{
			this.writeData = new Queue<object>(10);
		}
		else
		{
			this.readData = incomingData;
		}
	}

	// Token: 0x06001D79 RID: 7545 RVA: 0x0008C93C File Offset: 0x0008AB3C
	internal void ResetWriteStream()
	{
		this.writeData.Clear();
	}

	// Token: 0x17000429 RID: 1065
	// (get) Token: 0x06001D7A RID: 7546 RVA: 0x0008C94C File Offset: 0x0008AB4C
	public bool isWriting
	{
		get
		{
			return this.write;
		}
	}

	// Token: 0x1700042A RID: 1066
	// (get) Token: 0x06001D7B RID: 7547 RVA: 0x0008C954 File Offset: 0x0008AB54
	public bool isReading
	{
		get
		{
			return !this.write;
		}
	}

	// Token: 0x1700042B RID: 1067
	// (get) Token: 0x06001D7C RID: 7548 RVA: 0x0008C960 File Offset: 0x0008AB60
	public int Count
	{
		get
		{
			return (!this.isWriting) ? this.readData.Length : this.writeData.Count;
		}
	}

	// Token: 0x06001D7D RID: 7549 RVA: 0x0008C988 File Offset: 0x0008AB88
	public object ReceiveNext()
	{
		if (this.write)
		{
			Debug.LogError("Error: you cannot read this stream that you are writing!");
			return null;
		}
		object result = this.readData[(int)this.currentItem];
		this.currentItem += 1;
		return result;
	}

	// Token: 0x06001D7E RID: 7550 RVA: 0x0008C9CC File Offset: 0x0008ABCC
	public object PeekNext()
	{
		if (this.write)
		{
			Debug.LogError("Error: you cannot read this stream that you are writing!");
			return null;
		}
		return this.readData[(int)this.currentItem];
	}

	// Token: 0x06001D7F RID: 7551 RVA: 0x0008CA00 File Offset: 0x0008AC00
	public void SendNext(object obj)
	{
		if (!this.write)
		{
			Debug.LogError("Error: you cannot write/send to this stream that you are reading!");
			return;
		}
		this.writeData.Enqueue(obj);
	}

	// Token: 0x06001D80 RID: 7552 RVA: 0x0008CA30 File Offset: 0x0008AC30
	public object[] ToArray()
	{
		return (!this.isWriting) ? this.readData : this.writeData.ToArray();
	}

	// Token: 0x06001D81 RID: 7553 RVA: 0x0008CA54 File Offset: 0x0008AC54
	public void Serialize(ref bool myBool)
	{
		if (this.write)
		{
			this.writeData.Enqueue(myBool);
		}
		else if (this.readData.Length > (int)this.currentItem)
		{
			myBool = (bool)this.readData[(int)this.currentItem];
			this.currentItem += 1;
		}
	}

	// Token: 0x06001D82 RID: 7554 RVA: 0x0008CABC File Offset: 0x0008ACBC
	public void Serialize(ref int myInt)
	{
		if (this.write)
		{
			this.writeData.Enqueue(myInt);
		}
		else if (this.readData.Length > (int)this.currentItem)
		{
			myInt = (int)this.readData[(int)this.currentItem];
			this.currentItem += 1;
		}
	}

	// Token: 0x06001D83 RID: 7555 RVA: 0x0008CB24 File Offset: 0x0008AD24
	public void Serialize(ref string value)
	{
		if (this.write)
		{
			this.writeData.Enqueue(value);
		}
		else if (this.readData.Length > (int)this.currentItem)
		{
			value = (string)this.readData[(int)this.currentItem];
			this.currentItem += 1;
		}
	}

	// Token: 0x06001D84 RID: 7556 RVA: 0x0008CB84 File Offset: 0x0008AD84
	public void Serialize(ref char value)
	{
		if (this.write)
		{
			this.writeData.Enqueue(value);
		}
		else if (this.readData.Length > (int)this.currentItem)
		{
			value = (char)this.readData[(int)this.currentItem];
			this.currentItem += 1;
		}
	}

	// Token: 0x06001D85 RID: 7557 RVA: 0x0008CBEC File Offset: 0x0008ADEC
	public void Serialize(ref short value)
	{
		if (this.write)
		{
			this.writeData.Enqueue(value);
		}
		else if (this.readData.Length > (int)this.currentItem)
		{
			value = (short)this.readData[(int)this.currentItem];
			this.currentItem += 1;
		}
	}

	// Token: 0x06001D86 RID: 7558 RVA: 0x0008CC54 File Offset: 0x0008AE54
	public void Serialize(ref float obj)
	{
		if (this.write)
		{
			this.writeData.Enqueue(obj);
		}
		else if (this.readData.Length > (int)this.currentItem)
		{
			obj = (float)this.readData[(int)this.currentItem];
			this.currentItem += 1;
		}
	}

	// Token: 0x06001D87 RID: 7559 RVA: 0x0008CCBC File Offset: 0x0008AEBC
	public void Serialize(ref PhotonPlayer obj)
	{
		if (this.write)
		{
			this.writeData.Enqueue(obj);
		}
		else if (this.readData.Length > (int)this.currentItem)
		{
			obj = (PhotonPlayer)this.readData[(int)this.currentItem];
			this.currentItem += 1;
		}
	}

	// Token: 0x06001D88 RID: 7560 RVA: 0x0008CD1C File Offset: 0x0008AF1C
	public void Serialize(ref Vector3 obj)
	{
		if (this.write)
		{
			this.writeData.Enqueue(obj);
		}
		else if (this.readData.Length > (int)this.currentItem)
		{
			obj = (Vector3)this.readData[(int)this.currentItem];
			this.currentItem += 1;
		}
	}

	// Token: 0x06001D89 RID: 7561 RVA: 0x0008CD8C File Offset: 0x0008AF8C
	public void Serialize(ref Vector2 obj)
	{
		if (this.write)
		{
			this.writeData.Enqueue(obj);
		}
		else if (this.readData.Length > (int)this.currentItem)
		{
			obj = (Vector2)this.readData[(int)this.currentItem];
			this.currentItem += 1;
		}
	}

	// Token: 0x06001D8A RID: 7562 RVA: 0x0008CDFC File Offset: 0x0008AFFC
	public void Serialize(ref Quaternion obj)
	{
		if (this.write)
		{
			this.writeData.Enqueue(obj);
		}
		else if (this.readData.Length > (int)this.currentItem)
		{
			obj = (Quaternion)this.readData[(int)this.currentItem];
			this.currentItem += 1;
		}
	}

	// Token: 0x0400169E RID: 5790
	private bool write;

	// Token: 0x0400169F RID: 5791
	private Queue<object> writeData;

	// Token: 0x040016A0 RID: 5792
	private object[] readData;

	// Token: 0x040016A1 RID: 5793
	internal byte currentItem;
}
