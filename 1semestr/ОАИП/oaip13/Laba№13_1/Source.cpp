#include <iostream>
using namespace std;
void main() {
	setlocale(LC_ALL, "Rus");
	char sentence[99];
	int counter = 0, k;
	cout << "Введите предложение "; gets_s(sentence);
	cout << sentence;
	cout << "Ввведите k "; cin >> k;
	for (int i = 0; i < strlen(sentence); i++) {
		if (sentence[i] == ' ') {
			counter++;
		}
		if (i == k && sentence[k] != ' ') {
			cout << "Номер слова: " << ++counter;
		}
		else if (i == k && sentence[k] == ' ') {
			cout << "Номер слова: " << counter;
		}

	}
}