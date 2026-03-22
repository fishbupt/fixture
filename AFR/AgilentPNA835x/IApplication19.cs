using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000120 RID: 288
	[CompilerGenerated]
	[DefaultMember("Visible")]
	[Guid("0692DF2E-A511-4E08-B285-7E796F331D16")]
	[TypeIdentifier]
	[ComImport]
	public interface IApplication19 : IApplication18
	{
		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06001234 RID: 4660
		// (set) Token: 0x06001235 RID: 4661
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
