// 1
#include <iostream>
using namespace std;
void main() {
	setlocale(LC_ALL, "Rus");
	int arr[4], counter = 0, sum, n, maxx = 0, flag;
	for (int j = 0; j < 4; j++) {
		sum = 0;
		for (int i = 0; i < 7; i++) {
			cout << "¬ведите количество осадков за " << i + 1 << "-ый день " << j + 1 << "-й недели: "; cin >> n;
			sum += n;
		}
		arr[j] = sum;
	}
	for (int j = 0; j < 4; j++) {
		if (arr[j] > maxx) {
			maxx = arr[j];
			flag = j;
		}
		cout << " оличество осадков за " << j + 1 << "-ю неделю " << arr[j] << endl;
	}
	cout << "Ќаибольшее количество осадков выпало за " << flag + 1 << "-ю неделю: " << maxx;
}