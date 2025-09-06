#include <iostream>
#include <fstream>
#include <windows.h>
#include <string>
using namespace std;
struct Country {
	string name;
	string capital_city;
	double population;
	double area;
	string president_lname;
};

union CountryInfo {
	char name[50];
	char capital_city[50];
	double population;
	double area;
	char president_lname[50];
};


void inputFromKeyboard(Country*& countries, int& numCountries) {
	cout << "Введите количество стран: ";
	cin >> numCountries;
	cin.ignore();
	countries = new Country[numCountries];
	CountryInfo info;
	for (int i = 0; i < numCountries; ++i) {
		cout << "Страна " << i + 1 << endl;
		cout << "Введите название страны: ";
		cin.getline(info.name, 50);
		countries[i].name = info.name;
		cout << "Введите название столицы: ";
		cin.getline(info.capital_city, 50);
		countries[i].capital_city = info.capital_city;
		cout << "Введите население: ";
		cin >> info.population;
		countries[i].population = info.population;
		cout << "Введите площадь: ";
		cin >> info.area;
		countries[i].area = info.area;
		cin.ignore();
		cout << "Введите фамилию президента: ";
		cin.getline(info.president_lname, 50);
		countries[i].president_lname = info.president_lname;
	}
}


void writeToFile(const Country* countries, int numCountries, const string& filename) {
	ofstream file(filename);
	for (int i = 0; i < numCountries; ++i) {
		file << countries[i].name << endl;
		file << countries[i].capital_city << endl;
		file << countries[i].population << endl;
		file << countries[i].area << endl;
		file << countries[i].president_lname << endl;
	}
	file.close();
}

void readFromFile(Country*& countries, int& numCountries, const string& filename) {
	ifstream file(filename);
	numCountries = 0;
	Country country;
	string line;
	while (getline(file, line)) {
		++numCountries;
	}
	numCountries /= 5;
	file.close();
	file.open(filename);
	countries = new Country[numCountries];
	for (int i = 0; i < numCountries; ++i) {
		getline(file, countries[i].name);
		cout << "Название страны: " << countries[i].name << endl;
		getline(file, countries[i].capital_city);
		cout << "Столица: " << countries[i].capital_city << endl;
		file >> countries[i].population;
		cout << "Население: " << countries[i].population << endl;
		file >> countries[i].area;
		cout << "Площадь: " << countries[i].area << endl;
		file.ignore();
		getline(file, countries[i].president_lname);
		cout << "Фамилия президента: " << countries[i].president_lname << endl;
	}
	file.close();
}


void display(const Country* countries, int numCountries) {
	for (int i = 0; i < numCountries; ++i) {
		cout << "Название страны: " << countries[i].name << endl;
		cout << "Столица: " << countries[i].capital_city << endl;
		cout << "Население: " << countries[i].population << endl;
		cout << "Площадь: " << countries[i].area << endl;
		cout << "Фамилия президента: " << countries[i].president_lname << endl;
	}
}

Country searchByName(const string& name, const Country* countries, int numCountries) {
	for (int i = 0; i < numCountries; ++i) {
		if (countries[i].name == name) {
			return countries[i];
		}
	}
	return Country();
}

int main() {
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);
	Country* countries = nullptr;
	int numCountries = 0;
	string filename = "countries.txt";
	int choice;
	do {
		cout << "1. Ввод с клавиатуры\n2. Запись в файл\n3. Чтение из файла\n4. Вывод на экран\n5. Поиск по названию\n6. Выход\nВыберите действие: ";
		cin >> choice;
		cin.ignore();
		switch (choice) {
		case 1: {
			inputFromKeyboard(countries, numCountries);
			break;
		}
		case 2: {
			writeToFile(countries, numCountries, filename);
			break;
		}
		case 3: {
			readFromFile(countries, numCountries, filename);
			break;
		}
		case 4: {
			display(countries, numCountries);
			break;
		}
		case 5: {
			cout << "Введите название для поиска: ";
			string name;
			getline(cin, name);
			Country searchedCountry = searchByName(name, countries, numCountries);
			display(&searchedCountry, 1);
			break;
		}
		case 6: {
			cout << "Выход из программы.\n";
			break;
		}
		default: {
			cout << "Неверный выбор. Попробуйте еще раз.\n";
			break;
		}
		}
	} while (choice != 6);
	delete[] countries;
	return 0;
}
