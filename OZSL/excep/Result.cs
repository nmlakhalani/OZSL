namespace std.excep;

using System;
using String=std.basic.String;

public struct Result<T> where T: unmanaged, Disposable {
	
	private Status status;
	private T result;
	private Error.Token errToken;
	
	public Result(Error.Token errToken) {
		this.status=Status.ERR;
		this.result=default;
		this.errToken=errToken;
	}
	
	public Result(T result) {
		this.status=Status.OK;
		this.result=result;
		this.errToken=default;
	}
	
	private T getResult() {
		return this.result;
	}
	
	public void resolve(ref T? val) {
		if(canPanic && this.status==Status.ERR) Error.print(this.errToken);
		if(!canPanic && this.status==Status.ERR) val=null;
	}
	
}