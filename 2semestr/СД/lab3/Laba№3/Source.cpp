#include <iostream>
#include <string>
#include <fstream>
#include <windows.h>
using namespace std;

int inputFile(ofstream& file) {
	string name;
	cout << "Имя: "; getline(cin, name);
	file << name << endl;
	cout << "Фамилия: "; getline(cin, name);
	file << name << endl;
	cout << "Отчество: "; getline(cin, name);
	file << name << endl;
	cout << "Номер телефона: "; getline(cin, name);
	file << name;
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
	cout << "Удаление содержимого файла(4)." << endl << "Удаление самого файла(5)." << endl;
	cout << "Выход(6)." << endl;
	cin >> state_of_menu;
}
void main() {
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);
	menu();
	while (state_of_menu != 6) {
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
		case 2: {
			system("cls");

			string fileName;
			cout << "Введите название файла для создания: ";
			cin >> fileName;
			cin.ignore();
			fileName += ".txt";
			ofstream file(fileName);
			inputFile(file);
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
			exit(1);
		}
		default: cout << "Такого выбора нет.";
		}
	}
}
