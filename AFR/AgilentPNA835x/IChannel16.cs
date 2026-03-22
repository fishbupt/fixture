using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200013F RID: 319
	[Guid("A6147DBE-0649-423D-8ACC-F1F5DC54DA77")]
	[CompilerGenerated]
	[TypeIdentifier]
	[ComImport]
	public interface IChannel16 : IChannel15
	{
		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06001266 RID: 4710
		// (set) Token: 0x06001267 RID: 4711
		[DispId(1)]
		double StartFrequency { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001268 RID: 4712
		// (set) Token: 0x06001269 RID: 4713
		[DispId(2)]
		double StopFrequency { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600126A RID: 4714
		void _VtblGap1_15();

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x0600126B RID: 4715
		// (set) Token: 0x0600126C RID: 4716
		[DispId(12)]
		int NumberOfPoints { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x0600126D RID: 4717
		[DispId(13)]
		int channelNumber { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600126E RID: 4718
		void _VtblGap2_20();

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x0600126F RID: 4719
		// (set) Token: 0x06001270 RID: 4720
		[DispId(31)]
		int AveragingFactor { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06001271 RID: 4721
		// (set) Token: 0x06001272 RID: 4722
		[DispId(32)]
		bool Averaging { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001273 RID: 4723
		void _VtblGap3_2();

		// Token: 0x06001274 RID: 4724
		[DispId(35)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Single([In] bool bWait = false);

		// Token: 0x06001275 RID: 4725
		void _VtblGap4_16();

		// Token: 0x06001276 RID: 4726
		[DispId(49)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectCalSet([MarshalAs(UnmanagedType.BStr)] [In] string strGUID, [In] bool bRestoreCalSetStimulus);

		// Token: 0x06001277 RID: 4727
		void _VtblGap5_35();

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06001278 RID: 4728
		[DispId(72)]
		IFixturing Fixturing { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06001279 RID: 4729
		[DispId(73)]
		IBalancedTopology BalancedTopology { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600127A RID: 4730
		void _VtblGap6_1();

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x0600127B RID: 4731
		[DispId(75)]
		ICalSet CalSet { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600127C RID: 4732
		void _VtblGap7_1();

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x0600127D RID: 4733
		[DispId(77)]
		FOM FOM { [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600127E RID: 4734
		void _VtblGap8_13();

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x0600127F RID: 4735
		[DispId(87)]
		object CustomChannelConfiguration { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001280 RID: 4736
		void _VtblGap9_9();

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001281 RID: 4737
		[DispId(94)]
		string MeasurementClass { [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06001282 RID: 4738
		// (set) Token: 0x06001283 RID: 4739
		[DispId(95)]
		NAAverageMode AverageMode { [DispId(95)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(95)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
