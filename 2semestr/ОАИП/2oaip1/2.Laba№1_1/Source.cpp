#include <iostream>
#include <fstream>
#include <string>
#include <windows.h>
using namespace std;

void for_file1(ofstream& f) {
    string just_str;
    getline(cin, just_str);
    f << just_str;
    f.close();
}

void read_and_split(ifstream& readf, int k) {
    string just_str;
    string just_str05;
    string just_str1;
    if (readf.is_open()) {
        getline(readf, just_str);
        if (k <= just_str.length()) {
            just_str05 = just_str.substr(0, k);
            just_str1 = just_str.substr(k);
            cout << "Первая подстрока: " << just_str05 << endl;
            cout << "Вторая подстрока: " << just_str1 << endl;
        }
        else {
            cout << just_str.length();
            cout << "Число k больше длины строки." << endl;
        }
        readf.close();
    }
    else {
        cout << "Не удалось открыть файл." << endl;
    }
}

int main() {
    SetConsoleCP(1251);
    SetConsoleOutputCP(1251);
    int k;
    cout << "Введите строку" << endl;
    ofstream writef("START.txt");
    for_file1(writef);
    cout << "Введите число k: ";
    cin >> k;

    ifstream readf("START.txt");
    read_and_split(readf, k);
    return 0;
}
