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
	int age;
};

vector<Info> Bd;

void bubbleSort() {
	int n = Bd.size();
	for (int i = 0; i < n - 1; i++) {
		for (int j = 0; j < n - i - 1; j++) {
			if (Bd[j].age > Bd[j + 1].age) {
				Info temp = Bd[j];
				Bd[j] = Bd[j + 1];
				Bd[j + 1] = temp;
			}
		}
	}
}

void interIndSearch(int age) {
	bubbleSort();
	if (Bd.empty()) {
		cout << "Массив структур пуст." << endl;
		return;
	}

	int low = 0;
	int high = Bd.size() - 1;
	int mid;

	while (Bd[low].age <= age && Bd[high].age >= age && low <= high) {
		mid = low + ((age - Bd[low].age) * (high - low)) / (Bd[high].age - Bd[low].age);

		if (mid < 0 || mid >= Bd.size()) {
			break;
		}

		if (Bd[mid].age < age) {
			low = mid + 1;
		}
		else if (Bd[mid].age > age) {
			high = mid - 1;
		}
		else {
			cout << "Индекс: " << mid << endl;
			cout << "Имя: " << Bd[mid].name << endl;
			cout << "Фамилия: " << Bd[mid].surname << endl;
			cout << "Отчество: " << Bd[mid].midname << endl;
			cout << "Номер телефона: " << Bd[mid].phoneNumber << endl;
			cout << "Возраст: " << Bd[mid].age << endl;
			cout << "------------------------" << endl;
			return;
		}
	}

	cout << "Запись с таким возрастом не найдена." << endl;
}



void binSearch(string surname) {
	bubbleSort();
	int left = 0;
	int right = Bd.size() - 1;
	while (left <= right) {
		int mid = left + (right - left) / 2;
		if (Bd[mid].surname == surname) {
			cout << "Индекс: " << mid << endl;
			cout << "Имя: " << Bd[mid].name << endl;
			cout << "Фамилия: " << Bd[mid].surname << endl;
			cout << "Отчество: " << Bd[mid].midname << endl;
			cout << "Номер телефона: " << Bd[mid].phoneNumber << endl;
			cout << "Возраст: " << Bd[mid].age << endl;
			cout << "------------------------" << endl;
			return;
		}
		if (Bd[mid].surname < surname) {
			left = mid + 1;
		}
		else {
			right = mid - 1;
		}
	}
	cout << "Фамилия не найдена." << endl;
}


void subStr(string substring) {
	for (int i = 0; i < Bd.size(); i++) {
		if (Bd[i].surname.find(substring) != string::npos) {
			cout << "Индекс: " << i << endl;
			cout << "Имя: " << Bd[i].name << endl;
			cout << "Фамилия: " << Bd[i].surname << endl;
			cout << "Отчество: " << Bd[i].midname << endl;
			cout << "Номер телефона: " << Bd[i].phoneNumber << endl;
			cout << "Возраст: " << Bd[i].age << endl;
			cout << "------------------------" << endl;
		}
	}
}



void printAll() {
	for (int i = 0; i < Bd.size(); i++) {
		Info info = Bd[i];
		cout << "Индекс: " << i << endl;
		cout << "Имя: " << info.name << endl;
		cout << "Фамилия: " << info.surname << endl;
		cout << "Отчество: " << info.midname << endl;
		cout << "Номер телефона: " << info.phoneNumber << endl;
		cout << "Возраст: " << info.age << endl;
		cout << "------------------------" << endl;
	}
}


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
	cout << "Возраст: " << info.age << endl;
}

int inputFile(ofstream& file) {
	string name;
	int agec;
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
	cout << "Возраст: "; cin >> agec; cin.ignore();
	info.age = agec;
	file << agec;
	Bd.push_back(info);
	return 0;
}


