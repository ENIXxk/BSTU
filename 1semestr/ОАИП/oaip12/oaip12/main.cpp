#include <iostream>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	int n, X[99], counter = 0, *pn, *pn1, FLAG[99];
	cout << "Введите n "; cin >> n;
	for (int i = 0; i < n; i++) {
		cout << "Введите значение " << i << "-го" << " элемента массива"; cin >> *(X + i);
	}
	for (int j = 0; j < n; j++) {
		pn = &X[j]; pn1 = &X[j + 1];
		if (*pn != *pn1) {
			for (int z = 0; z < j; z++) {
				FLAG[z] = *pn;
			}
			counter++;
			}
	}
//for (int k = 0; k < n - 1; k++) {
//	for(int j = 0; j < k; j++){
//		if (X[k] != FLAG[j]) {
//			counter++;
//			break;
//		}
//	}			
//}
	

	cout << "Количество различных чисел: " << counter;
} 