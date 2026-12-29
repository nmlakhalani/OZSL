namespace std.util;

using System;

public unsafe struct List<T>: Exception where T: unmanaged, Disposable {
	
	private int size;
	private int length;
	private T* obj;
	
	private static Error.Token errListOutOfBoundsAccessToken=default;
	private static ReadOnlySpan<byte> errListOutOfBoundsAccessID=>"OZSL-List1\0"u8;
	private static ReadOnlySpan<byte> errListOutOfBoundsAccessMsg=>"List out of bounds access.\0"u8;
	
	static List() => Error.preRegister();
	
	public static void autoRegister() {
		errListOutOfBoundsAccessToken=Error.register(errListOutOfBoundsAccessID, errListOutOfBoundsAccessMsg);
		//add more errors if required
	}
	
	public List() {
		this.size=0;
		this.length=10;
		this.obj=C.alloc<T>(this.length);
		if(errListOutOfBoundsAccessToken.isEmpty()) autoRegister();
	}
	
	public int getSize() {
		return this.size;
	}
	
	public void addX(T x) {
		this.size++;
		T* newObj=null;
		if(this.size>this.length) {
			newObj=C.alloc<T>(this.length*2);
			C.mcopy(newObj, obj, length*sizeof(T));
			this.length=this.length*2;
			C.free(obj);
			obj=newObj;
		}
		obj[size-1]=x;
	}
	
	public Result<T> getX(int i) {
		Result<T> result=default;
		if(i>=this.size) result=new Result<T>(errListOutOfBoundsAccessToken);
		if(i<this.size) result=new Result<T>(obj[i]);
		return result;
	}
	
	public Result<T> setX(int i, T x) {
		Result<T> result=default;
		if(i>=this.size) result=new Result<T>(errListOutOfBoundsAccessToken);
		if(i<this.size) obj[i]=x;
		return result;
	}
	
	public void Dispose() {
		if(this.obj!=null) {
			for(int i=0; i<this.size; i++) { this.obj->Dispose(); this.obj++; }
			C.free(this.obj);
		}
	}
	
}
