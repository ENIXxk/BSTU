#include <iostream>
using namespace std;
int* getArr(int size) {
	int* array =  new int[size];
	cout << "Введите последовательность: ";
	for (int i = 0; i < size; i++) {
		cin >> array[i];
	}
	return array;
}
int fmin(int size, int* Array) {
	int min = *(Array + 0);
	for (int i = 1; i < size; i++) {
		if (Array[i] < min) {
			min = Array[i];
		}
	}
	return min;
}
void main() {
	setlocale(LC_ALL, "Rus");
	int sizeArr;
	cout << "Введите размер последовательности: "; cin >> sizeArr;
	int *Array = getArr(sizeArr);
	int minimal = fmin(sizeArr, Array);
	cout << "Минимальное значение в последовательности: " << minimal;
	delete[] Array;
}