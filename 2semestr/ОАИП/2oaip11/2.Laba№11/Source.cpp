#include <iostream>
#include <vector>
#include <cmath> // Для использования fmod

struct HashTable {
    std::vector<int> table;
    std::vector<bool> occupied;
    int collisionsModulo;
    int collisionsMultiplicative;

    HashTable() : table(32, 0), occupied(32, false), collisionsModulo(0), collisionsMultiplicative(0) {}

    void insert(int key) {
        int indexModulo = hashModulo(key);
        int indexMultiplicative = hashMultiplicative(key);

        while (occupied[indexModulo]) {
            indexModulo = (indexModulo + 1) % table.size();
            collisionsModulo++;
        }
        table[indexModulo] = key;
        occupied[indexModulo] = true;

        while (occupied[indexMultiplicative]) {
            indexMultiplicative = (indexMultiplicative + 1) % table.size();
            collisionsMultiplicative++;
        }
        table[indexMultiplicative] = key;
        occupied[indexMultiplicative] = true;
    }

    int hashModulo(int key) {
        return key % table.size();
    }

    int hashMultiplicative(int key) {
        float A = 0.6180339887;
        return static_cast<int>(table.size() * fmod(key * A, 1));
    }
};

void printResults(HashTable& ht, int key) {
    std::cout << "Ключ: " << key << std::endl;
    std::cout << "Хэш (модульно): " << ht.hashModulo(key) << std::endl;
    std::cout << "Хэш (мультипликативно): " << ht.hashMultiplicative(key) << std::endl;
}

int main() {
    setlocale(LC_CTYPE, "Rus");
    HashTable ht;
    int keys[] = { 10, 22, 31, 4, 5, 15, 28, 17, 88, 59 };

    for (int key : keys) {
        ht.insert(key);
    }
    for (int key : keys) {
        printResults(ht, key);
    }
    std::cout << "Коллизии (модульное хеширование): " << ht.collisionsModulo << std::endl;
    std::cout << "Коллизии (мультипликативное хеширование): " << ht.collisionsMultiplicative << std::endl;

    return 0;
}
