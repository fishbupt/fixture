using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200014E RID: 334
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("844567F7-49E6-40E8-A09B-0097C1DE4AF7")]
	[ComImport]
	public interface IFixturing6 : IFixturing5
	{
		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x0600128A RID: 4746
		// (set) Token: 0x0600128B RID: 4747
		[DispId(1)]
		bool FixturingState { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600128C RID: 4748
		void _VtblGap1_6();

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x0600128D RID: 4749
		// (set) Token: 0x0600128E RID: 4750
		[DispId(5)]
		bool Port2PdeembedState { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600128F RID: 4751
		void _VtblGap2_32();

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001290 RID: 4752
		// (set) Token: 0x06001291 RID: 4753
		[DispId(22)]
		NAFixturing2PdeembedCkt Port2PdeembedCktModel { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001292 RID: 4754
		// (set) Token: 0x06001293 RID: 4755
		[DispId(23)]
		string StrPort2Pdeembed_S2PFile { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001294 RID: 4756
		void _VtblGap3_14();

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001295 RID: 4757
		// (set) Token: 0x06001296 RID: 4758
		[DispId(32)]
		bool Embed4PortState { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001297 RID: 4759
		// (set) Token: 0x06001298 RID: 4760
		[DispId(33)]
		NA4PortEmbedTopology Embed4PortTopology { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001299 RID: 4761
		void _VtblGap4_4();

		// Token: 0x17000567 RID: 1383
		// (set) Token: 0x0600129A RID: 4762
		[DispId(38)]
		short Embed4PortList { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] set; }

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x0600129B RID: 4763
		// (set) Token: 0x0600129C RID: 4764
		[DispId(39)]
		NA4PortEmbedNetworkMode Embed4PortNetworkMode { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x0600129D RID: 4765
		// (set) Token: 0x0600129E RID: 4766
		[DispId(40)]
		string Embed4PortNetworkFilename { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600129F RID: 4767
		void _VtblGap5_50();

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060012A0 RID: 4768
		// (set) Token: 0x060012A1 RID: 4769
		[DispId(66)]
		bool EnablePowerCompensation { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060012A2 RID: 4770
		// (set) Token: 0x060012A3 RID: 4771
		[DispId(67)]
		bool Reverse2PortAdapter { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012A4 RID: 4772
		void _VtblGap6_4();

		// Token: 0x060012A5 RID: 4773
		[DispId(72)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NetworkPortMap([In] short networkNum, [In] int inputA, [In] int inputB, [In] int outputA, [In] int outputB);

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060012A6 RID: 4774
		// (set) Token: 0x060012A7 RID: 4775
		[DispId(73)]
		bool EnableSnPDataExtrapolation { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
