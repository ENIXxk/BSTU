#include <iostream>
using namespace std;
void main() {
	setlocale(LC_ALL, "Rus");
	int n, m, c[99][99] = {}, min, column, counter = 0;
	cout << "Введите количество строк матрицы: "; cin >> n;
	cout << "Введите количество столбцов матрицы: "; cin >> m;
	for (int i = 0; i < n; i++) {
		cout << "Введите элементы " << i << "-й строки матрицы." << endl;
		for (int j = 0; j < m; j++) {
			cout << j << "-й элемент: "; cin >> c[i][j];
		}
	}
	for (int i = 0; i < n; i++) {
		int max = c[i][0];
		int sum = 0;
		for (int j = 0; j < m; j++) {
			if (c[j][i] > max) {
				max = c[j][i];
			}
			sum += c[j][i];
		}
		sum -= max;
		if (max > sum) {
			counter++;
		}
	}
	cout << "Количество элементов: " << counter;
}