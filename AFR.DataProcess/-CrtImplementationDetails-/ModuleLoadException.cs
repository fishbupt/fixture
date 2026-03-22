using System;
using System.Runtime.Serialization;

namespace <CrtImplementationDetails>
{
	// Token: 0x020000BC RID: 188
	[Serializable]
	internal class ModuleLoadException : Exception
	{
		// Token: 0x0600043B RID: 1083 RVA: 0x0001AFA0 File Offset: 0x0001A3A0
		protected ModuleLoadException(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
		{
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0001AF88 File Offset: 0x0001A388
		public ModuleLoadException(string string_0, Exception exception_0) : base(string_0, exception_0)
		{
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001AF74 File Offset: 0x0001A374
		public ModuleLoadException(string string_0) : base(string_0)
		{
		}

		// Token: 0x04000247 RID: 583
		public const string Nested = "A nested exception occurred after the primary exception that caused the C++ module to fail to load.\n";
	}
}
