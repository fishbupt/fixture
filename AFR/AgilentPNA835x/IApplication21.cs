using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200010D RID: 269
	[CompilerGenerated]
	[Guid("E2743AB2-56BE-481C-AA3C-5957B75A6FE0")]
	[DefaultMember("Visible")]
	[TypeIdentifier]
	[ComImport]
	public interface IApplication21 : IApplication20
	{
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060011F7 RID: 4599
		// (set) Token: 0x060011F8 RID: 4600
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060011F9 RID: 4601
		[DispId(1)]
		IScpiStringParser ScpiStringParser { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060011FA RID: 4602
		void _VtblGap1_3();

		// Token: 0x060011FB RID: 4603
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateMeasurement([In] int ChannelNum, [MarshalAs(UnmanagedType.BStr)] [In] string strParameter, [In] int lPort, [In] int windowNumber = 0);

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060011FC RID: 4604
		[DispId(6)]
		IChannel ActiveChannel { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060011FD RID: 4605
		void _VtblGap2_1();

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060011FE RID: 4606
		[DispId(8)]
		IChannels Channels { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x060011FF RID: 4607
		[DispId(9)]
		Measurements Measurements { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001200 RID: 4608
		[DispId(10)]
		NAWindows NAWindows { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001201 RID: 4609
		void _VtblGap3_17();

		// Token: 0x06001202 RID: 4610
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Recall([MarshalAs(UnmanagedType.BStr)] string bstrFile);

		// Token: 0x06001203 RID: 4611
		void _VtblGap4_28();

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001204 RID: 4612
		// (set) Token: 0x06001205 RID: 4613
		[DispId(50)]
		double SystemImpedanceZ0 { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06001206 RID: 4614
		[DispId(51)]
		string IDString { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001207 RID: 4615
		[DispId(52)]
		string Options { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001208 RID: 4616
		void _VtblGap5_9();

		// Token: 0x06001209 RID: 4617
		[DispId(61)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ICalManager GetCalManager();

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x0600120A RID: 4618
		[DispId(62)]
		int NumberOfPorts { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600120B RID: 4619
		void _VtblGap6_4();

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x0600120D RID: 4621
		// (set) Token: 0x0600120C RID: 4620
		[DispId(66)]
		bool DisplayAutomationErrors { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600120E RID: 4622
		void _VtblGap7_36();

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x0600120F RID: 4623
		[DispId(94)]
		IMeasurement Measurement { [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
