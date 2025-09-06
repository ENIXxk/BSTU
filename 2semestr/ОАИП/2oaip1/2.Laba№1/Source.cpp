#include <iostream>
#include <windows.h>
#include <string>
#include <fstream>

using namespace std;

int main() {

	SetConsoleCP(1251);
	SetConsoleOutputCP(1251);

	ifstream readf("FILE1.txt");
	ofstream writef("FILE2.txt");

	if (!readf.is_open()) {
		cout << "Error";
		exit(0);
	}
	else {
		cout << "OK" << endl;

		string str;
		string words[50];
		int word_count = 0;
		int counter;
		string words_with_a[50];
		int counter_with_a = 0;

		while (!readf.eof()) {
			str = "";
			getline(readf, str);

			word_count = 0;
			counter = 0;

			for (int i = 0; i < str.length(); i++) {
				if (str[i] == ' ' || i == str.length() - 1) {
					if (i == str.length() - 1) {
						words[word_count] += str[i];
					}
					word_count++;
				}
				else {
					words[word_count] += str[i];
				}
			}

			for (int i = 0; i < word_count; i++) {
				for (int j = i + 1; j < word_count; j++) {
					if (words[i] == words[j]) {
						counter++;
						break;
					}
				}
			}

			if (counter > 0) {
				writef << str << endl;
			}

			int counter_of_a[50];
			for (int i = 0; i < word_count; i++) {
				counter_of_a[i] = 0;
				for (int j = 0; j < words[i].length(); j++) {
					if (words[i][j] == 'а') {
						counter_of_a[i]++;
					}
				}
			}

			int max_a = 0;
			int max_a_index = 0;

			for (int i = 0; i < word_count; i++) {
				if (counter_of_a[i] > max_a) {
					max_a = counter_of_a[i];
					max_a_index = i;
				}
			}

			if (max_a > 0) {
				words_with_a[counter_with_a] = words[max_a_index];
				counter_with_a++;
			}


			for (int i = 0; i < word_count; i++) {
				words[i] = "";
			}

		}
		int max = 0, counter_for_max = 0, index = 0;

		for (int i = 0; i < counter_with_a; i++) {
			for (int j = 0; j < words_with_a[i].length(); j++) {
				if (words_with_a[i][j] == 'а')counter_for_max++;
			}
			if (counter_for_max > max) {
				max = counter_for_max;
				index = i;
			}
			counter_for_max = 0;
		}
		writef << "Слово(первое встречающееся) с наибольшим количеством букв 'а' : " << words_with_a[index] << "!!!";
	}
	readf.close();
	writef.close();
	return 0;
}

