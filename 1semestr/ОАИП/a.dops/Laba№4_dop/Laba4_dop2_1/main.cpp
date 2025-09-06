#include <iostream>
#include <stdio.h>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	float h = 3, a, S;
	a = 2 * h;
	S = (a * h) / 2;
	printf("Высота прямоугольника равна: %2.0f\n ", h);
	printf("Основание прямоугольника равно: %2.0f\n ", a);
	printf("Площадь прямоугольника равна: %2.0f\n ", S);
}`