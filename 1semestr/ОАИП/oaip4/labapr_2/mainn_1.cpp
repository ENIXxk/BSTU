#include <iostream>
using namespace std;
void main() {	
	setlocale(LC_CTYPE, "Russian");
	double A, B, C, score;
	cout << "¬ведите количество сбитых самолетов "; cin >> A;
	cout << "¬ведите количество сбитых ракет "; cin >> B;
	cout << "¬ведите количество сбитых спутников "; cin >> C;
	score = A * 50 + B * 100 + C * 200;
	cout << "¬аш итоговый счет = " << score;
}