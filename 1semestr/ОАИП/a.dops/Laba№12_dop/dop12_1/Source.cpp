//3
#include <iostream>
using namespace std;
void main() {
	setlocale(LC_ALL, "Rus");
	int choice;
	cout << "1 - первое задание, 2 - второе задание. "; cin >> choice;
	switch (choice)
	{
	case 1: {
		int *masA, *masB, size, t, counterA = 0, counterB = 0;
		cout << "¬ведите размер массивов: "; cin >> size;
		masA = new int[size];
		masB = new int[size];
		cout << "¬ведите значение t: "; cin >> t;
		for (int i = 0; i < size; i++) {
			cout << "¬ведите " << i << "-й элемент первого массива: "; cin >> masA[i];
			if (masA[i] < t) {
				counterA++;
			}
		}
		cout << "__________________________" << endl;
		for (int i = 0; i < size; i++) {
			cout << "¬ведите " << i << "-й элемент второго массива: "; cin >> masB[i];
			if (masB[i] < t) {
				counterB++;
			}
		}
		if (counterA > counterB) {
			for (int i = 0; i < size; i++) {
				cout << masA[i] << " ";
			}
			break;
		}
		else if (counterB > counterA) {
			for (int i = 0; i < size; i++) {
				cout << masB[i] << " ";
			}
			break;
		}
	}
	case 2: 
		int m, *C, *D, counter_of_greater = 0, counter_of_less = 0, counter_of_equal = 0;
		cout << "¬ведите размер массивов: "; cin >> m;
		C = new int[m];
		D = new int[m];
		for (int i = 0; i < m; i++) {
			cout << "¬ведите " << i << "-й элемент первого массива: "; cin >> C[i];
		}
		cout << "----------------------------" << endl;
		for (int j = 0; j < m; j++) {
			cout << "¬ведите " << j << "-й элемент второго массива: "; cin >> D[j];
		}
		for (int k = 0; k < m; k++) {
			if (C[k] > D[k]) {
				counter_of_greater++;
			}
			if (C[k] < D[k]) {
				counter_of_less++;
			}
			if (C[k] == D[k]) {
				counter_of_equal++;
			}
		}
		cout << "C[k] > D[k]: " << counter_of_greater << endl;
		cout << "C[k] < D[k]: " << counter_of_less << endl;
		cout << "C[k] = D[k]: " << counter_of_equal;
		break;
	}
}