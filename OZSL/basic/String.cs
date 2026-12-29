namespace std.basic;

using System;

public unsafe struct String: Disposable {
	
	private byte* str;
	private int len;
	
	public String(ReadOnlySpan<byte> rawString) {
		this.str=C.alloc<byte>(rawString.Length);
		byte* org=str;
		int i=0;
		while(i<rawString.Length) {
			*org=rawString[i];
			org++;
			i++;
		}
	}
	
	public String(Span<byte> rawString) {
		this.str=C.alloc<byte>(rawString.Length);
		byte* org=str;
		int i=0;
		while(i<rawString.Length) {
			*org=rawString[i];
			org++;
			i++;
		}
	}
	
	public Span<byte> getString() {
		return new Span<byte>(this.str, this.len);
	}
	
	public int length() {
		return this.len;
	}
	
	//other String based shenanigans will be implemented later
	
	public void Dispose() {
		if(this.str!=null) {
			C.free(this.str);
			this.str=null;
			this.len=-1; //this tells the user that it was freed, reinitialize the instance, to use it again
		}
	}
	
}
