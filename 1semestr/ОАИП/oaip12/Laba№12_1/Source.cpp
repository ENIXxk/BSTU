#include <iostream>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	int arr[99]{}, arr_of_less[45] = {}, arr_of_great[44]{}, n, n1 = 0, n2 = 0, arithm, sum = 0;
	cout << "¬ведите размер массива "; cin >> n;
	for (int i = 0; i < n; i++) {
		cout << "¬ведите значение " << i << "-го" << "элемента массива "; cin >> *(arr + i);
		sum += *(arr +i);
	} 
	arithm = sum / n;
	for (int j = 0, k = 0; j < n;j++ ){
		if (*(arr + j) <= arithm) {
			*(arr_of_less + k) = *(arr + j);
			k++;
			n1++;
		}	
	}
	for (int j = 0, k = 0; j < n; j++) {
		if (*(arr + j) > arithm) {
			*(arr_of_great + k) = *(arr + j);
			k++;
			n2++;
		}
	}
	cout << "Ёлементы начального массива: ";
	for (int k = 0; k < n; k++) {
		cout << *(arr + k) << " ";
	}
	cout << endl;
	cout << "Ёлементы первого массива: ";
	for (int k = 0; k < n1; k++) {
		cout << *(arr_of_less + k) << " ";

	}
	cout << endl;
	cout << "Ёлементы второго массива: ";
	for (int k = 0; k < n2; k++) {
		cout << *(arr_of_great + k) << " ";
	}
	cout << endl;
	cout << arithm;
}