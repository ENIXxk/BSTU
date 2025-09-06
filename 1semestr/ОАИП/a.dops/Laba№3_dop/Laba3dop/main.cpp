//3 var
#include <iostream>
using namespace std;
void main() {
	float i = -6, x = 4.5, z = 1.5e-6, d, f;
	d = tan(-x * i) / sqrt(x - z);
	f = sin(2 * d) / d;
	cout << d << endl;
	cout << f;
}