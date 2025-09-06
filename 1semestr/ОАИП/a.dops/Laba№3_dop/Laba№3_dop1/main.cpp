//7 var
#include <iostream>
using namespace std;
void main() {
	float x = 1.4, m = 6, z = 0.05e-5, y, w;
	y = sqrt(1 + x) - cos(2 / m);
	w = 0.6 * z - 2 * exp(-2 * y * m);
	cout << y << endl;
	cout << w;
}