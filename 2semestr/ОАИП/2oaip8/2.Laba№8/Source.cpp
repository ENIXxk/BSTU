#include <iostream>
using namespace std;
int counter = 0;
int dnx(int n, int x) {
	if (x == 1)return 1;
	if ((n % x == 0) && (x > 1)) {
		counter++;
		x -= 1;
		dnx(n, x);
	}
	else if (n % x != 0 && x > 1) {
		x -= 1;
		dnx(n, x);
	}
	return counter;
}
void main() {
	int n;
	int x;
	cout << "Input n: "; cin >> n;
	cout << "Input x: "; cin >> x;
	cout << dnx(n, x);
}