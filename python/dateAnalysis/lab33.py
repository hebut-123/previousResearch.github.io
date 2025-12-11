import matplotlib.pyplot as plt
import numpy as np

print("\n" + "=" * 50)
print("问题3：生活花费曲线拟合")
print("=" * 50)

# 模拟过去12个月的生活花费数据（单位：元）
# 请用您的实际数据替换下面的数据
months = np.arange(1, 13)
# 模拟数据：基本趋势 + 随机波动
np.random.seed(123)  # 为了结果可重现
actual_spending = np.array([2800, 2950, 3100, 2900, 3200, 3300, 
                          3400, 3150, 3250, 3350, 3450, 3600]) + np.random.normal(0, 100, 12)

print("模拟的12个月生活花费:")
for i, (month, spending) in enumerate(zip(months, actual_spending)):
    print(f"第{month}月: {spending:.2f}元")

# 拟合曲线
# 一次多项式拟合
coeff1 = np.polyfit(months, actual_spending, 1)
poly1 = np.poly1d(coeff1)

# 二次多项式拟合
coeff2 = np.polyfit(months, actual_spending, 2)
poly2 = np.poly1d(coeff2)

# 三次多项式拟合
coeff3 = np.polyfit(months, actual_spending, 3)
poly3 = np.poly1d(coeff3)

# 生成拟合曲线数据
months_fine = np.linspace(1, 12, 100)
fit1 = poly1(months_fine)
fit2 = poly2(months_fine)
fit3 = poly3(months_fine)

# 计算拟合优度 R²
def r_squared(y_true, y_pred):
    ss_res = np.sum((y_true - y_pred) ** 2)
    ss_tot = np.sum((y_true - np.mean(y_true)) ** 2)
    return 1 - (ss_res / ss_tot)

r2_1 = r_squared(actual_spending, poly1(months))
r2_2 = r_squared(actual_spending, poly2(months))
r2_3 = r_squared(actual_spending, poly3(months))

# 绘图
plt.figure(figsize=(12, 8))
plt.scatter(months, actual_spending, color='black', s=80, zorder=5, label='实际花费')
plt.plot(months_fine, fit1, 'r-', linewidth=3, label=f'一次拟合 (R²={r2_1:.4f})')
plt.plot(months_fine, fit2, 'g--', linewidth=3, label=f'二次拟合 (R²={r2_2:.4f})')
plt.plot(months_fine, fit3, 'b:', linewidth=3, label=f'三次拟合 (R²={r2_3:.4f})')

plt.xlabel('月份', fontsize=12)
plt.ylabel('生活花费 (元)', fontsize=12)
plt.title('过去12个月生活花费曲线拟合', fontsize=14)
plt.legend(fontsize=12)
plt.grid(True, alpha=0.3)
plt.xticks(months)
plt.tight_layout()
plt.show()

print(f"\n拟合方程:")
print(f"一次拟合: y = {coeff1[0]:.2f}x + {coeff1[1]:.2f}, R² = {r2_1:.4f}")
print(f"二次拟合: y = {coeff2[0]:.2f}x² + {coeff2[1]:.2f}x + {coeff2[2]:.2f}, R² = {r2_2:.4f}")
print(f"三次拟合: y = {coeff3[0]:.2f}x³ + {coeff3[1]:.2f}x² + {coeff3[2]:.2f}x + {coeff3[3]:.2f}, R² = {r2_3:.4f}")