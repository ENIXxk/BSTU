#include <iostream>
void main(){
	setlocale(LC_CTYPE, "Russian");
	float z, y, x, sd;
	sd = 1.0 / 3.0;
	for (int n = 0; n < 4; n++) {
		printf("¬ведите x  ");
		scanf_s("%f", &x);
		z = 2 * pow(x, 2);
		y = 2 + pow(x, sd);
		printf("z = %5.2f\t", z);
		printf("y = %5.2f\n", y);
	}
}