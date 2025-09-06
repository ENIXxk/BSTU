#include <iostream>
#include <vector>
using namespace std;

struct Node {
    int data;
    Node* left;
    Node* right;
};

Node* newNode(int data) {
    Node* node = new Node();
    node->data = data;
    node->left = node->right = NULL;
    return node;
}

Node* insert(Node* node, int data) {
    if (node == NULL) return newNode(data);
    if (data < node->data)
        node->left = insert(node->left, data);
    else if (data > node->data)
        node->right = insert(node->right, data);
    return node;
}

void levelSum(Node* node, int level, vector<int>& sums) {
    if (node == NULL) return;
    if (level == sums.size())
        sums.push_back(0);
    sums[level] += node->data;
    levelSum(node->left, level + 1, sums);
    levelSum(node->right, level + 1, sums);
}

void printLevelSums(Node* root) {
    vector<int> sums;
    levelSum(root, 0, sums);
    for (int i = 0; i < sums.size(); i++)
        cout << "Уровень " << i << ": " << sums[i] << endl;
}

int main() {
    setlocale(LC_ALL, "Rus");
    Node* root = NULL;
    root = insert(root, 3);
    insert(root, 25);
    insert(root, 7);
    insert(root, 30);
    insert(root, 8);
    insert(root, 9);
    insert(root, 2);
    printLevelSums(root);
    return 0;
}    
