#include<stdio.h>
#include<stdbool.h>
#define MAX 100

bool zifan(int arr[MAX][MAX],int hang){
    for(int i =0;i< hang;i++){
        if(arr[i][i] != 1){
            return false;
        }
    }
    return true;
}
bool fanzifan(int arr[MAX][MAX],int hang){
    for(int i =0;i<hang;i++){
        if(arr[i][i] == 1){
            return false;
        }
    }
    return true;
}
bool duichen (int arr[MAX][MAX],int hang){
    for(int i =0;i<hang;i++){
        for(int j = 0 ; j< hang ;j++){
            if(arr[i][j]!= arr[j][i]){
                return false;
            }
        }
    }
    return true;
}
bool fanduichen (int arr[MAX][MAX],int hang){
    for(int i =0;i<hang;i++){
        for(int j =0;j<hang;j++){
            if(i!= j && arr[i][j] == 1&& arr[j][i] == 1){
                return false;
            }
        }
    }
    return true;
}
bool chuan (int arr[MAX][MAX],int hang){
    for(int i =0;i<hang;i++){
        for(int j =0;j<hang;j++){
            for(int k =0;k<hang;k++){
                if(arr[i][j] == 1&&arr[j][k] ==1&&arr[i][k] != 1){
                    return false;
                }
            }
        }
        
    }
    return true;
}
void zifanbao(int arr[MAX][MAX],int hang){
    for(int i =0;i<hang;i++){
        arr[i][i] = 1;
    }
}
void duichenbao(int arr[MAX][MAX],int hang){
    for(int i =0;i<hang;i++){
        for(int j =0;j<hang ;j++){
            if(arr[i][j] == 1||arr[j][i] ==1){
                arr[i][j] = arr[j][i] =1;
            }
        }
    }
}

void transitivebao(int arr[MAX][MAX], int n) {
    int A[MAX][MAX];

     // 初始化A为输入矩阵
    for (int i = 0; i < n; i++) {
        for (int j = 0; j < n; j++) {
            A[i][j] = arr[i][j];
        }
    }

    for(int i =0;i<n;i++){
        for(int  j =0;j<n;j++){
            if(A[j][i] == i){
                for(int k =0;k<n;k++){
                    A[j][k] = A[j][k] || A[i][k];
                }
            }
        }
    }

    for (int i = 0; i < n; i++) {
        for (int j = 0; j < n; j++) {
            arr[i][j] = A[i][j];
        }
    }
}
void print(int arr[MAX][MAX], int n) {
    for (int i = 0; i < n; i++) {
        for (int j = 0; j < n; j++) {
            printf("%d ", arr[i][j]);
        }
        printf("\n");
    }
}


int main(){
    int hang;
    int arr[MAX][MAX];
    printf("请输入矩阵的大小 (n):");
    scanf("%d",&hang);
    printf("请输入关系矩阵 (n x n):\n");
    for(int i = 0;i < hang; i++){
        for(int j =0 ;j <hang ; j++){
            scanf("%d",&arr[i][j]);
        }
    }
    
    printf("关系是否自反: %s\n", zifan(arr,hang) ? "是" : "否");
    printf("关系是否反自反: %s\n", fanzifan(arr,hang) ? "是" : "否");
    printf("关系是否对称: %s\n", duichen(arr,hang) ? "是" : "否");
    printf("关系是否反对称: %s\n", fanduichen(arr,hang) ? "是" : "否");
    printf("关系是否传递: %s\n", chuan(arr,hang) ? "是" : "否");

    // 自反闭包
    printf("\n自反闭包:\n");
    zifanbao(arr,hang);
    print(arr,hang);

    // 对称闭包
    printf("\n对称闭包:\n");
    duichenbao(arr,hang);
    print(arr,hang);

    // 传递闭包
    printf("\n传递闭包:\n");
    transitivebao(arr,hang);
    print(arr,hang);
    return 0;
}