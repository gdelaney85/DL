using System;

namespace SocialPoint.Attributes
{
	// Token: 0x02000492 RID: 1170
	public class TransitionAttrStorage : IAttrStorage
	{
		// Token: 0x06002656 RID: 9814 RVA: 0x000B4240 File Offset: 0x000B2440
		public TransitionAttrStorage(IAttrStorage from, IAttrStorage to)
		{
			this.From = from;
			this.To = to;
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x000B4258 File Offset: 0x000B2458
		public Attr Load(string key)
		{
			Attr attr = this.From.Load(key);
			if (attr != null)
			{
				this.To.Save(key, attr);
			}
			else
			{
				attr = this.To.Load(key);
				if (attr != null)
				{
					this.From.Save(key, attr);
				}
			}
			return attr;
		}

		// Token: 0x06002658 RID: 9816 RVA: 0x000B42B8 File Offset: 0x000B24B8
		public bool Has(string key)
		{
			return this.From.Has(key) || this.To.Has(key);
		}

		// Token: 0x06002659 RID: 9817 RVA: 0x000B42E8 File Offset: 0x000B24E8
		public void Save(string key, Attr attr)
		{
			Attr attr2 = this.From.Load(key);
			this.From.Save(key, attr);
			try
			{
				this.To.Save(key, attr);
			}
			catch (Exception ex)
			{
				if (attr2 == null)
				{
					this.From.Remove(key);
				}
				else
				{
					this.From.Save(key, attr2);
				}
				throw ex;
			}
		}

		// Token: 0x0600265A RID: 9818 RVA: 0x000B4370 File Offset: 0x000B2570
		public void Remove(string key)
		{
			Attr attr = this.From.Load(key);
			this.From.Remove(key);
			try
			{
				this.To.Remove(key);
			}
			catch (Exception ex)
			{
				if (attr != null)
				{
					this.From.Save(key, attr);
				}
				throw ex;
			}
		}

		// Token: 0x04001BB6 RID: 7094
		public IAttrStorage From;

		// Token: 0x04001BB7 RID: 7095
		public IAttrStorage To;
	}
}
