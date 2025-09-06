#include <iostream>
using namespace std;
void main() {
	float a = 1, b = 4, n = 200;
	double h = (b - a) / n, x = a, S = 0;
	while (x <= (b - h)) {
		S = S + h * ((pow(x, 4) + 4) + (pow(x + h, 4) + 4)) / 2;
		x = x + h;
	}
	cout << S;
}