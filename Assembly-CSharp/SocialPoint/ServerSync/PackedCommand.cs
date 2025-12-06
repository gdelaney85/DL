using System;

namespace SocialPoint.ServerSync
{
	// Token: 0x02000566 RID: 1382
	public class PackedCommand
	{
		// Token: 0x06002F58 RID: 12120 RVA: 0x000D3634 File Offset: 0x000D1834
		public PackedCommand(Command cmd, CommandErrorDelegate finish = null)
		{
			this.Command = cmd;
			this.Finished = finish;
		}

		// Token: 0x04002196 RID: 8598
		public Command Command;

		// Token: 0x04002197 RID: 8599
		public CommandErrorDelegate Finished;
	}
}
