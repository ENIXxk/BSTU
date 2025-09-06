//#2
#include <iostream>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	int n, array_oF_prices[99];
	float sum = 0, p;
	cout << "¬ведите количество лет "; cin >> n;
	cout << "¬ведите общий процент уценки оборудовани€ "; cin >> p;
	for (int i = 1; i <= n; i++) {
		cout << "¬ведите цену оборудовани€ за " << i << "-ый год "; cin >> array_oF_prices[i - 1];
	}
	for (int j = 0; j < n; j++) {
		sum += array_oF_prices[j] - array_oF_prices[j] * (0.01 * p);
	}
	cout << "ќбща€ стоимость оборудовани€, накопленного за "  << n << " лет = " << sum;
}