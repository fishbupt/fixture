using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000150 RID: 336
	[TypeIdentifier]
	[DefaultMember("Start")]
	[CompilerGenerated]
	[Guid("A52373A1-F945-11D3-988B-0060B0C33310")]
	[ComImport]
	public interface IGating
	{
		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x060012AD RID: 4781
		// (set) Token: 0x060012AE RID: 4782
		[DispId(0)]
		[IndexerName("Start")]
		double Start { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
