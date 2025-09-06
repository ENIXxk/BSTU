#include <iostream>
#include <stdio.h>
void main() {
	float y, z, b = 2, j = 6, a = 1.5e8, i;
	for (float iter = 0; iter < 4; iter++) {
		if (iter == 0) {
			i = 7;
		}
		else if (iter == 1) {
			i = 4;
		}
		else if (iter == 2) {
			i = 2;
		}
		else{
			i = 6;
		}
		y = a / (b + exp(b)) / (1 + j * i);
		z = cos(y + 1) / sqrt(abs(-2 * j));
		printf("y = %.2f\t", y);
		printf("t = %.2f\n", z);
	}
}