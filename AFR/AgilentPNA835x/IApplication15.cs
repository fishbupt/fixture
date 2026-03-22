using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200011C RID: 284
	[CompilerGenerated]
	[Guid("0CAE5891-9741-4606-8CEE-01C2905AE75C")]
	[TypeIdentifier]
	[DefaultMember("Visible")]
	[ComImport]
	public interface IApplication15 : IApplication14
	{
		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x0600122C RID: 4652
		// (set) Token: 0x0600122D RID: 4653
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
