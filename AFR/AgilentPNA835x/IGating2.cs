using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000114 RID: 276
	[TypeIdentifier]
	[Guid("567C0387-A29D-4F07-AE9B-74980D95485E")]
	[DefaultMember("Start")]
	[CompilerGenerated]
	[ComImport]
	public interface IGating2 : IGating
	{
		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06001214 RID: 4628
		// (set) Token: 0x06001215 RID: 4629
		[DispId(0)]
		[IndexerName("Start")]
		double Start { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001216 RID: 4630
		// (set) Token: 0x06001217 RID: 4631
		[DispId(1)]
		double Stop { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001218 RID: 4632
		void _VtblGap1_4();

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001219 RID: 4633
		// (set) Token: 0x0600121A RID: 4634
		[DispId(4)]
		bool State { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600121B RID: 4635
		void _VtblGap2_5();

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x0600121C RID: 4636
		// (set) Token: 0x0600121D RID: 4637
		[DispId(7)]
		int CoupledParameters { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
