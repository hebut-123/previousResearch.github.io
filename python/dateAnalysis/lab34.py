from scipy.integrate import odeint
import matplotlib.pyplot as plt
import numpy as np

print("\n" + "=" * 50)
print("问题4：微分方程求解")
print("=" * 50)

# 微分方程: xy' + y - exp(x) = 0
# 转换为: y' = (exp(x) - y)/x

def dy_dx(y, x):
    return (np.exp(x) - y) / x

# 初始条件
x0 = 1.0
y0 = 2 * np.exp(1)  # y(1) = 2e

print(f"求解微分方程: xy' + y - exp(x) = 0")
print(f"初始条件: y({x0}) = {y0:.4f}")

# 求解区间
x_range = np.linspace(1, 5, 100)

# 求解微分方程
solution = odeint(dy_dx, y0, x_range)
y_solution = solution.flatten()

# 解析解（精确解）
# 该方程的通解为: y = (e^x + C)/x
# 代入初始条件: 2e = (e + C)/1 => C = 2e^2 - e
C = 2 * np.exp(2) - np.exp(1)
y_analytical = (np.exp(x_range) + C) / x_range

# 计算数值解与解析解的误差
error = np.abs(y_solution - y_analytical)

print(f"\n解函数在几个点的值:")
print(f"y(1) = {y_solution[0]:.4f} (精确值: {y_analytical[0]:.4f})")
print(f"y(2) = {y_solution[25]:.4f} (精确值: {y_analytical[25]:.4f})")
print(f"y(3) = {y_solution[50]:.4f} (精确值: {y_analytical[50]:.4f})")
print(f"y(4) = {y_solution[75]:.4f} (精确值: {y_analytical[75]:.4f})")
print(f"y(5) = {y_solution[-1]:.4f} (精确值: {y_analytical[-1]:.4f})")
print(f"\n最大误差: {np.max(error):.6e}")

# 绘图
plt.figure(figsize=(12, 8))

# 解函数图形
plt.subplot(2, 1, 1)
plt.plot(x_range, y_solution, 'b-', linewidth=3, label='数值解')
plt.plot(x_range, y_analytical, 'r--', linewidth=2, label='解析解', alpha=0.7)
plt.xlabel('x')
plt.ylabel('y(x)')
plt.title('微分方程解: xy\' + y - exp(x) = 0, y(1) = 2e')
plt.legend()
plt.grid(True, alpha=0.3)

# 误差图形
plt.subplot(2, 1, 2)
plt.plot(x_range, error, 'g-', linewidth=2)
plt.xlabel('x')
plt.ylabel('绝对误差')
plt.title('数值解与解析解的误差')
plt.grid(True, alpha=0.3)

plt.tight_layout()
plt.show()

print(f"\n解析解表达式: y(x) = (e^x + {C:.4f})/x")