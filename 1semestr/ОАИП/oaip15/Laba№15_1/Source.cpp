#include <iostream>
using namespace std;
void main() {
	setlocale(LC_ALL, "Rus");
	int size, flag_for_column;
	bool flag;
	cout << "¬ведите размер матрицы nxn: "; cin >> size;
	int **massiv;
	massiv = new int* [size];
	for (int i = 0; i < size; i++) {
		massiv[i] = new int[size];
	}
	for (int i = 0; i < size; i++) {
		for (int j = 0; j < size; j++) {
			cin >> massiv[i][j];
		}
	}
	for (int i = 0; i < size; i++) {
		flag = true;
		for (int j = 0; j < size; j++) {
			if (massiv[i][j] == 0) {
			}
			else {
				flag = false;
			}
		}
		if (flag) {
			flag_for_column = i;
			break;
		}
	}
	for (int row = 0; row < size; row++) {
		for (int column = 0; column < size; column++) {
			if (column == flag_for_column) {
				massiv[row][column] /= 2;
			}
			cout << massiv[row][column] << '|';
		}
		cout << endl;
	}
	cout << "номер строки: " << flag_for_column + 1;
}