using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000153 RID: 339
	[CompilerGenerated]
	[TypeIdentifier]
	[DefaultMember("Name")]
	[Guid("1649C326-284A-11D3-A44D-0010A4FEC852")]
	[ComImport]
	public interface IMeasurement
	{
		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060012BB RID: 4795
		// (set) Token: 0x060012BC RID: 4796
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060012BD RID: 4797
		void _VtblGap1_3();

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x060012BE RID: 4798
		[DispId(3)]
		int channelNumber { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060012BF RID: 4799
		void _VtblGap2_1();

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060012C0 RID: 4800
		// (set) Token: 0x060012C1 RID: 4801
		[DispId(6)]
		NADataFormat Format { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012C2 RID: 4802
		void _VtblGap3_16();

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060012C3 RID: 4803
		[DispId(18)]
		ITransform Transform { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060012C4 RID: 4804
		void _VtblGap4_2();

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060012C5 RID: 4805
		[DispId(21)]
		ITrace Trace { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060012C6 RID: 4806
		void _VtblGap5_2();

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x060012C8 RID: 4808
		// (set) Token: 0x060012C7 RID: 4807
		[DispId(23)]
		bool ErrorCorrection { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012C9 RID: 4809
		void _VtblGap6_1();

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x060012CA RID: 4810
		[DispId(25)]
		IMarker marker { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060012CB RID: 4811
		void _VtblGap7_16();

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x060012CC RID: 4812
		[DispId(39)]
		IGating Gating { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060012CD RID: 4813
		void _VtblGap8_8();

		// Token: 0x060012CE RID: 4814
		[DispId(47)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
