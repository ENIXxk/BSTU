#include <iostream>
#include <Windows.h>
void main() {
	SetConsoleOutputCP(1251);
	SetConsoleCP(1251);
	char name[60];
	puts("Как Вас зовут?");
	gets_s(name);
	printf("Привет, %s\n", name);
}