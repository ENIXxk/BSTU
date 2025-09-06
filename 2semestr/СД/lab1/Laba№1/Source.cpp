#include <iostream>
#include <list>



void clearList(std::list<int>& myList) {
	myList.clear();
}

void addElements(std::list<int>& myList, int n) {
	for (int i = 0; i < n; i++) {
		myList.push_back(i + 1);
	}
}

void printList(const std::list<int>& myList) {
	for (auto const& i : myList) {
		std::cout << i << ' ';
	}
}

///

enum class Planets{mercury = 1, venus, earth, mars, jupiter, saturn, uranus, neptune};
void Far_planets(Planets choice) {
	switch (static_cast<int>(choice)) {
	case 1: std::cout << "Меркурий";
		break;
	case 2: std::cout << "Венера";
		break;
	case 3: std::cout << "Земля";
		break;
	case 4: std::cout << "Марс";
		break;
	case 5: std::cout << "Юпитер";
		break;
	case 6: std::cout << "Сатурн";
		break;
	case 7: std::cout << "Уран";
		break;
	case 8: std::cout << "Нептун";
		break;
	}
}

///

enum class rainbow {red = 1, orng, yell, green, cyan, blue, viol};
void Rainbow_color(rainbow color) {
	switch (color) {
	case rainbow::red: std::cout << "Красный цвет радуги";
		break;
	case rainbow::orng: std::cout << "Оранжевый цвет радуги";
		break;
	case rainbow::yell: std::cout << "Желтый цвет радуги";
		break;
	case rainbow::green: std::cout << "Зеленый цвет радуги";
		break;
	case rainbow::cyan: std::cout << "Голоубой цвет радуги";
		break;
	case rainbow::blue: std::cout << "Синий цвет радуги";
		break;
	case rainbow::viol: std::cout << "Фиолетовый цвет радуги";
		break;
	}
}

///

enum class PC { ON, OFF, ASLEEP };
void PC_STATE(PC state){
	switch (state) {
	case PC::ASLEEP: std::cout << "ПК в спящем режиме";
		break;
	case PC::OFF: std::cout << "ПК выключен";
		break;
	case PC::ON: std::cout << "ПК включен";
		break;
	}
}
//////////////////////////////////////////////////////////////////////
void main() {
	setlocale(LC_CTYPE, "Rus");
	int k;
	std::cout << "Number of task(13): "; std::cin >> k;
	switch (k) {
	case 1: {
		int choice;
		std::cout << "Выберите состояние ПК(1-спит, 2-выключен, 3-включен): "; std::cin >> choice;
		switch (choice) {
		case 1:PC_STATE(PC::ASLEEP);
			break;
		case 2:PC_STATE(PC::OFF);
			break;
		case 3:PC_STATE(PC::ON);
			break;
		default: { std::cout << "Выбрано что-то не то...";
			exit(0);
		}
		}
	}
	case 2: {
		int choice_rnb;
		std::cout << "Введите номер цвета радуги(от 1 до 7): "; std::cin >> choice_rnb;
		if (choice_rnb >= 1 && choice_rnb <= 7) {
			Rainbow_color(static_cast<rainbow>(choice_rnb));
		}
		else std::cout << "Недопустимое значение!!!";
	}
	case 3: {
		int choice_planet;
		std::cout << "Введите номер планеты в солнечной системе: "; std::cin >> choice_planet;
		Far_planets(static_cast<Planets>(choice_planet));
	}
	case 13: {
		std::list<int> myList;
		int n;

		myList.push_back(1);
		myList.push_back(3);
		myList.push_back(2);
		clearList(myList);

		std::cout << "Введите количество новых элементов n: "; std::cin >> n;
		addElements(myList, n);
		printList(myList);
	}
	}

}