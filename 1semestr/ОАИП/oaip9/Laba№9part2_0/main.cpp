// x^3 + x - 2
#include <iostream>
using namespace std;
void main() {
	float e = 0.0001, a = 0, b = 2, x;
	while (abs(a - b) > 2 * e) {
		x = (a + b) / 2;
		if ((pow(x, 3) + x - 2) * (pow(a, 3) + a - 2) <= 0) {
			b = x;
		}
		else {
			a = x;
		}
	}
	cout << x;
}