#include <iostream>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Russian");
	float z, c = 10.1, sum = 0;
	float y;
	
	for (int iter = 0; iter < 6; iter++) {
		cout << "¬ведите значение " << iter << "-го" << " элемента массива ";
		cin >> y;
		sum += y;
	}
	if (sum > c)
		z = pow(sin(c), 2);
	else
		z = pow(cos(c), 2);
	cout << z;
}