#nullable enable
namespace ShellN;

[UnmanagedFunctionPointer(CallingConvention.Winapi)]
public delegate nint PFN_CRYPT_ALLOC(nuint cbSize);
