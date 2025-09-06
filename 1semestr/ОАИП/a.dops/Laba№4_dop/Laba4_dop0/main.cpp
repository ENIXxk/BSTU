//1 var
#include <iostream>
#include <iomanip>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	char c, probel = ' ';
	cout << "Введите символ"; cin >> c;
	cout << setw(37) << setfill(probel) << probel;
	cout << setw(4) << setfill(c) << c << endl;
	cout << setw(35) << setfill(probel) << probel;
	cout << setw(6) << setfill(c) << c << endl;
	cout << setw(33) << setfill(probel) << probel;
	cout << setw(8) << setfill(c) << c << endl;
	cout << setw(31) << setfill(probel) << probel;
	cout << setw(10) << setfill(c) << c << endl;
	cout << setw(31) << setfill(probel) << probel;
	cout << setw(10) << setfill(c) << c << endl;
	cout << setw(33) << setfill(probel) << probel;
	cout << setw(8) << setfill(c) << c << endl;
	cout << setw(35) << setfill(probel) << probel;
	cout << setw(6) << setfill(c) << c << endl;
	cout << setw(37) << setfill(probel) << probel;
	cout << setw(4) << setfill(c) << c << endl;
}