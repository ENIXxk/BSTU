#include <iostream>
#include <ctime>
using namespace std;

int main() {
    srand(0);
    int n, numGreater = 0, numLesser = 0, index = 0;
    cin >> n;
    int* mas = new int[2 * n + 1];

    for (int i = 0; i < 2 * n + 1; i++) {
        mas[i] = rand() % 40;
        cout << mas[i] << " ";
    }

    for (int i = 0; i < 2 * n + 1; i++) {
        numGreater = 0;
        numLesser = 0;
        //---------------------------------------------
        //---------------------------------------------
        for (int j = 0; j < 2 * n + 1; j++) {
            if ((i != j) && (mas[i] >= mas[j])) { numGreater += 1; }
            if ((i != j) && (mas[i] <= mas[j])) { numLesser += 1; }
        }
        //---------------------------------------------
        //---------------------------------------------

        if (numGreater == numLesser) {
            index = i;
            break;
        }
    
    }
    cout << endl;
    cout << mas[index];
    return 0;
}