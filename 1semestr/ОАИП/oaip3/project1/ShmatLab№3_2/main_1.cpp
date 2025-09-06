#include <iostream>
#include <stdio.h>
void main()
{
	float t, u, k = 4, x = 2 / 10000, a = 8.1;
	t = 2 * k / a + log(2 + x);
	u = sqrt(k - 1) / (t + 1);
	printf("t = %f\n", t);
	printf("u = %f\n", u);
}