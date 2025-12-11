#include <stdio.h>
#include <stdint.h>

// CRC8 多项式：x^8 + x^2 + x + 1 (即 0x07)
#define POLYNOMIAL 0x07

// 计算CRC8
uint8_t calculate_crc8(uint8_t crc, uint8_t data) {
    crc ^= data;  // 初始CRC值和数据字节进行异或操作

    // 逐位运算，按照CRC8的标准多项式进行处理
    for (int i = 0; i < 8; i++) {  // 对数据的每一位进行运算
        if (crc & 0x80) {  // 如果CRC的最高位为1
            crc = (crc << 1) ^ POLYNOMIAL;  // CRC左移一位，并与多项式做异或
        }
        else {
            crc = crc << 1;  // 如果CRC的最高位为0，直接左移一位
        }
    }

    return crc;
}

// 随机生成数据
void generate_random_data(uint8_t data[100]) {
    for (int i = 0; i < 100; i++) {
        data[i] = rand() % 256;  // 生成0到255之间的随机数（8位数据）
    }
}

// 计算并显示CRC8
void calculate_and_display_crc(uint8_t data[100], uint8_t crc[100]) {
    for (int i = 0; i < 100; i++) {
        crc[i] = calculate_crc8(0x00, data[i]);  // 初始CRC值为0x00
        printf("Data %d: CRC = 0x%02X\n", i, crc[i]);
    }
}

int main() {
    uint8_t data[100];    // 存储生成的数据
    uint8_t crc[100];     // 存储CRC8结果

    // 1. 随机生成100个数据
    generate_random_data(data);
    printf("Generated Data:\n");
    for (int i = 0; i < 100; i++) {
        printf("Data %d: 0x%02X\n", i, data[i]);
    }

    // 2. 计算并显示100个数据的CRC8
    printf("\nCalculated CRC8 Results:\n");
    calculate_and_display_crc(data, crc);

    return 0;
}
