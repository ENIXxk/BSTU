#include <iostream>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	float v, s = 5.2, j = 10.4e4;
	float x[4] = { 5, 0.4, -2.1, 6 };
	for (int iter = 0; iter < 4; iter++) {
		if (2 * s > x[iter] * j)
			v = pow(cos(j * x[iter]), 2);
		else if (2 * s < x[iter] * j)
			v = 2 * tan(j * x[iter]);
		else if (2 * s == x[iter] * j)
			v = 5 - exp(x[iter] / 2);
		cout << "Значение v" << iter << " = " << v << endl;
	}
}