#include <stdio.h>
void main() {
	float y, x = 0;
	while (x < 7) {
		if (x < 4)
			y = x;
		else if (x > 4)
			y = x * x;
		else
			y = 1;
		printf("y = %.2f\t", y);
		printf("x = %.2f\n", x);
		x += 2;
	}
}