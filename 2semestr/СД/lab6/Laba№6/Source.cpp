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
		cout << "Неверный индекс." << endl;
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
	Info infoc;
	int lineCounter = 0;
	while (getline(file, line)) {
		switch (lineCounter % 4) {
		case 0: infoc.name = line; break;
		case 1: infoc.surname = line; break;
		case 2: infoc.midname = line; break;
		case 3: infoc.phoneNumber = line; Bd.push_back(infoc); break;
		}
		lineCounter++;
		cout << line << endl;
	}

	return 0;
}

void deleteFind(int index) {
	if (index < 0 || index >= Bd.size()) {
		cout << "Такого элемента нет." << endl;
		return;
	}
	Bd.erase(Bd.begin() + index);
	cout << "Элемент успешно удален." << endl;
}


void deleteAll(vector<Info> &sum) {
	sum.clear();
	cout << "Удалено!";
}

void changeFind(vector<Info>& smth, int index) {
	if (index < 0 || index >= Bd.size()) {
		cout << "Такого элемента нет." << endl;
		return;
	}
	Info buf;
	string bufLine;
	cout << "Изменение..:" << endl;
	cout << smth[index].name << " изменить на:  "; cin >> bufLine; cout << endl;
	buf.name = bufLine;
	cout << smth[index].surname << " изменить на:  "; cin >> bufLine; cout << endl;
	buf.surname = bufLine;
	cout << smth[index].midname << " изменить на:  "; cin >> bufLine; cout << endl;
	buf.midname = bufLine;
	cout << smth[index].phoneNumber << " изменить на:  "; cin >> bufLine; cout << endl;
	buf.phoneNumber = bufLine;
	smth[index].name = buf.name;
	smth[index].surname = buf.surname;
	smth[index].midname = buf.midname;
	smth[index].phoneNumber = buf.phoneNumber;
}

int state_of_menu;
void menu() {
	cout << "Выберите действие: " << endl;
	cout << "Покупка товаров(1)." << endl << "Ввод пользовательских данных для анкеты(2)." << endl << "Вывести цену за товары(3)." << endl;
	cout << "Удаление содержимого файла(4)." << endl << "Удаление самого файла(5)." << endl << "Поиск структуры по индексу(6)." << endl << "Считывание с файла(7)." << endl;
	cout << "Выборочное удаление(8)." << endl << "Полное удаление(9)." << endl << "Изменение определенной структуры(10)." << endl;
	cout << "Выход(11)." << endl;
	cin >> state_of_menu;
}
void main() {
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);
	menu();
	while (state_of_menu != 11) {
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
			cout << "Введите название файла, для вывода: "; cin >> fileName;
			fileName += ".txt";
			ifstream file(fileName);
			fromFile(file);
			system("pause");
			system("cls");
			menu();
			break;
		}
		case 8: {
			int ind;
			system("cls");
			cout << "Введите индекс для удаления: "; cin >> ind;
			deleteFind(ind);
			system("pause");
			system("cls");
			menu();
			break;
		}
		case 9: {
			system("cls");
			deleteAll(Bd);
			system("pause");
			system("cls");
			menu();
			break;
		}
		case 10:{
			int ind;
			system("cls");
			cout << "Введите индекс для изменения." << endl;
			cin >> ind;
			changeFind(Bd, ind);
			system("pause");
			system("cls");
			menu();
			break;
		}
		case 11: {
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