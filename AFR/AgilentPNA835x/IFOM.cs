using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000110 RID: 272
	[DefaultMember("Item")]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("6689B7A6-E43D-47FE-BAB3-113CD7E67F7C")]
	[ComImport]
	public interface IFOM : IEnumerable
	{
		// Token: 0x06001210 RID: 4624
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FOMRange Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001211 RID: 4625
		void _VtblGap1_1();

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06001212 RID: 4626
		// (set) Token: 0x06001213 RID: 4627
		[DispId(2)]
		bool State { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
