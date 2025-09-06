#include <iostream>
#include <stdio.h>
void main() 
{	
	float s, w, v, t = 4e-8, a = 1.5, b = -8.1, j = 4;
	s = sqrt(t * a / t + 1) + 4 * exp(2 * b);
	w = s * a / (1 + a / 10);
	v = s + j * sqrt(pow(a, 2) + pow(b, 2));
	printf("s = %f\n", s);
	printf("w = %f\n", w);
	printf("v = %f", v);
}