int fromFile(ifstream& file) {
	string line;
	Info infoc;
	int lineCounter = 0;
	while (getline(file, line)) {
		switch (lineCounter % 5) {
		case 0: infoc.name = line; break;
		case 1: infoc.surname = line; break;
		case 2: infoc.midname = line; break;
		case 3: infoc.phoneNumber = line; break;
		case 4: infoc.age = stoi(line); Bd.push_back(infoc); break;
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


void deleteAll(vector<Info>& sum) {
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
	int bufInt;
	cout << "Изменение..:" << endl;
	cout << smth[index].name << " изменить на:  "; cin >> bufLine; cout << endl; cin.ignore();
	buf.name = bufLine;
	cout << smth[index].surname << " изменить на:  "; cin >> bufLine; cout << endl; cin.ignore();
	buf.surname = bufLine;
	cout << smth[index].midname << " изменить на:  "; cin >> bufLine; cout << endl; cin.ignore();
	buf.midname = bufLine;
	cout << smth[index].phoneNumber << " изменить на:  "; cin >> bufLine; cout << endl; cin.ignore();
	buf.phoneNumber = bufLine;
	cout << smth[index].age << " изменить на:  "; cin >> bufInt; cout << endl; cin.ignore();
	buf.age = bufInt;
	smth[index].name = buf.name;
	smth[index].surname = buf.surname;
	smth[index].midname = buf.midname;
	smth[index].phoneNumber = buf.phoneNumber;
	smth[index].age = buf.age;
}

int state_of_menu;
void menu() {
	cout << "Выберите действие: " << endl << endl;
	cout << "Покупка товаров(1)." << endl << endl << "Ввод пользовательских данных для анкеты(2)." << endl << endl << "Вывести цену за товары(3)." << endl << endl;
	cout << "Удаление содержимого файла(4)." << endl << endl << "Удаление самого файла(5)." << endl << endl << "Поиск структуры по индексу(6)." << endl << endl;
	cout << "Считывание с файла(7)." << endl << endl;
	cout << "Выборочное удаление(8)." << endl << endl << "Полное удаление(9)." << endl << endl << "Изменение определенной структуры(10)." << endl << endl;
	cout << "Сортировка по возрасту(11)." << endl << endl << "Вывод данных(12)." << endl << endl << "Поиск подстроки в фамилии(13)." << endl << endl;
	cout << "Бинарный поиск фамилии(14)" << endl << endl << "Интерполирующий поиск по возрасту(15)." << endl << endl;
	cout << "Выход(16)." << endl;
	cin >> state_of_menu; cin.ignore();
}
void main() {
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);
	while (state_of_menu != 16) {
		menu();
		switch (state_of_menu) {
		case 1: {
			system("cls");
			int choice_of_prod;
			int quantity;
			cout << "Выберите товар: " << endl << "1:Товар 1" << endl << "2:Товар 2" << endl << "3:Товар 3" << endl; cin >> choice_of_prod; cin.ignore();
			cout << "Введите количество товара: "; cin >> quantity; cin.ignore();
			system("pause");
			system("cls");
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
			break;

		}
		case 3: {
			system("cls");
			ifstream fileOut("Smth.txt");
			fromFile(fileOut);
			fileOut.close();
			system("pause");
			system("cls");
			break;
		}
		case 4: {
			system("cls");
			ofstream fileClear("Smth1.txt");
			fileClear.close();
			system("pause");
			system("cls");
			break;
		}
		case 5: {
			system("cls");
			remove("Smth1.txt");
			system("pause");
			system("cls");
			break;
		}
		case 6: {
			int ind;
			system("cls");
			cout << "Введите индекс: "; cin >> ind; cin.ignore();
			findByIndex(ind);
			system("pause");
			system("cls");
			break;
		}
		case 7: {
			string fileName;
			system("cls");
			cout << "Введите название файла, для вывода: "; cin >> fileName; cin.ignore();
			fileName += ".txt";
			ifstream file(fileName);
			fromFile(file);
			system("pause");
			system("cls");
			break;
		}
		case 8: {
			int ind;
			system("cls");
			cout << "Введите индекс для удаления: "; cin >> ind; cin.ignore();
			deleteFind(ind);
			system("pause");
			system("cls");
			break;
		}
		case 9: {
			system("cls");
			deleteAll(Bd);
			system("pause");
			system("cls");
			break;
		}
		case 10: {
			int ind;
			system("cls");
			cout << "Введите индекс для изменения." << endl;
			cin >> ind; cin.ignore();
			changeFind(Bd, ind);
			system("pause");
			system("cls");
			break;
		}
		case 11: {
			system("cls");
			bubbleSort();
			cout << "Сортировка завершена." << endl;
			system("pause");
			system("cls");
			break;
		}
		case 12: {
			system("cls");
			printAll();
			system("pause");
			system("cls");
			break;
		}
		case 13: {
			string sub;
			system("cls");
			cout << "Введите подстроку для поиска: "; cin >> sub; cin.ignore();
			subStr(sub);
			system("pause");
			system("cls");
			break;
		}
		case 14: {
			string sur;
			system("cls");
			cout << "Введите фамилию для поиска: "; cin >> sur; cin.ignore();
			binSearch(sur);
			system("pause");
			system("cls");
			break;
		}
		case 15: {
			int iage;
			system("cls");
			cout << "Введите возраст: "; cin >> iage; cin.ignore();
			interIndSearch(iage);
			system("pause");
			system("cls");
			break;
		}
		case 16: {
			exit(1);
		}
		default: {
			system("cls");
			cout << "Такого выбора нет." << endl;
			system("pause");
			system("cls");
			break;
		}
		}
	}
}