#include<iostream>
using namespace std;
int main(){
    int a =10;
    int &b = a; //引用
    cout << "a的值是" << endl;
    cout << "b" << b << endl;
    b = 100;
    cout << "a" << a << endl;
    cout << "b" << b << endl;
    //引用的本质是指针
    system("pause");
    return 0;

    //引用必须初始化；int &b; //错误
    //引用不能改变引用的对象；int a = 10; int b = 20; b = a; //错误
}