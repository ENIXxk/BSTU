#include <iostream>
#include <ctime>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	const int N = 99;
	int size, masA[N], mn = 0, mx = 99, flag = 0;
	cout << "Введите размер массива"; cin >> size;
	//srand((unsigned)time(NULL));
	for (int i = 0; i < size; i++) {
		//masA[i] = (int)(((double)rand() / (double)RAND_MAX) * (mx - mn) + mn);
		//cout << masA[i] << " ";
		cout << "Введите " << i << "-й" << "элемент массива"; cin >> masA[i];
	}
	for (int i = 0; i < size; i++) {
		if (masA[i] == 0) {
			cout  << "Индекс первого нуля: " << i << endl;
			flag = i;
			break;
		}
	}
	for (int i = size; i > 0; i--) {
		if (masA[i] == 0 && i != flag) {
			cout << "Индекс последнего нуля: " << i << endl;
			break;
		}
		else if(masA[i] == 0 && i == flag) {
			cout << "В массиве всего один ноль";
		}
	}
}