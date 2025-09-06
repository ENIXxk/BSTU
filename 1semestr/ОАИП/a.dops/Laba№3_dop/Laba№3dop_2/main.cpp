//9 var
#include <iostream>
using namespace std;
void main() {
	float y = 0.5, c = 1.4, x = 2e-4, z, u;
	z = exp(c * x) / y + 3;
	u = sqrt(pow(z, 3) - 0.1 * z);
	cout << z << endl;
	cout << u << endl;
}
