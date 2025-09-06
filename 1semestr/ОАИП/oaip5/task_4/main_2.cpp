#include <iostream>
using namespace std;
void main() {
	int a, b, c, d;
	cout << "¬ведите значение a"; cin >> a;
	cout << "¬ведите значение b"; cin >> b;
	cout << "¬ведите значение c"; cin >> c;
	d = a;
	if (b > d) {
		d = b;
	}
	if (c > d) {
		d = c;
	}

}