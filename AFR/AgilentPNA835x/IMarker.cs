using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000152 RID: 338
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("24BAE55D-0F09-11D4-B455-001083344685")]
	[ComImport]
	public interface IMarker
	{
		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x060012B2 RID: 4786
		// (set) Token: 0x060012B3 RID: 4787
		[DispId(1)]
		NAMarkerFormat Format { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012B4 RID: 4788
		void _VtblGap1_8();

		// Token: 0x060012B5 RID: 4789
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SearchMin();

		// Token: 0x060012B6 RID: 4790
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SearchMax();

		// Token: 0x060012B7 RID: 4791
		void _VtblGap2_20();

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x060012B8 RID: 4792
		[DispId(27)]
		object Value { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x060012B9 RID: 4793
		// (set) Token: 0x060012BA RID: 4794
		[DispId(28)]
		double Stimulus { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
