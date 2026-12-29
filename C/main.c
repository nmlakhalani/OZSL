#include<stdlib.h>
#include<stdio.h>
#include<string.h>
#include<stdint.h>

__declspec(dllexport) void* new_obj(int size) {
	return calloc(1, size);
}

__declspec(dllexport) void free_obj(void* obj) {
	free(obj);
}

__declspec(dllexport) void* mcopy(void* y, void* x, size_t size) {
	memcpy(y, x, size);
	return y;
}

__declspec(dllexport) void print_str(char* c) {
	printf("%s", c);
}

__declspec(dllexport) const uint8_t* rospan_to_ptr(const uint8_t* ptr) {
	return ptr;
}
