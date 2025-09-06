//#1
#include <iostream>
using namespace std;
void main() {
	setlocale(LC_CTYPE, "Rus");
	float P, Q, counter_of_days = 0, P_copy;
	cout << "Значение P ="; cin >> P;
	cout << "Значение Q ="; cin >> Q;
	do {
		P += P * 0.03;
		counter_of_days += 1;
	} while (P <= Q);
	cout << "Выручка =" << P << endl;
	cout << "Количество дней = " << counter_of_days << endl;
}