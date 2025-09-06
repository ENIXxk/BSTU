#include <iostream>
#include <string>
#include <windows.h>
using namespace std;
enum class Faculty {
    Science,
    Engineering,
    Law = 23,
    IT,
    Medicine
};
struct Date {
    unsigned day : 5;
    unsigned month : 4;
    unsigned year : 7;
};
struct Student {
    string name;
    Date admissionDate;
    string specialty;
    string group;
    Faculty faculty;
    double averageScore;
};
const int MAX_STUDENTS = 100;
Student students[MAX_STUDENTS];
int numStudents = 0;
void addStudent(const Student& student) {
    if (numStudents < MAX_STUDENTS) {
        students[numStudents++] = student;
    }
}
void sortStudents() {
    for (int i = 0; i < numStudents; ++i) {
        for (int j = i + 1; j < numStudents; ++j) {
            if (students[i].averageScore < students[j].averageScore) {
                Student temp = students[i];
                students[i] = students[j];
                students[j] = temp;
            }
        }
    }
}
void printStudent(const Student& student) {
    cout << "Имя: " << student.name << endl;
    cout << "Дата поступления: " << student.admissionDate.day << "." << student.admissionDate.month << "." << (2000 + student.admissionDate.year) << endl; // Исправлено здесь
    cout << "Специальность: " << student.specialty << endl;
    cout << "Группа: " << student.group << endl;
    cout << "Факультет: ";
    switch (student.faculty) {
    case Faculty::Science: cout << "Наука"; break;
    case Faculty::Engineering: cout << "Инженерия"; break;
    case Faculty::Law: cout << "Право"; break;
    case Faculty::IT: cout << "ИТ"; break;
    case Faculty::Medicine: cout << "Медицина"; break;
    }
    cout << endl;
    cout << "Средний балл: " << student.averageScore << endl;
    cout << endl;
}
Student* findStudentByScore(double score) {
    for (int i = 0; i < numStudents; ++i) {
        if (students[i].averageScore == score) {
            return &students[i];
        }
    }
    return nullptr;
}
void deleteStudentByScore(double score) {
    int i = 0;
    while (i < numStudents && students[i].averageScore != score) {
        ++i;
    }
    if (i < numStudents) {
        --numStudents;
        for (; i < numStudents; ++i) {
            students[i] = students[i + 1];
        }
    }
}
void inputStudent() {
    Student student;
    cout << "Введите имя студента: ";
    cin.ignore();
    getline(cin, student.name);
    cout << "Введите день поступления: ";
    unsigned int day;
    cin >> day;
    if (day > 31) {
        cout << "День должен быть в диапазоне от 1 до 31." << endl;
        return;
    }
    student.admissionDate.day = day;
    cout << "Введите месяц поступления: ";
    unsigned int month;
    cin >> month;
    if (month > 12) {
        cout << "Месяц должен быть в диапазоне от 1 до 12." << endl;
        return;
    }
    student.admissionDate.month = month;
    cout << "Введите год поступления (в формате YY): ";
    unsigned int year;
    cin >> year;
    if (year > 127) {
        cout << "Год поступления должен быть в диапазоне от 2000 до 2127." << endl;
        return;
    }
    student.admissionDate.year = year;
    cout << "Введите специальность: ";
    cin.ignore();
    getline(cin, student.specialty);
    cout << "Введите группу: ";
    cin.ignore();
    getline(cin, student.group);
    cout << "Введите номер факультета (0 - Наука, 1 - Инженерия, 2 - Право, 3 - ИТ, 4 - Медицина): ";
    int faculty;
    cin >> faculty;
    student.faculty = static_cast<Faculty>(faculty);
    cout << "Введите средний балл: ";
    cin >> student.averageScore;
    addStudent(student);
}



int main() {
    SetConsoleOutputCP(1251);
    SetConsoleCP(1251);
    Faculty f;
    Student student1;
    student1.name = "Иванов Иван Иванович";
    student1.admissionDate = { 15, 9, 20 };
    student1.specialty = "Информационные системы и технологии";
    student1.group = "IT1-1";
    student1.faculty = Faculty::IT;
    student1.averageScore = 4.5;
    addStudent(student1);
    Student student2;
    student2.name = "Петров Петр Петрович";
    student2.admissionDate = { 1, 9, 21 };
    student2.specialty = "Инженерия";
    student2.group = "ENG1-2";
    student2.faculty = Faculty::Engineering;
    student2.averageScore = 4.7;
    addStudent(student2);
    sortStudents();
    for (int i = 0; i < numStudents; ++i) {
        cout << students[i].name << " " << students[i].averageScore << endl;
    }

    while (true) {
        cout << "Меню:\n";
        cout << "1. Добавить студента\n";
        cout << "2. Вывести всех студентов\n";
        cout << "3. Удалить студента по среднему баллу\n";
        cout << "4. Найти студента по среднему баллу\n";
        cout << "5. Выход\n";
        cout << "Введите номер операции: ";
        int answ;
        cin >> answ;
        switch (answ) {
        case 1: {
            inputStudent();
            break;
        }
        case 2: {
            for (int i = 0; i < numStudents; i++) {
                printStudent(students[i]);
            }
            break;
        }
        case 3: {
            double del_score;
            cout << "Введите средний балл студента, который подлежит удалению."; cin >> del_score;
            deleteStudentByScore(del_score);
            break;
        }
        case 4: {
            double score;
            cout << "Введите искомый средний балл." << endl;
            cin >> score;
            Student* student_buff = findStudentByScore(score);
            if (student_buff != nullptr) {
                printStudent(*student_buff);
            }
            else cout << "Нет такого.";
            break;
        }
        case 5:
            return 0;
        default:
            cout << "Неверный номер операции\n";
        }
    }
    return 0;
}
