namespace std;

using System;
using System.Runtime.InteropServices;

public static unsafe class C {
	
	public static byte target=(byte)Target.WIN_x86_64;
	
	[DllImport("OZSL/libc.dll")]
	private static extern void* new_obj(int length, int size);
	
	public static T* alloc<T>(int length) {
		return (T*)new_obj(length, sizeof(T));
	}
	
	[DllImport("OZSL/libc.dll")]
	private static extern void free_obj(void* ptr);
	
	public static void free(void* ptr) {
		free_obj(ptr);
	}
	
	[DllImport("OZSL/libc.dll")]
	public static extern void* mcopy(void* dst, void* src, int size);
	
	[DllImport("OZSL/libc.dll")]
	public static extern byte* rospan_to_ptr(in byte firstByte);
	
	[DllImport("OZSL/libc.dll")]
	public static extern void print_str(byte* c);
	
	public static void printString(ReadOnlySpan<byte> s) {
		byte* str=stackalloc byte[s.Length+1];
		for(int i=0; i<s.Length; i++) str[i]=s[i];
		str[s.Length]=0;
		print_str(str);
	}
	
	public static void printString(Span<byte> s) {
		byte* str=stackalloc byte[s.Length+1];
		for(int i=0; i<s.Length; i++) str[i]=s[i];
		str[s.Length]=0;
		print_str(str);
	}		
	
}
