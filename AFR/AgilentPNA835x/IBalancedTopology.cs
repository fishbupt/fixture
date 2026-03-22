using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000129 RID: 297
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("71618132-CEEB-492F-8BD9-A854724E61DE")]
	[ComImport]
	public interface IBalancedTopology
	{
		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001246 RID: 4678
		// (set) Token: 0x06001247 RID: 4679
		[DispId(1)]
		NADUTTopology DUTTopology { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001248 RID: 4680
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSBPorts([In] int singleEnded, [In] int balanced_pos, [In] int balanced_neg);

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06001249 RID: 4681
		[DispId(3)]
		int SB_SEPort { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x0600124A RID: 4682
		[DispId(4)]
		int SB_BalPortPositive { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x0600124B RID: 4683
		[DispId(5)]
		int SB_BalPortNegative { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600124C RID: 4684
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetSSBPorts([In] int singleEnded1, [In] int singleEnded2, [In] int balanced_pos, [In] int balanced_neg);

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x0600124D RID: 4685
		[DispId(7)]
		int SSB_SEPort1 { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x0600124E RID: 4686
		[DispId(8)]
		int SSB_SEPort2 { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x0600124F RID: 4687
		[DispId(9)]
		int SSB_BalPortPositive { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001250 RID: 4688
		[DispId(10)]
		int SSB_BalPortNegative { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001251 RID: 4689
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBBPorts([In] int port1_pos, [In] int port1_neg, [In] int port2_pos, [In] int port2_neg);

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001252 RID: 4690
		[DispId(12)]
		int BB_BalPort1Positive { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001253 RID: 4691
		[DispId(13)]
		int BB_BalPort1Negative { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001254 RID: 4692
		[DispId(14)]
		int BB_BalPort2Positive { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06001255 RID: 4693
		[DispId(15)]
		int BB_BalPort2Negative { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
