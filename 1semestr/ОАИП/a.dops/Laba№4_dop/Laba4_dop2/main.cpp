#include <iostream>
#include <iomanip>
using namespace std;
void main()
{
	setlocale(LC_CTYPE, "Russian");
	char c, probel; probel = ' ';
	cout << "Введите символ "; cin >> c;
	cout << setw(30) << setfill(probel) << probel;
	cout << setw(12) << setfill(c) << c << endl;
	cout << setw(30) << setfill(probel) << probel;
	cout << setw(12) << setfill(c) << c << endl;
	cout << setw(30) << setfill(probel) << probel;
	cout << setw(12) << setfill(c) << c << endl;
	cout << setw(30) << setfill(probel) << probel;
	cout << setw(12) << setfill(c) << c << endl;
	cout << setw(30) << setfill(probel) << probel;
	cout << setw(12) << setfill(c) << c << endl;
	cout << setw(30) << setfill(probel) << probel;
	cout << setw(12) << setfill(c) << c << endl;
}