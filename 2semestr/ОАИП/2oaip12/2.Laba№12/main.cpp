#include <iostream>
#include <string>

using namespace std;

const int TABLE_SIZE = 16;

struct StudentGroup {
    int groupNumber;
    int studentCount;
    StudentGroup* next;
};

StudentGroup* table[TABLE_SIZE] = { nullptr };

int xorHash(int groupNumber) {
    int hash = 0;
    while (groupNumber > 0) {
        hash ^= groupNumber % 10;
        groupNumber /= 10;
    }
    return hash % TABLE_SIZE;
}

int groupHash(int groupNumber) {
    return xorHash(groupNumber) % TABLE_SIZE;
}

void addGroup(int groupNumber, int studentCount) {
    int index = groupHash(groupNumber);
    StudentGroup* group = new StudentGroup;
    group->groupNumber = groupNumber;
    group->studentCount = studentCount;
    group->next = nullptr;

    if (table[index] == nullptr) {
        table[index] = group;
    }
    else {
        StudentGroup* currentGroup = table[index];
        while (currentGroup->next != nullptr) {
            currentGroup = currentGroup->next;
        }
        currentGroup->next = group;
    }
}

string findGroup(int groupNumber) {
    int index = groupHash(groupNumber);
    StudentGroup* currentGroup = table[index];
    while (currentGroup != nullptr) {
        if (currentGroup->groupNumber == groupNumber) {
            return "Группа найдена: " + to_string(currentGroup->studentCount) + " студентов";
        }
        currentGroup = currentGroup->next;
    }
    return "Группа не найдена";
}

void displayTable() {
    for (int i = 0; i < TABLE_SIZE; ++i) {
        cout << "Индекс " << i << ": ";
        StudentGroup* currentGroup = table[i];
        while (currentGroup != nullptr) {
            cout << "(" << currentGroup->groupNumber << ", " << currentGroup->studentCount << " студентов) ";
            currentGroup = currentGroup->next;
        }
        cout << endl;
    }
}

void deleteGroup(int groupNumber) {
    int index = groupHash(groupNumber);
    StudentGroup* currentGroup = table[index];
    StudentGroup* previousGroup = nullptr;

    while (currentGroup != nullptr) {
        if (currentGroup->groupNumber == groupNumber) {
            if (previousGroup == nullptr) {
                table[index] = currentGroup->next;
            }
            else {
                previousGroup->next = currentGroup->next;
            }
            delete currentGroup;
            cout << "Группа удалена" << endl;
            return;
        }
        previousGroup = currentGroup;
        currentGroup = currentGroup->next;
    }

    cout << "Группа не найдена" << endl;
}

int main() {
    setlocale(LC_ALL, "RU");
    int choice;
    int groupNumber;
    int studentCount;

    while (true) {
        cout << "Меню:" << endl;
        cout << "1. Добавить группу" << endl;
        cout << "2. Найти группу" << endl;
        cout << "3. Вывести таблицу" << endl;
        cout << "4. Удалить группу" << endl;
        cout << "5. Выйти" << endl;
        cout << "Выберите действие: ";
        cin >> choice;

        switch (choice) {
        case 1:
            cout << "Введите номер группы: ";
            cin >> groupNumber;
            cout << "Введите количество студентов: ";
            cin >> studentCount;
            addGroup(groupNumber, studentCount);
            cout << "Группа добавлена" << endl;
            break;
        case 2:
            cout << "Введите номер группы для поиска: ";
            cin >> groupNumber;
            cout << findGroup(groupNumber) << endl;
            break;
        case 3:
            displayTable();
            break;
        case 4:
            cout << "Введите номер группы для удаления: ";
            cin >> groupNumber;
            deleteGroup(groupNumber);
            break;
        case 5:
            return 0;
        default:
            cout << "Неверный выбор. Попробуйте еще раз." << endl;
            break;
        }
    }
    cout << endl;
}
