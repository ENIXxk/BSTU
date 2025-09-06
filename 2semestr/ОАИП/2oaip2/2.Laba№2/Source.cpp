#include <iostream>
#include <string>
#include <windows.h>
#include <fstream>
using namespace std;

struct Vokzal {
	int number_of_train;
	string to_where;
	string days[7];
	string time_of_coming;
	string time_of_departure;
};

void addVokzal(Vokzal& station) {
	cout << "Введите номер поезда: ";
	cin >> station.number_of_train;
	cout << "Введите пункт назначения: ";
	cin >> station.to_where;
	cout << "Введите дни следования (введите 'end' для окончания ввода): ";
	for (int i = 0; i < 7; i++) {
		cin >> station.days[i];
		if (station.days[i] == "end") {
			station.days[i] = "";
			break;
		}
	}
	cout << "Введите время прибытия: ";
	cin >> station.time_of_coming;
	cout << "Введите время отправления: ";
	cin >> station.time_of_departure;
}

void deleteVokzal(Vokzal& station) {
	station.number_of_train = 0;
	station.to_where = "";
	for (int i = 0; i < 7; i++) {
		station.days[i] = "";
	}
	station.time_of_coming = "";
	station.time_of_departure = "";
}

void outputfile(ifstream& f) {
	while (!f.eof()) {
		string strl;
		getline(f, strl);
		cout << strl << '\n';
	}
}

void searchStation(Vokzal stations[], int size, string name) {
	for (int i = 0; i < size; i++) {
		if (stations[i].to_where == name) {
			cout << "Номер поезда: " << stations[i].number_of_train << '\n';
			cout << "Пункт назначения: " << stations[i].to_where << '\n';
			cout << "Дни следования: ";
			for (int j = 0; j < 7 && !stations[i].days[j].empty(); j++) {
				cout << stations[i].days[j] << " ";
			}
			cout << '\n';
			cout << "Время прибытия: " << stations[i].time_of_coming << '\n';
			cout << "Время отправления: " << stations[i].time_of_departure << '\n';
			return;
		}
	}
	cout << "Станция не найдена.\n";
}

void menu(Vokzal stations[], int size) {
	int choice;
	do {
		cout << "1. Добавить станцию\n";
		cout << "2. Удалить станцию\n";
		cout << "3. Вывести информацию о станциях\n";
		cout << "4. Найти станцию\n";
		cout << "5. Выход\n";
		cout << "Выберите действие: ";
		string name;
		cin >> choice;
		switch (choice) {
		case 1:
			addVokzal(stations[size]);
			size++;
			break;
		case 2:
			int number;
			cout << "Введите номер поезда для удаления: ";
			cin >> number;
			for (int i = 0; i < size; i++) {
				if (stations[i].number_of_train == number) {
					deleteVokzal(stations[i]);
					break;
				}
			}
			break;
		case 3:
			for (int i = 0; i < size; i++) {
				cout << "Номер поезда: " << stations[i].number_of_train << '\n';
				cout << "Пункт назначения: " << stations[i].to_where << '\n';
				cout << "Дни следования: ";
				for (int j = 0; j < 7 && !stations[i].days[j].empty(); j++) {
					cout << stations[i].days[j] << " ";
				}
				cout << '\n';
				cout << "Время прибытия: " << stations[i].time_of_coming << '\n';
				cout << "Время отправления: " << stations[i].time_of_departure << '\n';
			}
			break;
		case 4:

			cout << "Введите название станции для поиска: ";
			cin >> name;
			searchStation(stations, size, name);
			break;
		case 5:
			cout << "Выход из программы...\n";
			break;
		default:
			cout << "Неверный выбор. Попробуйте еще раз.\n";
			break;
		}
	} while (choice != 5);
}

void main() {
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);

	Vokzal stations[10] = {
		{855, "Смолевичи", {"понедельник", "среда", "четверг", "суббота"}, "17:35", "17:00"},
		{857, "Жодино", {"вторник", "среда", "пятница", "воскресенье"}, "18:34", "17:37"},
		{859, "Борисов", {"понедельник", "воскресенье"}, "15:47", "14:48"},
		{861, "Крупки", {"вторник", "среда", "суббота"}, "16:55", "14:54"},
		{866, "Толочин", {"понедельник", "пятница", "суббота", "воскресенье"}, "12:59", "11:09"},
		{864, "Орша", {"ежедневно"}, "14:44", "12 : 36"}
	};

	menu(stations, 6);
}
