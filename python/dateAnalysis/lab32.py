import cvxpy as cp

print("\n" + "=" * 50)
print("问题2：优化问题求解")
print("=" * 50)

# 定义优化问题
x = cp.Variable(3)
objective = cp.Minimize(-x[0] - 0.8*x[1] - 1.2*x[2])
constraints = [
    x[0] - x[1] + x[2] <= 30,
    3*x[0] + 2*x[1] + 4*x[2] <= 42,
    3*x[0] + 2*x[1] <= 30,
    x[0] >= 0, x[1] >= 0, x[2] >= 0
]

prob = cp.Problem(objective, constraints)
result = prob.solve()

print(f"最优值 Z = {result:.4f}")
print(f"最优解: x1 = {x.value[0]:.4f}, x2 = {x.value[1]:.4f}, x3 = {x.value[2]:.4f}")

# 检查约束条件
print("\n约束条件检查:")
constraint1 = x.value[0] - x.value[1] + x.value[2]
constraint2 = 3*x.value[0] + 2*x.value[1] + 4*x.value[2]
constraint3 = 3*x.value[0] + 2*x.value[1]

print(f"约束1: x1 - x2 + x3 = {constraint1:.4f} <= 30 (满足: {constraint1 <= 30})")
print(f"约束2: 3x1 + 2x2 + 4x3 = {constraint2:.4f} <= 42 (满足: {constraint2 <= 42})")
print(f"约束3: 3x1 + 2x2 = {constraint3:.4f} <= 30 (满足: {constraint3 <= 30})")
print(f"非负约束: x1={x.value[0]:.4f}>=0, x2={x.value[1]:.4f}>=0, x3={x.value[2]:.4f}>=0")

# 检查有效约束（紧约束）
tolerance = 1e-5
active_constraints = []

if abs(constraint1 - 30) < tolerance:
    active_constraints.append("约束1: x1 - x2 + x3 <= 30")
if abs(constraint2 - 42) < tolerance:
    active_constraints.append("约束2: 3x1 + 2x2 + 4x3 <= 42")
if abs(constraint3 - 30) < tolerance:
    active_constraints.append("约束3: 3x1 + 2x2 <= 30")
if abs(x.value[0]) < tolerance:
    active_constraints.append("x1 >= 0")
if abs(x.value[1]) < tolerance:
    active_constraints.append("x2 >= 0")
if abs(x.value[2]) < tolerance:
    active_constraints.append("x3 >= 0")

print(f"\n有效约束（在最优解处取等号的约束）:")
if active_constraints:
    for constraint in active_constraints:
        print(f"  - {constraint}")
else:
    print("  没有发现有效约束")