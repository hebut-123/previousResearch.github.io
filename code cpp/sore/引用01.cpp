#include<iostream>
using namespace std;

void swap(int &a,int &b){
    int temp = a;
    a = b;
    b = temp;
}
void swap01(int *a,int *b){
    int temp = *a;
    *a = *b;
    *b = temp;
}
int main(){

    int a =10;
    int b =15;
    swap01(&a,&b);
    cout << "a的值是" << a << endl;
    cout << "b的值是" << b << endl;
    swap(a,b);
    cout << "a的值是" << a << endl;
    cout << "b的值是" << b << endl;
    //引用的本质是指针
    system("pause");    
    return 0;
}