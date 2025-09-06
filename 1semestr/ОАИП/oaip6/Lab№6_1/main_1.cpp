#include <iostream>
using namespace std;
void main() {
	float y, t, b = 2, j = 6, a = 1.5 * pow(10, 8), i = 3;
	while (i > 2.1) {	
		y = a / (b + exp(b)) / (1 + j * i);
		t = cos(y + 1) / sqrt(abs(-2 * j));
		cout << "y = " << y << " ";
		cout << "t = " << t << endl;
		i -= 0.1;
	}
}