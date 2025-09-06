#include <iostream>

void main() 
{
	setlocale(LC_CTYPE, "Russian");
	using namespace std;
	int t;
	cout << "Введите t=";
	cin >> t;
	cout << "t=" << t << endl;
	cout << "Тип Размер в байтах" << endl;
	cout << "int: " << sizeof(int) << endl;
	cout << "char: " << sizeof(char) << endl;
	cout << "float: " << sizeof(float) << endl;
	cout << "doubel: " << sizeof(double) << endl;
}