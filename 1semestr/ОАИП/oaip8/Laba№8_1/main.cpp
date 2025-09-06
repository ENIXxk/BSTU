#include <iostream>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	float x[5] = { 9, 1.7, 4, 6, 3 };
	float  max = x[0];
	
	for (int iter = 1; iter < 5; iter++) {
		
		if (x[iter] > max)
			max = x[iter];
	}
	
	float m = max + 1;
	
	float y = 0;
	for (int i = 0; i < 5; i++) {
		y += x[i] * x[i] + m;
	}
	cout << y;
}