//1
#include <iostream>
using namespace std;
void main() {
	setlocale(LC_ALL, "Rus");
	int choice;
	cout << "1 - первое задание, 2 - второе задание. "; cin >> choice;
	switch (choice)
	{
	case 1: {
		int m, num, massiv[20], counter = 0;
		cout << "¬ведите m: "; cin >> m;
		cout << "¬ведите число: "; cin >> num;
		while (num > 0) {
			int digit = num % 10;
			if (digit % m == 0) {
				massiv[counter] = digit;
				counter++;
			}
			num /= 10;
		}
		for (int i = 0; i < counter; i++) {
			cout << massiv[i] << " ";
		}
		break;
	}
	case 2:
		int arr1[10], arr2[10], max, arr1in2[10], counter1 = 0;
		for (int i = 0; i < 10; i++) {
			cout << "¬ведите " << i << "-й элемент первого массива: "; cin >> arr1[i];
			cout << "¬ведите " << i << "-й элемент второго массива: "; cin >> arr2[i];
			cout << "______________________________________________________________" << endl;
		}
		for (int j = 0; j < 10; j++) {
			bool flag = true;
			for (int k = 0; k < 10; k++) {
				if (arr1[j] == arr2[k]) {
					flag = false;
				}
			}
			if (flag) {
				arr1in2[counter1] = arr1[j];
				counter1++;
			}
		}
		max = arr1in2[0];
		for (int z = 0; z < 10; z++) {
			if (arr1in2[z] > max) {
				max = arr1in2[z];
			}
		}
		cout << max;
		break;
	}
}