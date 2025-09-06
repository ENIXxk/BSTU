#include <iostream>
using namespace std;
int* getArr(int size) {
	int* Array = new int[size];
	cout << "Введите последовательность чисел: ";
	for (int i = 0; i < size; i++) {
		cin >> Array[i];
	}
	return Array;
}
int mn(int* array, int size) {
	int max = array[0];
	for (int i = 0; i < size; i++) {
		if (array[i] > max)
			max = array[i];
	}
	return max;
}
void main() {
	setlocale(LC_ALL, "Rus");
	int SizeOfArr;
	cout << "Введите размер последовательности: "; cin >> SizeOfArr;
	int *mainArray = getArr(SizeOfArr);
	int maximum = mn(mainArray, SizeOfArr);
	cout << "Максимальное значение: " << maximum;
	delete[] mainArray;
}