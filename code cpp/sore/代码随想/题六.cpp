#include<iostream>
using namespace std;
int main(){
    int n,a,b;
    cin >> n;
        while(n--){
            cin >> a;
            int sum= 0;
            while(a--){
                cin>> b;
                sum += b;
            }
            cout<< sum <<endl;
            if(n!= 0 ) cout << endl;
        }
    
}