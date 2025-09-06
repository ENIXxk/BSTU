#include <iostream>
using namespace std;
void main() {
	setlocale(LC_ALL, "Rus");
	int arr[99], n, counter, counter_result = 0;
	cout << "Введите размер массива "; cin >> n;
	for (int i = 0; i < n; i++) {
		cout << "Введите " << i << "-тый элемент массива" << endl; cin >> arr[i];
	}
	for (int i = 0; i < n; i++) {
		for (int j = 0; j < n; j++) {
			counter = 0;
			if (i != j) {
				if (*(arr + i) == *(arr + j)) {
					counter++;
				}
			}
		}
		if (counter != 0) {
			counter_result += counter;
		}
	}
	cout << "Количество различных элементов: " << n - counter_result;
}

