using System;

namespace LitJson
{
	// Token: 0x0200026F RID: 623
	public class JsonException : ApplicationException
	{
		// Token: 0x060013E6 RID: 5094 RVA: 0x00046D88 File Offset: 0x00044F88
		public JsonException()
		{
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x00046D90 File Offset: 0x00044F90
		internal JsonException(ParserToken token) : base(string.Format("Invalid token '{0}' in input string", token))
		{
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x00046DA8 File Offset: 0x00044FA8
		internal JsonException(ParserToken token, Exception inner_exception) : base(string.Format("Invalid token '{0}' in input string", token), inner_exception)
		{
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x00046DC4 File Offset: 0x00044FC4
		internal JsonException(int c) : base(string.Format("Invalid character '{0}' in input string", (char)c))
		{
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x00046DE0 File Offset: 0x00044FE0
		internal JsonException(int c, Exception inner_exception) : base(string.Format("Invalid character '{0}' in input string", (char)c), inner_exception)
		{
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x00046DFC File Offset: 0x00044FFC
		public JsonException(string message) : base(message)
		{
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x00046E08 File Offset: 0x00045008
		public JsonException(string message, Exception inner_exception) : base(message, inner_exception)
		{
		}
	}
}
