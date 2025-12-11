#include<iostream>
using namespace std;
int main(){
    // 指针所占字节空间，64位os 占8个字节；
    int a = 100;
    int *p = &a;
    cout<<"sizeof(int *)= "<<sizeof(p)<<endl;

    // 空指针,不可以访问
    int *x = NULL;
    //野指针,需避免
    int *xx = (int *)0x1100;


    const int *pp = &a;//指针指向可以修改，指向的值不可修改，常量指针
    int* const ppp= &a;//指针指向不可以修改，指针的值可以修改，指针常量
    const int *const pppp = &a;



    //指针与数组
    int arr[] = {0,1,2,3,4};
    int *q =arr;
    cout<<"the first point"<<arr[0]<<endl;
    cout<<"the first point"<<*q<<endl;
    //遍历；
    for(int i =0;i<5;i++){
        cout<<*q<<endl;
        q++;
    }

   


    system("pause");
    return 0;
}