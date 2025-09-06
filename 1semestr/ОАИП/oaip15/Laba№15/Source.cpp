#include <iostream>
using namespace std;
void main() {
	setlocale(LC_ALL, "Rus");
	int size, *point, flag_of_neg1 = 0, flag_of_neg2 = 0, sum_of_odd = 0, sum_of_inneg = 0;
	cout << "Введите размер массива "; cin >> size;
	point = (int*)(malloc(size * sizeof(int)));
	for (int i = 0; i < size; i++){
		cout << "Введите " << i << "-й элемент массива: "; cin >> point[i];
	}
	//cout << "Your array: " << endl;
	for (int i = 0; i < size; i++) {
		if (i % 2 != 0) {
			sum_of_odd += *(point + i);
		}
	}
	for (int j = 0; j < size; j++) {
		if (*(point + j) < 0) {
			flag_of_neg1 = j;
			break;
		}
	}
	for (int k = size - 1; k >= 0; k--) {
		if (*(point + k) < 0) {
			flag_of_neg2 = k;
			break;
		}
	}
	if (flag_of_neg1 != flag_of_neg2) {
		for (int z = flag_of_neg1 + 1; z < flag_of_neg2; z++) {
			sum_of_inneg += *(point + z);
		}
	}
	else {
		cout << "В массиве один либо ноль отрицательных элементов!" << endl;
	}
	cout << "Сумма нечетных элементов массива: " << sum_of_odd << endl;
	cout << "Сумма элементов между первым и последним отрицательным элементом: " << sum_of_inneg;

	free(point);
}
