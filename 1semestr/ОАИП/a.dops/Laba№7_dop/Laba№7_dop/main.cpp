//#2
#include <iostream>
using namespace std;
void main() {
    setlocale(LC_CTYPE, "Rus");
    int sum = 100, counter = 0;
    for (int i = 0; i <= sum / 50; i++) {
        int rest1 = sum - i * 50;
        for (int j = 0; j <= rest1 / 20; j++) {
            int rest2 = rest1 - j * 20;
            for (int k = 0; k <= rest2 / 5; k++) {
                int rest3 = rest2 - k * 5;
                if (rest3 % 2 == 0) {
                    counter += 1;
                }
            }
        }
    }
    cout << "Количество способов набора 1 рубля = " << counter << endl;
}