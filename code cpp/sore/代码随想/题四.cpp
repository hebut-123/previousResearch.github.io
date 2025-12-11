#include<iostream>
using namespace std;
int main(){
    int a,n;
    while(cin>>n){
        if(n==0){
            break;
        }
        int sum =0;
        while(n--){
            cin>>a;
            sum += a;
        }
        cout<< sum <<endl;
    }
}