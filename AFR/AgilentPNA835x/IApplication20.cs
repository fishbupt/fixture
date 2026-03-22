using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000122 RID: 290
	[Guid("6A609173-67DC-4A72-AB62-DCE4BC43507F")]
	[CompilerGenerated]
	[TypeIdentifier]
	[DefaultMember("Visible")]
	[ComImport]
	public interface IApplication20 : IApplication19
	{
		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06001238 RID: 4664
		// (set) Token: 0x06001239 RID: 4665
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
