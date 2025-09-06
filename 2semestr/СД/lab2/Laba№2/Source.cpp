#include <iostream>
using namespace std;

int state_of_menu;
void menu() {
	cout << "Выберите действие: " << endl;
	cout << "Покупка товаров(1)." << endl << "Ввод пользовательских данных для анкеты(2)." << endl;
	cout << "Выход(3)." << endl;
	cin >> state_of_menu;
}
void main() {
	setlocale(LC_CTYPE, "Rus");
	menu();
	while (state_of_menu != 3) {
		switch (state_of_menu) {
		case 1: {
			system("cls");
			int choice_of_prod;
			int quantity;
			cout << "Выберите товар: " << endl << "1:Товар 1" << endl << "2:Товар 2" << endl << "3:Товар 3" << endl; cin >> choice_of_prod;
			system("pause");
			system("cls");
			menu();
			switch (choice_of_prod) {
			case 1:
				cout << "Введите количество Товара 1 в литрах" << endl;
				cin >> quantity;
				break;
			case 2:
				cout << "Введите количество Товара 2 в килограммах" << endl;
				cin >> quantity;
				break;
			case 3:
				cout << "Введите количество Товара 3 в штуках" << endl;
				cin >> quantity;
				break;
			default:
				cout << "У нас такого нет!" << endl;
				break;
			}
			break;
		}
		case 2: {
			cout << "Ваши пользовательские данные введены" << endl;
			break;
		}
		case 3:
			exit(0);
		default: cout << "Такого выбора нет.";
		}
	}
}