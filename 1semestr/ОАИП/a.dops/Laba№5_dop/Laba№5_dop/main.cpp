//#1
#include <iostream>
#include <stdio.h>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	int first_num, second_num, third_num, sum = 0, counter = 0;
	cout << "¬ведите первое число: "; cin >> first_num;
	cout << "¬ведите второе число: "; cin >> second_num;
	cout << "¬ведите третье число: "; cin >> third_num;
	int massiv[3] = { first_num, second_num, third_num };
	for (int i = 0; i < 3; i++) {
		massiv[i] % 5 == 0 ? sum = sum + massiv[i] : counter += 1;
	}
	counter < 3 ? printf("%d", sum) : printf("Error");
}