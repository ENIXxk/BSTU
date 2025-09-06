#include <iostream>
#include <string>
#include <windows.h>
using namespace std;
int main()
{
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);
	string str;
	char search; 
	int count = 0; 
	cout << "Введите текст: ";
	getline(cin, str);
	cout << "Символ для поиска: ";
	cin >> search;
	for (int i = 0; i < str.length(); i++) {
		if (str[i] == search) {
			count++;
		}
	}
	cout << "число появлений символа '" << search << "' в тексте: " << count << endl;
	return 0;
}