//4
#include <iostream>
using namespace std;
void main() {
	setlocale(LC_ALL, "Rus");
	int arr[99], k, counter, counter_result = 0;
	cout << "Введите размер массива "; cin >> k;
	for (int i = 0; i < k; i++) {
		cout << "Введите " << i << "-тый элемент массива" << endl; cin >> arr[i];
	}
	for (int i = 0; i < k; i++) {
		counter = 0;
		for (int j = 0; j < i; j++) {
			if (arr[j] == arr[i]) {
				counter++;
				break;
			}
		}
		if (counter == 0) {
		counter_result++;
		}
	}
	cout << "Количество различных элементов: " << counter_result;
}