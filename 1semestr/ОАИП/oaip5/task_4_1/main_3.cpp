#include <iostream>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Russian");
	double t, y1, y2, x2, minn;	
	cout << "¬ведите значение y1 "; cin >> y1;
	cout << "¬ведите значение y2 "; cin >> y2;
	cout << "¬ведите значение x2 "; cin >> x2;
	minn = y2;
	if (y1 + x2 * y2 < minn) {
		minn = y1 + x2 * y2;
	}
	if (y1 + y2 + x2 < minn) {
		minn = y1 + y2 + x2;
	}
	t = minn + 5;
	cout << t;
}