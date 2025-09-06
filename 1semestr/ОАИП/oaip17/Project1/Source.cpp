#include <iostream>
#include <windows.h>
using namespace std;
void arr(int array_of_numbers[20]);
void matrix(int **, int);
void main() {
	SetConsoleOutputCP(1251);
	int choice;
	cout << "Работа с массивом(1), работа с матрицей(2): "; cin >> choice;
	switch (choice)
	{
	case 1:{
		int *array = new int[20];
		cout << "Введите элементы массива" << endl << "-------------------------" << endl;
		for (int i = 0; i < 20; i++) {
			cout << "Введите " << i << "-ый элемент массива: "; cin >> *(array + i); cout << endl;
		}
		arr(array);
		}
	case 2: {
		int size;
		cout << "Введите размер матрицы nxn: "; cin >> size;
		int** matr = new int* [size];
		for (int k = 0; k < size; k++) {
			*(matr + k) = new int[size];
		}
		for (int i = 0; i < size; i++) {
			for (int j = 0; j < size; j++) {
				cout << "Введите элемент матрицы" << "[" << i << "]" << "[" << j << "]"; cin >> *(*(matr + i) + j);
			}
		}
		matrix(matr, size);
		for (int i = 0; i < size; i++) {
			delete matr[i];
		}
		delete[] matr;
	}
	}
}

////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

void arr(int array_of_numbers[20]) {
	int counter = 0;
	int* arrayB = new int[20];
	for (int i = 0; i < 20; i++) {
		if (array_of_numbers[i] > 0 && i % 2 == 0) {
			*(arrayB + counter) = *(array_of_numbers + i);
			cout << *(arrayB + counter) << ' ';
			counter++;
		}
	}
	delete[] arrayB;
	delete[] array_of_numbers;
}

//////////////////////////////////////////////////////////////////////////////////////////////////////////////

void matrix(int **x, int size) {
	int flagi = 0, flagj = 0;
	int min = x[0][0];
	for (int i = 1; i < size; i++) {
		for (int j = 1; j < size; j++) {
			if (x[i][j] < min) {
				min = x[i][j];
				flagi = i;
				flagj = j;
			}
		}
	}
	if (flagi == flagj) {
		cout << "Минимальный элемент находится на главной диагонали" << endl << "Этот элемент: " << *(*(x + flagi) + flagj)
			<< " | его индексы: [" << flagi << "][" << flagj << "]";
	}
	else {
		cout << "Минимальный элемент не на главной диагонали!!!";
	}
}

