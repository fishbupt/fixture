using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000125 RID: 293
	[TypeIdentifier]
	[DefaultMember("Visible")]
	[CompilerGenerated]
	[Guid("4EDDA978-D591-47DF-937D-FC0B8D5426A8")]
	[ComImport]
	public interface IApplication5 : IApplication4
	{
		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x0600123E RID: 4670
		// (set) Token: 0x0600123F RID: 4671
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
