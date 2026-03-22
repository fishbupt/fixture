using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000162 RID: 354
	[Guid("CF3ED153-2AD7-4A4C-B552-B16A33D44443")]
	[TypeIdentifier]
	[CompilerGenerated]
	[DefaultMember("Start")]
	[ComImport]
	public interface ITransform2 : ITransform
	{
		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x060012ED RID: 4845
		// (set) Token: 0x060012EE RID: 4846
		[DispId(0)]
		[IndexerName("Start")]
		double Start { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x060012EF RID: 4847
		// (set) Token: 0x060012F0 RID: 4848
		[DispId(1)]
		double Stop { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012F1 RID: 4849
		void _VtblGap1_4();

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x060012F2 RID: 4850
		// (set) Token: 0x060012F3 RID: 4851
		[DispId(4)]
		bool State { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x060012F4 RID: 4852
		// (set) Token: 0x060012F5 RID: 4853
		[DispId(5)]
		NATransformMode Mode { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012F6 RID: 4854
		void _VtblGap2_12();

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060012F7 RID: 4855
		// (set) Token: 0x060012F8 RID: 4856
		[DispId(12)]
		int CoupledParameters { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
