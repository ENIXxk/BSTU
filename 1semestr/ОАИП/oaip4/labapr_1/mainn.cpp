#include <iostream>
#include <iomanip>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Russian");	
	char c, probel; probel = ' ';
	cout << "Введите символ "; cin >> c;
	cout << setw(27) << setfill(probel) << probel;
	cout << setw(1) << setfill(c) << c << endl;
	cout << setw(26) << setfill(probel) << probel;
	cout << setw(3) << setfill(c) << c << endl;
	cout << setw(25) << setfill(probel) << probel;
	cout << setw(5) << setfill(c) << c << endl;
	cout << setw(24) << setfill(probel) << probel;
	cout << setw(7) << setfill(c) << c << endl;
	cout << setw(25) << setfill(probel) << probel;
	cout << setw(5) << setfill(c) << c << endl;
	cout << setw(26) << setfill(probel) << probel;
	cout << setw(3) << setfill(c) << c << endl;
	cout << setw(27) << setfill(probel) << probel;
	cout << setw(1) << setfill(c) << c << endl;
}