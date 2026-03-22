using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000155 RID: 341
	[TypeIdentifier]
	[Guid("6FFA55ED-7C25-11D3-8871-0060B0CC78C5")]
	[DefaultMember("Item")]
	[CompilerGenerated]
	[ComImport]
	public interface IMeasurements : IEnumerable
	{
		// Token: 0x060012DA RID: 4826
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		IMeasurement Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060012DB RID: 4827
		void _VtblGap1_2();

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x060012DC RID: 4828
		[DispId(3)]
		int Count { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
