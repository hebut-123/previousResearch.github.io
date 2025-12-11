#include<iostream>
using namespace std;
// int& func(){
//     int a =100;
//     return a;
// }
int& func01(){
    static int a = 10; //静态局部变量
    return a;
}



int main(){
    
    // int &x = func(); //错误
    // cout << x << endl; //错误
    //函数返回局部变量的引用是错误的


    int &xu01 = func01();
    cout << xu01 << endl; //正确
    //函数返回静态局部变量的引用是正确的


    func01() = 100; //可以修改静态局部变量的值
    cout << xu01 << endl; //正确

    system("pause");
    return 0;
}