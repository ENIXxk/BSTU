//#3
#include <iostream>
using namespace std;
int main() {
	setlocale(LC_CTYPE, "Rus");
	float C1, C2;
	cout << "С1 = "; cin >> C1;
	cout << "C2 = "; cin >> C2;
	//if ((C1 / 2 > C2) || (C2 / 2  > C1)) {
	//	cout << "Неверные значения!!!!!";
	//	return 0;
	//}
	for (int i = 0; i < 6; i++) {
		C2 += C1 / 2;
		C1 = C1 / 2;
		C1 += C2 / 2;
		C2 = C2 / 2;
	}
	cout << "Объем воды в первом сосуде: " << C1 << endl;
	cout << "Объем воды во втором сосуде: " << C2;
}