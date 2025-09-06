#include <iostream>
using namespace std;

struct Number {
    int info;
    Number* next;
};

void enqueue(Number** begin, Number** end, int p) {
    if (p < 0) {
        Number* t = new Number;
        t->info = p;
        t->next = NULL;

        if (*begin == NULL) {
            *begin = *end = t;
        }
        else {
            (*end)->next = t;
            *end = t;
        }
    }
}

void dequeue(Number** begin) {
    if (*begin == NULL) {
        cout << "Очередь пуста." << endl;
        return;
    }

    Number* temp = *begin;
    *begin = (*begin)->next;
    delete temp;
}

void view(Number* begin) {
    Number* p = begin;
    while (p != NULL) {
        cout << p->info << " ";
        p = p->next;
    }
    cout << endl;
}

int countElements(Number* begin) {
    int count = 0;
    Number* p = begin;
    while (p != NULL) {
        count++;
        p = p->next;
    }
    return count;
}

int findMin(Number* begin) {
    if (begin == NULL) {
        cout << "Очередь пуста." << endl;
        return -1;
    }

    int minElement = begin->info;
    Number* p = begin->next;

    while (p != NULL) {
        if (p->info < minElement) {
            minElement = p->info;
        }
        p = p->next;
    }

    return minElement;
}

int findMax(Number* begin) {
    if (begin == NULL) {
        cout << "Очередь пуста." << endl;
        return -1;
    }

    int maxElement = begin->info;
    Number* p = begin->next;

    while (p != NULL) {
        if (p->info > maxElement) {
            maxElement = p->info;
        }
        p = p->next;
    }

    return maxElement;
}

int menu() {
    int choice = 0;
    cout << "Выберите команду:" << endl;
    cout << "1 - Вывод элементов очереди." << endl;
    cout << "2 - Вывод количества элементов очереди." << endl;
    cout << "3 - Вывод минимального элемента очереди." << endl;
    cout << "4 - Вывод максимального элемента очереди." << endl;
    cout << "5 - Удаление элементов очереди." << endl;
    cout << "6 - Выход." << endl;
    cin >> choice;
    return choice;
}

void deleteQueue(Number** begin, Number** end) {
    while (*begin != NULL) {
        dequeue(begin);
    }
}

int main() {
    setlocale(LC_ALL, "Rus");
    Number* begin = NULL;
    Number* end = NULL;
    int p, size;
    cout << "Введите размер очереди: ";
    cin >> size;

    for (int i = 0; i < size; i++) {
        cout << "Введите число: ";
        cin >> p;
        enqueue(&begin, &end, p);
    }
    int choice;
    do {
        choice = menu();
        switch (choice) {
        case 1: {
            cout << "\nЭлементы очереди: ";
            view(begin);
            break;
        }

        case 2: {
            int count = countElements(begin);
            cout << "Количество элементов очереди: " << count << endl;
            break;
        }

        case 3: {
            int minElement = findMin(begin);
            cout << "Минимальный элемент очереди: " << minElement << endl;
            break;
        }

        case 4: {
            int maxElement = findMax(begin);
            cout << "Максимальный элемент очереди: " << maxElement << endl;
            break;
        }

        case 5: {
            deleteQueue(&begin, &end);
            cout << "Элементы очереди удалены." << endl;
            break;
        }

        default:
            cout << "Некорректный выбор." << endl;
            break;
        }
    } while (choice != 6);

    return 0;
}