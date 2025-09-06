#include <iostream>
#include <fstream>
#include <string>
#include <windows.h>
using namespace std;

struct InfoFlight {
    char toWhere[30];
    char when[20];
    InfoFlight* next;
    InfoFlight* prev;
};

void addLBegin(InfoFlight** phead, InfoFlight** plast, InfoFlight* L)
{
    if (!L) {
        cerr << "Список L пуст" << endl;
        return;
    }

    InfoFlight* t = L;
    while (t->next) {
        t = t->next;
    }

    if (*phead) {
        (*phead)->prev = t;
        t->next = *phead;
        *phead = L;
    }
    else {
        *phead = L;
        *plast = t;
    }

    cout << "Элементы L добавлены в начало списка" << endl;
}


int menu(void)
{
    char s[80];
    int c;
    cout << endl;
    cout << "1. Список L в главный список" << endl;
    cout << "2. Ввод пункта назначения и даты прибытия" << endl;
    cout << "3. Удаление пункта назначения и даты прибытия" << endl;
    cout << "4. Вывод на экран" << endl;
    cout << "5. Поиск" << endl;
    cout << "6. Запись в файл" << endl;
    cout << "7. Считывание с файла" << endl;
    cout << "8. Выход" << endl;
    cout << endl;
    do
    {
        cout << "Ваш выбор: ";
        cin.sync();
        cin.getline(s, sizeof(s));
        cout << endl;
        c = atoi(s);
    } while (c < 0 || c > 8);
    return c;
}

void insert(InfoFlight* e, InfoFlight** phead, InfoFlight** plast)
{
    InfoFlight* p = *plast;
    if (*plast == NULL) {
        e->next = NULL;
        e->prev = NULL;
        *plast = e;
        *phead = e;
    }
    else {
        p->next = e;
        e->next = NULL;
        e->prev = p;
        *plast = e;
    }
}

InfoFlight* setElement()
{
    InfoFlight* temp = new InfoFlight();
    if (!temp)
    {
        cerr << "Ошибка выделения памяти" << endl;
        return NULL;
    }
    cout << "Введите пункт назначения: ";
    cin.getline(temp->toWhere, sizeof(temp->toWhere));
    cout << "Введите дату прибытия: ";
    cin.getline(temp->when, sizeof(temp->when));
    temp->next = NULL;
    temp->prev = NULL;
    return temp;
}

void outputList(InfoFlight** phead, InfoFlight** plast)
{
    InfoFlight* t = *phead;
    while (t)
    {
        cout << t->toWhere << ' ' << t->when << endl;
        t = t->next;
    }
    cout << endl;
}

void find(char toWhere[30], InfoFlight** phead)
{
    InfoFlight* t = *phead;
    while (t)
    {
        if (!strcmp(toWhere, t->toWhere)) break;
        t = t->next;
    }
    if (!t)
        cerr << "Пункт назначения не найден" << endl;
    else
        cout << t->toWhere << ' ' << t->when << endl;
}

void delet(char toWhere[30], InfoFlight** phead, InfoFlight** plast)
{
    InfoFlight* t = *phead;
    while (t)
    {
        if (!strcmp(toWhere, t->toWhere)) break;
        t = t->next;
    }
    if (!t)
        cerr << "Пункт назначения не найден" << endl;
    else
    {
        if (*phead == t)
        {
            *phead = t->next;
            if (*phead)
                (*phead)->prev = NULL;
            else
                *plast = NULL;
        }
        else
        {
            t->prev->next = t->next;
            if (t != *plast)
                t->next->prev = t->prev;
            else
                *plast = t->prev;
        }
        delete t;
        cout << "Элемент удален";
    }
}

    //////////////////////////////////////////////files////////////////////////////////////////////////////
    void writeToFile(InfoFlight **phead) //Запись в файл
    {
        InfoFlight* t = *phead;
        ofstream file("mlist.txt");
        if (!file) {
            cerr << "Файл не открывается" << endl;
            return;
        }
        cout << "Сохранение в файл" << endl;
        while (t)
        {
            file << t->toWhere << ' ' << t->when << endl;
            t = t->next;
        }
        file.close();
    }

    void readFromFile(InfoFlight** phead, InfoFlight** plast) //Считывание из файла
    {
        ifstream file("mlist.txt");
        if (!file) {
            cerr << "Файл не открывается" << endl;
            return;
        }
        string line;
        cout << "Загрузка из файла" << endl;
        while (getline(file, line))
        {
            InfoFlight* t = new InfoFlight();
            if (!t)
            {
                cerr << "Ошибка выделения памяти" << endl;
                return;
            }
            sscanf_s(line.c_str(), "%s %s", t->toWhere, sizeof(t->toWhere), t->when, sizeof(t->when));
            insert(t, phead, plast);
        }
        file.close();
    }




int main(void)
{
	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);
	InfoFlight* head = NULL;
	InfoFlight* last = NULL;
	
	InfoFlight* L_head = NULL;
	InfoFlight* L_last = NULL;

	// Добавление элементов в список L
	InfoFlight* L_element1 = new InfoFlight();
	strcpy_s(L_element1->toWhere, "Москва");
	strcpy_s(L_element1->when, "2024-04-01");
	insert(L_element1, &L_head, &L_last);

	InfoFlight* L_element2 = new InfoFlight();
	strcpy_s(L_element2->toWhere, "Париж");
	strcpy_s(L_element2->when, "2024-04-02");
	insert(L_element2, &L_head, &L_last);

	while (true)
	{
		switch (menu())
		{
		case 1: addLBegin(&head, &last, L_head);
			break;
		case 2: insert(setElement(), &head, &last);
			break;
		case 3: { char dtoWhere[30];
			cout << "Введите название пункта назначения: ";
			cin.getline(dtoWhere, 30 - 1, '\n');
			cin.ignore(cin.rdbuf()->in_avail());
			cin.sync();
			delet(dtoWhere, &head, &last);
		}
			  break;
		case 4: outputList(&head, &last);
			break;
		case 5: { char ftoWhere[30];
			cout << "Введите название пункта назначения: ";
			cin.getline(ftoWhere, 30 - 1, '\n');
			cin.ignore(cin.rdbuf()->in_avail());
			cin.sync();
			find(ftoWhere, &head);
		}
			  break;
        case 6:writeToFile(&head); break;
        case 7:readFromFile(&head, &last); break;
		case 8: exit(0);
		default: exit(1);
		}
	}
	return 0;
}