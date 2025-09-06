#include <iostream>
#include <fstream>
#include <string>
using namespace std;

struct list {
	int number;
	list* next;
};

void addElement(list*& p, int value) //Добавление символа в начало списка
{
	list* newP = new list;
	if (newP != NULL) 	{
		newP->number = value;
		newP->next = p;
		p = newP;
	}
	else
		cout << "Операция добавления не выполнена" << endl;
}

void removeElement(list*& p) // Удаление элемента из начала списка
{
	if (p != NULL) 
	{
		list* temp = p;
		p = p->next;
		delete temp;
	}
	else
	{
		cout << "Список пуст, удаление невозможно" << endl;
	}
}


void clearList(list*& p) // Функция для очистки списка
{
	while (p != NULL) {
		removeElement(p);
	}
}


void main() {
	setlocale(LC_CTYPE, "Rus");
	list* first = nullptr;
	int choice;
	do {
		cout << "Выберите действие: \n";
		cout << "Добавление элемента(1)\nУдаление элемента(2)\nПоиск элемента(3)\nВывод списка в консоль(4)\nЗапись списка в файл(5)\nСчитывание списка из файла(6)\nСумма отрицательных двузначных элементов(7)\nВыход(8)";
		cout << endl;
		cin >> choice;
		cin.ignore();
		switch (choice) {
		case 1: {
			system("cls");
			int value;
			cout << "Введите число для добавления: " << endl;
			cin >> value;
			addElement(first, value);
			system("pause");
			system("cls");
			break;
		}
		case 2: {
			system("cls");
			cout << "Удаление первого элемента списка.." << endl;
			removeElement(first);
			break;
			system("pause");
			system("cls");
		}
		case 3: {
			system("cls");
			int ask, counter = 0;
			list* temp = first;
			cout << "Введите искомое значение: ";
			cin >> ask;
			while (temp) {
				if (temp->number == ask) {
					cout << "Индекс искомого элемента в списке: " << counter << endl;
					break;
				}
				temp = temp->next;
				counter++;
			}

			system("pause");
			system("cls");
			break;
		}
		
		case 4: {
			system("cls");
			cout << "Вывод элементов.." << endl;
			list* temp = first;
			while (temp) {
				cout << temp->number << endl;
				temp = temp->next;
			}
			system("pause");
			system("cls");
			break;
		}
		case 5: {
			system("cls");
			ofstream file("list.txt");
			if (!file) {
				cout << "Не удалось открыть файл.." << endl;
				break;
			}
			list* temp = first;
			while (temp) {
				file << temp->number << endl;
				temp = temp->next;
			}
			file.close();
			cout << "Список успешно записан в файл.." << endl;
			system("pause");
			system("cls");
			break;
		}

		case 6: {
			system("cls");
			ifstream fromFile("list.txt");
			int num;
			if (!fromFile) {
				cout << "Не удалось открыть файл..";
				break;
			}
			clearList(first);
			while (fromFile >> num) {
				cout << num << "  ";
				addElement(first, num);
			}
			cout << endl;
			system("pause");
			system("cls");
			break;
		}
		case 7: {
			system("cls");
			int sum = 0;
			list* temp = first;
			temp = first;
			while (temp) {
				if (temp->number < 0 && temp->number <= -10 && temp->number >= -99) {
					sum += temp->number;
				}
				temp = temp->next;
			}
			if (sum != 0) {
				cout << "Сумма отрицательных двузначных элементов: " << sum << endl;
			}
			else {
				cout << "Таких элементов нет." << endl;
			}
			system("pause");
			system("cls");
			break;
		}
		case 8: {
			system("cls");
			cout << "Выход из программы.\n";
			exit(0);
		}
		default: {
			system("cls");
			cout << "Неверный выбор. Попробуйте еще раз.\n";
			system("pause");
			system("cls");
			break;
		}
		}
	} while (choice != 8);
}