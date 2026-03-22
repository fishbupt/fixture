using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000119 RID: 281
	[Guid("4FAE508D-4E29-4E43-8F77-D592BA4EFFC1")]
	[CompilerGenerated]
	[TypeIdentifier]
	[DefaultMember("Visible")]
	[ComImport]
	public interface IApplication12 : IApplication11
	{
		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06001226 RID: 4646
		// (set) Token: 0x06001227 RID: 4647
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
