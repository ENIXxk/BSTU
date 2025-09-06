#include <iostream>
#include <iomanip>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Russian");
	double a, b, c, d, maxx;	
	cout << "Введите число a "; cin >> a;
	maxx = a;
	cout << "Введите число b "; cin >> b;
	cout << "Введите число c "; cin >> c;
	if (b > maxx)
		maxx = b;
	maxx = c > maxx ? c: maxx;
	d = maxx;
	cout << "Максимальное число из вводимых - " << d;
}