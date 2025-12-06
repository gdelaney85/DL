using System;

namespace SocialPoint.Json
{
	// Token: 0x0200059D RID: 1437
	public abstract class JsonStreamReader
	{
		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06003168 RID: 12648
		public abstract JsonToken Token { get; }

		// Token: 0x06003169 RID: 12649
		public abstract bool Read();

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x0600316A RID: 12650
		public abstract object Value { get; }

		// Token: 0x0600316B RID: 12651 RVA: 0x000D78A4 File Offset: 0x000D5AA4
		public void SkipToken()
		{
			int num = 0;
			do
			{
				if (this.Token == JsonToken.ArrayStart || this.Token == JsonToken.ObjectStart)
				{
					num++;
				}
				else if (this.Token == JsonToken.ArrayEnd || this.Token == JsonToken.ObjectEnd)
				{
					num--;
				}
				if (num <= 0)
				{
					break;
				}
			}
			while (this.Read());
		}

		// Token: 0x0600316C RID: 12652 RVA: 0x000D7908 File Offset: 0x000D5B08
		public void SkipToObjectEnd()
		{
			while (this.Read() && this.Token != JsonToken.ObjectEnd)
			{
				this.SkipToken();
			}
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x000D7938 File Offset: 0x000D5B38
		public int GetIntValue(int defaultValue = 0)
		{
			if (this.Token == JsonToken.Int)
			{
				return (int)this.Value;
			}
			if (this.Value == null || this.Token == JsonToken.Null)
			{
				return defaultValue;
			}
			int result;
			if (int.TryParse(this.Value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x000D7994 File Offset: 0x000D5B94
		public double GetDoubleValue(double defaultValue = 0.0)
		{
			if (this.Token == JsonToken.Double)
			{
				return (double)this.Value;
			}
			if (this.Value == null || this.Token == JsonToken.Null)
			{
				return defaultValue;
			}
			double result;
			if (double.TryParse(this.Value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		// Token: 0x0600316F RID: 12655 RVA: 0x000D79F0 File Offset: 0x000D5BF0
		public long GetLongValue(long defaultValue = 0L)
		{
			if (this.Token == JsonToken.Long)
			{
				return (long)this.Value;
			}
			if (this.Value == null || this.Token == JsonToken.Null)
			{
				return defaultValue;
			}
			long result;
			if (long.TryParse(this.Value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		// Token: 0x06003170 RID: 12656 RVA: 0x000D7A4C File Offset: 0x000D5C4C
		public float GetFloatValue(float defaultValue = 0f)
		{
			if (this.Value == null || this.Token == JsonToken.Null)
			{
				return defaultValue;
			}
			float result;
			if (float.TryParse(this.Value.ToString(), out result))
			{
				return result;
			}
			return defaultValue;
		}

		// Token: 0x06003171 RID: 12657 RVA: 0x000D7A90 File Offset: 0x000D5C90
		public bool GetBoolValue()
		{
			return this.Token == JsonToken.Boolean && (bool)this.Value;
		}

		// Token: 0x06003172 RID: 12658 RVA: 0x000D7AAC File Offset: 0x000D5CAC
		public string GetStringValue()
		{
			if (this.Value != null)
			{
				return this.Value.ToString();
			}
			return string.Empty;
		}
	}
}
