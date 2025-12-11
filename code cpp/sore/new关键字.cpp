#include<iostream>
using namespace std;

int *func(){
    int *p= new int (10);//new返回的是该数据类型的指针
    return p;
}
void test(){
    int *p = func();
    cout<< *p<<endl;


    delete p ;
    cout<<*p<<endl;
}

//在堆区开辟数组
void test01(){
    int *arr = new int [10];
    for(int i =0;i<10;i++){
        arr[i] =10;
    }
    for(int i =0;i<10;i++){
        cout<<arr[i]<<endl;
    }
    delete []arr;  //释放数组
}


int main(){
    test();
    test01();
}