using System;
using UnityEngine;

// Token: 0x02000306 RID: 774
public class UIGeometry
{
	// Token: 0x17000307 RID: 775
	// (get) Token: 0x060018FF RID: 6399 RVA: 0x0006D460 File Offset: 0x0006B660
	public bool hasVertices
	{
		get
		{
			return this.verts.size > 0;
		}
	}

	// Token: 0x17000308 RID: 776
	// (get) Token: 0x06001900 RID: 6400 RVA: 0x0006D470 File Offset: 0x0006B670
	public bool hasTransformed
	{
		get
		{
			return this.mRtpVerts != null && this.mRtpVerts.size > 0 && this.mRtpVerts.size == this.verts.size;
		}
	}

	// Token: 0x06001901 RID: 6401 RVA: 0x0006D4AC File Offset: 0x0006B6AC
	public void Clear()
	{
		this.verts.Clear();
		this.uvs.Clear();
		this.cols.Clear();
		this.mRtpVerts.Clear();
	}

	// Token: 0x06001902 RID: 6402 RVA: 0x0006D4E8 File Offset: 0x0006B6E8
	public void ApplyTransform(Matrix4x4 widgetToPanel, bool generateNormals = true)
	{
		if (this.verts.size > 0)
		{
			this.mRtpVerts.Clear();
			int i = 0;
			int size = this.verts.size;
			while (i < size)
			{
				this.mRtpVerts.Add(widgetToPanel.MultiplyPoint3x4(this.verts[i]));
				i++;
			}
			if (generateNormals)
			{
				this.mRtpNormal = widgetToPanel.MultiplyVector(Vector3.back).normalized;
				Vector3 normalized = widgetToPanel.MultiplyVector(Vector3.right).normalized;
				this.mRtpTan = new Vector4(normalized.x, normalized.y, normalized.z, -1f);
			}
		}
		else
		{
			this.mRtpVerts.Clear();
		}
	}

	// Token: 0x06001903 RID: 6403 RVA: 0x0006D5B8 File Offset: 0x0006B7B8
	public void WriteToBuffers(BetterList<Vector3> v, BetterList<Vector2> u, BetterList<Color32> c, BetterList<Vector3> n, BetterList<Vector4> t)
	{
		if (this.mRtpVerts != null && this.mRtpVerts.size > 0)
		{
			if (n == null)
			{
				for (int i = 0; i < this.mRtpVerts.size; i++)
				{
					v.Add(this.mRtpVerts.buffer[i]);
					u.Add(this.uvs.buffer[i]);
					c.Add(this.cols.buffer[i]);
				}
			}
			else
			{
				for (int j = 0; j < this.mRtpVerts.size; j++)
				{
					v.Add(this.mRtpVerts.buffer[j]);
					u.Add(this.uvs.buffer[j]);
					c.Add(this.cols.buffer[j]);
					n.Add(this.mRtpNormal);
					t.Add(this.mRtpTan);
				}
			}
		}
	}

	// Token: 0x04001254 RID: 4692
	public BetterList<Vector3> verts = new BetterList<Vector3>();

	// Token: 0x04001255 RID: 4693
	public BetterList<Vector2> uvs = new BetterList<Vector2>();

	// Token: 0x04001256 RID: 4694
	public BetterList<Color32> cols = new BetterList<Color32>();

	// Token: 0x04001257 RID: 4695
	private BetterList<Vector3> mRtpVerts = new BetterList<Vector3>();

	// Token: 0x04001258 RID: 4696
	private Vector3 mRtpNormal;

	// Token: 0x04001259 RID: 4697
	private Vector4 mRtpTan;
}
