namespace std.excep;

using System;

public unsafe struct Error: Disposable {
	
	public struct Token {
		
		private int errID;
		
		internal Token(int errID) {
			this.errID=errID;
		}
		
		internal int getTokenID() {
			return this.errID;
		}
		
		public bool isEmpty() {
			if(this.errID==0) return true;
			return false;
		}
		
	}

	private static byte** msgID; //the error id defined by the custom error
	private static byte** msgBuffer; //the error message defined by the custom error
	private static int relativeLength=0;
	private static int length=0;
	
	public Error() {
		Error.msgID=(byte**)C.alloc<nuint>(Error.length);
		Error.msgBuffer=(byte**)C.alloc<nuint>(Error.length);
	}
	
	public static void preRegister() {
		Error.length++;
	}
	
	public static Error.Token register(ReadOnlySpan<byte> msgID, ReadOnlySpan<byte> errorMsg) {
		Error.msgID[Error.relativeLength]=C.rospan_to_ptr(in msgID[0]);
		Error.msgBuffer[Error.relativeLength]=C.rospan_to_ptr(in errorMsg[0]);
		Error.relativeLength++;
		return new Token(Error.relativeLength-1);
	}
	
	public static void print(Error.Token token) {
		// C.print_str();
		Panic();
	}
	
	public void Dispose() {
		if(Error.msgID!=null) C.free(Error.msgID);
		if(Error.msgBuffer!=null) C.free(Error.msgBuffer);
		Error.msgID=null;
		Error.msgBuffer=null;
		Error.relativeLength=0;
		Error.length=0;
	}
	
}
