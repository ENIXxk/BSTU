//1 var
#include <iostream>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	float d, a, S;
	cout << "¬ведите диагональ квадрата"; cin >> d;
	a = d / sqrt(2);
	S = a * a;
	cout << S;
}