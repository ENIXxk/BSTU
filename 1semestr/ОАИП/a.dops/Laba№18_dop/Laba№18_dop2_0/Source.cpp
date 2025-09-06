//var 7
#include <iostream>
using namespace std;
int *getArr(int a, int b){
	int counter_of_iter = 0;
	int* Array = new int[b - a - 1];
	for (int i = a + 1; i < b; i++) {
		Array[counter_of_iter] = i;
		counter_of_iter++;
	}
	return Array;
}
int* prime_numbers(int *Array, int size) {
	int counter_of_iter = 0;
	int* Array_of_prime = new int[size];
	for (int i = 0; i < size; i++) {
		if ((Array[i] * Array[i]) % 24 == 1 || Array[i] == 2 || Array[i] == 3) {
			Array_of_prime[counter_of_iter] = Array[i];
			counter_of_iter++;
		}
	}
	Array_of_prime[counter_of_iter] = 0;
	return Array_of_prime;
}
int main() {
	setlocale(LC_ALL, "Rus");
	int a, b;
	cout << "Введите первую границу интервала: "; cin >> a;
	cout << "Введите втору границу интервала: "; cin >> b;
	if (b < a) {
		cout << "Вторая граница не может быть меньше первой!!!";
		return 0;
	}
	int size1 = b - a - 1;
	int* firstArr = getArr(a, b);
	int *finalArr = prime_numbers(firstArr, size1);
	cout << "Простые числа в Вашей последовательнсти: ";
	int counter = 0;
	 while(finalArr[counter] != 0) {
		cout << finalArr[counter] << ' ';
		counter += 1;
	}
}