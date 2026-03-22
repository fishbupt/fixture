using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000121 RID: 289
	[CompilerGenerated]
	[DefaultMember("Visible")]
	[Guid("C80810DF-89A6-4196-82B5-9B55AA04B8D4")]
	[TypeIdentifier]
	[ComImport]
	public interface IApplication2 : IApplication
	{
		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06001236 RID: 4662
		// (set) Token: 0x06001237 RID: 4663
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
