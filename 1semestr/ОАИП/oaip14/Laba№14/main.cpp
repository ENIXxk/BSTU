#include <iostream>
using namespace std;
void main() {
	setlocale(LC_ALL, "Rus");
	int n, c[99][99] = {}, min, column = 0;
	cout << "Введите размер матрицы n: "; cin >> n;
	for (int i = 0; i < n; i++) {
		cout << "Введите элементы " << i << "-й строки матрицы." << endl;
		for (int j = 0; j < n; j++) {
			cout << j << "-й элемент: "; cin >> c[i][j];
		}
	}
	min = c[0][0];
	for (int i = 0; i < n; i++) {
		for (int j = 0; j < n; j++) {
			if (i == j) {
				if (c[i][j] < min) {
					min = c[i][j];
					column = j;
				}
			}
		}
	}
	cout << "Найменьший элемент на главной диагонали: " << min << endl;
	cout << "Его стоблец: " << column << endl;
	for (int k = 0; k < n; k++) {
		for (int col = 0; col < n; col++) {
			if (col == column) {
				cout << c[k][col] << endl;
				break;
			}
		}
	}
}