//var 4
#include <iostream>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	float x, y, z, arifm, geom;
	cout << "¬ведите значение X "; cin >> x;
	cout << "¬ведите значение Y "; cin >> y;
	cout << "¬ведите значение Z "; cin >> z;
	arifm = (x + y + z) / 3;
	geom = pow(abs(x) * abs(y) * abs(z), 1/3.0);
	cout << arifm << endl;
	cout << geom;
}