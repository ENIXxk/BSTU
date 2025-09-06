#include <iostream>
#include <ctime>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	const int N = 99;
	int k;
	cout << "Введите размер массива"; cin >> k;
	int mx = 99, mn = 0, masA[N], masB[N], max;
	srand((unsigned)time(NULL));
	for (int i = 0; i < k; i++) {
		masA[i] = (int)(((double)rand() / (double)RAND_MAX) * (mx - mn) + mn);
		masB[i] = 0;
		cout << masA[i] << ' ' << endl;
	}
	for (int i = 0; i < k; i++) {
		for (int j = 1; j < k; j++) {
			if (i != j) {
				if (masA[i] == masA[j]) {
					masB[i] += 1;
				}
			}
		}
	}
	max = 0;
	for (int i = 1; i < k; i++) {
		if (masB[i] > masB[max]) {
			max = i;
		}
	}
	if (max != 0) {
		cout << masA[max];
	}
	else {
		cout << "Повторяющихся нет";
	}
}
