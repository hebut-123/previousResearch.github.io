#include<iostream>
using namespace std;

//指针与函数
int swap(int *p,int *pp){
    int temp = *p;
     *p = *pp;
    *pp = temp;
}
int main(){
    int a = 10;
    int  b = 20;
    swap(&a,&b);
    cout<<"a="<<a   <<"\nb="<<b<<endl;

    system("pause");
    return 0;
}
