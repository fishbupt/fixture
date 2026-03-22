using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000157 RID: 343
	[Guid("7407CD41-286A-11D3-A44D-0010A4FEC852")]
	[DefaultMember("Item")]
	[TypeIdentifier]
	[CompilerGenerated]
	[ComImport]
	public interface INAWindows : IEnumerable
	{
		// Token: 0x060012DD RID: 4829
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		INAWindow Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x060012DE RID: 4830
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060012DF RID: 4831
		void _VtblGap1_2();

		// Token: 0x060012E0 RID: 4832
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([In] int windowNumber = 0);
	}
}
