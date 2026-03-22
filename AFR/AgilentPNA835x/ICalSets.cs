using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000136 RID: 310
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("3E177469-A3B0-11D5-8D6C-00108334AE96")]
	[ComImport]
	public interface ICalSets : IEnumerable
	{
		// Token: 0x06001261 RID: 4705
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ICalSet Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001262 RID: 4706
		void _VtblGap1_1();

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06001263 RID: 4707
		[DispId(3)]
		int Count { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
