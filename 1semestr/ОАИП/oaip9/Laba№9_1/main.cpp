#include <iostream>
using namespace std;
void main() {
	float a = 1, b = 4, n = 200, i = 1, S;
	float h = (b - a) / (2 * n), x = a + (2 * h), s1 = 0, s2 = 0;
	while (i < n) {
		s2 += (pow(x, 4) + 4);
		x += h;
		s1 += (pow(x, 4) + 4);
		x += h;
		i += 1;
	}
	S = h/3 * ((pow(a, 4) + 4) + 4 * (pow(a + h, 4) + 4) + 4 * s1 + 2 * s2 + (pow(b, 4) + 4));
	cout << S;
}