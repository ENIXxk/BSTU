#include <iostream>
void main() {
	float y, t, b = 2.4, j = 6, a = 1.5 * pow(10, 8), i;
	while(b < 3.1) {
		b += 0.2; i = 0.1;
		for (int iter = 0; iter <= 2; iter++) {
			if (iter == 1) {
				i = -1;
			}
			else if (iter == 2) {
				i = 3;
			}
			y = a / (b + exp(b)) / (1 + j * i);
			t = cos(y + 1) / sqrt(abs(-2 * j));
			printf("y = %.2f\t", y);
			printf("t = %.2f\n", t);
		}
	}
}