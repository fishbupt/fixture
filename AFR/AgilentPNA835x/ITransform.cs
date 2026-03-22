using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000161 RID: 353
	[DefaultMember("Start")]
	[Guid("A52373A0-F945-11D3-988B-0060B0C33310")]
	[CompilerGenerated]
	[TypeIdentifier]
	[ComImport]
	public interface ITransform
	{
		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x060012EB RID: 4843
		// (set) Token: 0x060012EC RID: 4844
		[DispId(0)]
		[IndexerName("Start")]
		double Start { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
