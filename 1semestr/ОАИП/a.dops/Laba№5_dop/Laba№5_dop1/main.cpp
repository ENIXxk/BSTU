//#4
#include <iostream>
void main() {
	setlocale(LC_CTYPE, "Rus");
	float r, p, q;
	bool flag = true;
	std::cout << "Введите значение r"; std::cin >> r;
	std::cout << "Введите значение p"; std::cin >> p;
	std::cout << "Введите значение q"; std::cin >> q;
	r = r * 2;//диагональ 
	if (r > p) {
		flag = false;
	}
	if (r > q) {
		flag = false;
	}
	if (flag) {
		std::cout << "Пройдет";
	}
	else {
		std::cout << "Не пройдет";
	}
}