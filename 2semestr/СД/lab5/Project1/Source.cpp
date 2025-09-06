#include <iostream>
#include <string>
#include <fstream>
#include <windows.h>
#include <vector>
using namespace std;

struct Info {
	string name;
	string surname;
	string midname;
	string phoneNumber;
};

vector<Info> Bd;

void findByIndex(int index) {
	if (index < 0 || index >= Bd.size()) {
		cout << "Invalid index." << endl;
		return;
	}
	Info info = Bd[index];
	cout << "Имя: " << info.name << endl;
	cout << "Фамилия: " << info.surname << endl;
	cout << "Отчество: " << info.midname << endl;
	cout << "Номер телефона: " << info.phoneNumber << endl;
}

int inputFile(ofstream& file) {
	string name;
	Info info;
	cout << "Имя: "; getline(cin, name);
	info.name = name;
	file << name << endl;
	cout << "Фамилия: "; getline(cin, name);
	info.surname = name;
	file << name << endl;
	cout << "Отчество: "; getline(cin, name);
	info.midname = name;
	file << name << endl;
	cout << "Номер телефона: "; getline(cin, name);
	info.phoneNumber = name;
	file << name;
	Bd.push_back(info);
	return 0;
}


int fromFile(ifstream& file) {
	string line;
	while (getline(file, line)) {
		cout << line << endl;
	}
	return 0;
}

int state_of_menu;
void menu() {
	cout << "Выберите действие: " << endl;
	cout << "Покупка товаров(1)." << endl << "Ввод пользовательских данных для анкеты(2)." << endl << "Вывести цену за товары(3)." << endl;
	cout << "Удаление содержимого файла(4)." << endl << "Удаление самого файла(5)." << endl << "Поиск структуры по индексу(6)." << endl << "Считывание с файла(7)." << endl;
	cout << "Выход(8)." << endl;
	cin >> state_of_menu;
}
void main() {
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);
	menu();
	while (state_of_menu != 8) {
		switch (state_of_menu) {
		case 1: {
			system("cls");
			int choice_of_prod;
			int quantity;
			cout << "Выберите товар: " << endl << "1:Товар 1" << endl << "2:Товар 2" << endl << "3:Товар 3" << endl; cin >> choice_of_prod;
			cout << "Введите количество товара: "; cin >> quantity;
			system("pause");
			system("cls");
			menu();
			break;
		}
		case 2:{
			system("cls");

			string fileName;
			cout << "Введите название файла для создания: ";
			cin >> fileName;
			cin.ignore();
			fileName += ".txt";
			ofstream file(fileName);

			int count;
			cout << "Введите количество структур для записи: ";
			cin >> count;
			cin.ignore();

			for (int i = 0; i < count; i++) {
				inputFile(file);
				if (i != count - 1) {
					file << endl; 
				}
			}

			file.close();
			cout << "Ваши пользовательские данные введены" << endl;

			system("pause");
			system("cls");
			menu();
			break;
		
		}
		case 3: {
			system("cls");
			ifstream fileOut("Smth.txt");
			fromFile(fileOut);
			fileOut.close();
			system("pause");
			system("cls");
			menu();
			break;
		}
		case 4: {
			system("cls");
			ofstream fileClear("Smth1.txt");
			fileClear.close();
			system("pause");
			system("cls");
			menu();
			break;
		}
		case 5: {
			system("cls");
			remove("Smth1.txt");
			system("pause");
			system("cls");
			menu();
			break;
		}
		case 6: {
			int ind;
			system("cls");
			cout << "Введите индекс: "; cin >> ind;
			findByIndex(ind);
			system("pause");
			system("cls");
			menu();
			break;
		}
		case 7: {
			string fileName;
			system("cls");
			cout << "Введите название файла, для вывода: ";cin >> fileName;
			fileName += ".txt";
			ifstream file(fileName);
			fromFile(file);
			system("pause");
			system("cls");
			menu();
			break;
		}
		case 8: {
			exit(1);
		}
		default: {
			system("cls");
			cout << "Такого выбора нет." << endl;
			system("pause");
			system("cls");
			menu();
			break;
		}
		}
	}
}